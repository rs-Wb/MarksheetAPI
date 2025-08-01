using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarksheetWebUI.Pages.Student
{
    public class LoginModel : PageModel
    {
        [BindProperty] public string SchoolName { get; set; }
        [BindProperty] public string StudentId { get; set; }
        public string AlertMsg { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            // TODO: Connect to backend API for real lookup.
            // For now, just show a message.
            AlertMsg = "Marksheet search feature coming soon (API integration).";
            return Page();
        }
    }
}
