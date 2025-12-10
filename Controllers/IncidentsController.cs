using CAPA.Application.DTOs;
using CAPA.Interfaces;
using CAPA.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using CAPA.Service;
using CAPA.Application.Services;

namespace CAPA.Controllers
{
    // Api/IncidentsController.cs (Web Layer - API Endpoint)

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)] // Requires JWT token
    [Route("api/incidents")]
    [ApiController]
    public class IncidentsController : ControllerBase
    {
        private readonly INonConformityService _ncService;
        private readonly IRcaService _rcaService;
        private readonly WorkflowService _workflowService;

        // POST /api/incidents (Create)
        [HttpPost]
        [Authorize(Policy = "CanInitiateIncident")] // Only Initiators, QAM, Admin can create
        public async Task<IActionResult> CreateIncident([FromBody] CreateNonConformityDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var incidentId = await _ncService.CreateAsync(dto, userId);
            return CreatedAtAction(nameof(GetIncident), new { id = incidentId }, incidentId);
        }

        // POST /api/incidents/{id}/status (Update Status/Approve)
        [HttpPost("{id}/status")]
        [Authorize(Policy = "CanApproveWorkflow")] // Only QAM/Admin can approve status changes
        public async Task<IActionResult> UpdateIncidentStatus(int id, [FromBody] UpdateStatusDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            // Note: The service will perform *further* checks (e.g., is the QAM the responsible party?)
            await _ncService.UpdateStatusAsync(id, dto.NewStatus, User, dto.Note);
            return NoContent();
        }

        // GET /api/incidents/{id} (View Details)
        // We use the basic role check here, but complex read logic is in the service
        [HttpGet("{id}")]
        [Authorize(Policy = "CanViewReports")]
        public async Task<IActionResult> GetIncident(int id)
        {
            var result = await _ncService.GetDetailsAsync(id, User);
            if (result == null) return NotFound();
            return Ok(result);
        }
    

    // POST /api/incidents/{id}/rca
[HttpPost("{id}/rca")]
        [Authorize(Policy = "CanInvestigate")] // Investigator, QAM, Dept Lead can do RCA
        public async Task<IActionResult> SaveRca(int id, [FromBody] SaveRcaDto dto)
        {
            if (id != dto.NonConformityId) return BadRequest();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // The service handles mapping, data validation, and saving
            var rcaId = await _rcaService.SaveRcaAsync(dto, userId);

            // Also, mark the incident status as 'Investigation Complete' if the RCA is the final step
            // This is a good hand-off point to the WorkflowService:
            await _workflowService.AdvanceStatusAsync(id, NonConformityStatus.InvestigationComplete, User);

            return Ok(new { rcaId });
        }
    } }
