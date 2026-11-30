using SalesInventory.businesslogic;
using SalesInventory.ui;

namespace SalesInventory
{
    public partial class LoginFrom : Form
    {
        private readonly LoginService loginService;

        public LoginFrom()
        {
            InitializeComponent();
            loginService = new LoginService();

            SetupPasswordToggle();
        }

        private Button? btnShowPassword;
        private bool passwordVisible = false;

        private void SetupPasswordToggle()
        {
            txtPassword.UseSystemPasswordChar = false;
            txtPassword.PasswordChar = '\u25CF';   

            btnShowPassword = new Button
            {
                Text = "\uE7B3",                              
                Font = new Font("Segoe MDL2 Assets", 11f),
                Dock = DockStyle.Right,
                Width = 34,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.DimGray,
                TabStop = false,
                Cursor = Cursors.Hand
            };

            btnShowPassword.FlatAppearance.BorderSize = 0;
            btnShowPassword.Click += btnShowPassword_Click;

            txtPassword.Controls.Add(btnShowPassword);
        }

        private void btnShowPassword_Click(object? sender, EventArgs e)
        {
            SetPasswordVisible(!passwordVisible);
            txtPassword.Focus();
        }

        private void SetPasswordVisible(bool visible)
        {
            passwordVisible = visible;

            txtPassword.PasswordChar = visible ? '\0' : '\u25CF';

            if (btnShowPassword != null)
            {
              
                btnShowPassword.Text = visible ? "\uED1A" : "\uE7B3";
            }
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            try
            {
                User? user = loginService.Login(username, password);

                if (user == null)
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Session.CurrentUser = user;

                if (user.Role == "Admin")
                {
                    AdminDashboard adminDashboard = new AdminDashboard();
                    adminDashboard.Show();
                    this.Hide();
                }
                else if (user.Role == "Cashier")
                {
                    CashierDashboard cashierDashboard = new CashierDashboard();
                    cashierDashboard.Show();
                    this.Hide();
                }
                else
                {
                    Session.Clear();
                    MessageBox.Show("Unauthorized role.", "Access Denied",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to login:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        public void ResetForm()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            SetPasswordVisible(false);
            txtUsername.Focus();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}