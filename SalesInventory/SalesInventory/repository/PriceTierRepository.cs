using Microsoft.Data.SqlClient;
using SalesInventory.businesslogic;
using SalesInventory.Database;
using System;
using System.Collections.Generic;

namespace SalesInventory.Repository
{
    public class PriceTierRepository
    {
        private readonly DatabaseConnection db;

        public PriceTierRepository()
        {
            db = new DatabaseConnection();
        }

        public List<PriceTier> GetTiers(int productID)
        {
            List<PriceTier> list = new List<PriceTier>();

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
                    SELECT TierID, MinQuantity, UnitPrice
                    FROM ProductPriceTiers
                    WHERE ProductID = @ProductID
                    ORDER BY MinQuantity";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productID);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new PriceTier
                            {
                                TierID = Convert.ToInt32(reader["TierID"]),
                                MinQuantity = Convert.ToInt32(reader["MinQuantity"]),
                                UnitPrice = Convert.ToDecimal(reader["UnitPrice"])
                            });
                        }
                    }
                }
            }

            return list;
        }

        public void SaveTier(int productID, int minQuantity, decimal unitPrice)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
                    UPDATE ProductPriceTiers
                    SET UnitPrice = @UnitPrice
                    WHERE ProductID = @ProductID AND MinQuantity = @MinQuantity;

                    IF @@ROWCOUNT = 0
                        INSERT INTO ProductPriceTiers (ProductID, MinQuantity, UnitPrice)
                        VALUES (@ProductID, @MinQuantity, @UnitPrice);";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productID);
                    cmd.Parameters.AddWithValue("@MinQuantity", minQuantity);
                    cmd.Parameters.AddWithValue("@UnitPrice", unitPrice);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteTier(int tierID)
        {
            using (SqlConnection con = db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("DELETE FROM ProductPriceTiers WHERE TierID = @TierID", con))
                {
                    cmd.Parameters.AddWithValue("@TierID", tierID);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
