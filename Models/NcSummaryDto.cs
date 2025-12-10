namespace CAPA.Models
{
    // NcSummaryDto.cs (For the main dashboard widget)
    public class NcSummaryDto
    {
        public int TotalIncidents { get; set; }
        public int OpenIncidents { get; set; }
        public int ClosedIncidents { get; set; }
        public int DueSoonIncidents { get; set; } // Due in next 7 days
        public int OverdueActions { get; set; }
    }
}
