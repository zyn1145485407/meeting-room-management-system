namespace MeetingRoomWinForms;

public class MainForm : Form
{
    private readonly Panel _contentHost = new() { Dock = DockStyle.Fill, BackColor = Ui.PageBack };
    private readonly List<Button> _navButtons = [];
    private Form? _currentPage;

    public MainForm()
    {
        Text = $"{Texts.AppTitle} - {Texts.Main}";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1180, 720);
        MinimumSize = new Size(980, 620);
        BackColor = Ui.PageBack;

        var sidebar = BuildSidebar();
        var topbar = BuildTopbar();
        var workspace = new GradientPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(26),
            ColorTop = Color.FromArgb(231, 242, 250),
            ColorBottom = Color.FromArgb(247, 250, 253)
        };
        workspace.Controls.Add(_contentHost);

        var mainArea = new GradientPanel
        {
            Dock = DockStyle.Fill,
            ColorTop = Color.FromArgb(231, 242, 250),
            ColorBottom = Color.FromArgb(247, 250, 253)
        };
        mainArea.Controls.Add(workspace);
        mainArea.Controls.Add(topbar);

        Controls.Add(mainArea);
        Controls.Add(sidebar);

        Load += (_, _) => Navigate(new DashboardForm(), _navButtons[0]);
    }

    private Panel BuildSidebar()
    {
        var sidebar = new GradientPanel
        {
            Dock = DockStyle.Left,
            Width = 220,
            ColorTop = Color.FromArgb(18, 91, 139),
            ColorBottom = Color.FromArgb(18, 91, 139)
        };

        var brand = new Panel
        {
            Dock = DockStyle.Top,
            Height = 118,
            BackColor = Color.Transparent
        };
        var title = new Label
        {
            Text = Texts.AppTitle,
            ForeColor = Color.White,
            Font = Ui.HeaderFont,
            AutoSize = false,
            BackColor = Color.FromArgb(18, 91, 139),
            TextAlign = ContentAlignment.MiddleLeft,
            Location = new Point(22, 28),
            Size = new Size(190, 34)
        };
        var subtitle = new Label
        {
            Text = "\u8d44\u6e90\u8c03\u5ea6\u4e0e\u9884\u8ba2",
            ForeColor = Color.FromArgb(191, 218, 239),
            Font = Ui.SmallFont,
            AutoSize = false,
            BackColor = Color.FromArgb(18, 91, 139),
            TextAlign = ContentAlignment.MiddleLeft,
            Location = new Point(24, 64),
            Size = new Size(180, 24)
        };
        brand.Controls.Add(title);
        brand.Controls.Add(subtitle);

        var dashboardButton = AddNav("\u9996\u9875");
        dashboardButton.Click += (_, _) => Navigate(new DashboardForm(), dashboardButton);

        var roomButton = AddNav(Texts.RoomManage);
        roomButton.Click += (_, _) => Navigate(new RoomManagementForm(), roomButton);

        var bookingButton = AddNav(Texts.RoomBooking);
        bookingButton.Click += (_, _) => Navigate(new BookingForm(), bookingButton);

        var exitButton = Ui.NavButton("\u9000\u51fa\u7cfb\u7edf");
        exitButton.Dock = DockStyle.Bottom;
        exitButton.Click += (_, _) => Close();

        sidebar.Controls.Add(exitButton);
        sidebar.Controls.Add(bookingButton);
        sidebar.Controls.Add(roomButton);
        sidebar.Controls.Add(dashboardButton);
        sidebar.Controls.Add(brand);
        return sidebar;
    }

    private Button AddNav(string text)
    {
        var button = Ui.NavButton(text);
        _navButtons.Add(button);
        return button;
    }

    private Panel BuildTopbar()
    {
        var topbar = new GlassPanel
        {
            Dock = DockStyle.Top,
            Height = 72,
            Margin = new Padding(0),
            Padding = new Padding(0),
            Radius = 0,
            FillColor = Color.FromArgb(248, 252, 255),
            BorderColor = Color.FromArgb(224, 236, 246)
        };

        var title = new Label
        {
            Text = "\u4f1a\u8bae\u5ba4\u7ba1\u7406\u5de5\u4f5c\u53f0",
            Font = Ui.TitleFont,
            ForeColor = Ui.Ink,
            AutoSize = true,
            BackColor = Color.Transparent,
            Location = new Point(26, 18)
        };
        var user = new Label
        {
            Text = $"{Texts.CurrentUser}\uff1a{AppDb.CurrentUserName}",
            Font = Ui.BodyFont,
            ForeColor = Ui.MutedInk,
            AutoSize = true,
            BackColor = Color.Transparent,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(760, 25)
        };
        topbar.Controls.Add(title);
        topbar.Controls.Add(user);
        topbar.Resize += (_, _) => user.Left = Math.Max(26, topbar.Width - user.Width - 28);
        return topbar;
    }

    private void Navigate(Form page, Button activeButton)
    {
        Ui.ActivateNav(activeButton, _navButtons);

        _currentPage?.Close();
        _contentHost.Controls.Clear();

        page.TopLevel = false;
        page.FormBorderStyle = FormBorderStyle.None;
        page.Dock = DockStyle.Fill;

        _contentHost.Controls.Add(page);
        page.Show();
        page.BringToFront();
        _currentPage = page;
    }
}
