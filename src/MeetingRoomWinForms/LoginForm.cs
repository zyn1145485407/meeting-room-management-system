using Microsoft.Data.SqlClient;

namespace MeetingRoomWinForms;

public class LoginForm : Form
{
    private readonly TextBox _userNameBox = Ui.TextBox();
    private readonly TextBox _passwordBox = Ui.TextBox(password: true);

    public LoginForm()
    {
        Text = $"{Texts.AppTitle} - {Texts.Login}";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(640, 430);
        BackColor = Ui.PageBack;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var title = new Label
        {
            Text = Texts.AppTitle,
            Font = Ui.HeroFont,
            ForeColor = Ui.Ink,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(80, 54),
            Size = new Size(480, 54)
        };

        var panel = Ui.Card();
        panel.Location = new Point(122, 132);
        panel.Size = new Size(396, 210);
        panel.Padding = new Padding(28);

        AddField(panel, Texts.UserName, _userNameBox, 34, 28);
        AddField(panel, Texts.Password, _passwordBox, 34, 86);

        var loginButton = Ui.PrimaryButton(Texts.Login);
        loginButton.Location = new Point(34, 148);
        loginButton.Width = 328;
        loginButton.Height = 42;
        loginButton.Click += (_, _) => Login();
        panel.Controls.Add(loginButton);

        AcceptButton = loginButton;
        Controls.Add(title);
        Controls.Add(panel);
    }

    private static void AddField(Control parent, string label, TextBox input, int x, int y)
    {
        var labelControl = Ui.Label(label);
        labelControl.Location = new Point(x, y + 4);
        input.Location = new Point(x + 82, y);
        input.Width = 246;
        input.Height = 32;
        parent.Controls.Add(labelControl);
        parent.Controls.Add(input);
    }

    private void Login()
    {
        var userName = _userNameBox.Text.Trim();
        var password = _passwordBox.Text;

        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("\u8bf7\u8f93\u5165\u7528\u6237\u540d\u548c\u5bc6\u7801\u3002", Texts.Tip, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            var table = AppDb.Query(
                "SELECT UserID, UserName FROM [User] WHERE UserName=@UserName AND Password=@Password",
                new SqlParameter("@UserName", userName),
                new SqlParameter("@Password", password));

            if (table.Rows.Count == 0)
            {
                MessageBox.Show("\u7528\u6237\u540d\u6216\u5bc6\u7801\u9519\u8bef\u3002", Texts.LoginFailed, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AppDb.CurrentUserId = Convert.ToInt32(table.Rows[0]["UserID"]);
            AppDb.CurrentUserName = table.Rows[0]["UserName"].ToString() ?? string.Empty;

            Hide();
            using var mainForm = new MainForm();
            mainForm.ShowDialog();
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"\u8fde\u63a5\u6570\u636e\u5e93\u5931\u8d25\uff1a{ex.Message}", Texts.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
