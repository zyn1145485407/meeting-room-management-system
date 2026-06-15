using MeetingRoomWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace MeetingRoomWeb.Pages;

public class LoginModel : PageModel
{
    [BindProperty] public string UserName { get; set; } = string.Empty;
    [BindProperty] public string Password { get; set; } = string.Empty;

    public string ErrorMessage { get; set; } = string.Empty;

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "请输入用户名和密码。";
            return Page();
        }

        var table = AppDb.Query(
            "SELECT UserID, UserName FROM [User] WHERE UserName=@UserName AND [Password]=@Password",
            new SqlParameter("@UserName", UserName.Trim()),
            new SqlParameter("@Password", Password));

        if (table.Rows.Count == 0)
        {
            ErrorMessage = "用户名或密码错误。";
            return Page();
        }

        HttpContext.Session.SetInt32("UserID", Convert.ToInt32(table.Rows[0]["UserID"]));
        HttpContext.Session.SetString("UserName", table.Rows[0]["UserName"].ToString() ?? string.Empty);
        return RedirectToPage("/Index");
    }
}
