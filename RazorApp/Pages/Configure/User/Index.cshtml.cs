using Frontend.Constants;
using Frontend.Models;
using Frontend.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.Configure.User;

[Authorize(AuthenticationSchemes =MyAuthScheme.Oidc)]
public class Index : PageModel
{
    public List<UserModel> Users { get; set; } = new List<UserModel>();
    private readonly ApiService _apiService;

    public Index(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task OnGet()
    {
        var access_token = await HttpContext.GetTokenAsync("oidc-cookie", "access_token");
        var response = await _apiService.GetAsync<ApiResponseModel<List<UserModel>>>("/my-api/api/v1/users",access_token);
        if (response.status)
        {
            Users = response.data;
        }
    }
}