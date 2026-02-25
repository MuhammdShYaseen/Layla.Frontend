namespace Layla.App.Core.DTOs.AuthDtos
{
    public class ResetPasswordRequest
    {
        public string Token { get; set; } = "";
        public string NewPassword { get; set; } = "";
    }
}
