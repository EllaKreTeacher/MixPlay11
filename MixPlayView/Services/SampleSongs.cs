using Model;

namespace MixPlayView.Services;

// Songs typed in the code, so we can build the pages before there is a database.
// In stage 10 the pages get the songs from the API instead, and this class is deleted.
public class SampleSongs
{
    public static List<Song> GetAll()
    {
        List<Song> songs = new List<Song>();
        songs.Add(Create(1, "Imagine", "John Lennon", "Rock", 183));
        songs.Add(Create(2, "Halo", "Beyonce", "Pop", 261));
        songs.Add(Create(3, "Yellow", "Coldplay", "Rock", 269));
        songs.Add(Create(4, "Fix You", "Coldplay", "Rock", 295));
        songs.Add(Create(5, "Shallow", "Lady Gaga", "Pop", 216));
        songs.Add(Create(6, "Perfect", "Ed Sheeran", "Pop", 263));
        return songs;
    }

    public static Song? GetById(int id)
    {
        foreach (Song song in GetAll())
        {
            if (song.Id == id)
            {
                return song;
            }
        }
        return null;
    }

    private static Song Create(int id, string title, string artist, string genre, int seconds)
    {
        Song song = new Song();
        song.Id = id;
        song.Title = title;
        song.Artist = artist;
        song.Genre = genre;
        song.Seconds = seconds;
        return song;
    }
}
