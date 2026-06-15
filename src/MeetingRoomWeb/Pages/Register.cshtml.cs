using MeetingRoomWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace MeetingRoomWeb.Pages;

public class RegisterModel : PageModel
{
    [BindProperty] public string UserName { get; set; } = string.Empty;
    [BindProperty] public string Phone { get; set; } = string.Empty;
    [BindProperty] public string Password { get; set; } = string.Empty;
    [BindProperty] public string ConfirmPassword { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        var name = UserName.Trim();
        var phone = Phone.Trim();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(Password))
        {
            Message = "用户名和密码不能为空。";
            return Page();
        }

        if (name.Length > 30)
        {
            Message = "用户名不能超过 30 个字符。";
            return Page();
        }

        if (Password.Length > 50)
        {
            Message = "密码不能超过 50 个字符。";
            return Page();
        }

        if (phone.Length > 20)
        {
            Message = "联系电话不能超过 20 个字符。";
            return Page();
        }

        if (Password != ConfirmPassword)
        {
            Message = "两次输入的密码不一致。";
            return Page();
        }

        var exists = Convert.ToInt32(AppDb.Scalar(
            "SELECT COUNT(1) FROM [User] WHERE UserName=@UserName",
            new SqlParameter("@UserName", name)));

        if (exists > 0)
        {
            Message = "用户名已存在，请换一个用户名。";
            return Page();
        }

        AppDb.Execute(
            "INSERT INTO [User](UserName, [Password], Phone) VALUES(@UserName,@Password,@Phone)",
            new SqlParameter("@UserName", name),
            new SqlParameter("@Password", Password),
            new SqlParameter("@Phone", string.IsNullOrWhiteSpace(phone) ? DBNull.Value : phone));

        TempData["RegisterSuccess"] = "注册成功，请登录。";
        return RedirectToPage("/Login");
    }
}
