using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarksheetWebUI.Pages.College
{
    public class ForgotPasswordModel : PageModel
    {
        [BindProperty]
        public string Email { get; set; }

        public string Message { get; set; }

        public void OnGet() { }

        public void OnPost()
        {
            // TODO: Implement actual password reset logic with backend.
            Message = "If your email exists in our system, a reset link will be sent.";
        }
    }
}
