namespace Model;

// A comment on a song, with the name of the user who wrote it (from a JOIN with Users)
public class Comment
{
    public int Id { get; set; }
    public int SongId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = "";
    public string Text { get; set; } = "";
    public DateTime Created { get; set; }

    public Comment() { }
}
