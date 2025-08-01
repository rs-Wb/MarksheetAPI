namespace MarksheetAPI.DTOs
{
    public class UserRegistrationDto
    {
        // We initialize the properties to an empty string to fix the warnings.
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
