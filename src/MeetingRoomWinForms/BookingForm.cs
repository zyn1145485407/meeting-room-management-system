using System.Data;
using Microsoft.Data.SqlClient;

namespace MeetingRoomWinForms;

public class BookingForm : Form
{
    private readonly DataGridView _grid = Ui.Grid();
    private readonly ComboBox _roomBox = Ui.ComboBox();
    private readonly DateTimePicker _datePicker = new() { Format = DateTimePickerFormat.Short, Font = Ui.BodyFont };
    private readonly ComboBox _slotBox = Ui.ComboBox();
    private int? _selectedBookingId;
    private bool _bindingGrid;

    public BookingForm()
    {
        Text = Texts.RoomBooking;
        BackColor = Ui.PageBack;
        FormBorderStyle = FormBorderStyle.None;

        _slotBox.Items.AddRange(new object[] { Texts.Morning, Texts.Afternoon, Texts.FullDay });
        _slotBox.SelectedIndex = 0;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Ui.PageBack,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(24, 36, 24, 24)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 188));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var header = new Label
        {
            Text = Texts.RoomBooking,
            Font = Ui.TitleFont,
            ForeColor = Ui.Ink,
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Ui.PageBack
        };

        root.Controls.Add(header, 0, 0);
        root.Controls.Add(BuildEditor(), 0, 1);
        root.Controls.Add(BuildGridPanel(), 0, 2);
        Controls.Add(root);

        Load += (_, _) => LoadAll();
        _datePicker.ValueChanged += (_, _) => RefreshBookings();
        _grid.SelectionChanged += (_, _) => FillEditorFromSelection();
        _grid.DataError += (_, e) =>
        {
            e.ThrowException = false;
            e.Cancel = true;
        };
    }

    private Panel BuildEditor()
    {
        var panel = Ui.Card();
        panel.Dock = DockStyle.Fill;
        panel.Margin = new Padding(0, 0, 0, 34);
        panel.Padding = new Padding(22);

        AddField(panel, Texts.RoomName, _roomBox, 24, 24, 390);
        _roomBox.DropDownWidth = 460;
        AddField(panel, Texts.BookDate, _datePicker, 456, 24, 160);
        AddField(panel, Texts.TimeSlot, _slotBox, 656, 24, 140);

        var addButton = Ui.PrimaryButton("\u65b0\u589e\u9884\u8ba2");
        addButton.Location = new Point(24, 92);
        addButton.Width = 120;
        addButton.Click += (_, _) => AddBooking();

        var cancelButton = Ui.SecondaryButton("\u53d6\u6d88\u9884\u8ba2");
        cancelButton.Location = new Point(164, 92);
        cancelButton.Width = 120;
        cancelButton.Click += (_, _) => UpdateStatus(Texts.Canceled);

        var finishButton = Ui.SecondaryButton("\u5b8c\u6210\u9884\u8ba2");
        finishButton.Location = new Point(304, 92);
        finishButton.Width = 120;
        finishButton.Click += (_, _) => UpdateStatus(Texts.Finished);

        var refreshButton = Ui.SecondaryButton(Texts.Refresh);
        refreshButton.Location = new Point(444, 92);
        refreshButton.Width = 100;
        refreshButton.Click += (_, _) => RefreshBookings();

        panel.Controls.Add(addButton);
        panel.Controls.Add(cancelButton);
        panel.Controls.Add(finishButton);
        panel.Controls.Add(refreshButton);
        return panel;
    }

    private Panel BuildGridPanel()
    {
        var panel = Ui.Card();
        panel.Dock = DockStyle.Fill;
        panel.Margin = new Padding(0);
        panel.Padding = new Padding(18);
        panel.Controls.Add(_grid);
        return panel;
    }

    private static void AddField(Control parent, string label, Control input, int x, int y, int width)
    {
        var labelControl = Ui.Label(label);
        labelControl.Location = new Point(x, y);
        input.Location = new Point(x, y + 28);
        input.Width = width;
        parent.Controls.Add(labelControl);
        parent.Controls.Add(input);
    }

    private void LoadAll()
    {
        try
        {
            _roomBox.DataSource = AppDb.Query("""
                SELECT r.RoomID,
                       r.RoomName + ' / ' + b.BuildingName + ' / ' + CAST(r.Capacity AS VARCHAR(10)) AS RoomDisplay
                FROM Room r
                INNER JOIN Building b ON r.BuildingID = b.BuildingID
                ORDER BY r.RoomID
                """);
            _roomBox.DisplayMember = "RoomDisplay";
            _roomBox.ValueMember = "RoomID";
            RefreshBookings();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"\u52a0\u8f7d\u9884\u8ba2\u6570\u636e\u5931\u8d25\uff1a{ex.Message}", Texts.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshBookings()
    {
        _bindingGrid = true;
        try
        {
            _grid.CurrentCell = null;
            _grid.DataSource = AppDb.Query("""
                SELECT ROW_NUMBER() OVER (
                           ORDER BY bk.BookDate DESC,
                                    CASE bk.TimeSlot
                                        WHEN N'上午' THEN 1
                                        WHEN N'下午' THEN 2
                                        WHEN N'全天' THEN 3
                                        ELSE 4
                                    END,
                                    bk.BookingID DESC
                       ) AS RowNumber,
                       bk.BookingID,
                       u.UserName,
                       r.RoomName,
                       bk.BookDate,
                       bk.TimeSlot,
                       bk.Status,
                       bk.RoomID
                FROM Booking bk
                INNER JOIN [User] u ON bk.UserID = u.UserID
                INNER JOIN Room r ON bk.RoomID = r.RoomID
                ORDER BY bk.BookDate DESC,
                         CASE bk.TimeSlot
                            WHEN N'上午' THEN 1
                            WHEN N'下午' THEN 2
                            WHEN N'全天' THEN 3
                            ELSE 4
                         END,
                         bk.BookingID DESC
            """);
            SetBookingHeaders();
            _grid.ClearSelection();
        }
        finally
        {
            _bindingGrid = false;
        }
    }

    private void SetBookingHeaders()
    {
        SetHeader("RowNumber", "\u5e8f\u53f7");
        SetHeader("UserName", Texts.BookingUser);
        SetHeader("RoomName", Texts.RoomName);
        SetHeader("BookDate", Texts.BookDate);
        SetHeader("TimeSlot", Texts.TimeSlot);
        SetHeader("Status", Texts.Status);
        HideColumn("BookingID");
        HideColumn("RoomID");
        var rowNumberColumn = _grid.Columns["RowNumber"];
        if (rowNumberColumn is not null)
        {
            rowNumberColumn.FillWeight = 45;
        }
        DisableColumnSorting();
    }

    private void SetHeader(string name, string text)
    {
        var column = _grid.Columns[name];
        if (column is not null)
        {
            column.HeaderText = text;
        }
    }

    private void HideColumn(string name)
    {
        var column = _grid.Columns[name];
        if (column is not null)
        {
            column.Visible = false;
        }
    }

    private void DisableColumnSorting()
    {
        foreach (DataGridViewColumn column in _grid.Columns)
        {
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
        }
    }

    private void FillEditorFromSelection()
    {
        if (_bindingGrid || _grid.CurrentRow?.DataBoundItem is not DataRowView row)
        {
            return;
        }

        _selectedBookingId = Convert.ToInt32(row["BookingID"]);
        _roomBox.SelectedValue = Convert.ToInt32(row["RoomID"]);
        _datePicker.Value = Convert.ToDateTime(row["BookDate"]);
        _slotBox.SelectedItem = row["TimeSlot"].ToString();
    }

    private void AddBooking()
    {
        if (_roomBox.SelectedValue is null)
        {
            MessageBox.Show("\u8bf7\u5148\u9009\u62e9\u4f1a\u8bae\u5ba4\u3002", Texts.Tip, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var roomId = Convert.ToInt32(_roomBox.SelectedValue);
        var bookDate = _datePicker.Value.Date;
        var timeSlot = _slotBox.Text;

        try
        {
            if (HasConflict(roomId, bookDate, timeSlot))
            {
                MessageBox.Show("\u8be5\u4f1a\u8bae\u5ba4\u5728\u8fd9\u4e2a\u65e5\u671f\u548c\u65f6\u95f4\u6bb5\u5df2\u88ab\u9884\u8ba2\u3002", "\u9884\u8ba2\u51b2\u7a81", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AppDb.Execute(
                "INSERT INTO Booking(UserID, RoomID, BookDate, TimeSlot, Status) VALUES(@UserID, @RoomID, @BookDate, @TimeSlot, @Status)",
                new SqlParameter("@UserID", AppDb.CurrentUserId),
                new SqlParameter("@RoomID", roomId),
                new SqlParameter("@BookDate", bookDate),
                new SqlParameter("@TimeSlot", timeSlot),
                new SqlParameter("@Status", Texts.Booked));
            RefreshBookings();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"\u9884\u8ba2\u5931\u8d25\uff1a{ex.Message}", Texts.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static bool HasConflict(int roomId, DateTime bookDate, string timeSlot)
    {
        var count = AppDb.Scalar("""
            SELECT COUNT(1)
            FROM Booking
            WHERE RoomID=@RoomID
              AND BookDate=@BookDate
              AND Status=@Status
              AND (TimeSlot=@FullDay OR @TimeSlot=@FullDay OR TimeSlot=@TimeSlot)
            """,
            new SqlParameter("@RoomID", roomId),
            new SqlParameter("@BookDate", bookDate),
            new SqlParameter("@Status", Texts.Booked),
            new SqlParameter("@FullDay", Texts.FullDay),
            new SqlParameter("@TimeSlot", timeSlot));

        return Convert.ToInt32(count) > 0;
    }

    private void UpdateStatus(string status)
    {
        if (_selectedBookingId is null)
        {
            MessageBox.Show("\u8bf7\u5148\u9009\u62e9\u4e00\u6761\u9884\u8ba2\u8bb0\u5f55\u3002", Texts.Tip, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            AppDb.Execute(
                "UPDATE Booking SET Status=@Status WHERE BookingID=@BookingID",
                new SqlParameter("@Status", status),
                new SqlParameter("@BookingID", _selectedBookingId.Value));
            RefreshBookings();
            _selectedBookingId = null;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"\u66f4\u65b0\u72b6\u6001\u5931\u8d25\uff1a{ex.Message}", Texts.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
