using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.SignalRHubs
{
    [Authorize]
    public class StockListModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
