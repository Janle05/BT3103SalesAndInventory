namespace SalesInventory.ui
{
    // Mga maliliit na tulong na ginagamit ng maraming form.
    public static class FormHelper
    {
        // ------------------------------------------------------------------
        // STATUS: nakatago kapag Add, lalabas kapag may napiling record
        // ------------------------------------------------------------------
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

        // ------------------------------------------------------------------
        // MULTILINE na textbox (nagbabalot ng mahabang text sa susunod na linya).
        // Hindi pwedeng mag-Enter para walang sumisingit na bagong linya sa database.
        // ------------------------------------------------------------------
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

            // Kung na-paste ang text na may Enter, gawing space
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

        // ------------------------------------------------------------------
        // NUMBER LANG (halimbawa phone number: 11 digits)
        // ------------------------------------------------------------------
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

            // Para sa paste: tanggalin ang hindi number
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

        // ------------------------------------------------------------------
        // LETTERS LANG (pangalan ng tao): titik, space, tuldok, gitling at apostrophe
        // ------------------------------------------------------------------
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

        // ------------------------------------------------------------------
        // "ALL TRANSACTIONS" na checkbox para sa mga page na may Start Date at End Date
        // ------------------------------------------------------------------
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

        // Kapag naka-check ang All, ibalik ang napakalawak na saklaw ng petsa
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
