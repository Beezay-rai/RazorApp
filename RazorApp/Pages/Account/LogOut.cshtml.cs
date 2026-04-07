using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;

namespace Frontend.Pages.Account
{
    public class LogOutModel : PageModel
    {
        private readonly IAuthenticationSchemeProvider _schemeProvider;

        public LogOutModel(IAuthenticationSchemeProvider schemeProvider)
        {
            _schemeProvider = schemeProvider;
        }

        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPost()
        {
            
            var schemes = await _schemeProvider.GetAllSchemesAsync();
            foreach (var scheme in schemes)
            {
                var result = await HttpContext.AuthenticateAsync(scheme.Name);
                if (result.Succeeded)
                {
                    await HttpContext.SignOutAsync(scheme.Name);
                    if (scheme.Name == "oidc")
                    {
                        return SignOut(
                            new AuthenticationProperties
                            {
                                RedirectUri = "/Account/Login"
                            }, "my-cookie","oidc");
                    }

                }
                
            }
            
            return RedirectToPage("/Account/Login");
     
        }
    }
}
