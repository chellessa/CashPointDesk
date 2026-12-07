using System;
using System.Collections.Generic;
using System.Text;
using CashPointDesk.Domain;
using CashPointDesk.Infrastructure;

namespace CashPointDesk.Application
{
    public class ExchangeService
    {
        private readonly ExchangeRepository _repository;

        // Порог, выше которого требуется идентификация клиента (проводится вне приложения)
        private const long IdentThresholdMinor = 4000000; // 40 000,00 руб в копейках

        public ExchangeService(ExchangeRepository repository)
        {
            _repository = repository;
        }

        // ЕДИНОЕ правило комиссии для обоих направлений:
        //   покупка у клиента: R = round(F * Kп, 2) - C  (клиент получает меньше рублей)
        //   продажа клиенту:   R = round(F * Kпр, 2) + C (клиент платит больше рублей)
        // Округляется произведение, комиссия добавляется уже к целым копейкам.
        public Quote Calculate(ExchangeRequest request, long shiftId)
        {
            var quote = new Quote { CurrencyCode = request.CurrencyCode };
            var checks = new List<string>();

            CurrencyInfo? currency = _repository.GetCurrency(request.CurrencyCode);
            if (currency == null) throw new InvalidOperationException("Валюта отсутствует в справочнике.");
            quote.MinorUnits = currency.MinorUnits;

            RateInfo? rate = _repository.GetActiveRate(currency.Code);
            ShiftInfo? shift = shiftId > 0 ? _repository.GetShift(shiftId) : null;

            checks.Add(shift != null && shift.IsOpen
                ? "OK   Смена открыта, кассир " + shift.Login
                : "ОШИБКА   Смена закрыта — проведение запрещено");

            checks.Add(currency.IsActive
                ? "OK   Валюта " + currency.Code + " активна"
                : "ОШИБКА   Валюта отключена администратором");

            checks.Add(rate != null
                ? "OK   Курс действует с " + rate.ValidFrom.ToString("dd.MM.yyyy HH:mm") + ", автор " + rate.Author
                : "ОШИБКА   Действующий курс не найден");

            if (rate == null)
            {
                quote.Checks = checks;
                quote.CanExecute = false;
                return quote;
            }

            quote.Rate = request.Direction == Direction.BuyFromClient ? rate.Buy : rate.Sell;
            quote.RateId = rate.Id;

            long scale = Money.Scale(currency.MinorUnits);
            decimal scaled = request.ForeignAmount * scale;
            bool exact = Math.Abs(scaled - Math.Round(scaled)) < 0.000001m;
            quote.ForeignMinor = Money.ToMinor(request.ForeignAmount, currency.MinorUnits);

            checks.Add(request.ForeignAmount <= 0
                ? "ОШИБКА   Сумма должна быть больше нуля"
                : (exact
                    ? "OK   Сумма кратна минорной единице валюты (" + currency.MinorUnits + " зн.)"
                    : "ОШИБКА   У валюты " + currency.Code + " не может быть дробных долей"));

            checks.Add(request.CommissionRub < 0
                ? "ОШИБКА   Комиссия не может быть отрицательной"
                : "OK   Комиссия задана корректно");

            checks.Add(rate.Buy < rate.Sell
                ? "OK   Спред корректен: курс покупки ниже курса продажи"
                : "ОШИБКА   Курс покупки не ниже курса продажи");

            decimal product = Money.ToMajor(quote.ForeignMinor, currency.MinorUnits) * quote.Rate;
            quote.RubMinor = Money.ToMinor(product, 2);
            quote.CommissionMinor = Money.ToMinor(request.CommissionRub, 2);
            quote.TotalMinor = request.Direction == Direction.BuyFromClient
                ? quote.RubMinor - quote.CommissionMinor
                : quote.RubMinor + quote.CommissionMinor;

            checks.Add(quote.TotalMinor > 0
                ? "OK   Итоговая сумма положительная"
                : "ОШИБКА   Итог неположительный: комиссия больше суммы обмена");

            long rub = _repository.GetBalanceMinor("RUB");
            long foreign = _repository.GetBalanceMinor(currency.Code);
            bool enough = request.Direction == Direction.BuyFromClient
                ? rub >= quote.TotalMinor
                : foreign >= quote.ForeignMinor;

            checks.Add(enough
                ? "OK   Наличности в кассе достаточно"
                : "ОШИБКА   Недостаточно наличности для выдачи");

            quote.IdentificationRequired = quote.TotalMinor >= IdentThresholdMinor;
            checks.Add(quote.IdentificationRequired
                ? "ВНИМАНИЕ   Сумма от 40 000 руб: требуется идентификация клиента"
                : "OK   Ниже порога идентификации");

            quote.Checks = checks;
            quote.CanExecute = shift != null && shift.IsOpen && currency.IsActive
                && request.ForeignAmount > 0 && exact && request.CommissionRub >= 0
                && rate.Buy < rate.Sell && quote.TotalMinor > 0 && enough;
            return quote;
        }

        public string Execute(ExchangeRequest request, long cashierId, long shiftId)
        {
            ShiftInfo? shift = _repository.GetShift(shiftId);
            if (shift == null || !shift.IsOpen)
                throw new InvalidOperationException("Операции вне открытой смены запрещены.");

            if (_repository.KeyExists(request.IdempotencyKey))
                throw new InvalidOperationException("Такая операция уже проведена: повторное нажатие заблокировано.");

            // Все проверки и запись — в одной транзакции.
            return Db.RunInTransaction(() =>
            {
                Quote quote = Calculate(request, shiftId);
                if (!quote.CanExecute)
                    throw new InvalidOperationException("Операция отклонена проверками. Данные не изменены.");

                long rub = _repository.GetBalanceMinor("RUB");
        
                long foreign = _repository.GetBalanceMinor(request.CurrencyCode);
                long newRub, newForeign;

                if (request.Direction == Direction.BuyFromClient)
                {
                    newRub = rub - quote.TotalMinor;
                    newForeign = foreign + quote.ForeignMinor;
                }
                else
                {
                    newRub = rub + quote.TotalMinor;
                    newForeign = foreign - quote.ForeignMinor;
                }

                string publicNo = _repository.NextPublicNo();
                _repository.InsertTransaction(publicNo, shiftId, cashierId, request, quote);
                _repository.SetBalanceMinor("RUB", newRub);
                _repository.SetBalanceMinor(request.CurrencyCode, newForeign);
                _repository.WriteAudit(cashierId, "Проведение обмена", "exchange_transactions", publicNo,
                    "RUB=" + rub + "; " + request.CurrencyCode + "=" + foreign,
                    "RUB=" + newRub + "; " + request.CurrencyCode + "=" + newForeign);

                return publicNo;
            });
        }

        // Текст внутренней квитанции. Реквизиты — по приложению 3 к Инструкции Банка России № 136-И.
        public string BuildReceipt(string publicNo, ExchangeRequest request, Quote quote)
        {
            var text = new StringBuilder();
            text.AppendLine("CASHPOINT DESK");
            text.AppendLine("Подтверждающий документ по операции обмена");
            text.AppendLine("(учебная форма, не является кассовым документом банка)");
            text.AppendLine("----------------------------------------");
            text.AppendLine("Номер операции:   " + publicNo);
            text.AppendLine("Дата и время:     " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
            text.AppendLine("Вид операции:     " + (request.Direction == Direction.BuyFromClient
                ? "покупка валюты у клиента" : "продажа валюты клиенту"));
            text.AppendLine("Валюта:           " + quote.CurrencyCode);
            text.AppendLine("Сумма в валюте:   " + Money.Format(quote.ForeignMinor, quote.MinorUnits));
            text.AppendLine("Курс:             " + quote.Rate.ToString("N4"));
            text.AppendLine("Сумма по курсу:   " + Money.Format(quote.RubMinor, 2) + " RUB");
            text.AppendLine("Комиссия:         " + Money.Format(quote.CommissionMinor, 2) + " RUB");
            text.AppendLine("ИТОГО:            " + Money.Format(quote.TotalMinor, 2) + " RUB");
            text.AppendLine("Идентификация:    " + (quote.IdentificationRequired ? "требуется" : "не требуется"));
            return text.ToString();
        }
    }
}