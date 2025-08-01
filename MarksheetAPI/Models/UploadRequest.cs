using Microsoft.AspNetCore.Http;

namespace MarksheetAPI.Models
{
    public class UploadRequest
    {
        public IFormFile File { get; set; } = null!; // Initialize with null-forgiving operator
        public string CollegeUrl { get; set; } = string.Empty; // Initialize as an empty string
    }
}
