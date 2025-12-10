namespace CAPA.Models
{
    public class ActionComment
    {
        public int Id { get; set; }
        public int ActionId { get; set; } // FK to Action

        public string Text { get; set; }

        // Audit fields
        public string UserId { get; set; } // FK to ApplicationUser (who made the comment)
        public DateTime Timestamp { get; set; }

        // Navigation Properties
        public Action Action { get; set; }
        // public ApplicationUser User { get; set; } 
    }
}
