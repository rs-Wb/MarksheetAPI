using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
// Required for deserializing the API response
using System.Text.Json;

namespace MarksheetWebUI.Pages.College
{
    public class LoginModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public LoginModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        // A helper class to match the JSON response from the API
        private class LoginResponse
        {
            public string Token { get; set; }
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            var httpClient = _httpClientFactory.CreateClient("ApiClient");
            var loginRequest = new { Username, Password };

            try
            {
                var response = await httpClient.PostAsJsonAsync("api/auth/login", loginRequest);

                if (response.IsSuccessStatusCode)
                {
                    // --- MODIFICATION: Read the token from the response ---
                    var responseBody = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseBody, options);

                    if (!string.IsNullOrEmpty(loginResponse?.Token))
                    {
                        // --- MODIFICATION: Save the token into the session ---
                        HttpContext.Session.SetString("JWToken", loginResponse.Token);

                        // Now redirect to the dashboard
                        return RedirectToPage("./Dashboard");
                    }

                    // Handle cases where the API returns success but no token
                    ErrorMessage = "Login was successful, but no token was received.";
                    return Page();
                }
                else
                {
                    ErrorMessage = "Invalid username or password.";
                    return Page();
                }
            }
            catch (HttpRequestException)
            {
                ErrorMessage = "Cannot connect to the server. Please ensure the API is running.";
                return Page();
            }
        }
    }
}
