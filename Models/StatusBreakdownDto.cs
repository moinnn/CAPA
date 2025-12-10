namespace CAPA.Models
{
    // StatusBreakdownDto.cs (For a pie chart)
    public class StatusBreakdownDto
    {
        public string Status { get; set; } // E.g., "Investigation"
        public int Count { get; set; }
        public decimal Percentage { get; set; }
    }
}
