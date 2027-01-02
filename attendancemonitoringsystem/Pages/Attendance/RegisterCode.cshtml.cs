using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace attendancemonitoringsystem.Pages.Attendance
{
    [Authorize(Roles = "Student")]
    public class RegisterCodeModel : PageModel
    {

        public string? sessionCode { get; set; }
        public void OnGet()
        {
        }
    }
}
