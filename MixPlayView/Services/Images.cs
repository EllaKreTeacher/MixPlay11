using Model;

namespace MixPlayView.Services;

// A cover (or a profile picture) comes from the API as bytes. A browser can show bytes as an image with a "data URL":
// data:image/png;base64,iVBORw0KGgo...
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

    // The same for a profile picture. No picture: a default image
    public static string ToSource(User user)
    {
        if (user.ProfileImage == null)
        {
            return "images/no-avatar.png";
        }
        return "data:" + user.ProfileImageType + ";base64," + Convert.ToBase64String(user.ProfileImage);
    }
}
