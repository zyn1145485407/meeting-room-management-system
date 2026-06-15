# MeetingRoomWinForms

WinForms meeting room management system for the `MeetingRoomDB` database.

## Screens

- Login
- Main menu
- Room management
- Room booking

## How to run

1. Open `MeetingRoomWinForms.csproj` in Visual Studio.
2. Make sure SQL Server already has the `MeetingRoomDB` database and sample data.
3. Check `AppDb.cs` and update `ConnectionString` if your SQL Server name is different.
4. Run the project.

Default account:

```text
UserName: admin
Password: 123456
```

Default connection string:

```text
Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MeetingRoomDB;Integrated Security=True;TrustServerCertificate=True
```

For SQL Server Express, try:

```text
Data Source=localhost\SQLEXPRESS;Initial Catalog=MeetingRoomDB;Integrated Security=True;TrustServerCertificate=True
```

Note: the SQL script in the prompt creates foreign keys inside `CREATE TABLE`, then adds the same foreign keys again with `ALTER TABLE`. Keep one version only when running the script from scratch.
