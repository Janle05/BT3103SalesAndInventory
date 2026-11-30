namespace SalesInventory.ui
{
    partial class AdminArchiveForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminArchiveForm));
            panel1 = new Panel();
            btnArchive = new Button();
            btnLogout = new Button();
            btnReports = new Button();
            btnPaymensts = new Button();
            btnSales = new Button();
            btnInventory = new Button();
            btnProducts = new Button();
            btnCategories = new Button();
            btnSuppliers = new Button();
            btnDashBoard = new Button();
            pictureBox4 = new PictureBox();
            label1 = new Label();
            label10 = new Label();
            lblShow = new Label();
            cmbType = new ComboBox();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnClear = new Button();
            dgvArchive = new DataGridView();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            lblCount = new Label();
            btnRestore = new Button();
            btnDeletePermanently = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvArchive).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.MidnightBlue;
            panel1.Controls.Add(btnArchive);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(btnReports);
            panel1.Controls.Add(btnPaymensts);
            panel1.Controls.Add(btnSales);
            panel1.Controls.Add(btnInventory);
            panel1.Controls.Add(btnProducts);
            panel1.Controls.Add(btnCategories);
            panel1.Controls.Add(btnSuppliers);
            panel1.Controls.Add(btnDashBoard);
            panel1.Controls.Add(pictureBox4);
            panel1.Location = new Point(4, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(505, 1099);
            panel1.TabIndex = 3;
            // 
            // btnArchive
            // 
            btnArchive.FlatStyle = FlatStyle.Flat;
            btnArchive.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnArchive.ForeColor = Color.White;
            btnArchive.Location = new Point(0, 746);
            btnArchive.Name = "btnArchive";
            btnArchive.Size = new Size(505, 71);
            btnArchive.TabIndex = 22;
            btnArchive.Text = "Archive";
            btnArchive.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(0, 1021);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(505, 71);
            btnLogout.TabIndex = 21;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // btnReports
            // 
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(0, 675);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(505, 71);
            btnReports.TabIndex = 19;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = true;
            // 
            // btnPaymensts
            // 
            btnPaymensts.FlatStyle = FlatStyle.Flat;
            btnPaymensts.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnPaymensts.ForeColor = Color.White;
            btnPaymensts.Location = new Point(0, 533);
            btnPaymensts.Name = "btnPaymensts";
            btnPaymensts.Size = new Size(505, 71);
            btnPaymensts.TabIndex = 18;
            btnPaymensts.Text = "Payments";
            btnPaymensts.UseVisualStyleBackColor = true;
            // 
            // btnSales
            // 
            btnSales.FlatStyle = FlatStyle.Flat;
            btnSales.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnSales.ForeColor = Color.White;
            btnSales.Location = new Point(0, 604);
            btnSales.Name = "btnSales";
            btnSales.Size = new Size(505, 71);
            btnSales.TabIndex = 17;
            btnSales.Text = "Sales";
            btnSales.UseVisualStyleBackColor = true;
            // 
            // btnInventory
            // 
            btnInventory.FlatStyle = FlatStyle.Flat;
            btnInventory.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnInventory.ForeColor = Color.White;
            btnInventory.Location = new Point(0, 462);
            btnInventory.Name = "btnInventory";
            btnInventory.Size = new Size(505, 71);
            btnInventory.TabIndex = 16;
            btnInventory.Text = "Inventory";
            btnInventory.UseVisualStyleBackColor = true;
            // 
            // btnProducts
            // 
            btnProducts.FlatStyle = FlatStyle.Flat;
            btnProducts.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnProducts.ForeColor = Color.White;
            btnProducts.Location = new Point(0, 391);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(505, 71);
            btnProducts.TabIndex = 15;
            btnProducts.Text = "Products";
            btnProducts.UseVisualStyleBackColor = true;
            // 
            // btnCategories
            // 
            btnCategories.FlatStyle = FlatStyle.Flat;
            btnCategories.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnCategories.ForeColor = Color.White;
            btnCategories.Location = new Point(0, 320);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(505, 71);
            btnCategories.TabIndex = 14;
            btnCategories.Text = "Categories";
            btnCategories.UseVisualStyleBackColor = true;
            // 
            // btnSuppliers
            // 
            btnSuppliers.FlatStyle = FlatStyle.Flat;
            btnSuppliers.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnSuppliers.ForeColor = Color.White;
            btnSuppliers.Location = new Point(0, 249);
            btnSuppliers.Name = "btnSuppliers";
            btnSuppliers.Size = new Size(505, 71);
            btnSuppliers.TabIndex = 13;
            btnSuppliers.Text = "Suppliers";
            btnSuppliers.UseVisualStyleBackColor = true;
            // 
            // btnDashBoard
            // 
            btnDashBoard.FlatStyle = FlatStyle.Flat;
            btnDashBoard.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnDashBoard.ForeColor = Color.White;
            btnDashBoard.Location = new Point(0, 178);
            btnDashBoard.Name = "btnDashBoard";
            btnDashBoard.Size = new Size(505, 71);
            btnDashBoard.TabIndex = 12;
            btnDashBoard.Text = "Dashboard";
            btnDashBoard.UseVisualStyleBackColor = true;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(126, 0);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(249, 139);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 11;
            pictureBox4.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 20F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(559, 54);
            label1.Name = "label1";
            label1.Size = new Size(154, 45);
            label1.TabIndex = 52;
            label1.Text = "Archive";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.ForeColor = Color.Black;
            label10.Location = new Point(559, 86);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(1265, 25);
            label10.TabIndex = 53;
            label10.Text = "___________________________________________________________________________________________________________________________________________________________________________________";
            // 
            // lblShow
            // 
            lblShow.AutoSize = true;
            lblShow.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblShow.Location = new Point(559, 178);
            lblShow.Name = "lblShow";
            lblShow.Size = new Size(86, 33);
            lblShow.TabIndex = 54;
            lblShow.Text = "Show:";
            // 
            // cmbType
            // 
            cmbType.FormattingEnabled = true;
            cmbType.Location = new Point(671, 175);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(217, 33);
            cmbType.TabIndex = 55;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(918, 168);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(302, 40);
            txtSearch.TabIndex = 56;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DodgerBlue;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1239, 162);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(182, 46);
            btnSearch.TabIndex = 57;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.LightGray;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(1444, 165);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(182, 46);
            btnClear.TabIndex = 58;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // dgvArchive
            // 
            dgvArchive.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArchive.Location = new Point(559, 217);
            dgvArchive.Name = "dgvArchive";
            dgvArchive.RowHeadersWidth = 62;
            dgvArchive.Size = new Size(1229, 497);
            dgvArchive.TabIndex = 59;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(559, 766);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(247, 33);
            lblCount.TabIndex = 55;
            lblCount.Text = "Archived products: 0";
            // 
            // btnRestore
            // 
            btnRestore.BackColor = Color.FromArgb(0, 192, 0);
            btnRestore.FlatStyle = FlatStyle.Flat;
            btnRestore.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnRestore.ForeColor = Color.White;
            btnRestore.Location = new Point(559, 830);
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(293, 71);
            btnRestore.TabIndex = 23;
            btnRestore.Text = "RESTORE";
            btnRestore.UseVisualStyleBackColor = false;
            // 
            // btnDeletePermanently
            // 
            btnDeletePermanently.BackColor = Color.Red;
            btnDeletePermanently.FlatStyle = FlatStyle.Flat;
            btnDeletePermanently.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeletePermanently.ForeColor = Color.White;
            btnDeletePermanently.Location = new Point(895, 830);
            btnDeletePermanently.Name = "btnDeletePermanently";
            btnDeletePermanently.Size = new Size(279, 71);
            btnDeletePermanently.TabIndex = 60;
            btnDeletePermanently.Text = "DELETE PERMANENTLY";
            btnDeletePermanently.UseVisualStyleBackColor = false;
            // 
            // AdminArchiveForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(1918, 1094);
            Controls.Add(btnDeletePermanently);
            Controls.Add(btnRestore);
            Controls.Add(lblCount);
            Controls.Add(dgvArchive);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(cmbType);
            Controls.Add(lblShow);
            Controls.Add(label1);
            Controls.Add(label10);
            Controls.Add(panel1);
            Name = "AdminArchiveForm";
            Text = "AdminArchiveForm";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvArchive).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btnArchive;
        private Button btnLogout;
        private Button btnReports;
        private Button btnPaymensts;
        private Button btnSales;
        private Button btnInventory;
        private Button btnProducts;
        private Button btnCategories;
        private Button btnSuppliers;
        private Button btnDashBoard;
        private PictureBox pictureBox4;
        private Label label1;
        private Label label10;
        private Label lblShow;
        private ComboBox cmbType;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvArchive;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Label lblCount;
        private Button btnRestore;
        private Button btnDeletePermanently;
    }
}