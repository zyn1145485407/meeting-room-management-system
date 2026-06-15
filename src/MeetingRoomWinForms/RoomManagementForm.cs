using Microsoft.Data.SqlClient;

namespace MeetingRoomWinForms;

public class RoomManagementForm : Form
{
    private readonly DataGridView _grid = Ui.Grid();
    private readonly TextBox _roomNameBox = Ui.TextBox();
    private readonly NumericUpDown _capacityBox = new() { Minimum = 1, Maximum = 10000, Font = Ui.BodyFont };
    private readonly ComboBox _buildingBox = Ui.ComboBox();
    private readonly ComboBox _typeBox = Ui.ComboBox();
    private int? _selectedRoomId;

    public RoomManagementForm()
    {
        Text = Texts.RoomManage;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(920, 560);
        MinimumSize = new Size(860, 520);
        BackColor = Ui.PageBack;

        var header = new Label
        {
            Text = Texts.RoomManage,
            Font = Ui.TitleFont,
            ForeColor = Ui.Ink,
            AutoSize = true,
            BackColor = Color.Transparent,
            Location = new Point(24, 20)
        };

        var editor = BuildEditor();
        editor.Location = new Point(24, 82);
        editor.Size = new Size(860, 146);
        editor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        var gridPanel = Ui.Card();
        gridPanel.Location = new Point(24, 248);
        gridPanel.Size = new Size(860, 300);
        gridPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        gridPanel.Padding = new Padding(18);
        gridPanel.Controls.Add(_grid);
        _grid.SelectionChanged += (_, _) => FillEditorFromSelection();

        Controls.Add(header);
        Controls.Add(editor);
        Controls.Add(gridPanel);
        Load += (_, _) => LoadAll();
    }

    private Panel BuildEditor()
    {
        var panel = Ui.Card();
        AddField(panel, Texts.RoomName, _roomNameBox, 24, 22, 220);
        AddField(panel, Texts.Capacity, _capacityBox, 296, 22, 130);
        AddField(panel, Texts.Building, _buildingBox, 476, 22, 160);
        AddField(panel, Texts.RoomType, _typeBox, 684, 22, 160);

        var addButton = Ui.PrimaryButton(Texts.Add);
        addButton.Location = new Point(24, 96);
        addButton.Width = 100;
        addButton.Click += (_, _) => AddRoom();

        var updateButton = Ui.SecondaryButton(Texts.Update);
        updateButton.Location = new Point(140, 96);
        updateButton.Width = 100;
        updateButton.Click += (_, _) => UpdateRoom();

        var deleteButton = Ui.SecondaryButton(Texts.Delete);
        deleteButton.Location = new Point(256, 96);
        deleteButton.Width = 100;
        deleteButton.Click += (_, _) => DeleteRoom();

        var clearButton = Ui.SecondaryButton(Texts.Clear);
        clearButton.Location = new Point(372, 96);
        clearButton.Width = 100;
        clearButton.Click += (_, _) => ClearEditor();

        panel.Controls.Add(addButton);
        panel.Controls.Add(updateButton);
        panel.Controls.Add(deleteButton);
        panel.Controls.Add(clearButton);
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
            _buildingBox.DataSource = AppDb.Query("SELECT BuildingID, BuildingName FROM Building ORDER BY BuildingID");
            _buildingBox.DisplayMember = "BuildingName";
            _buildingBox.ValueMember = "BuildingID";
            _typeBox.DataSource = AppDb.Query("SELECT TypeID, TypeName FROM RoomType ORDER BY TypeID");
            _typeBox.DisplayMember = "TypeName";
            _typeBox.ValueMember = "TypeID";
            RefreshRooms();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"\u52a0\u8f7d\u4f1a\u8bae\u5ba4\u6570\u636e\u5931\u8d25\uff1a{ex.Message}", Texts.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshRooms()
    {
        _grid.DataSource = AppDb.Query("""
            SELECT ROW_NUMBER() OVER (ORDER BY r.RoomID) AS RowNumber,
                   r.RoomID,
                   r.RoomName,
                   r.Capacity,
                   b.BuildingName,
                   t.TypeName,
                   r.BuildingID,
                   r.TypeID
            FROM Room r
            INNER JOIN Building b ON r.BuildingID = b.BuildingID
            INNER JOIN RoomType t ON r.TypeID = t.TypeID
            ORDER BY r.RoomID
            """);
        SetRoomHeaders();
    }

    private void SetRoomHeaders()
    {
        SetHeader("RowNumber", "\u5e8f\u53f7");
        SetHeader("RoomName", Texts.RoomName);
        SetHeader("Capacity", Texts.Capacity);
        SetHeader("BuildingName", Texts.Building);
        SetHeader("TypeName", Texts.RoomType);
        HideColumn("RoomID");
        HideColumn("BuildingID");
        HideColumn("TypeID");
        DisableColumnSorting();
        var rowNumberColumn = _grid.Columns["RowNumber"];
        if (rowNumberColumn is not null)
        {
            rowNumberColumn.FillWeight = 45;
        }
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
        if (_grid.CurrentRow?.DataBoundItem is not System.Data.DataRowView row)
        {
            return;
        }

        _selectedRoomId = Convert.ToInt32(row["RoomID"]);
        _roomNameBox.Text = row["RoomName"].ToString();
        _capacityBox.Value = Convert.ToDecimal(row["Capacity"]);
        _buildingBox.SelectedValue = Convert.ToInt32(row["BuildingID"]);
        _typeBox.SelectedValue = Convert.ToInt32(row["TypeID"]);
    }

    private bool ValidateEditor()
    {
        if (string.IsNullOrWhiteSpace(_roomNameBox.Text))
        {
            MessageBox.Show("\u8bf7\u8f93\u5165\u4f1a\u8bae\u5ba4\u540d\u79f0\u3002", Texts.Tip, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        if (_buildingBox.SelectedValue is null || _typeBox.SelectedValue is null)
        {
            MessageBox.Show("\u8bf7\u9009\u62e9\u697c\u680b\u548c\u4f1a\u8bae\u5ba4\u7c7b\u522b\u3002", Texts.Tip, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        return true;
    }

    private bool RoomNameExists(string roomName, int? exceptRoomId = null)
    {
        var count = AppDb.Scalar(
            """
            SELECT COUNT(1)
            FROM Room
            WHERE RoomName=@RoomName
              AND (@RoomID IS NULL OR RoomID<>@RoomID)
            """,
            new SqlParameter("@RoomName", roomName.Trim()),
            new SqlParameter("@RoomID", (object?)exceptRoomId ?? DBNull.Value));

        return Convert.ToInt32(count) > 0;
    }

    private static void ShowDuplicateRoomName()
    {
        MessageBox.Show(
            "\u4f1a\u8bae\u5ba4\u540d\u79f0\u5df2\u5b58\u5728\uff0c\u8bf7\u66f4\u6362\u540d\u79f0\u540e\u518d\u64cd\u4f5c\u3002",
            "\u540d\u79f0\u91cd\u590d",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    private void AddRoom()
    {
        if (!ValidateEditor())
        {
            return;
        }

        try
        {
            if (RoomNameExists(_roomNameBox.Text))
            {
                ShowDuplicateRoomName();
                return;
            }

            AppDb.Execute(
                "INSERT INTO Room(RoomName, Capacity, BuildingID, TypeID) VALUES(@RoomName, @Capacity, @BuildingID, @TypeID)",
                new SqlParameter("@RoomName", _roomNameBox.Text.Trim()),
                new SqlParameter("@Capacity", (int)_capacityBox.Value),
                new SqlParameter("@BuildingID", Convert.ToInt32(_buildingBox.SelectedValue)),
                new SqlParameter("@TypeID", Convert.ToInt32(_typeBox.SelectedValue)));
            RefreshRooms();
            ClearEditor();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"\u65b0\u589e\u5931\u8d25\uff1a{ex.Message}", Texts.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateRoom()
    {
        if (_selectedRoomId is null || !ValidateEditor())
        {
            MessageBox.Show("\u8bf7\u5148\u9009\u62e9\u8981\u4fee\u6539\u7684\u4f1a\u8bae\u5ba4\u3002", Texts.Tip, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            if (RoomNameExists(_roomNameBox.Text, _selectedRoomId.Value))
            {
                ShowDuplicateRoomName();
                return;
            }

            AppDb.Execute(
                "UPDATE Room SET RoomName=@RoomName, Capacity=@Capacity, BuildingID=@BuildingID, TypeID=@TypeID WHERE RoomID=@RoomID",
                new SqlParameter("@RoomName", _roomNameBox.Text.Trim()),
                new SqlParameter("@Capacity", (int)_capacityBox.Value),
                new SqlParameter("@BuildingID", Convert.ToInt32(_buildingBox.SelectedValue)),
                new SqlParameter("@TypeID", Convert.ToInt32(_typeBox.SelectedValue)),
                new SqlParameter("@RoomID", _selectedRoomId.Value));
            var roomId = _selectedRoomId.Value;
            RefreshRooms();
            SelectRoom(roomId);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"\u4fee\u6539\u5931\u8d25\uff1a{ex.Message}", Texts.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteRoom()
    {
        if (_selectedRoomId is null)
        {
            MessageBox.Show("\u8bf7\u5148\u9009\u62e9\u8981\u5220\u9664\u7684\u4f1a\u8bae\u5ba4\u3002", Texts.Tip, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show("\u786e\u5b9a\u5220\u9664\u8fd9\u4e2a\u4f1a\u8bae\u5ba4\u5417\uff1f\u5df2\u6709\u9884\u8ba2\u8bb0\u5f55\u65f6\u4e0d\u80fd\u5220\u9664\u3002", "\u786e\u8ba4", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            AppDb.Execute("DELETE FROM Room WHERE RoomID=@RoomID", new SqlParameter("@RoomID", _selectedRoomId.Value));
            RefreshRooms();
            ClearEditor();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"\u5220\u9664\u5931\u8d25\uff1a{ex.Message}", Texts.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearEditor()
    {
        _selectedRoomId = null;
        _roomNameBox.Clear();
        _capacityBox.Value = 1;
        if (_buildingBox.Items.Count > 0)
        {
            _buildingBox.SelectedIndex = 0;
        }
        if (_typeBox.Items.Count > 0)
        {
            _typeBox.SelectedIndex = 0;
        }
    }

    private void SelectRoom(int roomId)
    {
        foreach (DataGridViewRow gridRow in _grid.Rows)
        {
            if (gridRow.DataBoundItem is System.Data.DataRowView row && Convert.ToInt32(row["RoomID"]) == roomId)
            {
                gridRow.Selected = true;
                if (gridRow.Cells.Count > 0)
                {
                    _grid.CurrentCell = gridRow.Cells[0];
                }
                return;
            }
        }
    }
}
