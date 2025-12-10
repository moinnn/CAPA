// CAPA.Application/Services/RcaService.cs


using CAPA.Application.Interfaces;

using CAPA.Interfaces;
using CAPA.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAPA.Application.Services
{
    public class RcaService : IRcaService
    {
        // Assuming IRcaRepository is defined in Application/Interfaces
        private readonly IRcaRepository _repository;
        private readonly ILogger<RcaService> _logger;

        public RcaService(IRcaRepository repository, ILogger<RcaService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<int> SaveRcaAsync(SaveRcaDto dto, string actorUserId)
        {
            if (dto.NonConformityId <= 0)
            {
                throw new ArgumentException("NonConformity ID is required.");
            }
            if (string.IsNullOrWhiteSpace(dto.RcaJsonData))
            {
                throw new ArgumentException("RCA data cannot be empty.");
            }

            // Note: In a real implementation, detailed JSON validation 
            // (e.g., ensuring 5 Whys data matches expected structure) would occur here.

            var rcaEntry = new RCAEntry
            {
                NonConformityId = dto.NonConformityId,
                Type = dto.Type,
                Data = dto.RcaJsonData, // Save the structured JSON data
                CreatedByUserId = actorUserId,
                CreatedAt = DateTime.UtcNow
            };

            // 1. Save the new RCA entry
            await _repository.AddAsync(rcaEntry);

            // 2. Commit the transaction
            await _repository.CommitAsync();

            _logger.LogInformation($"RCA Entry (Type: {dto.Type}) created for NC ID {dto.NonConformityId} by user {actorUserId}.");

            return rcaEntry.Id;
        }

        public async Task<int> GetRcaEntriesCountAsync(int nonConformityId)
        {
            // Delegates the counting operation directly to the repository
            return await _repository.GetEntriesByNcIdAsync(nonConformityId).ContinueWith(t => t.Result.Count());
        }

        public async Task<int> CountRcaEntriesByNcIdAsync (int nonConformityId)
        {
            // Delegates the counting operation directly to the repository
            return await _repository.CountRcaEntriesByNcIdAsync(nonConformityId);
        }

        public async Task<IEnumerable<RCAEntry>> GetRcaEntriesAsync(int nonConformityId)
        {
            // Delegates the retrieval operation directly to the repository
            return await _repository.GetEntriesByNcIdAsync(nonConformityId);
        }




    }


}