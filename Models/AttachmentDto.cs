namespace CAPA.Models
{
    public class AttachmentDto
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }
        public DateTime UploadedAt { get; set; }
        public string UploadedBy { get; set; } // User name

        // Link to download the file
        public string DownloadUrl { get; set; }
    }
}
