using System.Data.Common;
using Model;
using MySql.Data.MySqlClient;

namespace DAL;

// Data access for Songs and Likes, and the statistics queries.
public class SongDB
{
    private readonly string connectionString;

    public SongDB(string connectionString)
    {
        this.connectionString = connectionString;
    }

    private const string SelectSong =
        "SELECT s.SongID, s.Title, s.Artist, s.Genre, s.Seconds, s.Cover, s.CoverType, " +
        "COUNT(l.UserID) AS Likes " +
        "FROM Songs s LEFT JOIN Likes l ON l.SongID = s.SongID ";

    private Song ReadSong(DbDataReader reader)
    {
        Song song = new Song();
        song.Id = (int)reader["SongID"];
        song.Title = (string)reader["Title"];
        song.Artist = (string)reader["Artist"];
        song.Genre = (string)reader["Genre"];
        song.Seconds = (int)reader["Seconds"];
        if (reader["Cover"] != DBNull.Value)
        {
            song.Cover = (byte[])reader["Cover"];
        }
        song.CoverType = (string)reader["CoverType"];
        song.Likes = Convert.ToInt32(reader["Likes"]);
        return song;
    }

    // Q4 (LEFT JOIN + GROUP BY + LIKE + ORDER BY): search by title or artist, sorted by a column
    public async Task<List<Song>> GetSongsAsync(string search, string sortColumn, bool ascending)
    {
        List<Song> songs = new List<Song>();
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = SelectSong +
                     "WHERE s.Title LIKE @pattern OR s.Artist LIKE @pattern " +
                     "GROUP BY s.SongID ORDER BY " + GetSafeColumn(sortColumn);
        if (ascending)
        {
            sql = sql + " ASC";
        }
        else
        {
            sql = sql + " DESC";
        }
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@pattern", "%" + search + "%");
        using DbDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            songs.Add(ReadSong(reader));
        }
        return songs;
    }

    // Q5: one song by Id, or null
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

    // Q8: like or unlike. Returns true if the song is now liked by this user.
    public async Task<bool> ToggleLikeAsync(int songId, int userId)
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string deleteSql = "DELETE FROM Likes WHERE SongID = @songId AND UserID = @userId";
        using MySqlCommand delete = new MySqlCommand(deleteSql, connection);
        delete.Parameters.AddWithValue("@songId", songId);
        delete.Parameters.AddWithValue("@userId", userId);
        int removed = await delete.ExecuteNonQueryAsync();
        if (removed > 0)
        {
            return false;
        }
        string insertSql = "INSERT INTO Likes (SongID, UserID) VALUES (@songId, @userId)";
        using MySqlCommand insert = new MySqlCommand(insertSql, connection);
        insert.Parameters.AddWithValue("@songId", songId);
        insert.Parameters.AddWithValue("@userId", userId);
        await insert.ExecuteNonQueryAsync();
        return true;
    }

    // Did this user like this song?
    public async Task<bool> HasLikedAsync(int songId, int userId)
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = "SELECT COUNT(*) FROM Likes WHERE SongID = @songId AND UserID = @userId";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@songId", songId);
        command.Parameters.AddWithValue("@userId", userId);
        long count = Convert.ToInt64(await command.ExecuteScalarAsync());
        return count > 0;
    }

    // Q9 (GROUP BY + HAVING): artists with at least minSongs songs, and their total likes
    public async Task<List<ArtistStat>> GetArtistStatsAsync(int minSongs)
    {
        List<ArtistStat> stats = new List<ArtistStat>();
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = "SELECT s.Artist, COUNT(DISTINCT s.SongID) AS SongCount, COUNT(l.UserID) AS TotalLikes " +
                     "FROM Songs s LEFT JOIN Likes l ON l.SongID = s.SongID " +
                     "GROUP BY s.Artist HAVING COUNT(DISTINCT s.SongID) >= @minSongs " +
                     "ORDER BY TotalLikes DESC, s.Artist";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@minSongs", minSongs);
        using DbDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            ArtistStat stat = new ArtistStat();
            stat.Artist = (string)reader["Artist"];
            stat.SongCount = Convert.ToInt32(reader["SongCount"]);
            stat.TotalLikes = Convert.ToInt32(reader["TotalLikes"]);
            stats.Add(stat);
        }
        return stats;
    }

    // Q10 (subquery): songs with more likes than the average song in a genre (or in all genres)
    public async Task<List<Song>> GetAboveAverageAsync(string genre)
    {
        List<Song> songs = new List<Song>();
        using MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        string sql = SelectSong + "WHERE s.Genre LIKE @genre GROUP BY s.SongID " +
                     "HAVING COUNT(l.UserID) > (" +
                     "  SELECT AVG(t.LikeCount) FROM (" +
                     "    SELECT COUNT(l2.UserID) AS LikeCount FROM Songs s2 " +
                     "    LEFT JOIN Likes l2 ON l2.SongID = s2.SongID " +
                     "    WHERE s2.Genre LIKE @genre GROUP BY s2.SongID) AS t) " +
                     "ORDER BY Likes DESC";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@genre", "%" + genre + "%");
        using DbDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            songs.Add(ReadSong(reader));
        }
        return songs;
    }

    // A column name can't be a parameter, so it comes only from this closed list
    private string GetSafeColumn(string column)
    {
        switch (column)
        {
            case "Title": return "s.Title";
            case "Artist": return "s.Artist";
            case "Seconds": return "s.Seconds";
            case "Likes": return "Likes";
            default: return "s.Title";
        }
    }
}
