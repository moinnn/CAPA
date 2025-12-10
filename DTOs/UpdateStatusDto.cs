// CAPA.Application/DTOs/UpdateStatusDto.cs

using CAPA.Models;
using System.ComponentModel.DataAnnotations;

namespace CAPA.Application.DTOs
{
    public class UpdateStatusDto
    {
        /// <summary>
        /// The target status the NonConformity should transition to.
        /// </summary>
        [Required]
        public NonConformityStatus NewStatus { get; set; }

        /// <summary>
        /// A note or justification required for the status change (e.g., approval comments).
        /// </summary>
        [Required]
        [StringLength(500, MinimumLength = 10)]
        public string Note { get; set; }
    }
}