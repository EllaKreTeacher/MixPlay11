namespace Model;

// A song in the catalog. Passes between the layers as JSON, so it uses public properties
// (JSON only sees public properties — a class with private fields and Get/Set arrives as {}).
public class Song
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Artist { get; set; } = "";
    public string Genre { get; set; } = "";
    public int Seconds { get; set; }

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
