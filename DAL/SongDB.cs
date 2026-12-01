using System.Data.Common;
using Model;
using MySql.Data.MySqlClient;

namespace DAL;

// Data access for Songs. The only place in the solution with SQL about songs.
// Every value from outside is a parameter, and every call is asynchronous.
public class SongDB
{
    private readonly string connectionString;

    public SongDB(string connectionString)
    {
        this.connectionString = connectionString;
    }

    // Every song with the number of its likes (LEFT JOIN: a song with no likes is still in the result)
    private const string SelectSong =
        "SELECT s.SongID, s.Title, s.Artist, s.Genre, s.Seconds, COUNT(l.UserID) AS Likes " +
        "FROM Songs s LEFT JOIN Likes l ON l.SongID = s.SongID ";

    // Turns the current row into a Song
    private Song ReadSong(DbDataReader reader)
    {
        Song song = new Song();
        song.Id = (int)reader["SongID"];
        song.Title = (string)reader["Title"];
        song.Artist = (string)reader["Artist"];
        song.Genre = (string)reader["Genre"];
        song.Seconds = (int)reader["Seconds"];
        song.Likes = Convert.ToInt32(reader["Likes"]);
        return song;
    }

    // All the songs, sorted by title
    public async Task<List<Song>> GetSongsAsync()
    {
        List<Song> songs = new List<Song>();
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = SelectSong + "GROUP BY s.SongID ORDER BY s.Title";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        using DbDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            songs.Add(ReadSong(reader));
        }
        return songs;
    }

    // One song by Id, or null
    public async Task<Song?> GetByIdAsync(int id)
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = SelectSong + "WHERE s.SongID = @id GROUP BY s.SongID";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        using DbDataReader reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return ReadSong(reader);
        }
        return null;
    }
}
