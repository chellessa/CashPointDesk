namespace CashPointDesk
{
    partial class ShiftReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Код конструктора форм Windows

        private void InitializeComponent()
        {
            this.cmbShift = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblTurnover = new System.Windows.Forms.Label();
            this.lblCommission = new System.Windows.Forms.Label();
            this.lblCorrections = new System.Windows.Forms.Label();
            this.lblTotals = new System.Windows.Forms.Label();
            this.dgvTotals = new System.Windows.Forms.DataGridView();
            this.colTotCurrency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotForeign = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotRub = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotCommission = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblRevision = new System.Windows.Forms.Label();
            this.dgvRevision = new System.Windows.Forms.DataGridView();
            this.colRevCurrency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRevOpening = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRevAccount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRevFact = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRevDiff = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnCloseShift = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTotals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevision)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbShift
            // 
            this.cmbShift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbShift.Location = new System.Drawing.Point(12, 14);
            this.cmbShift.Name = "cmbShift";
            this.cmbShift.Size = new System.Drawing.Size(340, 23);
            this.cmbShift.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(360, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 27);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(480, 12);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(160, 27);
            this.btnExport.TabIndex = 2;
            this.btnExport.Text = "Выгрузить отчёт";
            this.btnExport.UseVisualStyleBackColor = true;
            // 
            // lblCount
            // 
            this.lblCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCount.Location = new System.Drawing.Point(12, 48);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(228, 48);
            this.lblCount.TabIndex = 3;
            this.lblCount.Text = "Операций: 0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTurnover
            // 
            this.lblTurnover.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTurnover.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTurnover.ForeColor = System.Drawing.Color.FromArgb(30, 120, 80);
            this.lblTurnover.Location = new System.Drawing.Point(236, 48);
            this.lblTurnover.Name = "lblTurnover";
            this.lblTurnover.Size = new System.Drawing.Size(228, 48);
            this.lblTurnover.TabIndex = 4;
            this.lblTurnover.Text = "Оборот: 0,00 ₽";
            this.lblTurnover.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCommission
            // 
            this.lblCommission.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCommission.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCommission.Location = new System.Drawing.Point(460, 48);
            this.lblCommission.Name = "lblCommission";
            this.lblCommission.Size = new System.Drawing.Size(228, 48);
            this.lblCommission.TabIndex = 5;
            this.lblCommission.Text = "Комиссия: 0,00 ₽";
            this.lblCommission.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCorrections
            // 
            this.lblCorrections.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCorrections.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCorrections.Location = new System.Drawing.Point(684, 48);
            this.lblCorrections.Name = "lblCorrections";
            this.lblCorrections.Size = new System.Drawing.Size(228, 48);
            this.lblCorrections.TabIndex = 6;
            this.lblCorrections.Text = "Корректировок: 0";
            this.lblCorrections.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotals
            // 
            this.lblTotals.AutoSize = true;
            this.lblTotals.Location = new System.Drawing.Point(12, 106);
            this.lblTotals.Name = "lblTotals";
            this.lblTotals.TabIndex = 7;
            this.lblTotals.Text = "Обороты по валютам";
            // 
            // dgvTotals
            // 
            this.dgvTotals.AllowUserToAddRows = false;
            this.dgvTotals.AllowUserToDeleteRows = false;
            this.dgvTotals.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTotals.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTotals.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTotCurrency, this.colTotCount, this.colTotForeign, this.colTotRub, this.colTotCommission});
            this.dgvTotals.Location = new System.Drawing.Point(12, 126);
            this.dgvTotals.MultiSelect = false;
            this.dgvTotals.Name = "dgvTotals";
            this.dgvTotals.ReadOnly = true;
            this.dgvTotals.RowHeadersVisible = false;
            this.dgvTotals.Size = new System.Drawing.Size(900, 150);
            this.dgvTotals.TabIndex = 8;
            // 
            // colTotCurrency
            // 
            this.colTotCurrency.HeaderText = "Валюта";
            this.colTotCurrency.Name = "colTotCurrency";
            this.colTotCurrency.ReadOnly = true;
            // 
            // colTotCount
            // 
            this.colTotCount.HeaderText = "Операций";
            this.colTotCount.Name = "colTotCount";
            this.colTotCount.ReadOnly = true;
            // 
            // colTotForeign
            // 
            this.colTotForeign.HeaderText = "Оборот в валюте";
            this.colTotForeign.Name = "colTotForeign";
            this.colTotForeign.ReadOnly = true;
            // 
            // colTotRub
            // 
            this.colTotRub.HeaderText = "Оборот, ₽";
            this.colTotRub.Name = "colTotRub";
            this.colTotRub.ReadOnly = true;
            // 
            // colTotCommission
            // 
            this.colTotCommission.HeaderText = "Комиссия, ₽";
            this.colTotCommission.Name = "colTotCommission";
            this.colTotCommission.ReadOnly = true;
            // 
            // lblRevision
            // 
            this.lblRevision.AutoSize = true;
            this.lblRevision.Location = new System.Drawing.Point(12, 286);
            this.lblRevision.Name = "lblRevision";
            this.lblRevision.TabIndex = 9;
            this.lblRevision.Text = "Сверка наличности: введите фактический остаток в столбец «Фактически»";
            // 
            // dgvRevision
            // 
            this.dgvRevision.AllowUserToAddRows = false;
            this.dgvRevision.AllowUserToDeleteRows = false;
            this.dgvRevision.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRevision.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRevision.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRevCurrency, this.colRevOpening, this.colRevAccount, this.colRevFact, this.colRevDiff});
            this.dgvRevision.Location = new System.Drawing.Point(12, 306);
            this.dgvRevision.MultiSelect = false;
            this.dgvRevision.Name = "dgvRevision";
            this.dgvRevision.RowHeadersVisible = false;
            this.dgvRevision.Size = new System.Drawing.Size(900, 180);
            this.dgvRevision.TabIndex = 10;
            // 
            // colRevCurrency
            // 
            this.colRevCurrency.HeaderText = "Валюта";
            this.colRevCurrency.Name = "colRevCurrency";
            this.colRevCurrency.ReadOnly = true;
            // 
            // colRevOpening
            // 
            this.colRevOpening.HeaderText = "Остаток на начало смены";
            this.colRevOpening.Name = "colRevOpening";
            this.colRevOpening.ReadOnly = true;
            // 
            // colRevAccount
            // 
            this.colRevAccount.HeaderText = "Учётный остаток";
            this.colRevAccount.Name = "colRevAccount";
            this.colRevAccount.ReadOnly = true;
            // 
            // colRevFact
            // 
            this.colRevFact.HeaderText = "Фактически";
            this.colRevFact.Name = "colRevFact";
            // 
            // colRevDiff
            // 
            this.colRevDiff.HeaderText = "Расхождение";
            this.colRevDiff.Name = "colRevDiff";
            this.colRevDiff.ReadOnly = true;
            // 
            // lblHint
            // 
            this.lblHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(110, 120, 116);
            this.lblHint.Location = new System.Drawing.Point(12, 496);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(900, 34);
            this.lblHint.TabIndex = 11;
            this.lblHint.Text = "Ревизия наличной иностранной валюты и акт в произвольной форме предусмотрены пунк" +
    "том 9 Указания Банка России от 03.10.2024 № 6896-У.";
            // 
            // btnCloseShift
            // 
            this.btnCloseShift.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCloseShift.BackColor = System.Drawing.Color.FromArgb(200, 120, 30);
            this.btnCloseShift.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseShift.ForeColor = System.Drawing.Color.White;
            this.btnCloseShift.Location = new System.Drawing.Point(12, 540);
            this.btnCloseShift.Name = "btnCloseShift";
            this.btnCloseShift.Size = new System.Drawing.Size(280, 40);
            this.btnCloseShift.TabIndex = 12;
            this.btnCloseShift.Text = "Закрыть смену и сохранить акт";
            this.btnCloseShift.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(792, 540);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 40);
            this.btnClose.TabIndex = 13;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // ShiftReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(924, 592);
            this.Controls.Add(this.cmbShift);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblTurnover);
            this.Controls.Add(this.lblCommission);
            this.Controls.Add(this.lblCorrections);
            this.Controls.Add(this.lblTotals);
            this.Controls.Add(this.dgvTotals);
            this.Controls.Add(this.lblRevision);
            this.Controls.Add(this.dgvRevision);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnCloseShift);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(860, 560);
            this.Name = "ShiftReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "CashPoint Desk — отчёт за смену";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTotals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevision)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ComboBox cmbShift;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblTurnover;
        private System.Windows.Forms.Label lblCommission;
        private System.Windows.Forms.Label lblCorrections;
        private System.Windows.Forms.Label lblTotals;
        private System.Windows.Forms.DataGridView dgvTotals;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotForeign;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotRub;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotCommission;
        private System.Windows.Forms.Label lblRevision;
        private System.Windows.Forms.DataGridView dgvRevision;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRevCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRevOpening;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRevAccount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRevFact;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRevDiff;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnCloseShift;
        private System.Windows.Forms.Button btnClose;
    }
}