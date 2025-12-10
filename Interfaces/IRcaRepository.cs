
using CAPA.Models;


namespace CAPA.Application.Interfaces
{
    public interface IRcaRepository
    {
       
        Task AddAsync(RCAEntry rcaEntry);

      
        Task<RCAEntry> GetByIdAsync(int id);

       
        Task<IEnumerable<RCAEntry>> GetEntriesByNcIdAsync(int nonConformityId);

       
        Task<int> CountRcaEntriesByNcIdAsync(int nonConformityId);

      
        Task<bool> CommitAsync();
    }
}