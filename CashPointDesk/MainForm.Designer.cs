namespace CashPointDesk
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код конструктора форм Windows

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            tableRoot = new TableLayoutPanel();
            panelHeader = new Panel();
            lblAppTitle = new Label();
            lblCurrentUser = new Label();
            lblShiftState = new Label();
            btnOpenShift = new Button();
            btnCloseShift = new Button();
            panelNav = new Panel();
            lblNavTitle = new Label();
            btnNewExchange = new Button();
            btnRates = new Button();
            btnBalances = new Button();
            btnJournal = new Button();
            btnShiftReport = new Button();
            btnUsers = new Button();
            btnAudit = new Button();
            btnBackup = new Button();
            btnLogout = new Button();
            tableContent = new TableLayoutPanel();
            grpRates = new GroupBox();
            dgvRates = new DataGridView();
            colRateCurrency = new DataGridViewTextBoxColumn();
            colRateBuy = new DataGridViewTextBoxColumn();
            colRateSell = new DataGridViewTextBoxColumn();
            colRateUpdated = new DataGridViewTextBoxColumn();
            grpBalances = new GroupBox();
            dgvBalances = new DataGridView();
            colBalCurrency = new DataGridViewTextBoxColumn();
            colBalAmount = new DataGridViewTextBoxColumn();
            colBalUpdated = new DataGridViewTextBoxColumn();
            grpJournal = new GroupBox();
            dgvJournal = new DataGridView();
            colTxNo = new DataGridViewTextBoxColumn();
            colTxTime = new DataGridViewTextBoxColumn();
            colTxCurrency = new DataGridViewTextBoxColumn();
            colTxDirection = new DataGridViewTextBoxColumn();
            colTxForeign = new DataGridViewTextBoxColumn();
            colTxRate = new DataGridViewTextBoxColumn();
            colTxRub = new DataGridViewTextBoxColumn();
            colTxStatus = new DataGridViewTextBoxColumn();
            panelJournalTools = new Panel();
            txtSearch = new TextBox();
            cmbJournalCurrency = new ComboBox();
            btnRefreshJournal = new Button();
            btnOpenCard = new Button();
            statusStrip = new StatusStrip();
            lblStatusShift = new ToolStripStatusLabel();
            lblStatusUser = new ToolStripStatusLabel();
            lblStatusDb = new ToolStripStatusLabel();
            tableRoot.SuspendLayout();
            panelHeader.SuspendLayout();
            panelNav.SuspendLayout();
            tableContent.SuspendLayout();
            grpRates.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRates).BeginInit();
            grpBalances.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBalances).BeginInit();
            grpJournal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvJournal).BeginInit();
            panelJournalTools.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // tableRoot
            // 
            tableRoot.ColumnCount = 2;
            tableRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240F));
            tableRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableRoot.Controls.Add(panelHeader, 0, 0);
            tableRoot.Controls.Add(panelNav, 0, 1);
            tableRoot.Controls.Add(tableContent, 1, 1);
            tableRoot.Dock = DockStyle.Fill;
            tableRoot.Location = new Point(0, 0);
            tableRoot.Margin = new Padding(3, 4, 3, 4);
            tableRoot.Name = "tableRoot";
            tableRoot.RowCount = 2;
            tableRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
            tableRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableRoot.Size = new Size(1349, 907);
            tableRoot.TabIndex = 0;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(235, 240, 238);
            tableRoot.SetColumnSpan(panelHeader, 2);
            panelHeader.Controls.Add(lblAppTitle);
            panelHeader.Controls.Add(lblCurrentUser);
            panelHeader.Controls.Add(lblShiftState);
            panelHeader.Controls.Add(btnOpenShift);
            panelHeader.Controls.Add(btnCloseShift);
            panelHeader.Dock = DockStyle.Fill;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1349, 85);
            panelHeader.TabIndex = 0;
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblAppTitle.Location = new Point(16, 11);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(189, 32);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "CashPoint Desk";
            // 
            // lblCurrentUser
            // 
            lblCurrentUser.AutoSize = true;
            lblCurrentUser.ForeColor = Color.FromArgb(90, 100, 96);
            lblCurrentUser.Location = new Point(18, 51);
            lblCurrentUser.Name = "lblCurrentUser";
            lblCurrentUser.Size = new Size(304, 20);
            lblCurrentUser.TabIndex = 1;
            lblCurrentUser.Text = "Рабочее место кассира обменного пункта";
            // 
            // lblShiftState
            // 
            lblShiftState.AutoSize = true;
            lblShiftState.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblShiftState.Location = new Point(709, 29);
            lblShiftState.Name = "lblShiftState";
            lblShiftState.Size = new Size(141, 23);
            lblShiftState.TabIndex = 2;
            lblShiftState.Text = "Смена: закрыта";
            // 
            // btnOpenShift
            // 
            btnOpenShift.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOpenShift.Location = new Point(989, 20);
            btnOpenShift.Margin = new Padding(3, 4, 3, 4);
            btnOpenShift.Name = "btnOpenShift";
            btnOpenShift.Size = new Size(166, 45);
            btnOpenShift.TabIndex = 3;
            btnOpenShift.Text = "Открыть смену";
            btnOpenShift.UseVisualStyleBackColor = true;
            // 
            // btnCloseShift
            // 
            btnCloseShift.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCloseShift.Enabled = false;
            btnCloseShift.Location = new Point(1166, 20);
            btnCloseShift.Margin = new Padding(3, 4, 3, 4);
            btnCloseShift.Name = "btnCloseShift";
            btnCloseShift.Size = new Size(166, 45);
            btnCloseShift.TabIndex = 4;
            btnCloseShift.Text = "Закрыть смену";
            btnCloseShift.UseVisualStyleBackColor = true;
            // 
            // panelNav
            // 
            panelNav.BackColor = Color.FromArgb(245, 246, 245);
            panelNav.Controls.Add(lblNavTitle);
            panelNav.Controls.Add(btnNewExchange);
            panelNav.Controls.Add(btnRates);
            panelNav.Controls.Add(btnBalances);
            panelNav.Controls.Add(btnJournal);
            panelNav.Controls.Add(btnShiftReport);
            panelNav.Controls.Add(btnUsers);
            panelNav.Controls.Add(btnAudit);
            panelNav.Controls.Add(btnBackup);
            panelNav.Controls.Add(btnLogout);
            panelNav.Dock = DockStyle.Fill;
            panelNav.Location = new Point(0, 85);
            panelNav.Margin = new Padding(0);
            panelNav.Name = "panelNav";
            panelNav.Padding = new Padding(11, 13, 11, 13);
            panelNav.Size = new Size(240, 822);
            panelNav.TabIndex = 1;
            // 
            // lblNavTitle
            // 
            lblNavTitle.AutoSize = true;
            lblNavTitle.ForeColor = Color.FromArgb(120, 130, 126);
            lblNavTitle.Location = new Point(14, 16);
            lblNavTitle.Name = "lblNavTitle";
            lblNavTitle.Size = new Size(75, 20);
            lblNavTitle.TabIndex = 0;
            lblNavTitle.Text = "РАЗДЕЛЫ";
            // 
            // btnNewExchange
            // 
            btnNewExchange.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnNewExchange.BackColor = Color.FromArgb(46, 160, 110);
            btnNewExchange.FlatStyle = FlatStyle.Flat;
            btnNewExchange.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNewExchange.ForeColor = Color.White;
            btnNewExchange.Location = new Point(14, 48);
            btnNewExchange.Margin = new Padding(3, 4, 3, 4);
            btnNewExchange.Name = "btnNewExchange";
            btnNewExchange.Size = new Size(213, 59);
            btnNewExchange.TabIndex = 1;
            btnNewExchange.Text = "Новый обмен";
            btnNewExchange.UseVisualStyleBackColor = false;
            // 
            // btnRates
            // 
            btnRates.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnRates.Location = new Point(14, 117);
            btnRates.Margin = new Padding(3, 4, 3, 4);
            btnRates.Name = "btnRates";
            btnRates.Size = new Size(213, 48);
            btnRates.TabIndex = 2;
            btnRates.Text = "Курсы валют";
            btnRates.TextAlign = ContentAlignment.MiddleLeft;
            btnRates.UseVisualStyleBackColor = true;
            // 
            // btnBalances
            // 
            btnBalances.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnBalances.Location = new Point(14, 173);
            btnBalances.Margin = new Padding(3, 4, 3, 4);
            btnBalances.Name = "btnBalances";
            btnBalances.Size = new Size(213, 48);
            btnBalances.TabIndex = 3;
            btnBalances.Text = "Остатки кассы";
            btnBalances.TextAlign = ContentAlignment.MiddleLeft;
            btnBalances.UseVisualStyleBackColor = true;
            // 
            // btnJournal
            // 
            btnJournal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnJournal.Location = new Point(14, 229);
            btnJournal.Margin = new Padding(3, 4, 3, 4);
            btnJournal.Name = "btnJournal";
            btnJournal.Size = new Size(213, 48);
            btnJournal.TabIndex = 4;
            btnJournal.Text = "Журнал операций";
            btnJournal.TextAlign = ContentAlignment.MiddleLeft;
            btnJournal.UseVisualStyleBackColor = true;
            // 
            // btnShiftReport
            // 
            btnShiftReport.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnShiftReport.Location = new Point(14, 285);
            btnShiftReport.Margin = new Padding(3, 4, 3, 4);
            btnShiftReport.Name = "btnShiftReport";
            btnShiftReport.Size = new Size(213, 48);
            btnShiftReport.TabIndex = 5;
            btnShiftReport.Text = "Отчёт за смену";
            btnShiftReport.TextAlign = ContentAlignment.MiddleLeft;
            btnShiftReport.UseVisualStyleBackColor = true;
            // 
            // btnUsers
            // 
            btnUsers.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnUsers.Location = new Point(14, 341);
            btnUsers.Margin = new Padding(3, 4, 3, 4);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(213, 48);
            btnUsers.TabIndex = 6;
            btnUsers.Text = "Пользователи";
            btnUsers.TextAlign = ContentAlignment.MiddleLeft;
            btnUsers.UseVisualStyleBackColor = true;
            // 
            // btnAudit
            // 
            btnAudit.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnAudit.Location = new Point(14, 397);
            btnAudit.Margin = new Padding(3, 4, 3, 4);
            btnAudit.Name = "btnAudit";
            btnAudit.Size = new Size(213, 48);
            btnAudit.TabIndex = 7;
            btnAudit.Text = "Журнал аудита";
            btnAudit.TextAlign = ContentAlignment.MiddleLeft;
            btnAudit.UseVisualStyleBackColor = true;
            // 
            // btnBackup
            // 
            btnBackup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnBackup.Location = new Point(14, 453);
            btnBackup.Margin = new Padding(3, 4, 3, 4);
            btnBackup.Name = "btnBackup";
            btnBackup.Size = new Size(213, 48);
            btnBackup.TabIndex = 8;
            btnBackup.Text = "Резервная копия";
            btnBackup.TextAlign = ContentAlignment.MiddleLeft;
            btnBackup.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnLogout.Location = new Point(14, 758);
            btnLogout.Margin = new Padding(3, 4, 3, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(213, 48);
            btnLogout.TabIndex = 9;
            btnLogout.Text = "Сменить пользователя";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // tableContent
            // 
            tableContent.ColumnCount = 1;
            tableContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableContent.Controls.Add(grpRates, 0, 0);
            tableContent.Controls.Add(grpBalances, 0, 1);
            tableContent.Controls.Add(grpJournal, 0, 2);
            tableContent.Dock = DockStyle.Fill;
            tableContent.Location = new Point(240, 85);
            tableContent.Margin = new Padding(0);
            tableContent.Name = "tableContent";
            tableContent.Padding = new Padding(9, 11, 14, 11);
            tableContent.RowCount = 3;
            tableContent.RowStyles.Add(new RowStyle(SizeType.Percent, 32F));
            tableContent.RowStyles.Add(new RowStyle(SizeType.Percent, 26F));
            tableContent.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            tableContent.Size = new Size(1109, 822);
            tableContent.TabIndex = 2;
            // 
            // grpRates
            // 
            grpRates.Controls.Add(dgvRates);
            grpRates.Dock = DockStyle.Fill;
            grpRates.Location = new Point(12, 15);
            grpRates.Margin = new Padding(3, 4, 3, 4);
            grpRates.Name = "grpRates";
            grpRates.Padding = new Padding(9, 11, 9, 11);
            grpRates.Size = new Size(1080, 248);
            grpRates.TabIndex = 0;
            grpRates.TabStop = false;
            grpRates.Text = "Действующие курсы";
            // 
            // dgvRates
            // 
            dgvRates.AllowUserToAddRows = false;
            dgvRates.AllowUserToDeleteRows = false;
            dgvRates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRates.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRates.Columns.AddRange(new DataGridViewColumn[] { colRateCurrency, colRateBuy, colRateSell, colRateUpdated });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRates.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRates.Dock = DockStyle.Fill;
            dgvRates.Location = new Point(9, 31);
            dgvRates.Margin = new Padding(3, 4, 3, 4);
            dgvRates.MultiSelect = false;
            dgvRates.Name = "dgvRates";
            dgvRates.ReadOnly = true;
            dgvRates.RowHeadersVisible = false;
            dgvRates.RowHeadersWidth = 51;
            dgvRates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRates.Size = new Size(1062, 206);
            dgvRates.TabIndex = 0;
            // 
            // colRateCurrency
            // 
            colRateCurrency.HeaderText = "Валюта";
            colRateCurrency.MinimumWidth = 6;
            colRateCurrency.Name = "colRateCurrency";
            colRateCurrency.ReadOnly = true;
            // 
            // colRateBuy
            // 
            colRateBuy.HeaderText = "Курс покупки, ₽";
            colRateBuy.MinimumWidth = 6;
            colRateBuy.Name = "colRateBuy";
            colRateBuy.ReadOnly = true;
            // 
            // colRateSell
            // 
            colRateSell.HeaderText = "Курс продажи, ₽";
            colRateSell.MinimumWidth = 6;
            colRateSell.Name = "colRateSell";
            colRateSell.ReadOnly = true;
            // 
            // colRateUpdated
            // 
            colRateUpdated.HeaderText = "Действует с";
            colRateUpdated.MinimumWidth = 6;
            colRateUpdated.Name = "colRateUpdated";
            colRateUpdated.ReadOnly = true;
            // 
            // grpBalances
            // 
            grpBalances.Controls.Add(dgvBalances);
            grpBalances.Dock = DockStyle.Fill;
            grpBalances.Location = new Point(12, 271);
            grpBalances.Margin = new Padding(3, 4, 3, 4);
            grpBalances.Name = "grpBalances";
            grpBalances.Padding = new Padding(9, 11, 9, 11);
            grpBalances.Size = new Size(1080, 200);
            grpBalances.TabIndex = 1;
            grpBalances.TabStop = false;
            grpBalances.Text = "Остатки наличности в кассе";
            // 
            // dgvBalances
            // 
            dgvBalances.AllowUserToAddRows = false;
            dgvBalances.AllowUserToDeleteRows = false;
            dgvBalances.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvBalances.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvBalances.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBalances.Columns.AddRange(new DataGridViewColumn[] { colBalCurrency, colBalAmount, colBalUpdated });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvBalances.DefaultCellStyle = dataGridViewCellStyle4;
            dgvBalances.Dock = DockStyle.Fill;
            dgvBalances.Location = new Point(9, 31);
            dgvBalances.Margin = new Padding(3, 4, 3, 4);
            dgvBalances.MultiSelect = false;
            dgvBalances.Name = "dgvBalances";
            dgvBalances.ReadOnly = true;
            dgvBalances.RowHeadersVisible = false;
            dgvBalances.RowHeadersWidth = 51;
            dgvBalances.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBalances.Size = new Size(1062, 158);
            dgvBalances.TabIndex = 0;
            // 
            // colBalCurrency
            // 
            colBalCurrency.HeaderText = "Валюта";
            colBalCurrency.MinimumWidth = 6;
            colBalCurrency.Name = "colBalCurrency";
            colBalCurrency.ReadOnly = true;
            // 
            // colBalAmount
            // 
            colBalAmount.HeaderText = "Остаток";
            colBalAmount.MinimumWidth = 6;
            colBalAmount.Name = "colBalAmount";
            colBalAmount.ReadOnly = true;
            // 
            // colBalUpdated
            // 
            colBalUpdated.HeaderText = "Обновлён";
            colBalUpdated.MinimumWidth = 6;
            colBalUpdated.Name = "colBalUpdated";
            colBalUpdated.ReadOnly = true;
            // 
            // grpJournal
            // 
            grpJournal.Controls.Add(dgvJournal);
            grpJournal.Controls.Add(panelJournalTools);
            grpJournal.Dock = DockStyle.Fill;
            grpJournal.Location = new Point(12, 479);
            grpJournal.Margin = new Padding(3, 4, 3, 4);
            grpJournal.Name = "grpJournal";
            grpJournal.Padding = new Padding(9, 11, 9, 11);
            grpJournal.Size = new Size(1080, 328);
            grpJournal.TabIndex = 2;
            grpJournal.TabStop = false;
            grpJournal.Text = "Последние операции";
            // 
            // dgvJournal
            // 
            dgvJournal.AllowUserToAddRows = false;
            dgvJournal.AllowUserToDeleteRows = false;
            dgvJournal.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Control;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvJournal.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvJournal.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvJournal.Columns.AddRange(new DataGridViewColumn[] { colTxNo, colTxTime, colTxCurrency, colTxDirection, colTxForeign, colTxRate, colTxRub, colTxStatus });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvJournal.DefaultCellStyle = dataGridViewCellStyle6;
            dgvJournal.Dock = DockStyle.Fill;
            dgvJournal.Location = new Point(9, 84);
            dgvJournal.Margin = new Padding(3, 4, 3, 4);
            dgvJournal.MultiSelect = false;
            dgvJournal.Name = "dgvJournal";
            dgvJournal.ReadOnly = true;
            dgvJournal.RowHeadersVisible = false;
            dgvJournal.RowHeadersWidth = 51;
            dgvJournal.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvJournal.Size = new Size(1062, 233);
            dgvJournal.TabIndex = 1;
            // 
            // colTxNo
            // 
            colTxNo.HeaderText = "№";
            colTxNo.MinimumWidth = 6;
            colTxNo.Name = "colTxNo";
            colTxNo.ReadOnly = true;
            // 
            // colTxTime
            // 
            colTxTime.HeaderText = "Дата и время";
            colTxTime.MinimumWidth = 6;
            colTxTime.Name = "colTxTime";
            colTxTime.ReadOnly = true;
            // 
            // colTxCurrency
            // 
            colTxCurrency.HeaderText = "Валюта";
            colTxCurrency.MinimumWidth = 6;
            colTxCurrency.Name = "colTxCurrency";
            colTxCurrency.ReadOnly = true;
            // 
            // colTxDirection
            // 
            colTxDirection.HeaderText = "Направление";
            colTxDirection.MinimumWidth = 6;
            colTxDirection.Name = "colTxDirection";
            colTxDirection.ReadOnly = true;
            // 
            // colTxForeign
            // 
            colTxForeign.HeaderText = "Сумма в валюте";
            colTxForeign.MinimumWidth = 6;
            colTxForeign.Name = "colTxForeign";
            colTxForeign.ReadOnly = true;
            // 
            // colTxRate
            // 
            colTxRate.HeaderText = "Курс";
            colTxRate.MinimumWidth = 6;
            colTxRate.Name = "colTxRate";
            colTxRate.ReadOnly = true;
            // 
            // colTxRub
            // 
            colTxRub.HeaderText = "Сумма, ₽";
            colTxRub.MinimumWidth = 6;
            colTxRub.Name = "colTxRub";
            colTxRub.ReadOnly = true;
            // 
            // colTxStatus
            // 
            colTxStatus.HeaderText = "Статус";
            colTxStatus.MinimumWidth = 6;
            colTxStatus.Name = "colTxStatus";
            colTxStatus.ReadOnly = true;
            // 
            // panelJournalTools
            // 
            panelJournalTools.Controls.Add(txtSearch);
            panelJournalTools.Controls.Add(cmbJournalCurrency);
            panelJournalTools.Controls.Add(btnRefreshJournal);
            panelJournalTools.Controls.Add(btnOpenCard);
            panelJournalTools.Dock = DockStyle.Top;
            panelJournalTools.Location = new Point(9, 31);
            panelJournalTools.Margin = new Padding(3, 4, 3, 4);
            panelJournalTools.Name = "panelJournalTools";
            panelJournalTools.Size = new Size(1062, 53);
            panelJournalTools.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(0, 11);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Поиск по номеру операции";
            txtSearch.Size = new Size(274, 27);
            txtSearch.TabIndex = 0;
            // 
            // cmbJournalCurrency
            // 
            cmbJournalCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbJournalCurrency.Items.AddRange(new object[] { "Все валюты", "USD", "EUR", "CNY", "GBP", "JPY", "TRY" });
            cmbJournalCurrency.Location = new Point(283, 11);
            cmbJournalCurrency.Margin = new Padding(3, 4, 3, 4);
            cmbJournalCurrency.Name = "cmbJournalCurrency";
            cmbJournalCurrency.Size = new Size(159, 28);
            cmbJournalCurrency.TabIndex = 1;
            // 
            // btnRefreshJournal
            // 
            btnRefreshJournal.Location = new Point(453, 8);
            btnRefreshJournal.Margin = new Padding(3, 4, 3, 4);
            btnRefreshJournal.Name = "btnRefreshJournal";
            btnRefreshJournal.Size = new Size(126, 36);
            btnRefreshJournal.TabIndex = 2;
            btnRefreshJournal.Text = "Обновить";
            btnRefreshJournal.UseVisualStyleBackColor = true;
            // 
            // btnOpenCard
            // 
            btnOpenCard.Location = new Point(585, 8);
            btnOpenCard.Margin = new Padding(3, 4, 3, 4);
            btnOpenCard.Name = "btnOpenCard";
            btnOpenCard.Size = new Size(183, 36);
            btnOpenCard.TabIndex = 3;
            btnOpenCard.Text = "Карточка операции";
            btnOpenCard.UseVisualStyleBackColor = true;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatusShift, lblStatusUser, lblStatusDb });
            statusStrip.Location = new Point(0, 907);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 16, 0);
            statusStrip.Size = new Size(1349, 26);
            statusStrip.TabIndex = 1;
            // 
            // lblStatusShift
            // 
            lblStatusShift.Name = "lblStatusShift";
            lblStatusShift.Size = new Size(114, 20);
            lblStatusShift.Text = "Смена закрыта";
            // 
            // lblStatusUser
            // 
            lblStatusUser.Name = "lblStatusUser";
            lblStatusUser.Size = new Size(129, 20);
            lblStatusUser.Text = "Пользователь: —";
            // 
            // lblStatusDb
            // 
            lblStatusDb.Name = "lblStatusDb";
            lblStatusDb.Size = new Size(1089, 20);
            lblStatusDb.Spring = true;
            lblStatusDb.Text = "База: cashpoint.db";
            lblStatusDb.TextAlign = ContentAlignment.MiddleRight;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1349, 933);
            Controls.Add(tableRoot);
            Controls.Add(statusStrip);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1140, 838);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CashPoint Desk — рабочее место кассира";
            tableRoot.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelNav.ResumeLayout(false);
            panelNav.PerformLayout();
            tableContent.ResumeLayout(false);
            grpRates.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRates).EndInit();
            grpBalances.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBalances).EndInit();
            grpJournal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvJournal).EndInit();
            panelJournalTools.ResumeLayout(false);
            panelJournalTools.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableRoot;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblCurrentUser;
        private System.Windows.Forms.Label lblShiftState;
        private System.Windows.Forms.Button btnOpenShift;
        private System.Windows.Forms.Button btnCloseShift;
        private System.Windows.Forms.Panel panelNav;
        private System.Windows.Forms.Label lblNavTitle;
        private System.Windows.Forms.Button btnNewExchange;
        private System.Windows.Forms.Button btnRates;
        private System.Windows.Forms.Button btnBalances;
        private System.Windows.Forms.Button btnJournal;
        private System.Windows.Forms.Button btnShiftReport;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnAudit;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.TableLayoutPanel tableContent;
        private System.Windows.Forms.GroupBox grpRates;
        private System.Windows.Forms.DataGridView dgvRates;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRateCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRateBuy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRateSell;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRateUpdated;
        private System.Windows.Forms.GroupBox grpBalances;
        private System.Windows.Forms.DataGridView dgvBalances;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBalCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBalAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBalUpdated;
        private System.Windows.Forms.GroupBox grpJournal;
        private System.Windows.Forms.DataGridView dgvJournal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTxNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTxTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTxCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTxDirection;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTxForeign;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTxRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTxRub;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTxStatus;
        private System.Windows.Forms.Panel panelJournalTools;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbJournalCurrency;
        private System.Windows.Forms.Button btnRefreshJournal;
        private System.Windows.Forms.Button btnOpenCard;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusShift;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusUser;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusDb;
    }
}