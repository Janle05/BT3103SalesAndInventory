using SalesInventory.businesslogic;

namespace SalesInventory.ui
{
    // ARCHIVE FORM (bersyong gawa sa Designer)
    // Dito makikita ang mga "na-delete" na Product, Supplier at Category.
    //   RESTORE            = ibabalik sa listahan (Status = Active)
    //   DELETE PERMANENTLY = tuluyang buburahin sa database (kung hindi na ginagamit)
    //
    // Mga control na kailangang nasa Designer (eksaktong Name):
    //   cmbType, txtSearch, btnSearch, btnClear, dgvArchive, lblCount,
    //   btnRestore, btnDeletePermanently
    public partial class AdminArchiveForm : Form
    {
        private readonly ArchiveService archiveService = new ArchiveService();

        // Buong listahan ng napiling uri (para sa search)
        private List<ArchivedItem> archivedList = new List<ArchivedItem>();

        public AdminArchiveForm()
        {
            InitializeComponent();

            NavHelper.Wire(this, "Archive");
            GridHelper.Apply(dgvArchive);

            ConfigureControls();

            // "-=" muna bago "+=" para hindi tumakbo ng dalawang beses
            cmbType.SelectedIndexChanged -= cmbType_SelectedIndexChanged;
            cmbType.SelectedIndexChanged += cmbType_SelectedIndexChanged;

            btnSearch.Click -= btnSearch_Click;
            btnSearch.Click += btnSearch_Click;

            btnClear.Click -= btnClear_Click;
            btnClear.Click += btnClear_Click;

            btnRestore.Click -= btnRestore_Click;
            btnRestore.Click += btnRestore_Click;

            btnDeletePermanently.Click -= btnDeletePermanently_Click;
            btnDeletePermanently.Click += btnDeletePermanently_Click;

            LoadArchive();
        }

        // ------------------------------------------------------------------
        // AYOS NG MGA CONTROL
        // ------------------------------------------------------------------
        private void ConfigureControls()
        {
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Items.Clear();
            cmbType.Items.Add("Products");
            cmbType.Items.Add("Suppliers");
            cmbType.Items.Add("Categories");
            cmbType.SelectedIndex = 0;

            txtSearch.PlaceholderText = "Search by name or details...";
        }

        // Alin ang napili sa "Show:" dropdown
        private ArchiveType SelectedType
        {
            get
            {
                if (cmbType.SelectedIndex == 1) return ArchiveType.Supplier;
                if (cmbType.SelectedIndex == 2) return ArchiveType.Category;
                return ArchiveType.Product;
            }
        }

        // ------------------------------------------------------------------
        // PAG-LOAD NG DATA
        // ------------------------------------------------------------------
        private void LoadArchive()
        {
            try
            {
                archivedList = archiveService.GetArchived(SelectedType);
                ShowList(archivedList);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading the archive:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowList(List<ArchivedItem> list)
        {
            dgvArchive.DataSource = null;
            dgvArchive.DataSource = list;

            // Mas maliit ang ID column, at nagbabago ang pangalan ng "Details" depende sa uri
            if (dgvArchive.Columns["Id"] != null)
                dgvArchive.Columns["Id"]!.FillWeight = 25;

            if (dgvArchive.Columns["Details"] != null)
            {
                dgvArchive.Columns["Details"]!.HeaderText = SelectedType switch
                {
                    ArchiveType.Supplier => "Contact Person",
                    ArchiveType.Category => "Description",
                    _ => "Stock / Price"
                };
            }

            dgvArchive.ClearSelection();

            lblCount.Text = "Archived " + cmbType.Text.ToLower() + ": " + list.Count;
        }

        // ------------------------------------------------------------------
        // MGA EVENT
        // ------------------------------------------------------------------
        private void cmbType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadArchive();
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (keyword == "")
            {
                ShowList(archivedList);
                return;
            }

            List<ArchivedItem> result = archivedList
                .Where(x => x.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                         || x.Details.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            ShowList(result);

            if (result.Count == 0)
            {
                MessageBox.Show("No archived record matches \"" + keyword + "\".", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadArchive();
        }

        private ArchivedItem? GetSelected()
        {
            if (dgvArchive.SelectedRows.Count == 0 ||
                dgvArchive.SelectedRows[0].DataBoundItem is not ArchivedItem item)
            {
                MessageBox.Show("Please select a record in the table first.", "Archive",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return null;
            }

            return item;
        }

        private void btnRestore_Click(object? sender, EventArgs e)
        {
            ArchivedItem? item = GetSelected();

            if (item == null)
                return;

            DialogResult result = MessageBox.Show(
                "Restore \"" + item.Name + "\"?\nIt will appear again in the " + cmbType.Text + " list as Active.",
                "Confirm Restore",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                archiveService.Restore(SelectedType, item.Id);

                MessageBox.Show("\"" + item.Name + "\" was restored.", "Archive",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtSearch.Clear();
                LoadArchive();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Unable to Restore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeletePermanently_Click(object? sender, EventArgs e)
        {
            ArchivedItem? item = GetSelected();

            if (item == null)
                return;

            DialogResult result = MessageBox.Show(
                "Delete \"" + item.Name + "\" permanently?\nThis cannot be undone.",
                "Confirm Permanent Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                archiveService.DeletePermanently(SelectedType, item.Id);

                MessageBox.Show("\"" + item.Name + "\" was deleted permanently.", "Archive",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtSearch.Clear();
                LoadArchive();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Unable to Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
