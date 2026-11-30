using SalesInventory.Repository;

namespace SalesInventory.businesslogic
{
    public class ArchiveService
    {
        private readonly ArchiveRepository repository;

        public ArchiveService()
        {
            repository = new ArchiveRepository();
        }

        public List<ArchivedItem> GetArchived(ArchiveType type)
        {
            return repository.GetArchived(type);
        }

        public void Archive(ArchiveType type, int id)
        {
            if (id <= 0)
                throw new Exception("Please select a record first.");

            repository.Archive(type, id);
        }

        public void Restore(ArchiveType type, int id)
        {
            if (id <= 0)
                throw new Exception("Please select a record first.");

            repository.Restore(type, id);
        }

        public void DeletePermanently(ArchiveType type, int id)
        {
            if (id <= 0)
                throw new Exception("Please select a record first.");

            repository.DeletePermanently(type, id);
        }
    }
}
