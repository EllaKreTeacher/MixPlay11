namespace Model;

// A song in the catalog. The cover image is stored in the database itself (MEDIUMBLOB)
// and travels through all four layers as bytes.
public class Song
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Artist { get; set; } = "";
    public string Genre { get; set; } = "";
    public int Seconds { get; set; }

    // The image bytes and their type (for example image/png). Null = no cover yet.
    public byte[]? Cover { get; set; }
    public string CoverType { get; set; } = "";

    // Calculated by the database: how many users liked the song
    public int Likes { get; set; }

    public Song() { }

    // 183 seconds -> "3:03"
    public string GetDurationText()
    {
        int minutes = Seconds / 60;
        int rest = Seconds % 60;
        if (rest < 10)
        {
            return minutes + ":0" + rest;
        }
        else
        {
            return minutes + ":" + rest;
        }
    }
}
