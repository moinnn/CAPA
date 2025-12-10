using CAPA.Models;
using System.Security.Claims;

namespace CAPA.Interfaces
{
    // IActionService.cs
    public interface IActionService
    {
        Task<int> CreateActionAsync(CreateActionDto dto, string createdByUserId);
        Task UpdateActionStatusAsync(int actionId, ActionStatus newStatus, ClaimsPrincipal actor, string comment);
        Task<IEnumerable<ActionDto>> GetMyOpenActionsAsync(string userId);
        Task<int> GetOpenActionsCountAsync(int ncId);
    }
}
