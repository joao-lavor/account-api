namespace Account.Core.Application.DTOs
{
    public class LoginResponse
    {
        public string? AccessToken { get; set; } 
        public string? TokenType { get; set; }
        public int ExpiresIn { get; set; }
    }
}
