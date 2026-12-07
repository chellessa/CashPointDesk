namespace CashPointDesk
{
    partial class ExchangeForm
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
            grpDirection = new GroupBox();
            rbBuy = new RadioButton();
            rbSell = new RadioButton();
            lblCurrency = new Label();
            cmbCurrency = new ComboBox();
            lblAmount = new Label();
            numAmount = new NumericUpDown();
            lblCommission = new Label();
            numCommission = new NumericUpDown();
            grpResult = new GroupBox();
            lblRateCaption = new Label();
            lblRateValue = new Label();
            lblRubCaption = new Label();
            lblRubValue = new Label();
            lblCommissionCaption = new Label();
            lblCommissionValue = new Label();
            lblTotalCaption = new Label();
            lblTotalValue = new Label();
            lblChecksCaption = new Label();
            lstChecks = new ListBox();
            lblHint = new Label();
            btnConfirm = new Button();
            btnCancel = new Button();
            grpDirection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCommission).BeginInit();
            grpResult.SuspendLayout();
            SuspendLayout();
            // 
            // grpDirection
            // 
            grpDirection.Controls.Add(rbBuy);
            grpDirection.Controls.Add(rbSell);
            grpDirection.Location = new Point(14, 16);
            grpDirection.Margin = new Padding(3, 4, 3, 4);
            grpDirection.Name = "grpDirection";
            grpDirection.Padding = new Padding(3, 4, 3, 4);
            grpDirection.Size = new Size(510, 83);
            grpDirection.TabIndex = 0;
            grpDirection.TabStop = false;
            grpDirection.Text = "Направление операции";
            // 
            // rbBuy
            // 
            rbBuy.AutoSize = true;
            rbBuy.Checked = true;
            rbBuy.Location = new Point(18, 35);
            rbBuy.Margin = new Padding(3, 4, 3, 4);
            rbBuy.Name = "rbBuy";
            rbBuy.Size = new Size(215, 24);
            rbBuy.TabIndex = 0;
            rbBuy.TabStop = true;
            rbBuy.Text = "Покупка валюты у клиента";
            rbBuy.UseVisualStyleBackColor = true;
            // 
            // rbSell
            // 
            rbSell.AutoSize = true;
            rbSell.Location = new Point(274, 35);
            rbSell.Margin = new Padding(3, 4, 3, 4);
            rbSell.Name = "rbSell";
            rbSell.Size = new Size(209, 24);
            rbSell.TabIndex = 1;
            rbSell.Text = "Продажа валюты клиенту";
            rbSell.UseVisualStyleBackColor = true;
            // 
            // lblCurrency
            // 
            lblCurrency.AutoSize = true;
            lblCurrency.Location = new Point(14, 115);
            lblCurrency.Name = "lblCurrency";
            lblCurrency.Size = new Size(60, 20);
            lblCurrency.TabIndex = 1;
            lblCurrency.Text = "Валюта";
            // 
            // cmbCurrency
            // 
            cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCurrency.Items.AddRange(new object[] { "USD", "EUR", "CNY", "GBP", "JPY", "TRY" });
            cmbCurrency.Location = new Point(14, 141);
            cmbCurrency.Margin = new Padding(3, 4, 3, 4);
            cmbCurrency.Name = "cmbCurrency";
            cmbCurrency.Size = new Size(239, 28);
            cmbCurrency.TabIndex = 2;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(274, 115);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(121, 20);
            lblAmount.TabIndex = 3;
            lblAmount.Text = "Сумма в валюте";
            // 
            // numAmount
            // 
            numAmount.DecimalPlaces = 2;
            numAmount.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            numAmount.Location = new Point(274, 141);
            numAmount.Margin = new Padding(3, 4, 3, 4);
            numAmount.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numAmount.Name = "numAmount";
            numAmount.Size = new Size(249, 27);
            numAmount.TabIndex = 4;
            numAmount.ThousandsSeparator = true;
            numAmount.Value = new decimal(new int[] { 300, 0, 0, 0 });
            // 
            // lblCommission
            // 
            lblCommission.AutoSize = true;
            lblCommission.Location = new Point(14, 189);
            lblCommission.Name = "lblCommission";
            lblCommission.Size = new Size(93, 20);
            lblCommission.TabIndex = 5;
            lblCommission.Text = "Комиссия, ₽";
            // 
            // numCommission
            // 
            numCommission.DecimalPlaces = 2;
            numCommission.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            numCommission.Location = new Point(14, 216);
            numCommission.Margin = new Padding(3, 4, 3, 4);
            numCommission.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numCommission.Name = "numCommission";
            numCommission.Size = new Size(240, 27);
            numCommission.TabIndex = 6;
            numCommission.ThousandsSeparator = true;
            // 
            // grpResult
            // 
            grpResult.Controls.Add(lblRateCaption);
            grpResult.Controls.Add(lblRateValue);
            grpResult.Controls.Add(lblRubCaption);
            grpResult.Controls.Add(lblRubValue);
            grpResult.Controls.Add(lblCommissionCaption);
            grpResult.Controls.Add(lblCommissionValue);
            grpResult.Controls.Add(lblTotalCaption);
            grpResult.Controls.Add(lblTotalValue);
            grpResult.Location = new Point(14, 261);
            grpResult.Margin = new Padding(3, 4, 3, 4);
            grpResult.Name = "grpResult";
            grpResult.Padding = new Padding(3, 4, 3, 4);
            grpResult.Size = new Size(510, 187);
            grpResult.TabIndex = 7;
            grpResult.TabStop = false;
            grpResult.Text = "Предварительный расчёт";
            // 
            // lblRateCaption
            // 
            lblRateCaption.AutoSize = true;
            lblRateCaption.Location = new Point(18, 37);
            lblRateCaption.Name = "lblRateCaption";
            lblRateCaption.Size = new Size(150, 20);
            lblRateCaption.TabIndex = 0;
            lblRateCaption.Text = "Применяемый курс:";
            // 
            // lblRateValue
            // 
            lblRateValue.Location = new Point(320, 35);
            lblRateValue.Name = "lblRateValue";
            lblRateValue.Size = new Size(171, 27);
            lblRateValue.TabIndex = 1;
            lblRateValue.Text = "—";
            lblRateValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblRubCaption
            // 
            lblRubCaption.AutoSize = true;
            lblRubCaption.Location = new Point(18, 72);
            lblRubCaption.Name = "lblRubCaption";
            lblRubCaption.Size = new Size(121, 20);
            lblRubCaption.TabIndex = 2;
            lblRubCaption.Text = "Сумма по курсу:";
            // 
            // lblRubValue
            // 
            lblRubValue.Location = new Point(320, 69);
            lblRubValue.Name = "lblRubValue";
            lblRubValue.Size = new Size(171, 27);
            lblRubValue.TabIndex = 3;
            lblRubValue.Text = "—";
            lblRubValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCommissionCaption
            // 
            lblCommissionCaption.AutoSize = true;
            lblCommissionCaption.Location = new Point(18, 107);
            lblCommissionCaption.Name = "lblCommissionCaption";
            lblCommissionCaption.Size = new Size(81, 20);
            lblCommissionCaption.TabIndex = 4;
            lblCommissionCaption.Text = "Комиссия:";
            // 
            // lblCommissionValue
            // 
            lblCommissionValue.Location = new Point(320, 104);
            lblCommissionValue.Name = "lblCommissionValue";
            lblCommissionValue.Size = new Size(171, 27);
            lblCommissionValue.TabIndex = 5;
            lblCommissionValue.Text = "—";
            lblCommissionValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalCaption.Location = new Point(18, 144);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(146, 23);
            lblTotalCaption.TabIndex = 6;
            lblTotalCaption.Text = "Итого к выдаче:";
            // 
            // lblTotalValue
            // 
            lblTotalValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTotalValue.ForeColor = Color.FromArgb(30, 120, 80);
            lblTotalValue.Location = new Point(263, 133);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new Size(229, 40);
            lblTotalValue.TabIndex = 7;
            lblTotalValue.Text = "0,00 ₽";
            lblTotalValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblChecksCaption
            // 
            lblChecksCaption.AutoSize = true;
            lblChecksCaption.Location = new Point(14, 461);
            lblChecksCaption.Name = "lblChecksCaption";
            lblChecksCaption.Size = new Size(225, 20);
            lblChecksCaption.TabIndex = 8;
            lblChecksCaption.Text = "Проверки перед проведением";
            // 
            // lstChecks
            // 
            lstChecks.FormattingEnabled = true;
            lstChecks.IntegralHeight = false;
            lstChecks.Location = new Point(14, 488);
            lstChecks.Margin = new Padding(3, 4, 3, 4);
            lstChecks.Name = "lstChecks";
            lstChecks.SelectionMode = SelectionMode.None;
            lstChecks.Size = new Size(509, 145);
            lstChecks.TabIndex = 9;
            // 
            // lblHint
            // 
            lblHint.ForeColor = Color.FromArgb(110, 120, 116);
            lblHint.Location = new Point(14, 645);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(510, 43);
            lblHint.TabIndex = 10;
            lblHint.Text = "Кнопка проведения станет доступной после прохождения всех проверок: открытая смена, действующий курс, достаточный остаток.";
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.FromArgb(46, 160, 110);
            btnConfirm.Enabled = false;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(14, 696);
            btnConfirm.Margin = new Padding(3, 4, 3, 4);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(251, 56);
            btnConfirm.TabIndex = 11;
            btnConfirm.Text = "Провести обмен";
            btnConfirm.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(277, 696);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(247, 56);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // ExchangeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(537, 768);
            Controls.Add(grpDirection);
            Controls.Add(lblCurrency);
            Controls.Add(cmbCurrency);
            Controls.Add(lblAmount);
            Controls.Add(numAmount);
            Controls.Add(lblCommission);
            Controls.Add(numCommission);
            Controls.Add(grpResult);
            Controls.Add(lblChecksCaption);
            Controls.Add(lstChecks);
            Controls.Add(lblHint);
            Controls.Add(btnConfirm);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ExchangeForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "CashPoint Desk — новая операция";
            Load += ExchangeForm_Load;
            grpDirection.ResumeLayout(false);
            grpDirection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCommission).EndInit();
            grpResult.ResumeLayout(false);
            grpResult.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpDirection;
        private System.Windows.Forms.RadioButton rbBuy;
        private System.Windows.Forms.RadioButton rbSell;
        private System.Windows.Forms.Label lblCurrency;
        private System.Windows.Forms.ComboBox cmbCurrency;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.Label lblCommission;
        private System.Windows.Forms.NumericUpDown numCommission;
        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.Label lblRateCaption;
        private System.Windows.Forms.Label lblRateValue;
        private System.Windows.Forms.Label lblRubCaption;
        private System.Windows.Forms.Label lblRubValue;
        private System.Windows.Forms.Label lblCommissionCaption;
        private System.Windows.Forms.Label lblCommissionValue;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Label lblChecksCaption;
        private System.Windows.Forms.ListBox lstChecks;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
    }
}