using CAPA.Models;

namespace CAPA.Interfaces
{
    public interface INonConformityRepository
    {
        Task AddAsync(NonConformity nc);
        // C - Create
        

        // R - Read
        Task<NonConformity> GetByIdAsync(int id);
        Task<IEnumerable<NonConformity>> GetAllAsync();

        // Read with specific filtering/includes
        Task<NonConformity> GetByIdWithDetailsAsync(int id); // Includes Attachments, Actions, History
        Task<IEnumerable<NonConformity>> GetClosedIncidentsWithHistoryAsync();

        // --- IQueryable Access (for filtering in ReportingService) ---
        IQueryable<NonConformity> GetBaseQuery();
        IQueryable<NonConformity> GetReportQueryWithDetails();
        Task<bool> CommitAsync();
        // U - Update
        void Update(NonConformity nc);

        // D - Delete
        void Delete(NonConformity nc);

        // Unit of Work (for transactional integrity across multiple operations)

    }

}


