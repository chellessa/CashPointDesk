using System;

namespace CashPointDesk.Domain
{
    public class AuditEntry
    {
        public long Id { get; set; }
        public DateTime At { get; set; }
        public string Login { get; set; } = "";
        public string Action { get; set; } = "";
        public string Entity { get; set; } = "";
        public string EntityId { get; set; } = "";
        public string OldValue { get; set; } = "";
        public string NewValue { get; set; } = "";
    }

    public class ShiftListItem
    {
        public long Id { get; set; }
        public string Text { get; set; } = "";
        public string Login { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime OpenedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public string OpeningJson { get; set; } = "";
    }

    public class OperationInfo
    {
        public long Id { get; set; }
        public string No { get; set; } = "";
        public long ShiftId { get; set; }
        public string CurrencyCode { get; set; } = "";
        public string Direction { get; set; } = "";
        public long ForeignMinor { get; set; }
        public decimal Rate { get; set; }
        public long RateId { get; set; }
        public long RubMinor { get; set; }
        public long CommissionMinor { get; set; }
        public long TotalMinor { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = "";
    }
}