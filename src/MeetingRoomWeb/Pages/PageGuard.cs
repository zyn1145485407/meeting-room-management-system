using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MeetingRoomWeb.Pages;

public abstract class PageGuard : PageModel
{
    public int CurrentUserId => HttpContext.Session.GetInt32("UserID") ?? 0;
    public string CurrentUserName => HttpContext.Session.GetString("UserName") ?? string.Empty;
    public bool IsLoggedIn => CurrentUserId > 0;

    protected IActionResult? RequireLogin()
    {
        return IsLoggedIn ? null : RedirectToPage("/Login");
    }
}
