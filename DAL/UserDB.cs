using System.Data.Common;
using Model;
using MySql.Data.MySqlClient;

namespace DAL;

// Data access for Users (and Roles). The only place in the solution with SQL about users.
// Every value from outside is a parameter, and every call is asynchronous.
public class UserDB : BaseDB
{
    public UserDB(string connectionString) : base(connectionString)
    {
    }

    private const string SelectUser =
        "SELECT u.UserID, u.UserName, u.FullName, u.Email, u.JoinDate, r.RoleName " +
        "FROM Users u INNER JOIN Roles r ON u.RoleID = r.RoleID ";

    // Turns the current row into a User. The password is never read.
    private User ReadUser(DbDataReader reader)
    {
        User user = new User();
        user.Id = (int)reader["UserID"];
        user.UserName = (string)reader["UserName"];
        user.FullName = (string)reader["FullName"];
        user.Email = (string)reader["Email"];
        user.JoinDate = (DateTime)reader["JoinDate"];
        user.RoleName = (string)reader["RoleName"];
        return user;
    }

    // Q2: is the user name (or email) already taken?
    public async Task<bool> ExistsAsync(string column, string value)
    {
        using MySqlConnection connection = await OpenConnectionAsync();
        string sql = "SELECT COUNT(*) FROM Users WHERE " + GetSafeColumn(column) + " = @value";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@value", value);
        long count = Convert.ToInt64(await command.ExecuteScalarAsync());
        return count > 0;
    }

    // Q3 (subquery): a new user always starts as a Student
    public async Task AddAsync(User user)
    {
        using MySqlConnection connection = await OpenConnectionAsync();
        string sql = "INSERT INTO Users (UserName, FullName, Email, Password, RoleID, JoinDate) " +
                     "VALUES (@userName, @fullName, @email, @password, " +
                     "(SELECT RoleID FROM Roles WHERE RoleName = 'Student'), CURDATE())";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@userName", user.UserName);
        command.Parameters.AddWithValue("@fullName", user.FullName.Trim());
        command.Parameters.AddWithValue("@email", user.Email);
        command.Parameters.AddWithValue("@password", user.Password);
        await command.ExecuteNonQueryAsync();
        user.Id = (int)command.LastInsertedId;
        user.RoleName = "Student";
        user.JoinDate = DateTime.Today;
    }

    // A column name can't be a parameter, so it comes only from this closed list
    private string GetSafeColumn(string column)
    {
        if (column == "Email")
        {
            return "Email";
        }
        return "UserName";
    }
}
