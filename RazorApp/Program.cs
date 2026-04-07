using System.Security.Claims;
using Frontend.Data;
using Frontend.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "my-cookie";
    options.DefaultChallengeScheme = "my-cookie";
})
.AddCookie("my-cookie",op =>
{
    op.ExpireTimeSpan = TimeSpan.FromHours(24);
    op.LoginPath = "/Account/Login";
    op.SlidingExpiration = false;
    op.Cookie.MaxAge = TimeSpan.FromHours(24);

})
.AddCookie("oidc-cookie")
.AddOpenIdConnect("oidc",op =>
{
    op.SignInScheme = "oidc-cookie";
    op.Authority = builder.Configuration["IdentityConfig:Authority_Url"];
    op.RequireHttpsMetadata = false;
    op.ResponseType = OpenIdConnectResponseType.Code;
    op.ClientId = "my-razor-page";
    op.ClientSecret = "razor-secret";
    op.CallbackPath = "/signin-oidc";
    op.SignedOutCallbackPath = "/signout-callback-oidc";
    op.SignedOutRedirectUri = "/";
    op.RemoteSignOutPath = "/signout-oidc";
    op.SaveTokens = true;
    op.Scope.Add("openid");
    op.Scope.Add("profile");
    op.Scope.Add("email");
    op.Scope.Add("learning-api");   
    
    
    op.Events.OnRedirectToIdentityProvider = context =>
    {
        context.ProtocolMessage.Prompt = "login";
        return Task.CompletedTask;
    };
    
    op.GetClaimsFromUserInfoEndpoint = true; 
    
    op.BackchannelHttpHandler = new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    };
    op.Events.OnTokenValidated = async ctx =>
    {

        await ctx.HttpContext.SignInAsync("oidc-cookie", ctx.Principal);

    };
    op.Events.OnAccessDenied = context =>
    {
        Console.WriteLine("Access Denied"); 
        context.Response.Redirect("/Account/Login");
        return Task.CompletedTask;
    };

});

// builder.Services.AddSingleton<IEmailService, SendGridEmailService>(provider =>
// {
//     var config = provider.GetService<IConfiguration>();
//     var service = new SendGridEmailService(apiKey:config[""]??"",senderEmail:"",senderName:"");
//     return service;
// });

builder.Services.AddRazorPages();
builder.Services.AddHttpClient<ApiService>(op =>
{
    op.BaseAddress = new Uri(builder.Configuration["API_GATEWAY_URL"]??"");
}).ConfigurePrimaryHttpMessageHandler(() =>
{
    return new HttpClientHandler // For Dev only
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    };
});

var app = builder.Build();
    
app.UseExceptionHandler("/Error");
app.UseStaticFiles();
app.UseAuthentication();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
