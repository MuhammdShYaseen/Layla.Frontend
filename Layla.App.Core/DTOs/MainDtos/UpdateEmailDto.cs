using System.ComponentModel.DataAnnotations;

namespace Layla.App.Core.DTOs.MainDtos
{
    public class UpdateEmailDto
    {
        [Required]
        [EmailAddress]
        public string NewEmail { get; set; } = default!;
    }
}
