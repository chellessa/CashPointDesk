using System;
using System.Drawing;
using System.Windows.Forms;
using CashPointDesk.Application;
using CashPointDesk.Domain;
using CashPointDesk.Infrastructure;

namespace CashPointDesk
{
    public partial class ExchangeForm : Form
    {
        private readonly ExchangeRepository _repository = new ExchangeRepository();
        private readonly ExchangeService _service;
        private readonly long _cashierId;
        private readonly long _shiftId;
        private Quote? _quote;

        public ExchangeForm(long cashierId, long shiftId)
        {
            InitializeComponent();
            if (DesignMode) return;

            _service = new ExchangeService(_repository);
            _cashierId = cashierId;
            _shiftId = shiftId;

            cmbCurrency.DataSource = _repository.GetCurrencies(true).FindAll(c => c.Code != "RUB");
            cmbCurrency.DisplayMember = nameof(CurrencyInfo.Code);
            cmbCurrency.ValueMember = nameof(CurrencyInfo.Code);

            rbBuy.CheckedChanged += rbBuy_CheckedChanged;
            rbSell.CheckedChanged += rbSell_CheckedChanged;
            cmbCurrency.SelectedIndexChanged += cmbCurrency_SelectedIndexChanged;
            numAmount.ValueChanged += numAmount_ValueChanged;
            numCommission.ValueChanged += numCommission_ValueChanged;
            btnConfirm.Click += btnConfirm_Click;
            Load += ExchangeForm_Load;
        }

        private void ExchangeForm_Load(object? sender, EventArgs e) => Recalculate();
        private void rbBuy_CheckedChanged(object? sender, EventArgs e) { if (rbBuy.Checked) Recalculate(); }
        private void rbSell_CheckedChanged(object? sender, EventArgs e) { if (rbSell.Checked) Recalculate(); }
        private void numAmount_ValueChanged(object? sender, EventArgs e) => Recalculate();
        private void numCommission_ValueChanged(object? sender, EventArgs e) => Recalculate();

        private void cmbCurrency_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbCurrency.SelectedItem is CurrencyInfo currency)
                numAmount.DecimalPlaces = currency.MinorUnits;
            Recalculate();
        }

        private ExchangeRequest BuildRequest()
        {
            string code = (cmbCurrency.SelectedItem as CurrencyInfo)?.Code ?? "USD";
            Direction direction = rbBuy.Checked ? Direction.BuyFromClient : Direction.SellToClient;

            // Ключ идемпотентности: повторное нажатие с теми же параметрами не создаст дубль.
            string key = _shiftId + "|" + code + "|" + direction + "|" + numAmount.Value + "|"
                       + numCommission.Value + "|" + DateTime.Now.ToString("yyyyMMddHHmm");

            return new ExchangeRequest
            {
                CurrencyCode = code,
                Direction = direction,
                ForeignAmount = numAmount.Value,
                CommissionRub = numCommission.Value,
                IdempotencyKey = key
            };
        }

        private void Recalculate()
        {
            lstChecks.Items.Clear();
            try
            {
                _quote = _service.Calculate(BuildRequest(), _shiftId);

                lblRateValue.Text = _quote.Rate.ToString("N4") + " ₽";
                lblRubValue.Text = Money.Format(_quote.RubMinor, 2) + " ₽";
                lblCommissionValue.Text = (rbBuy.Checked ? "− " : "+ ") + Money.Format(_quote.CommissionMinor, 2) + " ₽";
                lblTotalCaption.Text = rbBuy.Checked ? "Итого к выдаче:" : "Итого к приёму:";
                lblTotalValue.Text = Money.Format(Math.Max(_quote.TotalMinor, 0), 2) + " ₽";
                lblTotalValue.ForeColor = _quote.CanExecute ? Color.FromArgb(30, 120, 80) : Color.FromArgb(180, 40, 50);

                foreach (string check in _quote.Checks) lstChecks.Items.Add(check);
                btnConfirm.Enabled = _quote.CanExecute;
            }
            catch (Exception error)
            {
                _quote = null;
                lblRateValue.Text = "—";
                lblRubValue.Text = "—";
                lblCommissionValue.Text = "—";
                lblTotalValue.Text = "0,00 ₽";
                lstChecks.Items.Add("ОШИБКА   " + error.Message);
                btnConfirm.Enabled = false;
            }
        }

        private void btnConfirm_Click(object? sender, EventArgs e)
        {
            btnConfirm.Enabled = false;   // защита от двойного нажатия
            try
            {
                ExchangeRequest request = BuildRequest();
                Quote quote = _service.Calculate(request, _shiftId);
                string publicNo = _service.Execute(request, _cashierId, _shiftId);

                MessageBox.Show(this, _service.BuildReceipt(publicNo, request, quote),
                    "Операция " + publicNo + " проведена", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Операция отклонена",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Recalculate();
            }
        }
    }
}