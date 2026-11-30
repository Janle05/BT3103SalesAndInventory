using Microsoft.Data.SqlClient;
using SalesInventory.businesslogic;
using SalesInventory.Database;
using System;
using System.Collections.Generic;

namespace SalesInventory.Repository
{
    public class ArchiveRepository
    {
        private readonly DatabaseConnection db;

        public ArchiveRepository()
        {
            db = new DatabaseConnection();
        }

        private static (string Table, string Key, string Name, string Details) Map(ArchiveType type)
        {
            switch (type)
            {
                case ArchiveType.Product:
                    return ("Products", "ProductID", "ProductName",
                        "'Stock: ' + CAST(StockQuantity AS VARCHAR(20)) + '   Price: ' + CAST(UnitPrice AS VARCHAR(20))");

                case ArchiveType.Supplier:
                    return ("Suppliers", "SupplierID", "SupplierName", "ISNULL(ContactPerson, '')");

                default:
                    return ("Categories", "CategoryID", "CategoryName", "ISNULL(Description, '')");
            }
        }

        public List<ArchivedItem> GetArchived(ArchiveType type)
        {
            var m = Map(type);
            List<ArchivedItem> list = new List<ArchivedItem>();

            using (SqlConnection con = db.GetConnection())
            {
                string query =
                    "SELECT " + m.Key + " AS Id, " + m.Name + " AS Name, " + m.Details + " AS Details " +
                    "FROM " + m.Table + " WHERE Status = 'Archived' ORDER BY " + m.Name;

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new ArchivedItem
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"]?.ToString() ?? "",
                                Details = reader["Details"]?.ToString() ?? ""
                            });
                        }
                    }
                }
            }

            return list;
        }

        // DELETE button: ilipat sa Archive
        public void Archive(ArchiveType type, int id)
        {
            SetStatus(type, id, "Archived");
        }

        // RESTORE: ibalik sa Active
        public void Restore(ArchiveType type, int id)
        {
            SetStatus(type, id, "Active");
        }

        private void SetStatus(ArchiveType type, int id, string status)
        {
            var m = Map(type);

            using (SqlConnection con = db.GetConnection())
            {
                string query = "UPDATE " + m.Table + " SET Status = @Status WHERE " + m.Key + " = @Id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Id", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeletePermanently(ArchiveType type, int id)
        {
            var m = Map(type);

            try
            {
                using (SqlConnection con = db.GetConnection())
                {
                    string query = "DELETE FROM " + m.Table + " WHERE " + m.Key + " = @Id AND Status = 'Archived'";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new Exception(
                    "This record cannot be deleted permanently because it is still used by other records " +
                    "(for example sales, stock history, or products). Keep it in the Archive.");
            }
        }
    }
}
