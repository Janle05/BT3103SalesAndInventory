namespace SalesInventory.ui
{
    partial class AdminSales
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminSales));
            panel1 = new Panel();
            btnLogout = new Button();
            btnReports = new Button();
            btnPayments = new Button();
            btnSales = new Button();
            btnInventory = new Button();
            btnProducts = new Button();
            btnCategories = new Button();
            btnSuppliers = new Button();
            btnDashboard = new Button();
            pictureBox4 = new PictureBox();
            label1 = new Label();
            dtpStart = new DateTimePicker();
            label2 = new Label();
            dtpEnd = new DateTimePicker();
            btnSearch = new Button();
            dgvSales = new DataGridView();
            label4 = new Label();
            label5 = new Label();
            label3 = new Label();
            chkAllTransactions = new CheckBox();
            btnViewReceipt = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.MidnightBlue;
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(btnReports);
            panel1.Controls.Add(btnPayments);
            panel1.Controls.Add(btnSales);
            panel1.Controls.Add(btnInventory);
            panel1.Controls.Add(btnProducts);
            panel1.Controls.Add(btnCategories);
            panel1.Controls.Add(btnSuppliers);
            panel1.Controls.Add(btnDashboard);
            panel1.Controls.Add(pictureBox4);
            panel1.Location = new Point(-3, -3);
            panel1.Name = "panel1";
            panel1.Size = new Size(511, 1185);
            panel1.TabIndex = 3;
            panel1.Paint += panel1_Paint;
            // 
            // btnLogout
            // 
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(2, 1023);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(506, 72);
            btnLogout.TabIndex = 21;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // btnReports
            // 
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(3, 652);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(506, 72);
            btnReports.TabIndex = 19;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = true;
            // 
            // btnPayments
            // 
            btnPayments.FlatStyle = FlatStyle.Flat;
            btnPayments.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnPayments.ForeColor = Color.White;
            btnPayments.Location = new Point(3, 580);
            btnPayments.Name = "btnPayments";
            btnPayments.Size = new Size(506, 72);
            btnPayments.TabIndex = 18;
            btnPayments.Text = "Payments";
            btnPayments.UseVisualStyleBackColor = true;
            // 
            // btnSales
            // 
            btnSales.FlatStyle = FlatStyle.Flat;
            btnSales.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnSales.ForeColor = Color.White;
            btnSales.Location = new Point(3, 508);
            btnSales.Name = "btnSales";
            btnSales.Size = new Size(506, 72);
            btnSales.TabIndex = 17;
            btnSales.Text = "Sales";
            btnSales.UseVisualStyleBackColor = true;
            // 
            // btnInventory
            // 
            btnInventory.FlatStyle = FlatStyle.Flat;
            btnInventory.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnInventory.ForeColor = Color.White;
            btnInventory.Location = new Point(3, 436);
            btnInventory.Name = "btnInventory";
            btnInventory.Size = new Size(506, 72);
            btnInventory.TabIndex = 16;
            btnInventory.Text = "Inventory";
            btnInventory.UseVisualStyleBackColor = true;
            // 
            // btnProducts
            // 
            btnProducts.FlatStyle = FlatStyle.Flat;
            btnProducts.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnProducts.ForeColor = Color.White;
            btnProducts.Location = new Point(3, 364);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(506, 72);
            btnProducts.TabIndex = 15;
            btnProducts.Text = "Products";
            btnProducts.UseVisualStyleBackColor = true;
            // 
            // btnCategories
            // 
            btnCategories.FlatStyle = FlatStyle.Flat;
            btnCategories.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnCategories.ForeColor = Color.White;
            btnCategories.Location = new Point(3, 292);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(506, 72);
            btnCategories.TabIndex = 14;
            btnCategories.Text = "Categories";
            btnCategories.UseVisualStyleBackColor = true;
            // 
            // btnSuppliers
            // 
            btnSuppliers.FlatStyle = FlatStyle.Flat;
            btnSuppliers.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnSuppliers.ForeColor = Color.White;
            btnSuppliers.Location = new Point(3, 220);
            btnSuppliers.Name = "btnSuppliers";
            btnSuppliers.Size = new Size(506, 72);
            btnSuppliers.TabIndex = 13;
            btnSuppliers.Text = "Suppliers";
            btnSuppliers.UseVisualStyleBackColor = true;
            // 
            // btnDashboard
            // 
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Times New Roman", 15F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(3, 150);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(506, 72);
            btnDashboard.TabIndex = 12;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(126, 3);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(250, 142);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 11;
            pictureBox4.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 20F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(620, 97);
            label1.Name = "label1";
            label1.Size = new Size(333, 45);
            label1.TabIndex = 7;
            label1.Text = "Sales Transactions";
            // 
            // dtpStart
            // 
            dtpStart.Location = new Point(620, 258);
            dtpStart.Margin = new Padding(4, 5, 4, 5);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(248, 31);
            dtpStart.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label2.Location = new Point(620, 228);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(118, 26);
            label2.TabIndex = 9;
            label2.Text = "Start Date";
            // 
            // dtpEnd
            // 
            dtpEnd.Location = new Point(925, 258);
            dtpEnd.Margin = new Padding(4, 5, 4, 5);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(335, 31);
            dtpEnd.TabIndex = 11;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.DodgerBlue;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1503, 236);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(147, 53);
            btnSearch.TabIndex = 12;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // dgvSales
            // 
            dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSales.Location = new Point(643, 377);
            dgvSales.Name = "dgvSales";
            dgvSales.RowHeadersWidth = 62;
            dgvSales.Size = new Size(1203, 363);
            dgvSales.TabIndex = 25;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(608, 316);
            label4.Name = "label4";
            label4.Size = new Size(1265, 25);
            label4.TabIndex = 26;
            label4.Text = "___________________________________________________________________________________________________________________________________________________________________________________";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(608, 147);
            label5.Name = "label5";
            label5.Size = new Size(1265, 25);
            label5.TabIndex = 27;
            label5.Text = "___________________________________________________________________________________________________________________________________________________________________________________";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label3.Location = new Point(925, 227);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(108, 26);
            label3.TabIndex = 10;
            label3.Text = "End Date";
            // 
            // chkAllTransactions
            // 
            chkAllTransactions.AutoSize = true;
            chkAllTransactions.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkAllTransactions.Location = new Point(1292, 261);
            chkAllTransactions.Name = "chkAllTransactions";
            chkAllTransactions.Size = new Size(205, 30);
            chkAllTransactions.TabIndex = 28;
            chkAllTransactions.Text = "All Transactions";
            chkAllTransactions.UseVisualStyleBackColor = true;
            // 
            // btnViewReceipt
            // 
            btnViewReceipt.BackColor = Color.Green;
            btnViewReceipt.FlatStyle = FlatStyle.Flat;
            btnViewReceipt.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnViewReceipt.ForeColor = Color.White;
            btnViewReceipt.Location = new Point(1683, 238);
            btnViewReceipt.Name = "btnViewReceipt";
            btnViewReceipt.Size = new Size(205, 53);
            btnViewReceipt.TabIndex = 29;
            btnViewReceipt.Text = "VIEW RECEIPT";
            btnViewReceipt.UseVisualStyleBackColor = false;
            // 
            // AdminSales
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(1918, 1094);
            Controls.Add(btnViewReceipt);
            Controls.Add(chkAllTransactions);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(dgvSales);
            Controls.Add(btnSearch);
            Controls.Add(dtpEnd);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dtpStart);
            Controls.Add(label1);
            Controls.Add(panel1);
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AdminSales";
            Text = "AdminSales";
            Load += AdminSales_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btnLogout;
        private Button btnReports;
        private Button btnPayments;
        private Button btnSales;
        private Button btnInventory;
        private Button btnProducts;
        private Button btnCategories;
        private Button btnSuppliers;
        private Button btnDashboard;
        private PictureBox pictureBox4;
        private Label label1;
        private DateTimePicker dtpStart;
        private Label label2;
        private DateTimePicker dtpEnd;
        private Button btnSearch;
        private DataGridView dgvSales;
        private Label label4;
        private Label label5;
        private Label label3;
        private CheckBox chkAllTransactions;
        private Button btnViewReceipt;
    }
}