using System.Data.Common;
using Model;
using MySql.Data.MySqlClient;

namespace DAL;

// Data access for Users (and Roles). The only place in the solution with SQL about users.
// Every value from outside is a parameter, and every call is asynchronous.
public class UserDB
{
    private readonly string connectionString;

    public UserDB(string connectionString)
    {
        this.connectionString = connectionString;
    }

    private const string SelectUser =
        "SELECT u.UserID, u.UserName, u.Email, u.JoinDate, r.RoleName " +
        "FROM Users u INNER JOIN Roles r ON u.RoleID = r.RoleID ";

    // Turns the current row into a User. The password is never read.
    private User ReadUser(DbDataReader reader)
    {
        User user = new User();
        user.Id = (int)reader["UserID"];
        user.UserName = (string)reader["UserName"];
        user.Email = (string)reader["Email"];
        user.JoinDate = (DateTime)reader["JoinDate"];
        user.RoleName = (string)reader["RoleName"];
        return user;
    }

    // Q1 (JOIN): the user with this name and password, or null
    public async Task<User?> LoginAsync(string userName, string password)
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = SelectUser + "WHERE u.UserName = @userName AND u.Password = @password";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@userName", userName);
        command.Parameters.AddWithValue("@password", password);
        using DbDataReader reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return ReadUser(reader);
        }
        return null;
    }

    // One user by Id, or null (used to restore the session after F5)
    public async Task<User?> GetByIdAsync(int id)
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = SelectUser + "WHERE u.UserID = @id";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        using DbDataReader reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return ReadUser(reader);
        }
        return null;
    }

    // Q2: is the user name (or email) already taken?
    public async Task<bool> ExistsAsync(string column, string value)
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = "SELECT COUNT(*) FROM Users WHERE " + GetSafeColumn(column) + " = @value";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@value", value);
        long count = Convert.ToInt64(await command.ExecuteScalarAsync());
        return count > 0;
    }

    // Q3 (subquery): a new user always starts as a Student
    public async Task AddAsync(User user)
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = "INSERT INTO Users (UserName, Email, Password, RoleID, JoinDate) " +
                     "VALUES (@userName, @email, @password, " +
                     "(SELECT RoleID FROM Roles WHERE RoleName = 'Student'), CURDATE())";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@userName", user.UserName);
        command.Parameters.AddWithValue("@email", user.Email);
        command.Parameters.AddWithValue("@password", user.Password);
        await command.ExecuteNonQueryAsync();
        user.Id = (int)command.LastInsertedId;
        user.RoleName = "Student";
        user.JoinDate = DateTime.Today;
    }

    // The role name of a user, or "" if there is no such user. The API uses it to check permissions.
    public async Task<string> GetRoleNameAsync(int userId)
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = "SELECT r.RoleName FROM Users u " +
                     "INNER JOIN Roles r ON u.RoleID = r.RoleID WHERE u.UserID = @id";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", userId);
        object? result = await command.ExecuteScalarAsync();
        if (result == null)
        {
            return "";
        }
        return (string)result;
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
