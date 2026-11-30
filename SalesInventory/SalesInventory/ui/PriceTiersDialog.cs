using SalesInventory.businesslogic;

namespace SalesInventory.ui
{
    
    public class PriceTiersDialog : Form
    {
        private readonly PriceTierService service = new PriceTierService();
        private readonly int productID;
        private readonly decimal regularPrice;

        private readonly NumericUpDown numMin = new NumericUpDown();
        private readonly NumericUpDown numPrice = new NumericUpDown();
        private readonly DataGridView dgvTiers = new DataGridView();
        private readonly Label lblInfo = new Label();
        private readonly Label lblHelp = new Label();

        public PriceTiersDialog(int productID, string productName, decimal regularPrice)
        {
            this.productID = productID;
            this.regularPrice = regularPrice;

            Text = "Bundle / Bulk Prices";
            AutoScaleMode = AutoScaleMode.Dpi;              
            AutoScaleDimensions = new SizeF(96F, 96F);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(620, 520);
            BackColor = Color.LightBlue;

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                Padding = new Padding(15)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));          
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));          
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));          
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));          
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));     
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));          

            
            lblInfo.AutoSize = true;
            lblInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblInfo.Text = productName + Environment.NewLine +
                           "Regular price: ₱ " + regularPrice.ToString("N2") + " per unit";
            lblInfo.Margin = new Padding(0, 0, 0, 6);

            lblHelp.AutoSize = true;
            lblHelp.Text = "When the customer buys at least the minimum quantity, every unit uses the lower price.";
            lblHelp.Margin = new Padding(0, 0, 0, 10);

            FlowLayoutPanel inputRow = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 10)
            };

            Label lblMin = new Label { Text = "Buy at least (qty):", AutoSize = true, Margin = new Padding(0, 6, 6, 0) };

            numMin.Width = 90;
            numMin.Minimum = 2;
            numMin.Maximum = 1000000;
            numMin.Value = 6;
            numMin.Margin = new Padding(0, 2, 24, 0);

            Label lblPrice = new Label { Text = "Price per unit (₱):", AutoSize = true, Margin = new Padding(0, 6, 6, 0) };

            numPrice.Width = 130;
            numPrice.DecimalPlaces = 2;
            numPrice.Minimum = 0;
            numPrice.Maximum = 99999999;
            numPrice.TextAlign = HorizontalAlignment.Right;
            numPrice.Margin = new Padding(0, 2, 0, 0);

            inputRow.Controls.Add(lblMin);
            inputRow.Controls.Add(numMin);
            inputRow.Controls.Add(lblPrice);
            inputRow.Controls.Add(numPrice);

            FlowLayoutPanel buttonRow = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 10)
            };

            Button btnSave = MakeButton("ADD / UPDATE TIER", Color.Blue);
            Button btnRemove = MakeButton("REMOVE SELECTED", Color.Red);
            buttonRow.Controls.Add(btnSave);
            buttonRow.Controls.Add(btnRemove);

            dgvTiers.Dock = DockStyle.Fill;
            dgvTiers.Margin = new Padding(0, 0, 0, 10);
            GridHelper.Apply(dgvTiers);

            FlowLayoutPanel closeRow = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Fill,
                Margin = new Padding(0)
            };

            Button btnClose = new Button
            {
                Text = "CLOSE",
                AutoSize = true,
                MinimumSize = new Size(100, 36),
                Padding = new Padding(10, 2, 10, 2),
                DialogResult = DialogResult.OK
            };
            closeRow.Controls.Add(btnClose);

            layout.Controls.Add(lblInfo, 0, 0);
            layout.Controls.Add(lblHelp, 0, 1);
            layout.Controls.Add(inputRow, 0, 2);
            layout.Controls.Add(buttonRow, 0, 3);
            layout.Controls.Add(dgvTiers, 0, 4);
            layout.Controls.Add(closeRow, 0, 5);

            Controls.Add(layout);

            AcceptButton = btnClose;

            btnSave.Click += btnSave_Click;
            btnRemove.Click += btnRemove_Click;

            // Para bumalot ang mahahabang text ayon sa lapad ng bintana
            layout.Resize += (s, e) => FitLabels(layout);
            Load += (s, e) => FitLabels(layout);

            LoadTiers();
        }

        private static Button MakeButton(string text, Color color)
        {
            Button button = new Button
            {
                Text = text,
                AutoSize = true,
                MinimumSize = new Size(170, 36),
                Padding = new Padding(10, 2, 10, 2),
                Margin = new Padding(0, 0, 10, 0),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private void FitLabels(TableLayoutPanel layout)
        {
            int width = layout.ClientSize.Width - layout.Padding.Horizontal;
            if (width <= 0)
                return;

            lblInfo.MaximumSize = new Size(width, 0);
            lblHelp.MaximumSize = new Size(width, 0);
        }

        private void LoadTiers()
        {
            try
            {
                dgvTiers.DataSource = service.GetTiers(productID);
                GridHelper.FormatColumns(dgvTiers);
                dgvTiers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                service.SaveTier(productID, Convert.ToInt32(numMin.Value), numPrice.Value, regularPrice);
                LoadTiers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Bundle Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRemove_Click(object? sender, EventArgs e)
        {
            if (dgvTiers.SelectedRows.Count == 0 || dgvTiers.SelectedRows[0].DataBoundItem is not PriceTier tier)
            {
                MessageBox.Show("Please select a price tier in the table first.", "Bundle Price",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                service.DeleteTier(tier.TierID);
                LoadTiers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Bundle Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}