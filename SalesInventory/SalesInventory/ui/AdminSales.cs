using SalesInventory.businesslogic;

namespace SalesInventory.ui
{
    public partial class AdminSales : Form
    {
        private readonly SalesService salesService;

        public AdminSales()
        {
            InitializeComponent();

            salesService = new SalesService();

            NavHelper.Wire(this, "Sales");
            GridHelper.Apply(dgvSales);

            // Default: huling 30 araw hanggang ngayon
            dtpStart.Value = DateTime.Today.AddDays(-30);
            dtpEnd.Value = DateTime.Today;

            // "All Transactions": kapag naka-check, hindi na ginagamit ang Start at End Date
            FormHelper.LinkAllCheckBox(chkAllTransactions, dtpStart, dtpEnd);

            btnSearch.Click -= btnSearch_Click;
            btnSearch.Click += btnSearch_Click;

            btnViewReceipt.Click -= btnViewReceipt_Click;
            btnViewReceipt.Click += btnViewReceipt_Click;

            dgvSales.CellDoubleClick -= dgvSales_CellDoubleClick;
            dgvSales.CellDoubleClick += dgvSales_CellDoubleClick;

            LoadSales(false);
        }

        private void LoadSales(bool showEmptyMessage)
        {
            try
            {
                var range = FormHelper.DateRange(chkAllTransactions, dtpStart, dtpEnd);
                var list = salesService.GetSales(range.From, range.To);

                dgvSales.DataSource = list;
                GridHelper.FormatColumns(dgvSales);
                dgvSales.ClearSelection();

                if (showEmptyMessage && list.Count == 0)
                {
                    MessageBox.Show(
                        "No sales found for the selected dates.",
                        "Sales",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Load Sales",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            LoadSales(true);
        }

        // VIEW RECEIPT: buksan ang resibo ng napiling transaction
        private void btnViewReceipt_Click(object? sender, EventArgs e)
        {
            if (dgvSales.SelectedRows.Count == 0 ||
                dgvSales.SelectedRows[0].DataBoundItem is not SaleRecord sale)
            {
                MessageBox.Show(
                    "Please select a transaction from the table first.",
                    "View Receipt",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            OpenReceipt(sale.SaleID);
        }

        private void dgvSales_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSales.Rows[e.RowIndex].DataBoundItem is SaleRecord sale)
            {
                OpenReceipt(sale.SaleID);
            }
        }

        private void OpenReceipt(int saleID)
        {
            try
            {
                using (ReceiptForm receipt = new ReceiptForm(saleID))
                {
                    receipt.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Unable to Open Receipt",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void AdminSales_Load(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void btnDashboard_Click(object sender, EventArgs e) { }
    }
}
