namespace MeetingRoomWinForms;

internal static class Ui
{
    public static readonly Color PageBack = Color.FromArgb(238, 245, 250);
    public static readonly Color Surface = Color.White;
    public static readonly Color MutedSurface = Color.FromArgb(238, 243, 248);
    public static readonly Color Ink = Color.FromArgb(32, 41, 57);
    public static readonly Color MutedInk = Color.FromArgb(93, 107, 127);
    public static readonly Color Accent = Color.FromArgb(20, 104, 168);
    public static readonly Color AccentDark = Color.FromArgb(14, 68, 116);
    public static readonly Color Success = Color.FromArgb(30, 132, 94);
    public static readonly Color Warning = Color.FromArgb(182, 117, 30);

    public static Font HeroFont => new("Microsoft YaHei UI", 22F, FontStyle.Bold);
    public static Font TitleFont => new("Microsoft YaHei UI", 18F, FontStyle.Bold);
    public static Font HeaderFont => new("Microsoft YaHei UI", 12F, FontStyle.Bold);
    public static Font BodyFont => new("Microsoft YaHei UI", 10F);
    public static Font SmallFont => new("Microsoft YaHei UI", 9F);

    public static Button PrimaryButton(string text)
    {
        var button = new ModernButton
        {
            Text = text,
            Height = 38,
            Font = BodyFont,
            NormalBack = Color.FromArgb(20, 104, 168),
            HoverBack = Color.FromArgb(14, 76, 130),
            NormalFore = Color.White,
            Padding = new Padding(0),
            Radius = 15
        };
        return button;
    }

    public static Button SecondaryButton(string text)
    {
        var button = new ModernButton
        {
            Text = text,
            Height = 34,
            Font = BodyFont,
            NormalBack = Color.FromArgb(248, 252, 255),
            HoverBack = Color.FromArgb(232, 241, 248),
            NormalFore = Ink,
            Padding = new Padding(0),
            Radius = 14
        };
        return button;
    }

    public static Button NavButton(string text)
    {
        var button = new ModernButton
        {
            Text = text,
            Height = 46,
            Dock = DockStyle.Top,
            Font = BodyFont,
            Padding = new Padding(24, 0, 0, 0),
            NormalBack = Color.FromArgb(18, 91, 139),
            HoverBack = Color.FromArgb(25, 103, 151),
            ActiveBack = Color.FromArgb(63, 150, 198),
            NormalFore = Color.FromArgb(228, 241, 251),
            ActiveFore = Color.White,
            Radius = 0
        };
        return button;
    }

    public static TextBox TextBox(bool password = false)
    {
        return new TextBox
        {
            Height = 30,
            Font = BodyFont,
            UseSystemPasswordChar = password,
            BorderStyle = BorderStyle.FixedSingle
        };
    }

    public static ComboBox ComboBox()
    {
        return new ComboBox
        {
            Height = 30,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = BodyFont,
            IntegralHeight = false,
            DropDownHeight = 96
        };
    }

    public static Label Label(string text)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            Font = BodyFont,
            ForeColor = Ink,
            BackColor = Color.Transparent
        };
    }

    public static DataGridView Grid()
    {
        var grid = new DataGridView
        {
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToOrderColumns = false,
            AllowUserToResizeColumns = false,
            AllowUserToResizeRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.FromArgb(248, 251, 253),
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersHeight = 38,
            Dock = DockStyle.Fill,
            Font = BodyFont,
            ReadOnly = true,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            EnableHeadersVisualStyles = false,
            MultiSelect = false,
            GridColor = Color.FromArgb(215, 225, 235)
        };
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 241, 248);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
        grid.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(217, 234, 248);
        grid.DefaultCellStyle.SelectionForeColor = Ink;
        grid.RowTemplate.Height = 32;
        grid.RowsAdded += (_, _) => ResizeGridHeightToRows(grid);
        grid.RowsRemoved += (_, _) => ResizeGridHeightToRows(grid);
        grid.DataBindingComplete += (_, _) => ResizeGridHeightToRows(grid);
        return grid;
    }

    public static void ResizeGridHeightToRows(DataGridView grid)
    {
        var visibleRows = grid.Rows.Cast<DataGridViewRow>().Count(row => row.Visible && !row.IsNewRow);
        var height = grid.ColumnHeadersHeight + Math.Max(1, visibleRows) * grid.RowTemplate.Height + 4;
        grid.Height = Math.Min(height, grid.Parent?.ClientSize.Height ?? height);
    }

    public static Panel Card()
    {
        return new GlassPanel
        {
            FillColor = Color.FromArgb(248, 252, 255),
            BorderColor = Color.FromArgb(225, 236, 246),
            Padding = new Padding(18),
            Margin = new Padding(10)
        };
    }

    public static void ActivateNav(Button active, IEnumerable<Button> allButtons)
    {
        foreach (var button in allButtons)
        {
            button.Tag = null;
            button.Invalidate();
            button.ForeColor = Color.FromArgb(226, 239, 250);
        }

        active.Tag = "active";
        active.ForeColor = Color.White;
        active.Invalidate();
    }
}
