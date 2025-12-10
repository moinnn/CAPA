using CAPA.Models;
using System.Security.Claims;

namespace CAPA.Interfaces
{
    // IReportingService.cs
    public interface IReportingService
    {
        // --- Dashboard Metrics ---

        // Primary summary widget data
        Task<NcSummaryDto> GetIncidentSummaryAsync();

        // Breakdown of incidents by status (for pie/bar chart)
        Task<IEnumerable<StatusBreakdownDto>> GetStatusBreakdownAsync();

        // Key performance indicators (KPIs)
        Task<MetricReportDto> GetKeyMetricsAsync();

        // --- Detail Reports ---

        // Filterable report of incidents based on criteria
        Task<IEnumerable<NonConformityDetailDto>> GetFilteredIncidentsAsync(
            ReportFilters filters,
            ClaimsPrincipal user); // Note: Authorization is applied here for data visibility

        // Aggregation of open actions by responsible user
        Task<Dictionary<string, int>> GetOpenActionsByAssigneeAsync();
    }
}
