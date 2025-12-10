namespace CAPA.Models
{
    public class UserDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string DepartmentName { get; set; }

        // Optional: Indicator if the user is a Department Lead
        public bool IsDepartmentLead { get; set; }
    }
}
