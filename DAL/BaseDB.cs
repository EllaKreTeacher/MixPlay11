using MySql.Data.MySqlClient;

namespace DAL;

// The base class of every DB class in the DAL (UserDB, SongDB, CommentDB).
// It keeps the connection string and opens connections, so each class does not repeat it.
public abstract class BaseDB
{
    private readonly string connectionString;

    protected BaseDB(string connectionString)
    {
        this.connectionString = connectionString;
    }

    // A new, open connection to MySQL. The caller closes it: using MySqlConnection connection = ...
    protected async Task<MySqlConnection> OpenConnectionAsync()
    {
        MySqlConnection connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();
        return connection;
    }
}
