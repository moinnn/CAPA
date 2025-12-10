// CAPA.Application/Services/WorkflowService.cs


using CAPA.Interfaces;
using CAPA.Models;
using CAPA.Service;
using Microsoft.Extensions.Logging;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace CAPA.Application.Services
{
    public class WorkflowService : IWorkflowService
    {
        private readonly CAPA.Interfaces.INonConformityRepository _ncRepo;
        private readonly CAPA.Interfaces.IWorkflowHistoryRepository _historyRepo;
        private readonly IConfigurationRepository _configRepo;
        private readonly CAPA.Interfaces.IActionService _actionService;
        private readonly IRcaService _rcaService;
        private readonly ILogger<WorkflowService> _logger;
        private readonly IUserService _userService;

        public WorkflowService(
            CAPA.Interfaces.INonConformityRepository ncRepo,
            CAPA.Interfaces.IWorkflowHistoryRepository historyRepo,
            IConfigurationRepository configRepo,
            CAPA.Interfaces.IActionService actionService,
            IRcaService rcaService,
            IUserService userService,
            ILogger<WorkflowService> logger)
        {
            _ncRepo = ncRepo;
            _historyRepo = historyRepo;
            _configRepo = configRepo;
            _actionService = actionService;
            _rcaService = rcaService;
            _userService = userService;
            _logger = logger;
        }

        // --- Core Status Advancement Method ---

        public async Task AdvanceStatusAsync(int ncId, NonConformityStatus targetStatus, ClaimsPrincipal actor)
        {
            var nc = await _ncRepo.GetByIdAsync(ncId);
            if (nc == null)
            {
                throw new NotFoundException($"NonConformity ID {ncId} not found.");
            }

            var currentStatus = nc.Status;
            var actorId = actor.FindFirstValue(ClaimTypes.NameIdentifier);

            // 1. Get Workflow Configuration
            var config = await _configRepo.GetWorkflowStepAsync(
                (NonConformityStatus)currentStatus,
                (NonConformityStatus)targetStatus
            );
            if (config == null)
            {
                throw new InvalidOperationException($"Transition from {currentStatus} to {targetStatus} is not defined in the workflow configuration.");
            }

            // 2. Authorization Check (for Approval)
            if (config.RequiresApproval && !actor.IsInRole(config.RequiredRole))
            {
                // Note: The controller should have already blocked this based on the broad policy ("CanApproveWorkflow"), 
                // but this enforces the specific role (e.g., "QA Manager") required for THIS step.
                throw new UnauthorizedAccessException($"Transition to {targetStatus} requires approval from a user with the '{config.RequiredRole}' role.");
            }

            // 3. Prerequisite Check (Mandatory Artifacts)
            await CheckMandatoryPrerequisites(ncId, config.RequiredArtifact);

            // 4. Update Status and Audit Log
            nc.Status = (CAPA.Models.NonConformityStatus)targetStatus;
            _ncRepo.Update(nc);

            // Log the change for the immutable audit trail
            await LogHistoryAsync(ncId, currentStatus, (CAPA.Models.NonConformityStatus)targetStatus, actorId,
                $"Status advanced via user action ({actor.Identity.Name}).");

            // 5. Commit Transaction
            await _ncRepo.CommitAsync();
            _logger.LogInformation($"NCR {ncId} status advanced from {currentStatus} to {targetStatus}.");

            // 6. Handle Post-Transition Actions (Notifications)
            // Example: Notify relevant parties that a new stage has begun.
        }

        // --- Automated Transition Methods ---
        /// <summary>
        /// Checks configuration rules and required roles for a status transition.
        /// Implements the IWorkflowService.IsTransitionValidAsync contract and must be PUBLIC.
        /// </summary>
        public async Task<bool> IsTransitionValidAsync(NonConformity nc, NonConformityStatus targetStatus, ClaimsPrincipal actor)
        {
            // 1. Check if the transition is defined in configuration
            var config = await _configRepo.GetWorkflowStepAsync(
                (NonConformityStatus)nc.Status, // Explicit cast to match parameter type
                targetStatus
            );
            if (config == null) return false; // Transition not defined

            // 2. Check required role/permissions for approval
            if (config.RequiresApproval)
            {
                // Check if the actor is in the required role (e.g., QA Manager)
                if (!actor.IsInRole(config.RequiredRole))
                {
                    return false;
                }
            }

            // 3. (Optional) Check additional business rules (e.g., specific user approval, date constraints)

            return true;
        }

        public async Task CheckIfActionsPlanned(int ncId, string actorUserId)
        {
            var nc = await _ncRepo.GetByIdAsync(ncId);
            if (nc == null) return;

            // If the status is not yet in the Action Planning phase, and we're past RCA...
            if ((int)nc.Status < (int)NonConformityStatus.ActionPlanning)
            {
                // This ensures that creating the first action automatically advances the workflow stage.
                await ForceAdvanceStatus(ncId, NonConformityStatus.ActionPlanning, actorUserId, "First action created, advancing to Action Planning.");
            }
        }

        public async Task LogHistoryAsync(int ncId, NonConformityStatus fromStatus, NonConformityStatus toStatus, string actorId, string note)
        {
            var history = new WorkflowHistory
            {
                NonConformityId = ncId,
                FromStatus = (CAPA.Models.NonConformityStatus)fromStatus,
                ToStatus = (CAPA.Models.NonConformityStatus)toStatus,
                ActorId = actorId,
                Timestamp = DateTime.UtcNow,
                Note = note
            };

            await _historyRepo.AddAsync(history);
            // Commit the history record immediately to ensure immutable audit log integrity
            await _historyRepo.CommitAsync();
        }

        public async Task CheckAndAdvanceToVerificationAsync(int ncId, ClaimsPrincipal actor)
        {
            var nc = await _ncRepo.GetByIdAsync(ncId);
            if (nc == null) return;

            // Only proceed if the NC is currently in a state where actions are expected (e.g., ActionPlanning)
            if (!nc.Status.Equals(NonConformityStatus.ActionPlanning)) return;

            // Check if ALL linked actions are verified
            var openActionsCount = await _actionService.GetOpenActionsCountAsync(ncId);

            if (openActionsCount == 0)
            {
                // All actions are now Verified or Closed. Advance to Verification (effectiveness review)
                await AdvanceStatusAsync(ncId, NonConformityStatus.Verification, actor);
            }
        }

        // --- Audit History Method ---

        public async Task LogHistoryAsync(int ncId, CAPA.Models.NonConformityStatus fromStatus, CAPA.Models.NonConformityStatus toStatus, string actorId, string note)
        {
            var history = new WorkflowHistory
            {
                NonConformityId = ncId,
                FromStatus = fromStatus,
                ToStatus = toStatus,
                ActorId = actorId,
                Timestamp = DateTime.UtcNow,
                Note = note
            };

            await _historyRepo.AddAsync(history);
            await _historyRepo.CommitAsync();
        }

        // --- Private Helpers ---

        private async Task CheckMandatoryPrerequisites(int ncId, ArtifactRequirement requiredArtifact)
        {
            if (requiredArtifact == ArtifactRequirement.None)
            {
                return;
            }

            if (requiredArtifact == ArtifactRequirement.RCAEntry)
            {
                var rcaCount = await _rcaService.CountRcaEntriesByNcIdAsync(ncId);
                if (rcaCount == 0)
                {
                    throw new WorkflowException("Root Cause Analysis (RCA) is mandatory before this status change.");
                }
            }

            if (requiredArtifact == ArtifactRequirement.AllActionsVerified)
            {
                var openActionsCount = await _actionService.GetOpenActionsCountAsync(ncId);
                if (openActionsCount > 0)
                {
                    throw new WorkflowException($"All associated CAPA actions ({openActionsCount} remaining) must be Verified before closing the incident.");
                }
            }
        }

        // Helper to force a status advance when triggered by a system event (e.g., action creation)
        private async Task ForceAdvanceStatus(int ncId, NonConformityStatus targetStatus, string systemActorId, string note)
        {
            var nc = await _ncRepo.GetByIdAsync(ncId);
            var currentStatus = nc.Status;

            nc.Status = (CAPA.Models.NonConformityStatus)targetStatus;
            _ncRepo.Update(nc);

            await LogHistoryAsync(ncId, currentStatus, (CAPA.Models.NonConformityStatus)targetStatus, systemActorId, note);
            await _ncRepo.CommitAsync();
        }
    }
}