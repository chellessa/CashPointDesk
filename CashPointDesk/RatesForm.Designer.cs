namespace CashPointDesk
{
    partial class RatesForm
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
            dgvCurrencies = new DataGridView();
            colCurCurrency = new DataGridViewTextBoxColumn();
            colCurBuy = new DataGridViewTextBoxColumn();
            colCurSell = new DataGridViewTextBoxColumn();
            colCurSince = new DataGridViewTextBoxColumn();
            colCurAuthor = new DataGridViewTextBoxColumn();
            lblHistory = new Label();
            dgvHistory = new DataGridView();
            colHisFrom = new DataGridViewTextBoxColumn();
            colHisTo = new DataGridViewTextBoxColumn();
            colHisBuy = new DataGridViewTextBoxColumn();
            colHisSell = new DataGridViewTextBoxColumn();
            colHisAuthor = new DataGridViewTextBoxColumn();
            grpNew = new GroupBox();
            lblBuy = new Label();
            numBuy = new NumericUpDown();
            lblSell = new Label();
            numSell = new NumericUpDown();
            lblWarning = new Label();
            btnSave = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCurrencies).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            grpNew.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numBuy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSell).BeginInit();
            SuspendLayout();
            // 
            // dgvCurrencies
            // 
            dgvCurrencies.AllowUserToAddRows = false;
            dgvCurrencies.AllowUserToDeleteRows = false;
            dgvCurrencies.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvCurrencies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCurrencies.ColumnHeadersHeight = 29;
            dgvCurrencies.Columns.AddRange(new DataGridViewColumn[] { colCurCurrency, colCurBuy, colCurSell, colCurSince, colCurAuthor });
            dgvCurrencies.Location = new Point(14, 16);
            dgvCurrencies.Margin = new Padding(3, 4, 3, 4);
            dgvCurrencies.MultiSelect = false;
            dgvCurrencies.Name = "dgvCurrencies";
            dgvCurrencies.ReadOnly = true;
            dgvCurrencies.RowHeadersVisible = false;
            dgvCurrencies.RowHeadersWidth = 51;
            dgvCurrencies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCurrencies.Size = new Size(983, 293);
            dgvCurrencies.TabIndex = 0;
            // 
            // colCurCurrency
            // 
            colCurCurrency.HeaderText = "Валюта";
            colCurCurrency.MinimumWidth = 6;
            colCurCurrency.Name = "colCurCurrency";
            colCurCurrency.ReadOnly = true;
            // 
            // colCurBuy
            // 
            colCurBuy.HeaderText = "Курс покупки";
            colCurBuy.MinimumWidth = 6;
            colCurBuy.Name = "colCurBuy";
            colCurBuy.ReadOnly = true;
            // 
            // colCurSell
            // 
            colCurSell.HeaderText = "Курс продажи";
            colCurSell.MinimumWidth = 6;
            colCurSell.Name = "colCurSell";
            colCurSell.ReadOnly = true;
            // 
            // colCurSince
            // 
            colCurSince.HeaderText = "Действует с";
            colCurSince.MinimumWidth = 6;
            colCurSince.Name = "colCurSince";
            colCurSince.ReadOnly = true;
            // 
            // colCurAuthor
            // 
            colCurAuthor.HeaderText = "Автор";
            colCurAuthor.MinimumWidth = 6;
            colCurAuthor.Name = "colCurAuthor";
            colCurAuthor.ReadOnly = true;
            // 
            // lblHistory
            // 
            lblHistory.AutoSize = true;
            lblHistory.Location = new Point(14, 320);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new Size(261, 20);
            lblHistory.TabIndex = 1;
            lblHistory.Text = "История курсов выбранной валюты";
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.ColumnHeadersHeight = 29;
            dgvHistory.Columns.AddRange(new DataGridViewColumn[] { colHisFrom, colHisTo, colHisBuy, colHisSell, colHisAuthor });
            dgvHistory.Location = new Point(14, 347);
            dgvHistory.Margin = new Padding(3, 4, 3, 4);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.RowHeadersWidth = 51;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(983, 227);
            dgvHistory.TabIndex = 2;
            // 
            // colHisFrom
            // 
            colHisFrom.HeaderText = "Действует с";
            colHisFrom.MinimumWidth = 6;
            colHisFrom.Name = "colHisFrom";
            colHisFrom.ReadOnly = true;
            // 
            // colHisTo
            // 
            colHisTo.HeaderText = "Действовал по";
            colHisTo.MinimumWidth = 6;
            colHisTo.Name = "colHisTo";
            colHisTo.ReadOnly = true;
            // 
            // colHisBuy
            // 
            colHisBuy.HeaderText = "Покупка";
            colHisBuy.MinimumWidth = 6;
            colHisBuy.Name = "colHisBuy";
            colHisBuy.ReadOnly = true;
            // 
            // colHisSell
            // 
            colHisSell.HeaderText = "Продажа";
            colHisSell.MinimumWidth = 6;
            colHisSell.Name = "colHisSell";
            colHisSell.ReadOnly = true;
            // 
            // colHisAuthor
            // 
            colHisAuthor.HeaderText = "Автор";
            colHisAuthor.MinimumWidth = 6;
            colHisAuthor.Name = "colHisAuthor";
            colHisAuthor.ReadOnly = true;
            // 
            // grpNew
            // 
            grpNew.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpNew.Controls.Add(lblBuy);
            grpNew.Controls.Add(numBuy);
            grpNew.Controls.Add(lblSell);
            grpNew.Controls.Add(numSell);
            grpNew.Controls.Add(lblWarning);
            grpNew.Controls.Add(btnSave);
            grpNew.Location = new Point(14, 589);
            grpNew.Margin = new Padding(3, 4, 3, 4);
            grpNew.Name = "grpNew";
            grpNew.Padding = new Padding(3, 4, 3, 4);
            grpNew.Size = new Size(983, 147);
            grpNew.TabIndex = 3;
            grpNew.TabStop = false;
            grpNew.Text = "Установить новый курс";
            // 
            // lblBuy
            // 
            lblBuy.AutoSize = true;
            lblBuy.Location = new Point(18, 35);
            lblBuy.Name = "lblBuy";
            lblBuy.Size = new Size(102, 20);
            lblBuy.TabIndex = 0;
            lblBuy.Text = "Курс покупки";
            // 
            // numBuy
            // 
            numBuy.DecimalPlaces = 4;
            numBuy.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numBuy.Location = new Point(18, 61);
            numBuy.Margin = new Padding(3, 4, 3, 4);
            numBuy.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numBuy.Name = "numBuy";
            numBuy.Size = new Size(171, 27);
            numBuy.TabIndex = 1;
            // 
            // lblSell
            // 
            lblSell.AutoSize = true;
            lblSell.Location = new Point(217, 35);
            lblSell.Name = "lblSell";
            lblSell.Size = new Size(108, 20);
            lblSell.TabIndex = 2;
            lblSell.Text = "Курс продажи";
            // 
            // numSell
            // 
            numSell.DecimalPlaces = 4;
            numSell.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numSell.Location = new Point(217, 61);
            numSell.Margin = new Padding(3, 4, 3, 4);
            numSell.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numSell.Name = "numSell";
            numSell.Size = new Size(171, 27);
            numSell.TabIndex = 3;
            // 
            // lblWarning
            // 
            lblWarning.ForeColor = Color.FromArgb(110, 120, 116);
            lblWarning.Location = new Point(18, 101);
            lblWarning.Name = "lblWarning";
            lblWarning.Size = new Size(640, 40);
            lblWarning.TabIndex = 4;
            lblWarning.Text = "Прежняя запись закрывается по времени окончания. Проведённые операции хранят снимок курса и не пересчитываются.";
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.BackColor = Color.FromArgb(46, 160, 110);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(709, 48);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(251, 59);
            btnSave.TabIndex = 5;
            btnSave.Text = "Сохранить новый курс";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Location = new Point(859, 755);
            btnClose.Margin = new Padding(3, 4, 3, 4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(137, 45);
            btnClose.TabIndex = 4;
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // RatesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1010, 816);
            Controls.Add(dgvCurrencies);
            Controls.Add(lblHistory);
            Controls.Add(dgvHistory);
            Controls.Add(grpNew);
            Controls.Add(btnClose);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(866, 731);
            Name = "RatesForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "CashPoint Desk — справочник валют и курсы";
            Load += RatesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCurrencies).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            grpNew.ResumeLayout(false);
            grpNew.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numBuy).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSell).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCurrencies;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCurCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCurBuy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCurSell;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCurSince;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCurAuthor;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHisFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHisTo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHisBuy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHisSell;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHisAuthor;
        private System.Windows.Forms.GroupBox grpNew;
        private System.Windows.Forms.Label lblBuy;
        private System.Windows.Forms.NumericUpDown numBuy;
        private System.Windows.Forms.Label lblSell;
        private System.Windows.Forms.NumericUpDown numSell;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
    }
}