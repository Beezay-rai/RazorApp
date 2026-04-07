using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.SignalRHubs
{
    [Authorize(AuthenticationSchemes = "oidc")]
    public class ChatHubModel : PageModel
    {
        public void OnGet()
        {

        }
    }
}
