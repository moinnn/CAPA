namespace CAPA.Models
{
    public class RCAEntry
    {
        public int Id { get; set; }
        public int NonConformityId { get; set; } // FK to NonConformities
        public RCAType Type { get; set; } // Enum: 5Whys, Fishbone

        // Stored as JSON to handle flexible structure of both tools
        public string Data { get; set; }

        // Audit Fields
        public string CreatedByUserId { get; set; } // FK to AspNetUsers
        public DateTime CreatedAt { get; set; }

        // Navigation Property
        public NonConformity NonConformity { get; set; }
    }
}
