using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.SignalRHubs
{
    [Authorize(AuthenticationSchemes = "oidc")]
    public class HubAModel : PageModel
    {
        private readonly ILogger<HubAModel> _logger;
        public string access_token { get; set; }

        public HubAModel(ILogger<HubAModel> logger)
        {
            _logger = logger;
        }

        public async Task OnGet()
        {
            access_token = await HttpContext.GetTokenAsync("oidc-cookie", "access_token");
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = 
                    (message, cert, chain, errors) => true
            };

            var client = new HttpClient(handler);
            client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Bearer {access_token}");
            var response = await client.GetAsync("https://localhost:7245/hello");
            var test = await response.Content.ReadAsStringAsync();
        }
    }
}