using System.Data.Common;
using Model;
using MySql.Data.MySqlClient;

namespace DAL;

// Data access for Comments. Comments is linked to Users and to Songs with foreign keys.
public class CommentDB
{
    private readonly string connectionString;

    public CommentDB(string connectionString)
    {
        this.connectionString = connectionString;
    }

    // All the comments of a song, newest first, with the writer's name (JOIN with Users)
    public async Task<List<Comment>> GetBySongAsync(int songId)
    {
        List<Comment> comments = new List<Comment>();
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = "SELECT c.CommentID, c.SongID, c.UserID, u.UserName, c.Text, c.Created " +
                     "FROM Comments c INNER JOIN Users u ON c.UserID = u.UserID " +
                     "WHERE c.SongID = @songId ORDER BY c.Created DESC, c.CommentID DESC";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@songId", songId);
        using DbDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            Comment comment = new Comment();
            comment.Id = (int)reader["CommentID"];
            comment.SongId = (int)reader["SongID"];
            comment.UserId = (int)reader["UserID"];
            comment.UserName = (string)reader["UserName"];
            comment.Text = (string)reader["Text"];
            comment.Created = (DateTime)reader["Created"];
            comments.Add(comment);
        }
        return comments;
    }

    public async Task AddAsync(Comment comment)
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = "INSERT INTO Comments (SongID, UserID, Text, Created) " +
                     "VALUES (@songId, @userId, @text, NOW())";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@songId", comment.SongId);
        command.Parameters.AddWithValue("@userId", comment.UserId);
        command.Parameters.AddWithValue("@text", comment.Text.Trim());
        await command.ExecuteNonQueryAsync();
        comment.Id = (int)command.LastInsertedId;
    }

    // The writer of a comment, or 0 if there is no such comment
    public async Task<int> GetOwnerAsync(int commentId)
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = "SELECT UserID FROM Comments WHERE CommentID = @id";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", commentId);
        object? result = await command.ExecuteScalarAsync();
        if (result == null)
        {
            return 0;
        }
        return (int)result;
    }

    public async Task<bool> DeleteAsync(int commentId)
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = "DELETE FROM Comments WHERE CommentID = @id";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", commentId);
        int rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }
}
