using System.ComponentModel;

namespace SalesInventory.businesslogic
{
    public enum ArchiveType
    {
        Product,
        Supplier,
        Category
    }

    public class ArchivedItem
    {
        [DisplayName("ID")]
        public int Id { get; set; }

        [DisplayName("Name")]
        public string Name { get; set; } = "";

        [DisplayName("Details")]
        public string Details { get; set; } = "";
    }

    public class PriceTier
    {
        [Browsable(false)]
        public int TierID { get; set; }

        [DisplayName("Minimum Quantity")]
        public int MinQuantity { get; set; }

        [DisplayName("Price per Unit")]
        public decimal UnitPrice { get; set; }

        [DisplayName("Bundle Total")]
        public decimal BundleTotal
        {
            get { return MinQuantity * UnitPrice; }
        }
    }
}
