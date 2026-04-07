using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [IgnoreAntiforgeryToken]
    public class ErrorModel : PageModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        private readonly ILogger<ErrorModel> _logger;

        public ErrorModel(ILogger<ErrorModel> logger)
        {
            _logger = logger;
        }

        public IActionResult OnGet()
        {
            var exception = HttpContext.Features.Get<IExceptionHandlerFeature>();

            if (exception is not null && exception.Error is HttpRequestException httprequireException)
            {
                switch (httprequireException.StatusCode)
                {
                    case System.Net.HttpStatusCode.NotFound:
                        return RedirectToPage("/Errors/NotFound");
                        break;
                    case System.Net.HttpStatusCode.Forbidden:
                        return RedirectToPage("/Errors/Forbidden");
                    case System.Net.HttpStatusCode.Unauthorized:
                        return RedirectToPage("/Errors/Unauthorized");
                    default:
                        break;
                }
            }

            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            return Page();
        }
    }
}