using CAPA.Models;

namespace CAPA.Service
{
    public  interface INonConformityRepository
    {
        IQueryable<NonConformity> GetBaseQuery();

        // NEW: Helper for complex joins needed in reporting
        IQueryable<NonConformity> GetReportQueryWithDetails(); // Includes Actions, History, Reporter, Dept.
    }
}