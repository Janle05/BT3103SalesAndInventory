using SalesInventory.businesslogic;

namespace SalesInventory.ui
{
    public partial class InventoryManagement : Form
    {
        private readonly InventoryService inventoryService;

        private int selectedProductID = 0;
        private string selectedProductName = "";
        private int selectedStock = 0;

        public InventoryManagement()
        {
            InitializeComponent();

            inventoryService = new InventoryService();

            NavHelper.Wire(this, "Inventory");
            GridHelper.Apply(dgvInventory);

            // ISANG button na lang: UPDATE STOCK.
            // Ang Stock In / Stock Out / Set Count ay pinipili na sa loob ng dialog.
            btnAdd.Text = "UPDATE STOCK";
            btnUpdate.Visible = false;
            btnDelete.Visible = false;

            btnSearch.Click -= btnSearch_Click;
            btnSearch.Click += btnSearch_Click;

            btnAdd.Click -= btnUpdateStock_Click;
            btnAdd.Click += btnUpdateStock_Click;

            dgvInventory.CellClick -= dgvInventory_CellClick;
            dgvInventory.CellClick += dgvInventory_CellClick;

            dgvInventory.DataBindingComplete -= dgvInventory_DataBindingComplete;
            dgvInventory.DataBindingComplete += dgvInventory_DataBindingComplete;

            LoadInventory();
        }

        private void LoadInventory()
        {
            try
            {
                selectedProductID = 0;
                selectedProductName = "";
                selectedStock = 0;

                dgvInventory.DataSource = inventoryService.GetInventory(txtSearch.Text);
                dgvInventory.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading inventory:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Kulayan ang row: pula = Out of Stock, dilaw = Low Stock
        private void dgvInventory_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                string status = row.Cells["StockStatus"].Value?.ToString() ?? "";

                if (status == "Out of Stock")
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                }
                else if (status == "Low Stock")
                {
                    row.DefaultCellStyle.BackColor = Color.LemonChiffon;
                }
            }
        }

        private void dgvInventory_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvInventory.Rows[e.RowIndex];

            selectedProductID = Convert.ToInt32(row.Cells["ProductID"].Value);
            selectedProductName = row.Cells["ProductName"].Value?.ToString() ?? "";
            selectedStock = Convert.ToInt32(row.Cells["StockQuantity"].Value);
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            LoadInventory();
        }

        // UPDATE STOCK: Stock In, Stock Out o Set Count
        private void btnUpdateStock_Click(object? sender, EventArgs e)
        {
            if (selectedProductID == 0)
            {
                MessageBox.Show(
                    "Please select a product from the table first.",
                    "Inventory",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var input = InputDialogs.AskStockUpdate(selectedProductName, selectedStock);

            if (!input.Ok)
                return;

            try
            {
                string message;

                if (input.Type == "Stock In")
                {
                    inventoryService.StockIn(selectedProductID, input.Quantity, input.Reason, Session.UserId, input.Date);
                    message = "Stock added successfully!";
                }
                else if (input.Type == "Stock Out")
                {
                    inventoryService.StockOut(selectedProductID, input.Quantity, input.Reason, Session.UserId);
                    message = "Stock removed successfully!";
                }
                else
                {
                    inventoryService.SetCount(selectedProductID, input.Quantity, input.Reason, Session.UserId);
                    message = "Stock count updated successfully!";
                }

                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadInventory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Unable to Update Stock",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // WALA NANG LAMAN (NavHelper na ang gumagawa). HUWAG BURAHIN:
        // baka naka-wire sa .Designer.cs.
        private void btnDashboard_Click(object sender, EventArgs e) { }
    }
}
