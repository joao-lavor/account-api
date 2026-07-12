using System.ComponentModel.DataAnnotations;

namespace Account.Core.Application.DTOs
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "É necessario informa o email")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "É necessario informa o password")]
        public required string Password { get; set; }

    }
}
