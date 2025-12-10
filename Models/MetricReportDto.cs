namespace CAPA.Models
{
    // MetricReportDto.cs (For high-level performance metrics)
    public class MetricReportDto
    {
        public decimal OnTimeActionCompletionRate { get; set; } // Actions completed by DueDate
        public TimeSpan AverageTimeFromNewToClose { get; set; } // E.g., 45 days, 12 hours
        public int TopRootCauseId { get; set; } // The most frequent root cause category
    }
}
