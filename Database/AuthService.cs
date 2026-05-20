using System.Data;
using Microsoft.Data.SqlClient;
using BloodConnect.Data;
using BloodConnect.Models;

namespace BloodConnect.Services;

public class AuthService
{
    private readonly DataAccess _database;

    public AuthService(DataAccess database)
    {
        _database = database;
    }

    public void EnsureDefaultAdmin()
    {
        const string sql = "SELECT COUNT(1) FROM Users WHERE Role = @Role";
        var count = Convert.ToInt32(_database.ExecuteScalar(sql, new[] { new SqlParameter("@Role", Roles.Admin) }) ?? 0);

        if (count > 0)
        {
            return;
        }

        RegisterUser("System Admin", "admin@bloodconnect.com", "admin123", Roles.Admin);
    }

    public int RegisterUser(string name, string email, string password, string role)
    {
        const string existsSql = "SELECT COUNT(1) FROM Users WHERE Email = @Email";
        var exists = Convert.ToInt32(_database.ExecuteScalar(existsSql, new[] { new SqlParameter("@Email", email) }) ?? 0);

        if (exists > 0)
        {
            return -1;
        }

        const string insertSql = @"
INSERT INTO Users (Name, Email, Password, Role)
VALUES (@Name, @Email, @Password, @Role);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

        return Convert.ToInt32(_database.ExecuteScalar(
            insertSql,
            new[]
            {
                new SqlParameter("@Name", name),
                new SqlParameter("@Email", email),
                new SqlParameter("@Password", password),
                new SqlParameter("@Role", role)
            }) ?? 0);
    }

    public User? Login(string email, string password)
    {
        const string sql = @"
SELECT TOP 1 UserId, Name, Email, Password, Role
FROM Users
WHERE Email = @Email AND Password = @Password;";

        var table = _database.ExecuteQuery(
            sql,
            new[]
            {
                new SqlParameter("@Email", email),
                new SqlParameter("@Password", password)
            });

        if (table.Rows.Count == 0)
        {
            return null;
        }

        return MapUser(table.Rows[0]);
    }

    private static User MapUser(DataRow row)
    {
        return new User
        {
            UserId = Convert.ToInt32(row["UserId"]),
            Name = Convert.ToString(row["Name"]) ?? string.Empty,
            Email = Convert.ToString(row["Email"]) ?? string.Empty,
            Password = Convert.ToString(row["Password"]) ?? string.Empty,
            Role = Convert.ToString(row["Role"]) ?? string.Empty
        };
    }
}
