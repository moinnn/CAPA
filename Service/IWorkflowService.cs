using CAPA.Models;
using System.Security.Claims;

namespace CAPA.Service
{
    // IWorkflowService.cs
    public interface IWorkflowService
    {
        // Primary method for status changes
        Task AdvanceStatusAsync(int ncId, NonConformityStatus targetStatus, ClaimsPrincipal actor);

        Task CheckAndAdvanceToVerificationAsync(int ncId, ClaimsPrincipal actor);

        Task CheckIfActionsPlanned(int ncId, string actorUserId);

        Task LogHistoryAsync(int ncId, NonConformityStatus fromStatus, NonConformityStatus toStatus, string actorId, string note);

        // Method required by the error message (Note: WorkflowService previously used this internally, 
        // but if the interface requires it, it must be here):
        Task<bool> IsTransitionValidAsync(NonConformity nc, NonConformityStatus targetStatus, ClaimsPrincipal actor);

        // Helper method to log all status changes
      

        // Method to check validity of a transition
       
    }
}
