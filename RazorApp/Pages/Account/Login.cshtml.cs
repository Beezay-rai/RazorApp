using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace Frontend.Pages.Account
{
    public class LoginModel : PageModel
    {

        [BindProperty]
        public string Username { get; set; }
        [BindProperty]
        public string Password { get; set; }

        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPost()
        {
            if (Username == "admin" && Password == "password" || Username == "bj" && Password == "password")
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, Username),
                };

                var identity = new ClaimsIdentity(claims, "MyCookie");
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync("my-cookie", principal);
                return RedirectToPage("/Index");
            }

            ModelState.AddModelError(string.Empty, "Invalid credentials");
            return Page();
        }
    }

}
