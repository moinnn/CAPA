using CAPA.Models;

namespace CAPA.Interfaces
{
    public interface IConfigurationRepository
    {
        // Used by NonConformityService to set the initial DueDate
        Task<int> GetDueDateDaysBySeverityAsync(Severity severity);

        // Used by WorkflowService to validate transitions
        Task<WorkflowStep> GetWorkflowStepAsync(NonConformityStatus fromStatus, NonConformityStatus toStatus);

        // Used by NotificationBackgroundService for escalation rules
        Task<string> GetEscalationRoleForDepartmentAsync(int departmentId);

        // Methods for CRUD operations on configuration entities (e.g., WorkflowStep, Settings)
        Task<IEnumerable<T>> GetAllSettingsAsync<T>() where T : class;
    }

}


