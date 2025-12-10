namespace CAPA.Models
{
    // SaveRcaDto.cs (Input DTO)
    public class SaveRcaDto
    {
        public int NonConformityId { get; set; }
        public RCAType Type { get; set; }
        public string RcaJsonData { get; set; } // JSON string from the UI
    }
}
