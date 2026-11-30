namespace SalesInventory.ui
{
    
    public static class NavHelper
    {
        private static bool isSwitching = false;

        private static readonly string[] Pages =
        {
            "Dashboard", "Suppliers", "Categories", "Products", "Inventory",
            "Payments", "Sales", "Reports", "Archive", "Logout"
        };

        public static void Wire(Form form, string currentPage)
        {
            form.FormClosed += (s, e) =>
            {
                if (!isSwitching)
                {
                    Application.Exit();
                }
            };

            EnsureArchiveButton(form);

            foreach (Button btn in GetButtons(form))
            {
                string text = btn.Text.Trim();

                if (!Array.Exists(Pages, p => p.Equals(text, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                string target = text;

                btn.Click += (s, e) =>
                {
                    if (target.Equals(currentPage, StringComparison.OrdinalIgnoreCase))
                    {
                        return; // nandito ka na sa page na yan
                    }

                    Go(form, target);
                };
            }
        }

        private static void Go(Form from, string page)
        {
            if (from.IsDisposed)
            {
                return;
            }

            if (page.Equals("Logout", StringComparison.OrdinalIgnoreCase))
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to logout?\nYou will be returned to the login screen.",
                    "Confirm Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                {
                    return;
                }

                Session.Clear();
                isSwitching = true;

                try
                {
                    LoginFrom? loginForm = Application.OpenForms.OfType<LoginFrom>().FirstOrDefault();

                    if (loginForm != null)
                    {
                        loginForm.ResetForm();
                        loginForm.Show();
                    }
                    else
                    {
                        new LoginFrom().Show();
                    }

                    from.Close();
                }
                finally
                {
                    isSwitching = false;
                }

                return;
            }

            Form? next = page switch
            {
                "Dashboard" => new AdminDashboard(),
                "Suppliers" => new AdminSupplierForm(),
                "Categories" => new AdminCategoryForm(),
                "Products" => new AdminProductMaintenanceForm(),
                "Inventory" => new InventoryManagement(),
                "Payments" => new AdminPayment(),
                "Sales" => new AdminSales(),
                "Reports" => new AdminReports(),
                "Archive" => new AdminArchiveForm(),
                _ => null
            };

            if (next == null)
            {
                return;
            }

            isSwitching = true;

            try
            {
                next.Show();
                from.Close();
            }
            finally
            {
                isSwitching = false;
            }
        }

        private static void EnsureArchiveButton(Form form)
        {
            Button? reports = GetButtons(form).FirstOrDefault(b => b.Text.Trim().Equals("Reports", StringComparison.OrdinalIgnoreCase));

            if (reports == null || reports.Parent == null)
                return;

            if (GetButtons(form).Any(b => b.Text.Trim().Equals("Archive", StringComparison.OrdinalIgnoreCase)))
                return;

            Button? sales = GetButtons(form).FirstOrDefault(b => b.Text.Trim().Equals("Sales", StringComparison.OrdinalIgnoreCase));

            int step = sales != null ? Math.Abs(reports.Top - sales.Top) : reports.Height;

            Button archive = new Button
            {
                Text = "Archive",
                Size = reports.Size,
                Font = reports.Font,
                ForeColor = reports.ForeColor,
                BackColor = reports.BackColor,
                FlatStyle = reports.FlatStyle,
                TextAlign = reports.TextAlign,
                Anchor = reports.Anchor,
                Cursor = reports.Cursor,
                UseVisualStyleBackColor = false,
                Location = new Point(reports.Left, reports.Top + step)
            };

            archive.FlatAppearance.BorderColor = reports.FlatAppearance.BorderColor;
            archive.FlatAppearance.BorderSize = reports.FlatAppearance.BorderSize;

            reports.Parent.Controls.Add(archive);
            archive.BringToFront();
        }

        private static IEnumerable<Button> GetButtons(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button b)
                {
                    yield return b;
                }

                foreach (Button child in GetButtons(c))
                {
                    yield return child;
                }
            }
        }
    }
}
