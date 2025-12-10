using CAPA.Models;
using System.Security.Claims;

namespace CAPA.Interfaces
{
    // INonConformityService.cs (Interface)
    public interface INonConformityService
    {
        Task<NonConformityDetailDto> GetDetailsAsync(int id, ClaimsPrincipal user); // Pass ClaimsPrincipal
        Task UpdateStatusAsync(int id, NonConformityStatus newStatus, ClaimsPrincipal user, string note);
        Task<int> CreateAsync(CreateNonConformityDto dto, string reporterUserId);
     

        // ... methods for filtering, searching, etc.
    }
}
