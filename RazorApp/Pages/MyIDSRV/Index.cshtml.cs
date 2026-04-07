using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.MyIDSRV;

[Authorize(AuthenticationSchemes ="oidc")]
public class Index : PageModel
{
    public void OnGet()
    {
        
    }

    public async Task<IActionResult> OnPost()
    {
        await HttpContext.SignOutAsync("oidc");
        await HttpContext.SignOutAsync("oidc-cookie");

        
        return SignOut(
            new AuthenticationProperties
            {
                RedirectUri = ""
            },"oidc","oidc-cookie");
    }
}