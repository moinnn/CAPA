using AutoMapper;
using CAPA.Interfaces;
using CAPA.Models;
using System.Security.Claims;
using Action = CAPA.Models.Action;

namespace CAPA.Service
{
    // ActionService.cs
    public class ActionService : IActionService
    {
        private readonly IActionRepository _repo;
        private readonly IWorkflowService _workflowService; // To track progress back to NC
        private readonly INotificationService _notificationService;
           private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public ActionService(
             IActionRepository repo,
             IWorkflowService workflowService,
             INotificationService notificationService,
             IUserService userService,
             IMapper mapper)
        {
            _repo = repo;
            _workflowService = workflowService;
            _notificationService = notificationService;
            _userService = userService;
            _mapper = mapper;
        }

        public async Task<int> CreateActionAsync(CreateActionDto dto, string createdByUserId)
        {
            // 1. Map DTO to Entity
            var action = _mapper.Map<Action>(dto);

            // 2. Apply Initial Business Rules
            action.CreatedAt = DateTime.UtcNow;
            action.Status = ActionStatus.Open;

            // 3. Validation
            if (action.DueDate <= DateTime.Today)
            {
                throw new InvalidOperationException("Action due date must be set in the future.");
            }

            // 4. Save Action
            await _repo.AddAsync(action);
            await _repo.CommitAsync();

            // 5. Trigger Workflow Progression (Advance NonConformity status if it was in RCA/Investigation)
            // This ensures the NC moves to ActionPlanning as soon as the first action is created.
            await _workflowService.CheckIfActionsPlanned(dto.NonConformityId, createdByUserId);

            // 6. Notify Assignee
            await _notificationService.SendNotificationAsync(
                action.AssignedToId,
                $"New CAPA Action Assigned: {action.Title}",
                $"You have been assigned a new action (ID: {action.Id}) related to NCR {dto.NonConformityId}. Due: {action.DueDate:d}.",
                NotificationType.Email
            );

            return action.Id;
        }

        public async Task UpdateActionStatusAsync(int actionId, ActionStatus newStatus, ClaimsPrincipal actor, string comment)
        {
            var action = await _repo.GetByIdAsync(actionId);
            if (action == null)
            {
                throw new NotFoundException($"Action ID {actionId} not found.");
            }

            var actorId = actor.FindFirstValue(ClaimTypes.NameIdentifier);

            // Log comment before status update
            await _repo.AddCommentAsync(new ActionComment
            {
                ActionId = actionId,
                UserId = actorId,
                Text = comment,
                Timestamp = DateTime.UtcNow
            });

            // --- Status Transition Logic ---

            if (newStatus == ActionStatus.Completed)
            {
                // Only the assigned user, Admin, or QA Manager can complete an action.
                if (action.AssignedToId != actorId && !actor.IsInRole("Admin") && !actor.IsInRole("QA Manager"))
                {
                    throw new UnauthorizedAccessException("Only the assigned user or management can complete this action.");
                }

                action.Status = ActionStatus.Completed;
                action.CompletedAt = DateTime.UtcNow;

                // Notify QA Manager that action is ready for verification
                await _notificationService.SendNotificationToRoleAsync("QA Manager",
                    $"Action {action.Id} ({action.Title}) is ready for verification.",
                    $"Please review the completed action for NCR {action.NonConformityId} and mark it Verified if effective.",
                    NotificationType.InApp
                );
            }
            else if (newStatus == ActionStatus.Verified)
            {
                // Only QA Manager or Admin can verify an action.
                if (!actor.IsInRole("Admin") && !actor.IsInRole("QA Manager"))
                {
                    throw new UnauthorizedAccessException("Only QA Manager/Admin can verify action effectiveness.");
                }

                action.Status = ActionStatus.Verified;
                action.VerifiedAt = DateTime.UtcNow;

                // Crucial: Check if all actions are complete/verified, then advance the NonConformity workflow.
                await _workflowService.CheckAndAdvanceToVerificationAsync(action.NonConformityId, actor);
            }
            else if (newStatus == ActionStatus.InProgress && action.Status == ActionStatus.Open)
            {
                action.Status = ActionStatus.InProgress;
            }
            else
            {
                throw new InvalidOperationException($"Invalid transition from {action.Status} to {newStatus}.");
            }

            // Persist changes
            _repo.Update(action);
            await _repo.CommitAsync();
        }

        public async Task<IEnumerable<ActionDto>> GetMyOpenActionsAsync(string userId)
        {
            var actions = await _repo.GetOpenActionsByUserIdAsync(userId);

            // Map to DTO, calculate IsOverdue flag
            var actionDtos = _mapper.Map<IEnumerable<ActionDto>>(actions).ToList();

            foreach (var dto in actionDtos)
            {
                dto.IsOverdue = dto.DueDate < DateTime.Today;
            }

            return actionDtos;
        }

        public async Task<int> GetOpenActionsCountAsync(int ncId)
        {
            return await _repo.GetOpenActionsCountByNcIdAsync(ncId);
        }

                public async Task<IEnumerable<Action>> GetOverdueActionsAsync()
        {
            // Retrieves actions that are Open/InProgress but past their DueDate
            return await _repo.GetActionsDueBeforeNowAsync();
        }

        public async Task MarkActionOverdueAsync(int actionId)
        {
            var action = await _repo.GetByIdAsync(actionId);
            if (action == null) return;

            // Only mark if it is still Open or InProgress (i.e., not already Completed/Verified)
            if (action.Status == ActionStatus.Open || action.Status == ActionStatus.InProgress)
            {
                action.Status = ActionStatus.Overdue;
                _repo.Update(action);
                await _repo.CommitAsync();

                // Optional: Notify Department Lead (Escalation)
                var leadId = await _userService.GetDepartmentLeadIdAsync(action.NonConformity.DepartmentId);
                if (!string.IsNullOrEmpty(leadId))
                {
                    await _notificationService.SendNotificationAsync(
                        leadId,
                        "ESCALATION: Overdue CAPA Action",
                        $"Action ID {actionId} assigned to {action.AssignedToId} is overdue and requires intervention.",
                        NotificationType.Email
                    );
                }
            }
        }
    }
}
