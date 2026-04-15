using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Real_Time_Chat_App.Pages.Home;

[Authorize]
public class ChatsModel : PageModel
{
    public void OnGet()
    {
    }
}