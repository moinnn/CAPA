using CAPA.Models;
using System.Security.Claims;
using Action = CAPA.Models.Action;

namespace CAPA.Service
{
    public interface IActionService
    {
        /// <summary>
        /// Creates a new Corrective or Preventive action linked to a NonConformity.
        /// </summary>
        /// <param name="dto">The data transfer object for action creation.</param>
        /// <param name="createdByUserId">The ID of the user creating the action.</param>
        /// <returns>The ID of the newly created Action record.</returns>
        Task<int> CreateActionAsync(CreateActionDto dto, string createdByUserId);

        /// <summary>
        /// Updates the status of an action (e.g., to Completed or Verified).
        /// </summary>
        /// <param name="actionId">The ID of the action to update.</param>
        /// <param name="newStatus">The target status.</param>
        /// <param name="actor">The claims principal of the user performing the update.</param>
        /// <param name="comment">The comment/justification for the status change.</param>
        Task UpdateActionStatusAsync(int actionId, ActionStatus newStatus, ClaimsPrincipal actor, string comment);

        /// <summary>
        /// Retrieves actions assigned to the current user that are still Open or In Progress.
        /// </summary>
        /// <param name="userId">The ID of the user whose tasks are being retrieved.</param>
        Task<IEnumerable<ActionDto>> GetMyOpenActionsAsync(string userId);

        /// <summary>
        /// Retrieves the count of unverified/open actions linked to a specific NonConformity.
        /// </summary>
        /// <param name="ncId">The NonConformity ID.</param>
        Task<int> GetOpenActionsCountAsync(int ncId);

        // Used by Background Service for overdue checks
        Task<IEnumerable<Action>> GetOverdueActionsAsync();
        Task MarkActionOverdueAsync(int actionId);
    }
}
