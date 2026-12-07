using System;
using System.Collections.Generic;

namespace CashPointDesk.Domain
{
    public enum Direction
    {
        BuyFromClient,   // покупаем валюту у клиента: валюта приходит, рубли уходят
        SellToClient     // продаём валюту клиенту: валюта уходит, рубли приходят
    }

    public class CurrencyInfo
    {
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public int MinorUnits { get; set; }
        public bool IsActive { get; set; }
    }

    public class RateInfo
    {
        public long Id { get; set; }
        public string CurrencyCode { get; set; } = "";
        public decimal Buy { get; set; }
        public decimal Sell { get; set; }
        public DateTime ValidFrom { get; set; }
        public string Author { get; set; } = "";
    }

    public class ShiftInfo
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string Login { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime OpenedAt { get; set; }
        public bool IsOpen => Status == "open";
    }

    // Параметры, которые форма передаёт в сервис
    public class ExchangeRequest
    {
        public string CurrencyCode { get; set; } = "";
        public Direction Direction { get; set; }
        public decimal ForeignAmount { get; set; }
        public decimal CommissionRub { get; set; }
        public string IdempotencyKey { get; set; } = "";
    }

    // Результат предварительного расчёта
    public class Quote
    {
        public string CurrencyCode = "";
        public int MinorUnits;
        public decimal Rate;
        public long RateId;
        public long ForeignMinor;      // сумма в валюте, в минорных единицах
        public long RubMinor;          // сумма по курсу, в копейках
        public long CommissionMinor;   // комиссия, в копейках
        public long TotalMinor;        // итог к выдаче/приёму, в копейках
        public bool IdentificationRequired;
        public bool CanExecute;
        public List<string> Checks = new List<string>();
    }

    public class TransactionRow
    {
        public string No = "";
        public DateTime CreatedAt;
        public string CurrencyCode = "";
        public string Direction = "";
        public long ForeignMinor;
        public decimal Rate;
        public long TotalMinor;
        public string Status = "";
    }

    // Деньги внутри системы хранятся целыми минорными единицами.
    // В SQLite нет десятичного типа, REAL теряет копейки.
    public static class Money
    {
        public static long Scale(int minorUnits)
        {
            long s = 1;
            for (int i = 0; i < minorUnits; i++) s *= 10;
            return s;
        }

        public static long ToMinor(decimal value, int minorUnits)
        {
            return (long)Math.Round(value * Scale(minorUnits), 0, MidpointRounding.AwayFromZero);
        }

        public static decimal ToMajor(long minor, int minorUnits)
        {
            return minor / (decimal)Scale(minorUnits);
        }

        public static string Format(long minor, int minorUnits)
        {
            return ToMajor(minor, minorUnits).ToString("N" + minorUnits);
        }
    }
}