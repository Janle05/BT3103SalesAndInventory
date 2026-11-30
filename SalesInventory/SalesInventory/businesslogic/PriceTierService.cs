using SalesInventory.Repository;

namespace SalesInventory.businesslogic
{
    public class PriceTierService
    {
        private readonly PriceTierRepository repository;

        public PriceTierService()
        {
            repository = new PriceTierRepository();
        }

        public List<PriceTier> GetTiers(int productID)
        {
            return repository.GetTiers(productID);
        }

        public void SaveTier(int productID, int minQuantity, decimal unitPrice, decimal regularPrice)
        {
            if (productID <= 0)
                throw new Exception("Please select a product first.");

            if (minQuantity < 2)
                throw new Exception("The minimum quantity for a bundle price must be at least 2.");

            if (unitPrice <= 0)
                throw new Exception("The price per unit must be greater than zero.");

            if (unitPrice >= regularPrice)
                throw new Exception(
                    "A bundle price must be lower than the regular price (" +
                    regularPrice.ToString("N2") + " per unit).");

            repository.SaveTier(productID, minQuantity, unitPrice);
        }

        public void DeleteTier(int tierID)
        {
            if (tierID <= 0)
                throw new Exception("Please select a price tier first.");

            repository.DeleteTier(tierID);
        }
    }
}
