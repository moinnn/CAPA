namespace CAPA.Models
{
    // Minimal definition for NonConformityAttachment to resolve CS0246
    public class NonConformityAttachment
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public int NonConformityId { get; set; }
        public NonConformity NonConformity { get; set; }
    }
}