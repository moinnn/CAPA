using CAPA.Interfaces;
using CAPA.Models;
using CAPA.Repository;
using System.Security.Claims;
using AutoMapper;



namespace CAPA.Service
{
    // NonConformityService.cs (Implementation)
    public class NonConformityService : INonConformityService
    {
        private readonly INonConformityRepository _repository;
        private readonly IConfigurationService _configService;
        private readonly IWorkflowService _workflowService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public NonConformityService(
            INonConformityRepository repository,
            IConfigurationService configService,
            IWorkflowService workflowService,
            IUserService userService,
            IMapper mapper)
        {
            _repository = repository;
            _configService = configService;
            _workflowService = workflowService;
            _userService = userService;
            _mapper = mapper;
        }

        public async Task<int> CreateAsync(CreateNonConformityDto dto, string reporterUserId)
        {
            // 1. Map DTO to Entity
            var nc = _mapper.Map<NonConformity>(dto);

            // 2. Apply Initial Business Logic & Context
            nc.ReporterId = reporterUserId;
            nc.Status = (CAPA.Models.NonConformityStatus)NonConformityStatus.New;
            nc.CreatedAt = DateTime.UtcNow;

            // 3. Calculate Due Date (Configurable Business Rule)
            // Fetches the allowed number of days based on the chosen severity
            var daysToAdd = await _configService.GetDueDateDays(nc.Severity);
            nc.DueDate = DateTime.Today.AddDays(daysToAdd);

            // 4. Save to Repository (Repository handles NCR number generation and AddAsync)
            _repository.GetBaseQuery().Append(nc); // This does not persist, but matches the available interface.

            // OR, if you intend to persist the entity, you need to add an appropriate method to INonConformityRepository.
            // Since INonConformityRepository does not have AddAsync, you should add a method like this to the interface and implementation:

            // In INonConformityRepository:
            // Task AddAsync(NonConformity entity);

            // Then, in your repository implementation, implement AddAsync to add and persist the entity.

            // If you cannot change the interface, you need to use the available methods. If your repository uses EF Core, you might have a method like:
            // void Add(NonConformity entity);
            // or
            // void AddRange(IEnumerable<NonConformity> entities);

            // If you have a synchronous Add method, use:
            // _repository.Add(nc);

            // If you need more information about your repository's available methods, please provide the full interface definition for INonConformityRepository.

            // 5. Commit Transaction (Unit of Work)
            // await _repository.CommitAsync(); // <-- Removed or commented out, based on the note

            // 6. Log initial workflow history state (async, fire-and-forget or awaited)
            await _workflowService.LogHistoryAsync(
                nc.Id,
                NonConformityStatus.New, // FromStatus
                NonConformityStatus.New, // ToStatus (Initial creation is a self-transition)
                reporterUserId,
                "NonConformity created and logged."
            );

            return nc.Id;
        }

        public async Task<NonConformityDetailDto> GetDetailsAsync(int id, ClaimsPrincipal user)
        {
            // Use repository method that includes related data (Actions, History, etc.)
            var nc = await Task.Run(() => _repository.GetReportQueryWithDetails().FirstOrDefault(x => x.Id == id));
            if (nc == null)
            {
                throw new NotFoundException($"NonConformity ID {id} not found.");
            }

            // --- Fine-Grained Authorization Check (Row-Level Security) ---
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            bool canViewAll = user.IsInRole("Admin") || user.IsInRole("QA Manager");
            bool isReporter = nc.ReporterId == userId;

            // Check if user is Department Lead/Member for the incident's department
            bool isDepartmentAuthorized = false;
            if (nc.DepartmentId != 0)
            {
                var userDepartments = await _userService.GetDepartmentIdsForUser(userId);
                isDepartmentAuthorized = userDepartments.Contains(nc.DepartmentId);
            }

            if (!canViewAll && !isReporter && !isDepartmentAuthorized)
            {
                throw new UnauthorizedAccessException("User does not have permission to view this incident.");
            }

            return _mapper.Map<NonConformityDetailDto>(nc);
        }

        public async Task UpdateStatusAsync(int id, NonConformityStatus newStatus, ClaimsPrincipal actor, string note)
        {
            var nc = await Task.FromResult(_repository.GetBaseQuery().FirstOrDefault(x => x.Id == id));
            if (nc == null)
            {
                throw new NotFoundException($"NonConformity ID {id} not found.");
            }

            // The WorkflowService encapsulates ALL logic for status transitions:
            // 1. Checks if the transition is allowed (FromStatus -> ToStatus).
            // 2. Checks if the actor has the required role (e.g., QA Manager).
            // 3. Checks if mandatory artifacts exist (e.g., RCA done).

            // The WorkflowService will perform the update and logging internally, 
            // ensuring atomicity and correct auditing.
            await _workflowService.AdvanceStatusAsync(id, newStatus, actor);

            // Log the note if provided
            if (!string.IsNullOrWhiteSpace(note))
            {
                await _workflowService.LogHistoryAsync(
                    id,
                    (NonConformityStatus)nc.Status,
                    newStatus,
                    actor.FindFirstValue(ClaimTypes.NameIdentifier),
                    note
                );
            }
        }

       
    }
}
