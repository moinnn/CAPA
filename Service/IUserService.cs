using CAPA.Models;

namespace CAPA.Service
{
    public interface IUserService
    {
        Task<string> GetFullNameAsync(string userId);
        Task<int?> GetDepartmentIdForUserAsync(string userId);
        Task<IEnumerable<int>> GetDepartmentIdsForUser(string userId); // Returns the single ID or more if multi-department access is allowed

        // Crucial for authorization checks
        Task<bool> IsDepartmentLeadForAsync(string userId, int departmentId);

        // Used for task assignment dropdowns
        Task<IEnumerable<UserDto>> GetUsersInDepartmentAsync(int departmentId);
        Task<string> GetDepartmentLeadIdAsync(int departmentId);
    }
}
