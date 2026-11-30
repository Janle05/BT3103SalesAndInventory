using SalesInventory.businesslogic;

namespace SalesInventory.ui
{
    public partial class AdminSupplierForm : Form
    {
        private readonly SupplierService supplierService;
        private readonly ArchiveService archiveService = new ArchiveService();
        private int selectedSupplierID = 0;

        public AdminSupplierForm()
        {
            InitializeComponent();

            supplierService = new SupplierService();

            NavHelper.Wire(this, "Suppliers");
            GridHelper.Apply(dgvSuppliers);

            ConfigureControls();
            ConfigureInputRules();
            LoadSuppliers();

            btnAdd.Click -= btnAdd_Click;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;

            btnClear.Click -= btnClear_Click;
            btnClear.Click += btnClear_Click;

            btnSearch.Click -= btnSearch_Click;
            btnSearch.Click += btnSearch_Click;

            dgvSuppliers.CellClick -= dgvSuppliers_CellClick;
            dgvSuppliers.CellClick += dgvSuppliers_CellClick;
        }

        private void ConfigureControls()
        {
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Active");
            cmbStatus.Items.Add("Inactive");
            cmbStatus.SelectedIndex = 0;

            // Bagong supplier = automatic na Active, kaya nakatago muna ang Status
            FormHelper.ShowStatus(this, cmbStatus, false);
        }

        // Mga patakaran sa pag-type (galing sa instructor)
        private void ConfigureInputRules()
        {
            // Multiline lahat ng textbox para makita ang mahabang text
            FormHelper.MakeMultiline(txtSupplierName);
            FormHelper.MakeMultiline(txtContactPerson);
            FormHelper.MakeMultiline(txtEmail);
            FormHelper.MakeMultiline(txtAddress);

            // Phone: number lang at 11 digits lang
            FormHelper.DigitsOnly(txtPhone, 11);

            // Contact person ay pangalan, kaya bawal ang number
            FormHelper.LettersOnly(txtContactPerson);

            // Label sa loob ng search box
            txtSearch.PlaceholderText = "Search by supplier name, contact person, phone or email...";
        }

        // Tinitiyak na tama ang laman bago i-save
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
            {
                MessageBox.Show("Supplier name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSupplierName.Focus();
                return false;
            }

            string contact = txtContactPerson.Text.Trim();

            if (contact.Length > 0 && !contact.All(FormHelper.IsNameChar))
            {
                MessageBox.Show("The contact person must be a name. Numbers are not allowed.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContactPerson.Focus();
                return false;
            }

            string phone = txtPhone.Text.Trim();

            if (phone.Length != 11 || !phone.All(char.IsDigit))
            {
                MessageBox.Show("The phone number must be exactly 11 digits (example: 09123456789).", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return false;
            }

            return true;
        }

        private void LoadSuppliers()
        {
            try
            {
                dgvSuppliers.DataSource = null;
                // Hindi ipinapakita ang mga nasa Archive
                dgvSuppliers.DataSource = supplierService.GetAllSuppliers()
                    .Where(x => x.Status != "Archived").ToList();
                dgvSuppliers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading suppliers:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            selectedSupplierID = 0;

            txtSupplierName.Clear();
            txtContactPerson.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();

            if (cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;

            FormHelper.ShowStatus(this, cmbStatus, false);

            dgvSuppliers.ClearSelection();
        }

        private Supplier ReadForm()
        {
            return new Supplier
            {
                SupplierID = selectedSupplierID,
                SupplierName = txtSupplierName.Text.Trim(),
                ContactPerson = txtContactPerson.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                EmailAddress = txtEmail.Text.Trim(),
                PhysicalAddress = txtAddress.Text.Trim(),
                // Add (walang napili) = laging Active. Update = kung ano ang pinili sa dropdown.
                Status = selectedSupplierID == 0 ? "Active" : cmbStatus.Text
            };
        }

        private void SelectSupplierRow(int rowIndex)
        {
            if (rowIndex < 0) return;

            try
            {
                DataGridViewRow row = dgvSuppliers.Rows[rowIndex];

                selectedSupplierID = Convert.ToInt32(row.Cells["SupplierID"].Value);

                txtSupplierName.Text = row.Cells["SupplierName"].Value?.ToString() ?? "";
                txtContactPerson.Text = row.Cells["ContactPerson"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["EmailAddress"].Value?.ToString() ?? "";
                txtAddress.Text = row.Cells["PhysicalAddress"].Value?.ToString() ?? "";

                string status = row.Cells["Status"].Value?.ToString() ?? "Active";

                if (cmbStatus.Items.Contains(status))
                    cmbStatus.SelectedItem = status;

                // May napiling supplier, kaya pwede nang i-edit ang Status
                FormHelper.ShowStatus(this, cmbStatus, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error selecting row:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SelectSupplierRow(e.RowIndex);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput())
                    return;

                Supplier supplier = ReadForm();
                supplier.SupplierID = 0;

                supplierService.AddSupplier(supplier);

                MessageBox.Show(
                    "Supplier added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadSuppliers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Add Supplier",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedSupplierID == 0)
                {
                    MessageBox.Show(
                        "Please select a supplier first.",
                        "Update Supplier",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (!ValidateInput())
                    return;

                supplierService.UpdateSupplier(ReadForm());

                MessageBox.Show(
                    "Supplier updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadSuppliers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Update Supplier",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedSupplierID == 0)
                {
                    MessageBox.Show(
                        "Please select a supplier first.",
                        "Delete Supplier",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Delete this supplier?\nIt will be moved to the Archive, where you can restore it later.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                archiveService.Archive(ArchiveType.Supplier, selectedSupplierID);

                MessageBox.Show(
                    "Supplier deleted and moved to the Archive.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadSuppliers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Delete Supplier",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var results = supplierService.SearchSuppliers(txtSearch.Text)
                    .Where(x => x.Status != "Archived").ToList();

                dgvSuppliers.DataSource = null;
                dgvSuppliers.DataSource = results;
                dgvSuppliers.ClearSelection();

                if (results.Count == 0)
                {
                    MessageBox.Show(
                        "No supplier found.",
                        "Search",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Search failed:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

      
        private void button9_Click(object sender, EventArgs e) { }
        private void AdminSupplierForm_Load(object sender, EventArgs e) { }
        private void btnCategories_Click(object sender, EventArgs e) { }
        private void button4_Click(object sender, EventArgs e) { }
        private void btnLogout_Click(object sender, EventArgs e) { }
        private void btnDashboard_Click(object sender, EventArgs e) { }

        private void dgvSuppliers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            SelectSupplierRow(e.RowIndex);
        }
    }
}
