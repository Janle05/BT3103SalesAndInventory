namespace SalesInventory.ui
{
    public static class FormHelper
    {
        
        public static void ShowStatus(Control root, ComboBox statusCombo, bool visible)
        {
            statusCombo.Visible = visible;

            foreach (Label lbl in FindLabels(root))
            {
                if (lbl.Text.Trim().Equals("Status", StringComparison.OrdinalIgnoreCase))
                {
                    lbl.Visible = visible;
                }
            }
        }

        private static IEnumerable<Label> FindLabels(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label l)
                {
                    yield return l;
                }

                foreach (Label child in FindLabels(c))
                {
                    yield return child;
                }
            }
        }

        public static void MakeMultiline(TextBox box)
        {
            box.Multiline = true;
            box.WordWrap = true;
            box.AcceptsReturn = false;
            box.ScrollBars = ScrollBars.None;

            box.KeyPress += (s, e) =>
            {
                if (e.KeyChar == '\r' || e.KeyChar == '\n')
                {
                    e.Handled = true;
                }
            };

            box.TextChanged += (s, e) =>
            {
                if (box.Text.Contains('\r') || box.Text.Contains('\n'))
                {
                    int pos = box.SelectionStart;
                    box.Text = box.Text.Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ');
                    box.SelectionStart = Math.Min(pos, box.Text.Length);
                }
            };
        }

        public static void DigitsOnly(TextBox box, int maxLength)
        {
            box.MaxLength = maxLength;

            box.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

            box.TextChanged += (s, e) =>
            {
                string cleaned = new string(box.Text.Where(char.IsDigit).ToArray());

                if (cleaned != box.Text)
                {
                    int pos = box.SelectionStart;
                    box.Text = cleaned;
                    box.SelectionStart = Math.Min(pos, box.Text.Length);
                }
            };
        }

        public static bool IsNameChar(char c)
        {
            return char.IsLetter(c) || c == ' ' || c == '.' || c == '-' || c == '\'';
        }

        public static void LettersOnly(TextBox box)
        {
            box.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !IsNameChar(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

            box.TextChanged += (s, e) =>
            {
                string cleaned = new string(box.Text.Where(IsNameChar).ToArray());

                if (cleaned != box.Text)
                {
                    int pos = box.SelectionStart;
                    box.Text = cleaned;
                    box.SelectionStart = Math.Min(pos, box.Text.Length);
                }
            };
        }

        public static void LinkAllCheckBox(CheckBox all, params DateTimePicker[] pickers)
        {
            all.CheckedChanged += (s, e) =>
            {
                foreach (DateTimePicker p in pickers)
                {
                    p.Enabled = !all.Checked;
                }
            };
        }

        public static (DateTime From, DateTime To) DateRange(CheckBox all, DateTimePicker start, DateTimePicker end)
        {
            if (all.Checked)
            {
                return (new DateTime(2000, 1, 1), new DateTime(2100, 12, 31));
            }

            return (start.Value, end.Value);
        }
    }
}
