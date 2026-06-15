using MeetingRoomWeb.Data;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomWeb.Pages;

public class IndexModel : PageGuard
{
    public int UserCount { get; set; }
    public int BuildingCount { get; set; }
    public int RoomCount { get; set; }
    public int BookingCount { get; set; }
    public List<BookingRow> RecentBookings { get; } = [];

    public IActionResult OnGet()
    {
        var redirect = RequireLogin();
        if (redirect is not null)
        {
            return redirect;
        }

        UserCount = Count("[User]");
        BuildingCount = Count("Building");
        RoomCount = Count("Room");
        BookingCount = Count("Booking");

        var table = AppDb.Query("""
            SELECT TOP 8 u.UserName, r.RoomName, bk.BookDate, bk.TimeSlot, bk.Status
            FROM Booking bk
            INNER JOIN [User] u ON bk.UserID = u.UserID
            INNER JOIN Room r ON bk.RoomID = r.RoomID
            ORDER BY bk.BookDate DESC, bk.BookingID DESC
            """);

        foreach (System.Data.DataRow row in table.Rows)
        {
            RecentBookings.Add(new BookingRow(
                row["UserName"].ToString() ?? string.Empty,
                row["RoomName"].ToString() ?? string.Empty,
                Convert.ToDateTime(row["BookDate"]),
                row["TimeSlot"].ToString() ?? string.Empty,
                row["Status"].ToString() ?? string.Empty));
        }

        return Page();
    }

    private static int Count(string tableName)
    {
        return Convert.ToInt32(AppDb.Scalar($"SELECT COUNT(*) FROM {tableName}"));
    }

    public record BookingRow(string UserName, string RoomName, DateTime BookDate, string TimeSlot, string Status);
}
