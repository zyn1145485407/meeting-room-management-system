using System.Data;
using Microsoft.Data.SqlClient;

namespace MeetingRoomWinForms;

internal static class AppDb
{
    public const string ConnectionString =
        "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=MeetingRoomDB;Integrated Security=True;TrustServerCertificate=True";

    public static int CurrentUserId { get; set; }
    public static string CurrentUserName { get; set; } = string.Empty;

    public static SqlConnection OpenConnection()
    {
        var connection = new SqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public static DataTable Query(string sql, params SqlParameter[] parameters)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        using var adapter = new SqlDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public static int Execute(string sql, params SqlParameter[] parameters)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        return command.ExecuteNonQuery();
    }

    public static object? Scalar(string sql, params SqlParameter[] parameters)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        return command.ExecuteScalar();
    }
}
