using System.ComponentModel;

namespace SalesInventory.businesslogic
{
    // Anong klase ng record ang nasa Archive
    public enum ArchiveType
    {
        Product,
        Supplier,
        Category
    }

    // Isang row sa Archive form
    public class ArchivedItem
    {
        [DisplayName("ID")]
        public int Id { get; set; }

        [DisplayName("Name")]
        public string Name { get; set; } = "";

        [DisplayName("Details")]
        public string Details { get; set; } = "";
    }

    // Presyo kada unit kapag umabot sa MinQuantity (bundle / bulk price)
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
