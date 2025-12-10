namespace CAPA.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Designate one user as the lead (optional design choice, alternative is a lookup table)
        public string LeadUserId { get; set; } // FK to ApplicationUser
        public ApplicationUser LeadUser { get; set; }

        public ICollection<ApplicationUser> Members { get; set; }
    }
}