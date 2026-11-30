using System.Text;

namespace SalesInventory.businesslogic
{
    public static class ReceiptBuilder
    {
        private const int Width = 40;

        private const string StoreName = "SALES AND INVENTORY SYSTEM";
        private const string StoreAddress = "Balayan, Batangas";
        private const string StoreTin = "VAT REG TIN: 183-756-980-439";

        private const decimal VatRate = 0.12m;

        public static string Build(ReceiptData r)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(Center(StoreName));
            sb.AppendLine(Center(StoreAddress));
            sb.AppendLine(Center(StoreTin));
            sb.AppendLine(Center("OFFICIAL RECEIPT"));
            sb.AppendLine(new string('=', Width));
            sb.AppendLine("Receipt #: " + r.SaleID.ToString("D6"));
            sb.AppendLine("Date     : " + r.SaleDate.ToString("yyyy-MM-dd hh:mm tt"));
            sb.AppendLine("Cashier  : " + r.Cashier);
            sb.AppendLine(new string('-', Width));

            foreach (ReceiptItem item in r.Items)
            {
                sb.AppendLine(Cut(item.ProductName, Width));

                string left = "  " + item.Quantity + " x " + item.UnitPrice.ToString("N2");
                sb.AppendLine(Line(left, item.LineTotal.ToString("N2")));
            }

            sb.AppendLine(new string('-', Width));

            // VAT: Total = VATable Sales + VAT
            decimal vatableSales = Math.Round(r.TotalAmount / (1 + VatRate), 2);
            decimal vat = r.TotalAmount - vatableSales;

            sb.AppendLine(Line("VATable Sales", vatableSales.ToString("N2")));
            sb.AppendLine(Line("VAT (12%)", vat.ToString("N2")));
            sb.AppendLine(Line("VAT-Exempt Sales", "0.00"));
            sb.AppendLine(new string('-', Width));

            sb.AppendLine(Line("TOTAL", "PHP " + r.TotalAmount.ToString("N2")));
            sb.AppendLine(Line("Paid (" + r.PaymentMethod + ")", "PHP " + r.AmountPaid.ToString("N2")));
            sb.AppendLine(Line("Change", "PHP " + r.ChangeAmount.ToString("N2")));

            if (!string.IsNullOrWhiteSpace(r.ReferenceNumber))
            {
                sb.AppendLine(Line("Ref No.", r.ReferenceNumber));
            }

            sb.AppendLine(new string('=', Width));
            sb.AppendLine(Center("Thank you! Please come again."));
            sb.AppendLine(Center("Prices are VAT-inclusive."));

            return sb.ToString();
        }

        private static string Line(string left, string right)
        {
            int spaces = Width - left.Length - right.Length;

            if (spaces < 1)
            {
                spaces = 1;
            }

            return left + new string(' ', spaces) + right;
        }

        private static string Center(string text)
        {
            if (text.Length >= Width)
            {
                return text;
            }

            int pad = (Width - text.Length) / 2;
            return new string(' ', pad) + text;
        }

        private static string Cut(string text, int max)
        {
            return text.Length <= max ? text : text.Substring(0, max);
        }
    }
}
