using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace MarksheetWebUI.Pages.College
{
    public class RegisterModel : PageModel
    {
        [BindProperty, Required]
        public string Username { get; set; }

        [BindProperty, Required, EmailAddress]
        public string Email { get; set; }

        [BindProperty, Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [BindProperty, Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        public string Message { get; set; }
        public bool IsSuccess { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                // If there are validation errors (e.g., passwords don't match), show them.
                IsSuccess = false;
                Message = "Please correct the errors and try again.";
                return Page();
            }

            // TODO: Implement actual registration logic with the backend.
            // This includes checking if the username/email already exists and saving the new user to the database.

            IsSuccess = true;
            Message = "Registration successful! You can now log in.";

            // Optionally, you can redirect to the login page after a successful registration
            // TempData["SuccessMessage"] = "Registration successful! Please log in.";
            // return RedirectToPage("Login");

            return Page();
        }
    }
}
