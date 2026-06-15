namespace MeetingRoomWinForms;

public class DashboardForm : Form
{
    private readonly TableLayoutPanel _stats = new()
    {
        Dock = DockStyle.Fill,
        BackColor = Ui.PageBack,
        ColumnCount = 4,
        RowCount = 1,
        Margin = new Padding(0)
    };
    private readonly DataGridView _recentGrid = Ui.Grid();

    public DashboardForm()
    {
        Text = "\u9996\u9875";
        BackColor = Ui.PageBack;
        FormBorderStyle = FormBorderStyle.None;

        for (var i = 0; i < 4; i++)
        {
            _stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        }
        _stats.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Ui.PageBack,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(0),
            Margin = new Padding(0)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 122));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        root.Controls.Add(BuildHero(), 0, 0);
        root.Controls.Add(_stats, 0, 1);
        root.Controls.Add(BuildRecent(), 0, 2);
        Controls.Add(root);

        Load += (_, _) => RefreshDashboard();
    }

    private static Panel PlainPanel()
    {
        return new Panel
        {
            BackColor = Color.FromArgb(248, 252, 255),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 14),
            Padding = new Padding(28, 20, 28, 20)
        };
    }

    private Control BuildHero()
    {
        var hero = new Panel
        {
            BackColor = Ui.PageBack,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(28, 14, 28, 8)
        };

        var title = new Label
        {
            Text = "\u4eca\u65e5\u603b\u89c8",
            Font = Ui.HeroFont,
            ForeColor = Ui.Ink,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft,
            Location = new Point(28, 14),
            Size = new Size(900, 54),
            BackColor = hero.BackColor
        };

        hero.Controls.Add(title);
        hero.Resize += (_, _) =>
        {
            title.Width = Math.Max(300, hero.Width - 56);
        };
        return hero;
    }

    private Control BuildRecent()
    {
        var card = PlainPanel();
        card.Margin = new Padding(0);
        card.Padding = new Padding(22, 54, 22, 22);

        var title = new Label
        {
            Text = "\u6700\u8fd1\u9884\u8ba2",
            Font = Ui.HeaderFont,
            ForeColor = Ui.Ink,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft,
            Location = new Point(22, 18),
            Size = new Size(260, 28),
            BackColor = card.BackColor
        };

        card.Controls.Add(_recentGrid);
        card.Controls.Add(title);
        title.BringToFront();
        return card;
    }

    public void RefreshDashboard()
    {
        try
        {
            _stats.Controls.Clear();
            AddStat(0, "\u7528\u6237", Count("[User]"), Ui.Accent);
            AddStat(1, "\u697c\u680b", Count("Building"), Ui.Success);
            AddStat(2, "\u4f1a\u8bae\u5ba4", Count("Room"), Color.FromArgb(98, 91, 190));
            AddStat(3, "\u9884\u8ba2", Count("Booking"), Ui.Warning);

            _recentGrid.DataSource = AppDb.Query("""
                SELECT TOP 8
                       ROW_NUMBER() OVER (ORDER BY bk.BookDate DESC, bk.BookingID DESC) AS RowNumber,
                       u.UserName,
                       r.RoomName,
                       bk.BookDate,
                       bk.TimeSlot,
                       bk.Status
                FROM Booking bk
                INNER JOIN [User] u ON bk.UserID = u.UserID
                INNER JOIN Room r ON bk.RoomID = r.RoomID
                ORDER BY bk.BookDate DESC, bk.BookingID DESC
                """);
            SetHeader("RowNumber", "\u5e8f\u53f7");
            SetHeader("UserName", "\u7528\u6237");
            SetHeader("RoomName", Texts.RoomName);
            SetHeader("BookDate", Texts.BookDate);
            SetHeader("TimeSlot", Texts.TimeSlot);
            SetHeader("Status", Texts.Status);
            DisableColumnSorting();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"\u52a0\u8f7d\u9996\u9875\u6570\u636e\u5931\u8d25\uff1a{ex.Message}", Texts.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static int Count(string table)
    {
        return Convert.ToInt32(AppDb.Scalar($"SELECT COUNT(*) FROM {table}"));
    }

    private void AddStat(int column, string title, int value, Color accent)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(248, 252, 255),
            Margin = new Padding(column == 0 ? 0 : 8, 0, column == 3 ? 0 : 8, 14),
            Padding = new Padding(22)
        };

        var bar = new Panel
        {
            BackColor = accent,
            Dock = DockStyle.Left,
            Width = 6
        };
        var number = new Label
        {
            Text = value.ToString(),
            Font = new Font("Microsoft YaHei UI", 22F, FontStyle.Bold),
            ForeColor = Ui.Ink,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = card.BackColor,
            Location = new Point(28, 14),
            Size = new Size(120, 44)
        };
        var caption = new Label
        {
            Text = title,
            Font = Ui.BodyFont,
            ForeColor = Ui.MutedInk,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = card.BackColor,
            Location = new Point(30, 66),
            Size = new Size(160, 24)
        };

        card.Controls.Add(number);
        card.Controls.Add(caption);
        card.Controls.Add(bar);
        _stats.Controls.Add(card, column, 0);
    }

    private void SetHeader(string name, string text)
    {
        var column = _recentGrid.Columns[name];
        if (column is not null)
        {
            column.HeaderText = text;
        }
    }

    private void DisableColumnSorting()
    {
        foreach (DataGridViewColumn column in _recentGrid.Columns)
        {
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
        }
    }
}
