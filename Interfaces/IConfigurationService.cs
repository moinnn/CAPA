using CAPA.Models;

namespace CAPA.Interfaces
{
    public interface IConfigurationService
    {
        // Fetches the number of calendar days allowed for closure based on severity.
        Task<int> GetDueDateDays(Severity severity);

        // Fetches the default user/role responsible for action verification in a department.
        Task<string> GetDefaultVerifierUserId(int departmentId);

        // ... other methods to expose configurable business rules
    }
}
