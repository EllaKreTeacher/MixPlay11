namespace Model;

// One row of the statistics page: an artist, how many songs, how many likes in total
// (the result of a GROUP BY ... HAVING query)
public class ArtistStat
{
    public string Artist { get; set; } = "";
    public int SongCount { get; set; }
    public int TotalLikes { get; set; }

    public ArtistStat() { }
}
