using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using CashPointDesk.Domain;
using CashPointDesk.Infrastructure;

namespace CashPointDesk
{
    public partial class ShiftReportForm : Form
    {
        private readonly ExchangeRepository _repository = new ExchangeRepository();
        private ShiftListItem? _shift;

        public ShiftReportForm()
        {
            InitializeComponent();
            if (DesignMode) return;

            colTotCurrency.DataPropertyName = nameof(TotalsRow.Currency);
            colTotCount.DataPropertyName = nameof(TotalsRow.Count);
            colTotForeign.DataPropertyName = nameof(TotalsRow.Foreign);
            colTotRub.DataPropertyName = nameof(TotalsRow.Rub);
            colTotCommission.DataPropertyName = nameof(TotalsRow.Commission);

            cmbShift.SelectedIndexChanged += (s, e) => BuildReport();
            btnRefresh.Click += (s, e) => { FillShifts(); BuildReport(); };
            btnExport.Click += btnExport_Click;
            btnCloseShift.Click += btnCloseShift_Click;
            btnClose.Click += (s, e) => Close();
            dgvRevision.CellEndEdit += dgvRevision_CellEndEdit;
            Load += (s, e) => { FillShifts(); BuildReport(); };
        }

        private void FillShifts()
        {
            List<ShiftListItem> shifts = _repository.GetShifts();
            cmbShift.DataSource = shifts;
            cmbShift.DisplayMember = nameof(ShiftListItem.Text);
            cmbShift.ValueMember = nameof(ShiftListItem.Id);
        }

        private void BuildReport()
        {
            _shift = cmbShift.SelectedItem as ShiftListItem;
            if (_shift == null) return;

            List<OperationInfo> operations = _repository.GetShiftOperations(_shift.Id);

            long turnover = 0, commission = 0;
            int corrections = 0;
            var byCurrency = new Dictionary<string, TotalsRow>();
            var minorByCurrency = new Dictionary<string, int>();

            foreach (OperationInfo op in operations)
            {
                turnover += Math.Abs(op.TotalMinor);
                commission += op.CommissionMinor;
                if (op.Status == "correction") corrections++;

                CurrencyInfo? info = _repository.GetCurrency(op.CurrencyCode);
                int minor = info?.MinorUnits ?? 2;
                minorByCurrency[op.CurrencyCode] = minor;

                if (!byCurrency.ContainsKey(op.CurrencyCode))
                    byCurrency[op.CurrencyCode] = new TotalsRow { Currency = op.CurrencyCode };

                TotalsRow row = byCurrency[op.CurrencyCode];
                row.CountValue++;
                row.ForeignValue += op.ForeignMinor;
                row.RubValue += Math.Abs(op.TotalMinor);
                row.CommissionValue += op.CommissionMinor;
            }

            var rows = new List<TotalsRow>();
            foreach (var pair in byCurrency)
            {
                TotalsRow row = pair.Value;
                int minor = minorByCurrency[pair.Key];
                row.Count = row.CountValue.ToString();
                row.Foreign = Money.Format(row.ForeignValue, minor);
                row.Rub = Money.Format(row.RubValue, 2);
                row.Commission = Money.Format(row.CommissionValue, 2);
                rows.Add(row);
            }
            dgvTotals.DataSource = rows;

            lblCount.Text = "Операций: " + operations.Count;
            lblTurnover.Text = "Оборот: " + Money.Format(turnover, 2) + " ₽";
            lblCommission.Text = "Комиссия: " + Money.Format(commission, 2) + " ₽";
            lblCorrections.Text = "Корректировок: " + corrections;
            btnCloseShift.Enabled = _shift.Status == "open";

            BuildRevision();
        }

        private void BuildRevision()
        {
            if (_shift == null) return;
            dgvRevision.Rows.Clear();

            Dictionary<string, long> opening = ParseJson(_shift.OpeningJson);

            foreach (CurrencyInfo currency in _repository.GetCurrencies(false))
            {
                long account = _repository.GetBalanceMinor(currency.Code);
                long start = opening.ContainsKey(currency.Code) ? opening[currency.Code] : 0;

                int index = dgvRevision.Rows.Add(
                    currency.Code,
                    Money.Format(start, currency.MinorUnits),
                    Money.Format(account, currency.MinorUnits),
                    "",
                    "—");

                dgvRevision.Rows[index].Tag = currency.MinorUnits;
                dgvRevision.Rows[index].Cells[2].Tag = account;
            }
        }

        private void dgvRevision_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != 3 || e.RowIndex < 0) return;
            DataGridViewRow row = dgvRevision.Rows[e.RowIndex];

            int minor = row.Tag is int value ? value : 2;
            long account = row.Cells[2].Tag is long acc ? acc : 0;
            string text = Convert.ToString(row.Cells[3].Value) ?? "";

            if (text.Trim().Length == 0)
            {
                row.Cells[4].Value = "—";
                row.Cells[4].Style.ForeColor = Color.Black;
                return;
            }

            text = text.Replace(" ", "").Replace("\u00A0", "").Replace(',', '.');
            if (!decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal fact))
            {
                row.Cells[4].Value = "не число";
                row.Cells[4].Style.ForeColor = Color.FromArgb(180, 40, 50);
                return;
            }

            long diff = Money.ToMinor(fact, minor) - account;
            row.Cells[4].Value = (diff > 0 ? "+" : "") + Money.Format(diff, minor);
            row.Cells[4].Style.ForeColor = diff == 0
                ? Color.FromArgb(30, 120, 80) : Color.FromArgb(180, 40, 50);
        }

        private void btnCloseShift_Click(object? sender, EventArgs e)
        {
            if (_shift == null || _shift.Status != "open") return;

            DialogResult answer = MessageBox.Show(this,
                "Закрыть смену № " + _shift.Id + " и сохранить акт сверки?\nПроведение операций станет недоступно.",
                "Закрытие смены", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            var closing = new StringBuilder();
            var revision = new StringBuilder();

            foreach (DataGridViewRow row in dgvRevision.Rows)
            {
                string code = Convert.ToString(row.Cells[0].Value) ?? "";
                long account = row.Cells[2].Tag is long acc ? acc : 0;
                closing.Append(code).Append('=').Append(account).Append(';');

                string fact = Convert.ToString(row.Cells[3].Value) ?? "";
                revision.Append(code).Append('=').Append(fact.Length == 0 ? "не указано" : fact).Append(';');
            }

            try
            {
                _repository.CloseShiftWithRevision(_shift.Id, closing.ToString(), revision.ToString(), Session.UserId);
                MessageBox.Show(this, "Смена закрыта, акт сверки сохранён.", "Отчёт",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                FillShifts();
                BuildReport();
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Смена не закрыта",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExport_Click(object? sender, EventArgs e)
        {
            if (_shift == null) return;

            var text = new StringBuilder();
            text.AppendLine("ОТЧЁТ ЗА СМЕНУ № " + _shift.Id);
            text.AppendLine("Кассир: " + _shift.Login);
            text.AppendLine("Открыта: " + _shift.OpenedAt.ToString("dd.MM.yyyy HH:mm"));
            text.AppendLine("Статус: " + (_shift.Status == "open" ? "открыта" : "закрыта"));
            text.AppendLine();
            text.AppendLine(lblCount.Text);
            text.AppendLine(lblTurnover.Text);
            text.AppendLine(lblCommission.Text);
            text.AppendLine(lblCorrections.Text);
            text.AppendLine();
            text.AppendLine("ОБОРОТЫ ПО ВАЛЮТАМ");
            foreach (DataGridViewRow row in dgvTotals.Rows)
                text.AppendLine(row.Cells[0].Value + " | операций " + row.Cells[1].Value
                    + " | валюта " + row.Cells[2].Value + " | RUB " + row.Cells[3].Value
                    + " | комиссия " + row.Cells[4].Value);
            text.AppendLine();
            text.AppendLine("АКТ СВЕРКИ НАЛИЧНОСТИ");
            foreach (DataGridViewRow row in dgvRevision.Rows)
                text.AppendLine(row.Cells[0].Value + " | начало " + row.Cells[1].Value
                    + " | учёт " + row.Cells[2].Value + " | факт " + row.Cells[3].Value
                    + " | расхождение " + row.Cells[4].Value);

            try
            {
                string name = "shift_" + _shift.Id + "_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ".txt";
                string path = Path.Combine(Path.GetDirectoryName(Db.DbPath) ?? "", name);
                File.WriteAllText(path, text.ToString(), Encoding.UTF8);
                MessageBox.Show(this, "Отчёт сохранён:\n" + path, "Экспорт",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Экспорт не выполнен",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Формат opening_json: "RUB=125000000;USD=1850000;..."
        private static Dictionary<string, long> ParseJson(string text)
        {
            var result = new Dictionary<string, long>();
            foreach (string part in text.Split(';'))
            {
                string[] pair = part.Split('=');
                if (pair.Length != 2) continue;
                if (long.TryParse(pair[1], out long value)) result[pair[0]] = value;
            }
            return result;
        }

        private class TotalsRow
        {
            public string Currency { get; set; } = "";
            public string Count { get; set; } = "";
            public string Foreign { get; set; } = "";
            public string Rub { get; set; } = "";
            public string Commission { get; set; } = "";
            public int CountValue;
            public long ForeignValue;
            public long RubValue;
            public long CommissionValue;
        }
    }
}