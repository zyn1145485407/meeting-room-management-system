using MeetingRoomWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace MeetingRoomWeb.Pages;

public class BookingsModel : PageGuard
{
    [BindProperty] public int RoomID { get; set; }
    [BindProperty] public DateTime BookDate { get; set; } = DateTime.Today;
    [BindProperty] public string TimeSlot { get; set; } = "上午";

    public string Message { get; set; } = string.Empty;
    public List<SelectListItem> RoomOptions { get; } = [];
    public List<SelectListItem> TimeSlots { get; } =
    [
        new("上午", "上午"),
        new("下午", "下午"),
        new("全天", "全天")
    ];
    public List<BookingRow> Bookings { get; } = [];

    public IActionResult OnGet()
    {
        var redirect = RequireLogin();
        if (redirect is not null) return redirect;
        LoadAll();
        return Page();
    }

    public IActionResult OnPostAdd()
    {
        var redirect = RequireLogin();
        if (redirect is not null) return redirect;
        LoadRooms();

        if (RoomID == 0)
        {
            Message = "请先选择会议室。";
            LoadBookings();
            return Page();
        }

        if (BookDate.Date < DateTime.Today)
        {
            Message = "请选择今天或之后的日期。";
            LoadBookings();
            return Page();
        }

        if (HasConflict(RoomID, BookDate.Date, TimeSlot))
        {
            Message = "该会议室在这个日期和时间段已被预订。";
            LoadBookings();
            return Page();
        }

        AppDb.Execute(
            "INSERT INTO Booking(UserID, RoomID, BookDate, TimeSlot, Status) VALUES(@UserID,@RoomID,@BookDate,@TimeSlot,@Status)",
            new SqlParameter("@UserID", CurrentUserId),
            new SqlParameter("@RoomID", RoomID),
            new SqlParameter("@BookDate", BookDate.Date),
            new SqlParameter("@TimeSlot", TimeSlot),
            new SqlParameter("@Status", "已预订"));

        return RedirectToPage("/Bookings");
    }

    public IActionResult OnPostStatus(int bookingId, string status)
    {
        var redirect = RequireLogin();
        if (redirect is not null) return redirect;
        if (bookingId <= 0 || (status != "已取消" && status != "已完成"))
        {
            TempData["Message"] = "操作信息不完整，请重新选择预订记录。";
            return RedirectToPage("/Bookings");
        }

        AppDb.Execute(
            "UPDATE Booking SET Status=@Status WHERE BookingID=@BookingID AND Status=N'已预订'",
            new SqlParameter("@Status", status),
            new SqlParameter("@BookingID", bookingId));
        return RedirectToPage("/Bookings");
    }

    private void LoadAll()
    {
        LoadRooms();
        LoadBookings();
        Message = TempData["Message"]?.ToString() ?? Message;
    }

    private void LoadRooms()
    {
        var table = AppDb.Query("""
            SELECT r.RoomID,
                   r.RoomName + N' / ' + b.BuildingName + N' / ' + CAST(r.Capacity AS NVARCHAR(10)) + N'人' AS DisplayName
            FROM Room r
            INNER JOIN Building b ON r.BuildingID=b.BuildingID
            ORDER BY r.RoomID
            """);
        foreach (System.Data.DataRow row in table.Rows)
        {
            RoomOptions.Add(new SelectListItem(row["DisplayName"].ToString(), row["RoomID"].ToString()));
        }
        RoomID = RoomID == 0 && RoomOptions.Count > 0 ? int.Parse(RoomOptions[0].Value!) : RoomID;
    }

    private void LoadBookings()
    {
        var table = AppDb.Query("""
            SELECT bk.BookingID, u.UserName, r.RoomName, bk.BookDate, bk.TimeSlot, bk.Status
            FROM Booking bk
            INNER JOIN [User] u ON bk.UserID=u.UserID
            INNER JOIN Room r ON bk.RoomID=r.RoomID
            ORDER BY bk.BookDate DESC,
                     CASE bk.TimeSlot
                        WHEN N'上午' THEN 1
                        WHEN N'下午' THEN 2
                        WHEN N'全天' THEN 3
                        ELSE 4
                     END,
                     bk.BookingID DESC
            """);
        foreach (System.Data.DataRow row in table.Rows)
        {
            Bookings.Add(new BookingRow(
                Convert.ToInt32(row["BookingID"]),
                row["UserName"].ToString() ?? string.Empty,
                row["RoomName"].ToString() ?? string.Empty,
                Convert.ToDateTime(row["BookDate"]),
                row["TimeSlot"].ToString() ?? string.Empty,
                row["Status"].ToString() ?? string.Empty));
        }
    }

    private static bool HasConflict(int roomId, DateTime bookDate, string timeSlot)
    {
        var count = AppDb.Scalar("""
            SELECT COUNT(1)
            FROM Booking
            WHERE RoomID=@RoomID
              AND BookDate=@BookDate
              AND Status=N'已预订'
              AND (TimeSlot=N'全天' OR @TimeSlot=N'全天' OR TimeSlot=@TimeSlot)
            """,
            new SqlParameter("@RoomID", roomId),
            new SqlParameter("@BookDate", bookDate),
            new SqlParameter("@TimeSlot", timeSlot));

        return Convert.ToInt32(count) > 0;
    }

    public record BookingRow(int BookingID, string UserName, string RoomName, DateTime BookDate, string TimeSlot, string Status);
}
