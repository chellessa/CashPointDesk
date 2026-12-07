using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CashPointDesk.Domain;
using CashPointDesk.Infrastructure;

namespace CashPointDesk
{
    public partial class AuditForm : Form
    {
        private readonly ExchangeRepository _repository = new ExchangeRepository();

        public AuditForm()
        {
            InitializeComponent();
            if (DesignMode) return;

            colAt.DataPropertyName = nameof(AuditRow.At);
            colUser.DataPropertyName = nameof(AuditRow.User);
            colAction.DataPropertyName = nameof(AuditRow.Action);
            colEntity.DataPropertyName = nameof(AuditRow.Entity);
            colOld.DataPropertyName = nameof(AuditRow.Old);
            colNew.DataPropertyName = nameof(AuditRow.New);

            txtSearch.TextChanged += (s, e) => FillAudit();
            btnRefresh.Click += (s, e) => FillAudit();
            btnClose.Click += (s, e) => Close();
            Load += (s, e) => FillAudit();
        }

        private void FillAudit()
        {
            var rows = new List<AuditRow>();
            foreach (AuditEntry entry in _repository.GetAudit(txtSearch.Text.Trim(), 500))
            {
                rows.Add(new AuditRow
                {
                    At = entry.At.ToString("dd.MM.yyyy HH:mm:ss"),
                    User = entry.Login,
                    Action = entry.Action,
                    Entity = entry.Entity + " · " + entry.EntityId,
                    Old = entry.OldValue,
                    New = entry.NewValue
                });
            }
            dgvAudit.DataSource = rows;
            Text = "CashPoint Desk — журнал аудита (записей: " + rows.Count + ")";
        }

        private class AuditRow
        {
            public string At { get; set; } = "";
            public string User { get; set; } = "";
            public string Action { get; set; } = "";
            public string Entity { get; set; } = "";
            public string Old { get; set; } = "";
            public string New { get; set; } = "";
        }
    }
}