using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PantherPeManagement.BLL.Interface;

namespace GameStore.Web.Pages
{
    public class LoginModel : PageModel
    {
        private readonly IPantherService _service;

        public LoginModel(IPantherService service) => _service = service;

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            var result = _service.Authenticate(Email, Password);
            if(result != null)
            {
                return RedirectToPage("/Index");
            }
            ModelState.AddModelError(" ", "Invalid login attempt.");
            return Page();
        }
    }
}
