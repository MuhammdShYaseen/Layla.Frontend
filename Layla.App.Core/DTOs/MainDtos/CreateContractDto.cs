using System.ComponentModel.DataAnnotations;

namespace Layla.App.Core.DTOs.MainDtos
{
    public class CreateContractDto
    {
        [Required]
        public int BookingId { get; set; }

        [Required]
        public string ContractUrl { get; set; } = string.Empty;

        public string? SpecialTerms { get; set; }
    }
}
