namespace CAPA.Models
{
    public class CreateActionDto
    {
        public int NonConformityId { get; set; }
        public ActionType Type { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string AssignedToUserId { get; set; } // ID of the responsible user
        public DateTime DueDate { get; set; }
    }
}
