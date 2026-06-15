using MeetingRoomWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace MeetingRoomWeb.Pages;

public class RoomsModel : PageGuard
{
    [BindProperty] public int? RoomID { get; set; }
    [BindProperty] public string RoomName { get; set; } = string.Empty;
    [BindProperty] public int Capacity { get; set; } = 1;
    [BindProperty] public int BuildingID { get; set; }
    [BindProperty] public int TypeID { get; set; }
    [BindProperty] public string NewBuildingName { get; set; } = string.Empty;
    [BindProperty] public string NewTypeName { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
    public List<SelectListItem> Buildings { get; } = [];
    public List<SelectListItem> RoomTypes { get; } = [];
    public List<RoomRow> Rooms { get; } = [];

    public IActionResult OnGet(int? id)
    {
        var redirect = RequireLogin();
        if (redirect is not null) return redirect;
        LoadLookups();
        LoadRooms();
        if (id is not null) LoadRoom(id.Value);
        return Page();
    }

    public IActionResult OnPostSave()
    {
        var redirect = RequireLogin();
        if (redirect is not null) return redirect;
        LoadLookups();

        RoomName = RoomName?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(RoomName))
        {
            Message = "请输入会议室名称。";
            LoadRooms();
            return Page();
        }

        if (RoomNameExists(RoomName, RoomID))
        {
            Message = "会议室名称已存在，请更换名称。";
            LoadRooms();
            return Page();
        }

        if (RoomID is null)
        {
            AppDb.Execute(
                "INSERT INTO Room(RoomName, Capacity, BuildingID, TypeID) VALUES(@RoomName,@Capacity,@BuildingID,@TypeID)",
                new SqlParameter("@RoomName", RoomName.Trim()),
                new SqlParameter("@Capacity", Capacity),
                new SqlParameter("@BuildingID", BuildingID),
                new SqlParameter("@TypeID", TypeID));
        }
        else
        {
            AppDb.Execute(
                "UPDATE Room SET RoomName=@RoomName, Capacity=@Capacity, BuildingID=@BuildingID, TypeID=@TypeID WHERE RoomID=@RoomID",
                new SqlParameter("@RoomName", RoomName.Trim()),
                new SqlParameter("@Capacity", Capacity),
                new SqlParameter("@BuildingID", BuildingID),
                new SqlParameter("@TypeID", TypeID),
                new SqlParameter("@RoomID", RoomID.Value));
        }

        return RedirectToPage("/Rooms");
    }

    public IActionResult OnPostAddBuilding()
    {
        var redirect = RequireLogin();
        if (redirect is not null) return redirect;
        var name = (NewBuildingName ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Message"] = "请输入楼栋名称。";
            return RedirectToPage("/Rooms");
        }

        if (NameExists("Building", "BuildingName", name))
        {
            TempData["Message"] = "楼栋名称已存在，请更换名称。";
            return RedirectToPage("/Rooms");
        }

        AppDb.Execute("INSERT INTO Building(BuildingName) VALUES(@Name)", new SqlParameter("@Name", name));
        TempData["Message"] = "楼栋添加成功。";
        return RedirectToPage("/Rooms");
    }

    public IActionResult OnPostAddRoomType()
    {
        var redirect = RequireLogin();
        if (redirect is not null) return redirect;
        var name = (NewTypeName ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Message"] = "请输入会议室类别名称。";
            return RedirectToPage("/Rooms");
        }

        if (NameExists("RoomType", "TypeName", name))
        {
            TempData["Message"] = "会议室类别已存在，请更换名称。";
            return RedirectToPage("/Rooms");
        }

        AppDb.Execute("INSERT INTO RoomType(TypeName) VALUES(@Name)", new SqlParameter("@Name", name));
        TempData["Message"] = "会议室类别添加成功。";
        return RedirectToPage("/Rooms");
    }

    public IActionResult OnPostDelete(int id)
    {
        var redirect = RequireLogin();
        if (redirect is not null) return redirect;
        try
        {
            AppDb.Execute("DELETE FROM Room WHERE RoomID=@RoomID", new SqlParameter("@RoomID", id));
        }
        catch
        {
            TempData["Message"] = "该会议室已有预订记录，不能删除。";
        }
        return RedirectToPage("/Rooms");
    }

    private void LoadLookups()
    {
        foreach (System.Data.DataRow row in AppDb.Query("SELECT BuildingID, BuildingName FROM Building ORDER BY BuildingID").Rows)
        {
            Buildings.Add(new SelectListItem(row["BuildingName"].ToString(), row["BuildingID"].ToString()));
        }
        foreach (System.Data.DataRow row in AppDb.Query("SELECT TypeID, TypeName FROM RoomType ORDER BY TypeID").Rows)
        {
            RoomTypes.Add(new SelectListItem(row["TypeName"].ToString(), row["TypeID"].ToString()));
        }
        BuildingID = BuildingID == 0 && Buildings.Count > 0 ? int.Parse(Buildings[0].Value!) : BuildingID;
        TypeID = TypeID == 0 && RoomTypes.Count > 0 ? int.Parse(RoomTypes[0].Value!) : TypeID;
        Message = TempData["Message"]?.ToString() ?? Message;
    }

    private void LoadRooms()
    {
        var table = AppDb.Query("""
            SELECT r.RoomID, r.RoomName, r.Capacity, b.BuildingName, t.TypeName
            FROM Room r
            INNER JOIN Building b ON r.BuildingID=b.BuildingID
            INNER JOIN RoomType t ON r.TypeID=t.TypeID
            ORDER BY r.RoomID
            """);
        foreach (System.Data.DataRow row in table.Rows)
        {
            Rooms.Add(new RoomRow(
                Convert.ToInt32(row["RoomID"]),
                row["RoomName"].ToString() ?? string.Empty,
                Convert.ToInt32(row["Capacity"]),
                row["BuildingName"].ToString() ?? string.Empty,
                row["TypeName"].ToString() ?? string.Empty));
        }
    }

    private void LoadRoom(int id)
    {
        var table = AppDb.Query("SELECT * FROM Room WHERE RoomID=@RoomID", new SqlParameter("@RoomID", id));
        if (table.Rows.Count == 0) return;
        var row = table.Rows[0];
        RoomID = id;
        RoomName = row["RoomName"].ToString() ?? string.Empty;
        Capacity = Convert.ToInt32(row["Capacity"]);
        BuildingID = Convert.ToInt32(row["BuildingID"]);
        TypeID = Convert.ToInt32(row["TypeID"]);
    }

    private static bool RoomNameExists(string roomName, int? exceptId)
    {
        var count = AppDb.Scalar(
            "SELECT COUNT(1) FROM Room WHERE RoomName=@RoomName AND (@RoomID IS NULL OR RoomID<>@RoomID)",
            new SqlParameter("@RoomName", roomName.Trim()),
            new SqlParameter("@RoomID", (object?)exceptId ?? DBNull.Value));
        return Convert.ToInt32(count) > 0;
    }

    private static bool NameExists(string tableName, string columnName, string name)
    {
        var sql = $"SELECT COUNT(1) FROM {tableName} WHERE {columnName}=@Name";
        return Convert.ToInt32(AppDb.Scalar(sql, new SqlParameter("@Name", name))) > 0;
    }

    public record RoomRow(int RoomID, string RoomName, int Capacity, string BuildingName, string TypeName);
}
