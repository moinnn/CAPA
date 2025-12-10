namespace CAPA.Models
{
    // CreateNonConformityDto.cs (Input DTO)
    public class CreateNonConformityDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int DepartmentId { get; set; }
        public Severity Severity { get; set; }
        public DateTime DiscoveryDate { get; set; }
        // Note: DueDate calculation and ReporterId assignment happen in the service.
    }
}
