using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CashPointDesk.Application;
using CashPointDesk.Domain;
using CashPointDesk.Infrastructure;

namespace CashPointDesk
{
    public partial class MainForm : Form
    {
        private readonly ExchangeRepository _repository = new ExchangeRepository();
        private readonly ExchangeService _service;

        private long _cashierId = 2;      // kassir01, пока нет формы входа
        private string _login = "kassir01";
        private long _shiftId = 0;

        public MainForm()
        {
            InitializeComponent();
            if (DesignMode) return;

            _service = new ExchangeService(_repository);
            Db.Init();
            _cashierId = Session.UserId;
            _login = Session.Login;

            // Обработчики подключаем кодом, а не в дизайнере — конструктор не сломается.
            btnOpenShift.Click += btnOpenShift_Click;
            btnCloseShift.Click += btnCloseShift_Click;
            btnNewExchange.Click += btnNewExchange_Click;
            btnRates.Click += btnRates_Click;
            btnBalances.Click += btnBalances_Click;
            btnJournal.Click += btnJournal_Click;
            btnShiftReport.Click += btnShiftReport_Click;
            btnUsers.Click += btnUsers_Click;
            btnAudit.Click += btnAudit_Click;
            btnBackup.Click += btnBackup_Click;
            btnLogout.Click += btnLogout_Click;
            btnRefreshJournal.Click += btnRefreshJournal_Click;
            btnOpenCard.Click += btnOpenCard_Click;
            txtSearch.TextChanged += txtSearch_TextChanged;
            cmbJournalCurrency.SelectedIndexChanged += cmbJournalCurrency_SelectedIndexChanged;
            dgvJournal.CellDoubleClick += dgvJournal_CellDoubleClick;
            Load += MainForm_Load;

            colRateCurrency.DataPropertyName = nameof(RateRow.Currency);
            colRateBuy.DataPropertyName = nameof(RateRow.Buy);
            colRateSell.DataPropertyName = nameof(RateRow.Sell);
            colRateUpdated.DataPropertyName = nameof(RateRow.Updated);

            colBalCurrency.DataPropertyName = nameof(BalanceRow.Currency);
            colBalAmount.DataPropertyName = nameof(BalanceRow.Amount);
            colBalUpdated.DataPropertyName = nameof(BalanceRow.Updated);

            colTxNo.DataPropertyName = nameof(JournalRow.No);
            colTxTime.DataPropertyName = nameof(JournalRow.Time);
            colTxCurrency.DataPropertyName = nameof(JournalRow.Currency);
            colTxDirection.DataPropertyName = nameof(JournalRow.Direction);
            colTxForeign.DataPropertyName = nameof(JournalRow.Foreign);
            colTxRate.DataPropertyName = nameof(JournalRow.Rate);
            colTxRub.DataPropertyName = nameof(JournalRow.Rub);
            colTxStatus.DataPropertyName = nameof(JournalRow.Status);

            colRateBuy.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colRateSell.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colBalAmount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTxForeign.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTxRate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTxRub.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            cmbJournalCurrency.SelectedIndex = 0;
            var journalMenu = new ContextMenuStrip();
            var menuCard = new ToolStripMenuItem("Карточка операции");
            menuCard.Click += (s, e) => ShowCard();
            var menuReverse = new ToolStripMenuItem("Сторнировать операцию");
            menuReverse.Click += (s, e) => ReverseSelected();
            journalMenu.Items.Add(menuCard);
            journalMenu.Items.Add(new ToolStripSeparator());
            journalMenu.Items.Add(menuReverse);
            dgvJournal.ContextMenuStrip = journalMenu;
        }

        private void MainForm_Load(object? sender, EventArgs e) => RefreshView();

        private void RefreshView()
        {
            ShiftInfo? shift = _repository.GetOpenShift();
            _shiftId = shift?.Id ?? 0;

            lblShiftState.Text = shift == null ? "Смена: закрыта" : "Смена № " + shift.Id + ": открыта";
            lblShiftState.ForeColor = shift == null ? Color.FromArgb(180, 40, 50) : Color.FromArgb(30, 120, 80);
            btnOpenShift.Enabled = shift == null;
            btnCloseShift.Enabled = shift != null;
            lblCurrentUser.Text = "Пользователь: " + _login + (Session.IsAdmin ? " (администратор)" : " (кассир)");
            lblStatusShift.Text = shift == null ? "Смена закрыта" : "Смена № " + shift.Id + " открыта";
            lblStatusUser.Text = "Пользователь: " + _login;
            lblStatusDb.Text = "База: " + Db.DbPath;

            FillRates();
            FillBalances();
            FillJournal();
        }

        private void FillRates()
        {
            var rows = new List<RateRow>();
            foreach (CurrencyInfo currency in _repository.GetCurrencies(true))
            {
                if (currency.Code == "RUB") continue;
                RateInfo? rate = _repository.GetActiveRate(currency.Code);
                if (rate == null) continue;
                rows.Add(new RateRow
                {
                    Currency = currency.Code + " — " + currency.Name,
                    Buy = rate.Buy.ToString("N4"),
                    Sell = rate.Sell.ToString("N4"),
                    Updated = rate.ValidFrom.ToString("dd.MM.yyyy HH:mm")
                });
            }
            dgvRates.DataSource = rows;
        }

        private void FillBalances()
        {
            var rows = new List<BalanceRow>();
            foreach (CurrencyInfo currency in _repository.GetCurrencies(true))
            {
                rows.Add(new BalanceRow
                {
                    Currency = currency.Code + " — " + currency.Name,
                    Amount = Money.Format(_repository.GetBalanceMinor(currency.Code), currency.MinorUnits),
                    Updated = _repository.GetBalanceUpdated(currency.Code)
                });
            }
            dgvBalances.DataSource = rows;
        }

        private void FillJournal()
        {
            string search = txtSearch.Text.Trim();
            string? currency = cmbJournalCurrency.SelectedIndex <= 0
                ? null : cmbJournalCurrency.SelectedItem?.ToString();

            var rows = new List<JournalRow>();
            foreach (TransactionRow transaction in _repository.GetTransactions(search, currency, 200))
            {
                CurrencyInfo? info = _repository.GetCurrency(transaction.CurrencyCode);
                int minor = info?.MinorUnits ?? 2;
                rows.Add(new JournalRow
                {
                    No = transaction.No,
                    Time = transaction.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                    Currency = transaction.CurrencyCode,
                    Direction = transaction.Direction == "buy" ? "покупка у клиента" : "продажа клиенту",
                    Foreign = Money.Format(transaction.ForeignMinor, minor),
                    Rate = transaction.Rate.ToString("N4"),
                    Rub = Money.Format(transaction.TotalMinor, 2),
                    Status = transaction.Status == "done" ? "проведена"
                           : transaction.Status == "reversed" ? "сторнирована" : "корректирующая"
                });
            }
            dgvJournal.DataSource = rows;
        }

        // ---------- смена ----------

        private void btnOpenShift_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_repository.GetOpenShift() != null)
                {
                    MessageBox.Show(this, "Смена уже открыта.", "Смена", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshView();
                    return;
                }

                var opening = new System.Text.StringBuilder();
                foreach (CurrencyInfo currency in _repository.GetCurrencies(false))
                    opening.Append(currency.Code).Append('=').Append(_repository.GetBalanceMinor(currency.Code)).Append(';');

                _shiftId = _repository.OpenShift(_cashierId, opening.ToString());
                _repository.WriteAudit(_cashierId, "Открытие смены", "shifts", "№ " + _shiftId,
                    "—", "Начальные остатки зафиксированы");
                RefreshView();
                MessageBox.Show(this, "Смена № " + _shiftId + " открыта.", "Смена",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception error) { ShowError(error); }
        }

        private void btnCloseShift_Click(object? sender, EventArgs e)
        {
            try
            {
                ShiftInfo? shift = _repository.GetOpenShift();
                if (shift == null) { RefreshView(); return; }

                DialogResult answer = MessageBox.Show(this,
                    "Закрыть смену № " + shift.Id + "? Проведение операций станет недоступно.",
                    "Закрытие смены", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (answer != DialogResult.Yes) return;

                var closing = new System.Text.StringBuilder();
                foreach (CurrencyInfo currency in _repository.GetCurrencies(false))
                    closing.Append(currency.Code).Append('=').Append(_repository.GetBalanceMinor(currency.Code)).Append(';');

                _repository.CloseShift(shift.Id, closing.ToString());
                _repository.WriteAudit(_cashierId, "Закрытие смены", "shifts", "№ " + shift.Id,
                    "status=open", "status=closed; итоги зафиксированы");
                RefreshView();
            }
            catch (Exception error) { ShowError(error); }
        }

        // ---------- обмен ----------

        private void btnNewExchange_Click(object? sender, EventArgs e)
        {
            if (_shiftId == 0)
            {
                MessageBox.Show(this, "Сначала откройте смену.", "Касса", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var form = new ExchangeForm(_cashierId, _shiftId);
            if (form.ShowDialog(this) == DialogResult.OK) RefreshView();
        }

        // ---------- журнал ----------

        private void btnRefreshJournal_Click(object? sender, EventArgs e) => FillJournal();
        private void txtSearch_TextChanged(object? sender, EventArgs e) => FillJournal();
        private void cmbJournalCurrency_SelectedIndexChanged(object? sender, EventArgs e) => FillJournal();
        private void btnJournal_Click(object? sender, EventArgs e) => FillJournal();
        private void btnBalances_Click(object? sender, EventArgs e) => FillBalances();
        private void dgvJournal_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) => ShowCard();
        private void btnOpenCard_Click(object? sender, EventArgs e) => ShowCard();

        private void ShowCard()
        {
            if (dgvJournal.CurrentRow?.DataBoundItem is not JournalRow row)
            {
                MessageBox.Show(this, "Выберите операцию в журнале.", "Журнал",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            MessageBox.Show(this,
                "Операция: " + row.No + Environment.NewLine +
                "Время: " + row.Time + Environment.NewLine +
                "Валюта: " + row.Currency + Environment.NewLine +
                "Направление: " + row.Direction + Environment.NewLine +
                "Сумма в валюте: " + row.Foreign + Environment.NewLine +
                "Курс на момент операции: " + row.Rate + Environment.NewLine +
                "Сумма: " + row.Rub + " RUB" + Environment.NewLine +
                "Статус: " + row.Status,
                "Карточка операции", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ---------- резервная копия ----------

        private void btnBackup_Click(object? sender, EventArgs e)
        {
            try
            {
                Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
                string name = "cashpoint_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".db";
                string target = Path.Combine(Path.GetDirectoryName(Db.DbPath) ?? "", name);
                File.Copy(Db.DbPath, target, true);
                _repository.WriteAudit(_cashierId, "Резервное копирование", "database", "cashpoint.db", "—", name);
                MessageBox.Show(this, "Копия создана:" + Environment.NewLine + target,
                    "Резервная копия", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception error) { ShowError(error); }
        }

        // ---------- разделы, которые делаем следующими ----------

        private void btnRates_Click(object? sender, EventArgs e)
        {
            if (!Session.IsAdmin) { DenyAdmin(); return; }
            using var form = new RatesForm();
            form.ShowDialog(this);
            RefreshView();
        }

        private void btnUsers_Click(object? sender, EventArgs e)
        {
            if (!Session.IsAdmin) { DenyAdmin(); return; }
            NotImplemented("Пользователи");
        }

        private void btnAudit_Click(object? sender, EventArgs e)
        {
            using var form = new AuditForm();
            form.ShowDialog(this);
        }

        private void btnShiftReport_Click(object? sender, EventArgs e)
        {
            using var form = new ShiftReportForm();
            form.ShowDialog(this);
            RefreshView();
        }

        // Сторно доступно администратору: исправление ошибки кассира — контролируемое действие.
        private void ReverseSelected()
        {
            if (!Session.IsAdmin) { DenyAdmin(); return; }

            if (dgvJournal.CurrentRow?.DataBoundItem is not JournalRow row)
            {
                MessageBox.Show(this, "Выберите операцию в журнале.", "Сторно",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (row.Status != "проведена")
            {
                MessageBox.Show(this, "Сторнировать можно только проведённую операцию.", "Сторно",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult answer = MessageBox.Show(this,
                "Сторнировать операцию " + row.No + "?\nЗапись не удаляется: будет создана корректирующая, остатки вернутся.",
                "Сторно", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                string correctionNo = _repository.ReverseOperation(row.No, Session.UserId);
                RefreshView();
                MessageBox.Show(this,
                    "Операция " + row.No + " сторнирована.\nСоздана корректирующая запись " + correctionNo + ".",
                    "Сторно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception error) { ShowError(error); }
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(this,
                "Сменить пользователя? Приложение перезапустится. Открытая смена сохранится в базе.",
                "Смена пользователя", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            _repository.WriteAudit(_cashierId, "Выход из системы", "users", _login, "—", "Смена пользователя");
            System.Windows.Forms.Application.Restart();
        }

        private void DenyAdmin()
        {
            MessageBox.Show(this,
                "Доступ запрещён: раздел доступен только администратору. Изменения не сохранены.",
                "Права доступа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        private void NotImplemented(string section)
        {
            MessageBox.Show(this,
                "Раздел «" + section + "» — следующий шаг разработки. Данные уже есть в базе, нужен только экран.",
                "В разработке", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowError(Exception error)
        {
            MessageBox.Show(this, error.Message, "Операция отклонена", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private class RateRow
        {
            public string Currency { get; set; } = "";
            public string Buy { get; set; } = "";
            public string Sell { get; set; } = "";
            public string Updated { get; set; } = "";
        }

        private class BalanceRow
        {
            public string Currency { get; set; } = "";
            public string Amount { get; set; } = "";
            public string Updated { get; set; } = "";
        }

        private class JournalRow
        {
            public string No { get; set; } = "";
            public string Time { get; set; } = "";
            public string Currency { get; set; } = "";
            public string Direction { get; set; } = "";
            public string Foreign { get; set; } = "";
            public string Rate { get; set; } = "";
            public string Rub { get; set; } = "";
            public string Status { get; set; } = "";
        }
    }
}