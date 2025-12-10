using Microsoft.AspNetCore.Identity;

namespace CAPA.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Extend the default IdentityUser
        public string FullName { get; set; }

        // Navigation properties for relationships
        public int? DepartmentId { get; set; } // The department the user belongs to
        public Department Department { get; set; }
    }
}
