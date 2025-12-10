using CAPA.Data;
using CAPA.Interfaces;
using CAPA.Models;
using Microsoft.EntityFrameworkCore;

namespace CAPA.Repository
{
    // NonConformityRepository.cs
    public class NonConformityRepository : INonConformityRepository // Interface in Application layer
    {
        private readonly AppDbContext _context;

        public NonConformityRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<NonConformity> GetByIdAsync(int id)
        {
            return await _context.NonConformities
                                 .Include(n => n.Department)
                                 .FirstOrDefaultAsync(n => n.Id == id);
        }


        public IQueryable<NonConformity> GetReportQueryWithDetails()
        {
            return _context.NonConformities
                .Include(nc => nc.Department)
                .Include(nc => nc.Actions)
                .Include(nc => nc.WorkflowHistory);
        }

        public Task<IEnumerable<NonConformity>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<NonConformity> GetByIdWithDetailsAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<NonConformity>> GetClosedIncidentsWithHistoryAsync()
        {
            // Optimized query for KPI calculation (Average Time to Close)
            return await _context.NonConformities
                .Where(nc => (int)nc.Status == (int)NonConformityStatus.Closed)
                .Include(nc => nc.WorkflowHistory)
                .Include(nc => nc.Actions) // Needed for action effectiveness KPI
                .AsNoTracking() // Recommended for reporting queries
                .ToListAsync();
        }

        public IQueryable<NonConformity> GetBaseQuery()
        {
            // Provides the base IQueryable for the ReportingService to filter
            return _context.NonConformities.AsQueryable();
        }

        public void Update(NonConformity nc)
        {
            throw new NotImplementedException();
        }

        public void Delete(NonConformity nc)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> CommitAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task AddAsync(NonConformity nc)
        {
            nc.NCRNumber = GenerateUniqueNcrNumber();

            await _context.NonConformities.AddAsync(nc);
            // Critical Step: Generate the unique NCR Number before tracking the entity
            if (string.IsNullOrEmpty(nc.NCRNumber))
            {
                nc.NCRNumber = GenerateUniqueNcrNumber(); // Helper method logic
            }

            // Note: DbContext.SaveChanges() or CommitAsync() is NOT called here,
            // as that is the responsibility of the Unit of Work.
        }

        // Helper method to generate a unique NCR number
        private string GenerateUniqueNcrNumber()
        {
            // Example implementation: Use current timestamp and a random number
            // Replace with your actual logic as needed
            return $"NCR-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 8)}";
        }
    }
}
