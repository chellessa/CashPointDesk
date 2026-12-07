using System;

namespace CashPointDesk.Domain
{
    public class UserInfo
    {
        public long Id { get; set; }
        public string Login { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "";
        public bool IsActive { get; set; }
    }

    public class RateHistoryInfo
    {
        public long Id { get; set; }
        public string CurrencyCode { get; set; } = "";
        public decimal Buy { get; set; }
        public decimal Sell { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string Author { get; set; } = "";
        public bool IsCurrent => ValidTo == null;
    }
}