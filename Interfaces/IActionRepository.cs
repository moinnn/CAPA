using CAPA.Models;
using Action = CAPA.Models.Action;

namespace CAPA.Interfaces
{
    public interface IActionRepository
    {
        // --- CRUD Operations ---

        /// <summary>
        /// Adds a new Action entity to the context (Create).
        /// </summary>
        Task AddAsync(Action action);

        /// <summary>
        /// Retrieves an Action by its ID, optionally including related entities.
        /// </summary>
        Task<Action> GetByIdAsync(int id);

        /// <summary>
        /// Marks an Action entity as modified (Update).
        /// </summary>
        void Update(Action action);

        // --- Query and Aggregation ---

        /// <summary>
        /// Retrieves all open or in-progress actions assigned to a specific user.
        /// </summary>
        Task<IEnumerable<Action>> GetOpenActionsByUserIdAsync(string userId);

        /// <summary>
        /// Retrieves the count of unverified/open actions linked to a specific NonConformity.
        /// </summary>
        Task<int> GetOpenActionsCountByNcIdAsync(int ncId);

        /// <summary>
        /// Retrieves all open or completed actions where the VerifiedAt date is null and DueDate has passed.
        /// </summary>
        Task<IEnumerable<Action>> GetActionsDueBeforeNowAsync();

        // --- Related Entity Operations ---

        /// <summary>
        /// Adds a comment associated with an action.
        /// </summary>
        Task AddCommentAsync(ActionComment comment);

        /// <summary>
        /// Adds an attachment associated with an action.
        /// </summary>
        Task AddAttachmentAsync(ActionAttachment attachment);

        // --- Unit of Work (UoW) ---

        /// <summary>
        /// Saves all changes tracked by the DbContext since the last commit (Commit UoW).
        /// </summary>
        Task<bool> CommitAsync();
    }
}
