using CAPA.Models;

namespace CAPA.Interfaces
{
    public class ConfigurationService : IConfigurationService
    {
        private readonly IConfigurationRepository _configRepo;

        public ConfigurationService(IConfigurationRepository configRepo)
        {
            _configRepo = configRepo;
        }

        public Task<string> GetDefaultVerifierUserId(int departmentId)
        {
            throw new NotImplementedException();
        }

        public async Task<int> GetDueDateDays(Severity severity)
        {
            // Logic to translate the Severity enum into a day count.
            // E.g., read a record from a Settings table where Key="DueDays_Critical"
            return await _configRepo.GetDueDateDaysBySeverityAsync(severity);
        }
        // ...
    }
}
