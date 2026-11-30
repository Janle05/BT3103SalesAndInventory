namespace SalesInventory.ui
{
    // Maliit na pop-up window na humihingi ng Quantity at Reason.
    // Ginawa sa code para hindi ka na gumawa ng bagong form sa Designer.
    public static class InputDialogs
    {
        public static (bool Ok, int Quantity, string Reason) AskQuantity(
            string title,
            string message,
            int minimum,
            int maximum,
            int startValue,
            string defaultReason)
        {
            using (Form dialog = new Form())
            {
                dialog.Text = title;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterScreen;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.ShowInTaskbar = false;
                dialog.ClientSize = new Size(390, 220);

                Label lblMessage = new Label
                {
                    Text = message,
                    Left = 15,
                    Top = 15,
                    Width = 360,
                    Height = 55
                };

                Label lblQuantity = new Label
                {
                    Text = "Quantity:",
                    Left = 15,
                    Top = 78,
                    Width = 80
                };

                int safeStart = Math.Min(Math.Max(startValue, minimum), maximum);

                NumericUpDown numQuantity = new NumericUpDown
                {
                    Left = 100,
                    Top = 75,
                    Width = 130,
                    Minimum = minimum,
                    Maximum = maximum,
                    Value = safeStart
                };

                Label lblReason = new Label
                {
                    Text = "Reason:",
                    Left = 15,
                    Top = 118,
                    Width = 80
                };

                TextBox txtReason = new TextBox
                {
                    Left = 100,
                    Top = 115,
                    Width = 275,
                    Text = defaultReason
                };

                Button btnOk = new Button
                {
                    Text = "OK",
                    Left = 205,
                    Top = 170,
                    Width = 80,
                    DialogResult = DialogResult.OK
                };

                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    Left = 295,
                    Top = 170,
                    Width = 80,
                    DialogResult = DialogResult.Cancel
                };

                dialog.Controls.Add(lblMessage);
                dialog.Controls.Add(lblQuantity);
                dialog.Controls.Add(numQuantity);
                dialog.Controls.Add(lblReason);
                dialog.Controls.Add(txtReason);
                dialog.Controls.Add(btnOk);
                dialog.Controls.Add(btnCancel);

                dialog.AcceptButton = btnOk;
                dialog.CancelButton = btnCancel;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    return (true, (int)numQuantity.Value, txtReason.Text.Trim());
                }

                return (false, 0, "");
            }
        }

        // ISANG dialog para sa Stock In, Stock Out at Set Count.
        // Ang "Action" dropdown ang pumipili kung ano ang gagawin.
        public static (bool Ok, string Type, int Quantity, string Reason, DateTime Date) AskStockUpdate(
            string productName,
            int currentStock)
        {
            using (Form dialog = new Form())
            {
                dialog.Text = "Update Stock";
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterScreen;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.ShowInTaskbar = false;
                dialog.ClientSize = new Size(430, 330);

                Label lblProduct = new Label
                {
                    Text = productName + "\nCurrent stock: " + currentStock,
                    Left = 15,
                    Top = 15,
                    Width = 400,
                    Height = 45
                };

                Label lblType = new Label { Text = "Action:", Left = 15, Top = 78, Width = 95 };

                ComboBox cmbType = new ComboBox
                {
                    Left = 120,
                    Top = 75,
                    Width = 295,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmbType.Items.Add("Stock In (items received)");
                cmbType.Items.Add("Stock Out (damaged / expired / lost)");
                cmbType.Items.Add("Set Count (physical count)");

                Label lblQuantity = new Label { Text = "Quantity:", Left = 15, Top = 120, Width = 95 };

                NumericUpDown numQuantity = new NumericUpDown
                {
                    Left = 120,
                    Top = 117,
                    Width = 130,
                    Minimum = 1,
                    Maximum = 1000000,
                    Value = 1
                };

                Label lblDate = new Label { Text = "Date received:", Left = 15, Top = 162, Width = 100 };

                DateTimePicker dtpDate = new DateTimePicker
                {
                    Left = 120,
                    Top = 159,
                    Width = 295,
                    Format = DateTimePickerFormat.Long,
                    MaxDate = DateTime.Today,
                    Value = DateTime.Today
                };

                Label lblReason = new Label { Text = "Reason:", Left = 15, Top = 204, Width = 95 };

                TextBox txtReason = new TextBox { Left = 120, Top = 201, Width = 295 };

                Button btnOk = new Button
                {
                    Text = "OK",
                    Left = 235,
                    Top = 275,
                    Width = 85,
                    DialogResult = DialogResult.OK
                };

                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    Left = 330,
                    Top = 275,
                    Width = 85,
                    DialogResult = DialogResult.Cancel
                };

                // Nagbabago ang dialog depende sa napiling Action
                EventHandler applyType = (s, e) =>
                {
                    int index = cmbType.SelectedIndex;

                    if (index == 0)
                    {
                        lblQuantity.Text = "Quantity:";
                        numQuantity.Minimum = 1;
                        numQuantity.Maximum = 1000000;
                        numQuantity.Value = 1;
                        lblDate.Visible = true;
                        dtpDate.Visible = true;
                        txtReason.Text = "Delivery from supplier";
                    }
                    else if (index == 1)
                    {
                        lblQuantity.Text = "Quantity:";
                        numQuantity.Minimum = 1;
                        numQuantity.Maximum = Math.Max(1, currentStock);
                        numQuantity.Value = 1;
                        lblDate.Visible = false;
                        dtpDate.Visible = false;
                        txtReason.Text = "Damaged / expired";
                    }
                    else
                    {
                        lblQuantity.Text = "New count:";
                        numQuantity.Minimum = 0;
                        numQuantity.Maximum = 1000000;
                        numQuantity.Value = Math.Min(Math.Max(currentStock, 0), 1000000);
                        lblDate.Visible = false;
                        dtpDate.Visible = false;
                        txtReason.Text = "Physical count";
                    }
                };

                cmbType.SelectedIndexChanged += applyType;
                cmbType.SelectedIndex = 0;

                dialog.Controls.Add(lblProduct);
                dialog.Controls.Add(lblType);
                dialog.Controls.Add(cmbType);
                dialog.Controls.Add(lblQuantity);
                dialog.Controls.Add(numQuantity);
                dialog.Controls.Add(lblDate);
                dialog.Controls.Add(dtpDate);
                dialog.Controls.Add(lblReason);
                dialog.Controls.Add(txtReason);
                dialog.Controls.Add(btnOk);
                dialog.Controls.Add(btnCancel);

                dialog.AcceptButton = btnOk;
                dialog.CancelButton = btnCancel;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string type = cmbType.SelectedIndex == 0 ? "Stock In"
                                : cmbType.SelectedIndex == 1 ? "Stock Out"
                                : "Set Count";

                    return (true, type, (int)numQuantity.Value, txtReason.Text.Trim(), dtpDate.Value.Date);
                }

                return (false, "", 0, "", DateTime.Today);
            }
        }
    }
}
