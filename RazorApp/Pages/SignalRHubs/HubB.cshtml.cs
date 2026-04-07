using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.SignalRHubs
{
    [Authorize]
    public class HubBModel : PageModel
    {
        private readonly ILogger<HubBModel> _logger;

        public HubBModel(ILogger<HubBModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {

        }
    }

}
