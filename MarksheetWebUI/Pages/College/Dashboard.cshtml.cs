using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Net.Http.Headers;

namespace MarksheetWebUI.Pages.College
{
    public class DashboardModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DashboardModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public string CollegeUrl { get; set; }

        [BindProperty]
        public IFormFile UploadedFile { get; set; }

        public string ProcessedFileName { get; private set; }

        public string Message { get; private set; }

        // --- MODIFICATION 1: Add a public property to hold the JWT for the view ---
        public string AuthToken { get; private set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (UploadedFile == null || UploadedFile.Length == 0)
            {
                Message = "Please select a file to upload.";
                return Page();
            }

            var token = HttpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/College/Login");
            }

            var httpClient = _httpClientFactory.CreateClient("ApiClient");
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var content = new MultipartFormDataContent();
            using var fileStream = UploadedFile.OpenReadStream();
            using var streamContent = new StreamContent(fileStream);

            content.Add(streamContent, "file", UploadedFile.FileName);
            content.Add(new StringContent(CollegeUrl ?? string.Empty), "collegeUrl");

            try
            {
                var response = await httpClient.PostAsync("api/Marksheets/upload", content);
                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var apiResponse = JsonSerializer.Deserialize<ApiResponse>(responseBody, options);

                    Message = apiResponse.Message;
                    ProcessedFileName = apiResponse.Filename;

                    // --- MODIFICATION 2: Assign the token to our public property ---
                    // This makes the token available to the .cshtml page.
                    AuthToken = token;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Message = $"Error: {response.StatusCode}. Could not process file. Details: {errorContent}";
                }
            }
            catch (HttpRequestException ex)
            {
                Message = $"Network error: Could not connect to the API. Details: {ex.Message}";
            }

            return Page();
        }

        private class ApiResponse
        {
            public string Message { get; set; }
            public string Filename { get; set; }
        }
    }
}
