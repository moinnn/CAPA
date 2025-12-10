namespace CAPA.Models
{
    // NonConformityDetailDto.cs (Output DTO)
    public class NonConformityDetailDto
    {
        public int Id { get; set; }
        public string NCRNumber { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } // Display string
        public string ReporterName { get; set; }
        public string DepartmentName { get; set; }
        public DateTime DueDate { get; set; }
        public IEnumerable<AttachmentDto> Attachments { get; set; }
        // ... other fields for actions, RCA, history
    }
}
