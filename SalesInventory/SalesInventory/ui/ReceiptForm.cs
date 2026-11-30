using SalesInventory.businesslogic;
using System.Drawing.Printing;

namespace SalesInventory.ui
{
    public partial class ReceiptForm : Form
    {
        private readonly string receiptText;

        public ReceiptForm(int saleID)
        {
            InitializeComponent();

            CashierService service = new CashierService();
            ReceiptData data = service.GetReceipt(saleID);

            receiptText = ReceiptBuilder.Build(data);

            this.Text = "Receipt #" + saleID.ToString("D6");

            txtReceipt.Multiline = true;
            txtReceipt.ReadOnly = true;
            txtReceipt.ScrollBars = ScrollBars.Vertical;
            txtReceipt.Font = new Font("Consolas", 10);
            txtReceipt.Text = receiptText;
            txtReceipt.SelectionStart = 0;
            txtReceipt.SelectionLength = 0;

            btnPrint.Click += btnPrint_Click;
            btnClose.Click += btnClose_Click;
        }

        private void btnPrint_Click(object? sender, EventArgs e)
        {
            try
            {
                string[] lines = receiptText.Replace("\r", "").TrimEnd('\n').Split('\n');

                const int paperWidth = 315;      
                const int margin = 10;
                const int lineHeight = 15;       

                int paperHeight = lines.Length * lineHeight + margin * 2 + 20;

                PrintDocument document = new PrintDocument();
                document.DocumentName = "Receipt " + this.Text;
                document.DefaultPageSettings.PaperSize = new PaperSize("Receipt 80mm", paperWidth, paperHeight);
                document.DefaultPageSettings.Margins = new Margins(margin, margin, margin, margin);

                document.PrintPage += (s, args) =>
                {
                    if (args.Graphics == null)
                        return;

                    using (Font font = new Font("Consolas", 8f))
                    {
                        float y = margin;

                        foreach (string line in lines)
                        {
                            args.Graphics.DrawString(line, font, Brushes.Black, margin, y);
                            y += lineHeight;
                        }
                    }

                    args.HasMorePages = false;
                };

                using (PrintPreviewDialog preview = new PrintPreviewDialog())
                {
                    preview.Document = document;
                    preview.Width = 500;
                    preview.Height = 800;
                    preview.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to print:\n" + ex.Message,
                    "Print",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
