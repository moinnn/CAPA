using CAPA.Models;

namespace CAPA.Interfaces
{
    // IRcaService.cs
    public interface IRcaService
    {
        Task<int> SaveRcaAsync(SaveRcaDto dto, string actorUserId);
        Task<IEnumerable<RCAEntry>> GetRcaEntriesAsync(int nonConformityId);

        Task<int> CountRcaEntriesByNcIdAsync(int nonConformityId);
      
    }
}
