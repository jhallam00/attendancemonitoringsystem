using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace attendancemonitoringsystem.Pages
{
    [Authorize(Roles = "Tutor")]
    public class PrivacyModel : PageModel
    {
        public void OnGet()
        {
        }
    }

}
