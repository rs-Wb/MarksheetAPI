namespace MarksheetAPI.DTOs
{
    public class UserLoginDto
    {
        // Initializing properties to string.Empty to satisfy nullability checks
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
