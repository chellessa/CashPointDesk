using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using CashPointDesk.Domain;
using CashPointDesk.Infrastructure;

namespace CashPointDesk
{
    public partial class RatesForm : Form
    {
        private readonly ExchangeRepository _repository = new ExchangeRepository();

        public RatesForm()
        {
            InitializeComponent();
            if (DesignMode) return;

            colCurCurrency.DataPropertyName = nameof(CurrencyRow.Currency);
            colCurBuy.DataPropertyName = nameof(CurrencyRow.Buy);
            colCurSell.DataPropertyName = nameof(CurrencyRow.Sell);
            colCurSince.DataPropertyName = nameof(CurrencyRow.Since);
            colCurAuthor.DataPropertyName = nameof(CurrencyRow.Author);

            colHisFrom.DataPropertyName = nameof(HistoryRow.From);
            colHisTo.DataPropertyName = nameof(HistoryRow.To);
            colHisBuy.DataPropertyName = nameof(HistoryRow.Buy);
            colHisSell.DataPropertyName = nameof(HistoryRow.Sell);
            colHisAuthor.DataPropertyName = nameof(HistoryRow.Author);

            dgvCurrencies.SelectionChanged += dgvCurrencies_SelectionChanged;
            btnSave.Click += btnSave_Click;
            btnClose.Click += btnClose_Click;
            Load += RatesForm_Load;
            var btnExpire = new Button
            {
                Text = "Снять курс с действия",
                Location = new Point(390, 32),
                Size = new Size(210, 38),
                Name = "btnExpire"
            };
            btnExpire.Click += btnExpire_Click;
            grpNew.Controls.Add(btnExpire);
        }
        private void btnExpire_Click(object? sender, EventArgs e)
        {
            if (dgvCurrencies.CurrentRow?.DataBoundItem is not CurrencyRow row)
            {
                MessageBox.Show(this, "Выберите валюту.", "Курсы",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show(this,
                "Снять действующий курс " + row.Code + "?\nОперации по этой валюте будут заблокированы до установки нового курса.",
                "Курсы", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                _repository.ExpireRate(row.Code, Session.UserId);
                FillCurrencies();
                FillHistory(row.Code);
                MessageBox.Show(this, "Курс снят с действия.", "Курсы",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Курс не снят",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RatesForm_Load(object? sender, EventArgs e)
        {
            // Повторная проверка прав внутри формы: обойти её через прямой вызов нельзя.
            if (!Session.IsAdmin)
            {
                MessageBox.Show(this, "Доступ запрещён: раздел доступен только администратору.",
                    "Права доступа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            FillCurrencies();
        }

        private void FillCurrencies()
        {
            var rows = new List<CurrencyRow>();
            foreach (CurrencyInfo currency in _repository.GetCurrencies(true))
            {
                if (currency.Code == "RUB") continue;
                RateInfo? rate = _repository.GetActiveRate(currency.Code);
                if (rate == null) continue;

                rows.Add(new CurrencyRow
                {
                    Code = currency.Code,
                    Currency = currency.Code + " — " + currency.Name,
                    Buy = rate.Buy.ToString("N4"),
                    Sell = rate.Sell.ToString("N4"),
                    Since = rate.ValidFrom.ToString("dd.MM.yyyy HH:mm"),
                    Author = rate.Author,
                    BuyValue = rate.Buy,
                    SellValue = rate.Sell
                });
            }
            dgvCurrencies.DataSource = rows;
        }

        private void dgvCurrencies_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvCurrencies.CurrentRow?.DataBoundItem is not CurrencyRow row) return;
            FillHistory(row.Code);
            numBuy.Value = row.BuyValue;
            numSell.Value = row.SellValue;
        }

        private void FillHistory(string code)
        {
            var rows = new List<HistoryRow>();
            foreach (RateHistoryInfo item in _repository.GetRateHistory(code))
            {
                rows.Add(new HistoryRow
                {
                    From = item.ValidFrom.ToString("dd.MM.yyyy HH:mm:ss"),
                    To = item.ValidTo == null ? "действует" : item.ValidTo.Value.ToString("dd.MM.yyyy HH:mm:ss"),
                    Buy = item.Buy.ToString("N4"),
                    Sell = item.Sell.ToString("N4"),
                    Author = item.Author
                });
            }
            dgvHistory.DataSource = rows;
            lblHistory.Text = "История курсов " + code + " (записей: " + rows.Count + ")";
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (dgvCurrencies.CurrentRow?.DataBoundItem is not CurrencyRow row)
            {
                MessageBox.Show(this, "Выберите валюту в списке.", "Курсы",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _repository.SetNewRate(row.Code, numBuy.Value, numSell.Value, Session.UserId);
                string code = row.Code;
                FillCurrencies();
                FillHistory(code);
                MessageBox.Show(this,
                    "Новый курс " + code + " установлен.\nПрежняя запись закрыта, проведённые операции не пересчитаны.",
                    "Курсы", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Курс не сохранён",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object? sender, EventArgs e) => Close();

        private class CurrencyRow
        {
            public string Code { get; set; } = "";
            public string Currency { get; set; } = "";
            public string Buy { get; set; } = "";
            public string Sell { get; set; } = "";
            public string Since { get; set; } = "";
            public string Author { get; set; } = "";
            public decimal BuyValue { get; set; }
            public decimal SellValue { get; set; }
        }

        private class HistoryRow
        {
            public string From { get; set; } = "";
            public string To { get; set; } = "";
            public string Buy { get; set; } = "";
            public string Sell { get; set; } = "";
            public string Author { get; set; } = "";
        }
    }
}