namespace CAPA.Models
{
    public class ActionAttachment
    {
        public int Id { get; set; }
        public int ActionId { get; set; } // FK to Action

        public string StorageKey { get; set; } // Unique key referencing file in Disk/Cloud Storage
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public long FileSize { get; set; }

        // Audit fields
        public string UploadedByUserId { get; set; } // FK to ApplicationUser
        public DateTime UploadedAt { get; set; }

        // Navigation Properties
        public Action Action { get; set; }
        // public ApplicationUser UploadedByUser { get; set; } 
    }
}
