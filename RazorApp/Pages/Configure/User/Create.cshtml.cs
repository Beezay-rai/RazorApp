using Frontend.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Pages.Configure.User;

public class Create : PageModel
{
    public UserModel Model { get; set; } = new UserModel(); 
    public void OnGet()
    {
        
    }
    
    public void OnPost()
    {
        
    }
}

