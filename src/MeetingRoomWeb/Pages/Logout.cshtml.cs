using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomWeb.Pages;

public class LogoutModel : PageGuard
{
    public IActionResult OnGet()
    {
        HttpContext.Session.Clear();
        return RedirectToPage("/Login");
    }
}
