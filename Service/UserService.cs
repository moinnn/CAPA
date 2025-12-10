// CAPA.Infrastructure/Services/UserService.cs

using CAPA.Data;
// Assuming AppDbContext is here
using CAPA.Models;
using CAPA.Service;
using Microsoft.EntityFrameworkCore;


namespace CAPA.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> GetFullNameAsync(string userId)
        {
            // Retrieves the FullName property from the extended ApplicationUser entity
            return await _context.Users
                .Where(u => u.Id == userId)
                .Select(u => u.FullName)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetDepartmentIdForUserAsync(string userId)
        {
            // Retrieves the user's primary DepartmentId
            return await _context.Users
                .Where(u => u.Id == userId)
                .Select(u => u.DepartmentId)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<int>> GetDepartmentIdsForUser(string userId)
        {
            // A simple implementation for single department affiliation.
            // For complex scenarios (users belonging to multiple departments), this query would be modified.
            var departmentId = await GetDepartmentIdForUserAsync(userId);

            return departmentId.HasValue
                ? new List<int> { departmentId.Value }
                : Enumerable.Empty<int>();
        }

        public async Task<bool> IsDepartmentLeadForAsync(string userId, int departmentId)
        {
            // Checks if the user's ID is set as the LeadUserId for the specific Department
            return await _context.Departments
                .AnyAsync(d => d.Id == departmentId && d.LeadUserId == userId);
        }

        public async Task<IEnumerable<UserDto>> GetUsersInDepartmentAsync(int departmentId)
        {
            // Retrieves users in a specific department, often used for assignment dropdowns
            return await _context.Users
                .Where(u => u.DepartmentId == departmentId)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    DepartmentName = u.Department.Name,
                    // Check if this specific user is the lead of that department
                    IsDepartmentLead = u.Department.LeadUserId == u.Id
                })
                .ToListAsync();
        }

        public async Task<string> GetDepartmentLeadIdAsync(int departmentId)
        {
            // Retrieves the ID of the Department Lead for escalation or notification
            return await _context.Departments
                .Where(d => d.Id == departmentId)
                .Select(d => d.LeadUserId)
                .FirstOrDefaultAsync();
        }
    }
}