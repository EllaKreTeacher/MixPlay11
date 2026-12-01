using Model;

namespace MixPlayMobile.Services;

// Shows the cover bytes from the API as an image (a data URL), like in the website
public class Images
{
    public static string ToSource(Song song)
    {
        if (song.Cover == null)
        {
            return "images/no-cover.png";
        }
        return "data:" + song.CoverType + ";base64," + Convert.ToBase64String(song.Cover);
    }
}
