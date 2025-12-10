using CAPA.Models;
using CAPA.Service;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using AutoMapper;

namespace CAPA.Interfaces
{
    public class ReportingService
    {
        private readonly INonConformityRepository _ncRepo;
        private readonly IMapper _mapper;
        private readonly IUserService _userService; // Add this field

        // Add IUserService to the constructor
        public ReportingService(INonConformityRepository ncRepo, IMapper mapper, IUserService userService)
        {
            _ncRepo = ncRepo;
            _mapper = mapper;
            _userService = userService; // Assign the injected IUserService
        }

        public async Task<MetricReportDto> GetKeyMetricsAsync()
        {
            // 1. Get closed incidents and their history in one query
            var closedIncidents = await _ncRepo.GetClosedIncidentsWithHistoryAsync();

            var totalIncidents = closedIncidents.Count();
            if (totalIncidents == 0) return new MetricReportDto();

            var totalDuration = TimeSpan.Zero;
            int completedActions = 0;
            int onTimeActions = 0;

            foreach (var nc in closedIncidents)
            {
                // 2. Find Creation Date (New) and Closure Date (Closed) from History
                var newEntry = nc.WorkflowHistory.FirstOrDefault(h => h.ToStatus.Equals(NonConformityStatus.New));
                var closedEntry = nc.WorkflowHistory.FirstOrDefault(h => h.ToStatus.Equals(NonConformityStatus.Closed));

                if (newEntry != null && closedEntry != null)
                {
                    totalDuration += (closedEntry.Timestamp - newEntry.Timestamp);
                }

                // 3. Aggregate Action Completion Rate
                foreach (var action in nc.Actions)
                {
                    if (action.Status == ActionStatus.Verified)
                    {
                        completedActions++;
                        // Check if the action was verified before or on the DueDate
                        if (action.VerifiedAt.HasValue && action.VerifiedAt.Value.Date <= action.DueDate.Date)
                        {
                            onTimeActions++;
                        }
                    }
                }
            }

            return new MetricReportDto
            {
                AverageTimeFromNewToClose = totalDuration / totalIncidents,
                OnTimeActionCompletionRate = completedActions > 0 ? (decimal)onTimeActions / completedActions : 0
            };
        }


        private async Task<IQueryable<NonConformity>> ApplyAuthorizationFilter(IQueryable<NonConformity> query, ClaimsPrincipal user)
        {
            // High-Level Access Check (Admin and QA Manager see everything)
            if (user.IsInRole("Admin") || user.IsInRole("QA Manager"))
            {
                return query;
            }

            // Row-Level Access Check for standard users (Initiator, Investigator, Viewer, Dept Lead)
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

            // Get the IDs of departments the user is responsible for (either member or lead)
            var allowedDepartmentIds = await _userService.GetDepartmentIdsForUser(userId); // Use the instance field

            // Users can view:
            // 1. Incidents they reported (nc.ReporterId == userId)
            // 2. Incidents within their department(s) (allowedDepartmentIds.Contains(nc.DepartmentId))

            query = query.Where(nc =>
                nc.ReporterId == userId ||
                (nc.DepartmentId.HasValue && allowedDepartmentIds.Contains(nc.DepartmentId.Value))
            );

            return query;
        }
        public async Task<IEnumerable<NonConformityDetailDto>> GetFilteredIncidentsAsync(ReportFilters filters, ClaimsPrincipal user)
        {
            // 1. Get the richly detailed base query
            IQueryable<NonConformity> query = _ncRepo.GetReportQueryWithDetails();

            // 2. Apply ALL filtering criteria from the DTO
            query = ApplyFilters(query, filters);

            // 3. Apply Authorization Filter (Row-Level Security)
            query = await ApplyAuthorizationFilter(query, user);

            // 4. Execute query and map results
            var incidents = await query.ToListAsync();
            return _mapper.Map<IEnumerable<NonConformityDetailDto>>(incidents);
        }

        // Private helper method in ReportingService
        private IQueryable<NonConformity> ApplyFilters(IQueryable<NonConformity> query, ReportFilters filters)
        {
            // Basic Filtering
            if (filters.DepartmentId.HasValue)
                query = query.Where(nc => nc.DepartmentId == filters.DepartmentId.Value);

            if (filters.Severity.HasValue)
                query = query.Where(nc => nc.Severity == filters.Severity.Value);

            if (filters.Status.HasValue)
                query = query.Where(nc => nc.Status == filters.Status.Value);

            // Keyword Search
            if (!string.IsNullOrEmpty(filters.Keyword))
                query = query.Where(nc =>
                    nc.Title.Contains(filters.Keyword) ||
                    nc.Description.Contains(filters.Keyword));

            // Date Range Filtering (e.g., Discovery Date)
            if (filters.DiscoveryDateStart.HasValue)
                query = query.Where(nc => nc.DiscoveryDate >= filters.DiscoveryDateStart.Value);
            if (filters.DiscoveryDateEnd.HasValue)
                query = query.Where(nc => nc.DiscoveryDate <= filters.DiscoveryDateEnd.Value);

            // Filtering by linked Action Status (requires joining or navigating)
            if (filters.ActionStatus.HasValue)
            {
                // This leverages the Include(nc => nc.Actions) from the report query
                query = query.Where(nc => nc.Actions.Any(a => a.Status == filters.ActionStatus.Value));
            }

            // Filtering by Assigned User
            if (!string.IsNullOrEmpty(filters.AssignedToUserId))
            {
                query = query.Where(nc => nc.Actions.Any(a => a.AssignedToId == filters.AssignedToUserId));
            }

            return query;
        }

    }
}
