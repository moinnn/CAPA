using CAPA.Models;

namespace CAPA.Interfaces
{
    public interface IWorkflowHistoryRepository
    {
        // C - Create (only creation is necessary, as history is immutable)
        Task AddAsync(WorkflowHistory history);

        // R - Read
        Task<IEnumerable<WorkflowHistory>> GetHistoryByNonConformityIdAsync(int nonConformityId);

        // Unit of Work (optional, often committed with the parent transaction)
        Task<bool> CommitAsync();
    }

}


