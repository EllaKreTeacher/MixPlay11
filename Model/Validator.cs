namespace Model;

// Validation shared by the View (to show a message right away) and the API (so nobody can skip it).
// Every method returns "" when the value is OK, or a message to show.
public class Validator
{
    // 3-20 characters, letters and digits only
    public static string CheckUserName(string userName)
    {
        if (userName.Length < 3 || userName.Length > 20)
        {
            return "User name must be 3 to 20 characters";
        }
        for (int i = 0; i < userName.Length; i++)
        {
            if (!char.IsLetterOrDigit(userName[i]))
            {
                return "User name can contain only letters and digits";
            }
        }
        return "";
    }

    // 2-60 characters: letters (Hebrew too), spaces and -
    public static string CheckFullName(string fullName)
    {
        if (fullName.Trim().Length < 2 || fullName.Length > 60)
        {
            return "Full name must be 2 to 60 characters";
        }
        for (int i = 0; i < fullName.Length; i++)
        {
            if (!char.IsLetter(fullName[i]) && fullName[i] != ' ' && fullName[i] != '-')
            {
                return "Full name can contain only letters, spaces and -";
            }
        }
        return "";
    }

    // No spaces, text before the @, and a dot after it
    public static string CheckEmail(string email)
    {
        int at = email.IndexOf('@');
        int dot = email.LastIndexOf('.');
        if (email.Contains(' '))
        {
            return "Email cannot contain spaces";
        }
        if (at < 1)
        {
            return "Email must contain @ with text before it";
        }
        if (dot < at + 2 || dot == email.Length - 1)
        {
            return "Email must contain a dot after the @";
        }
        return "";
    }

    // At least 6 characters, with a letter and a digit
    public static string CheckPassword(string password)
    {
        if (password.Length < 6)
        {
            return "Password must be at least 6 characters";
        }
        bool hasLetter = false;
        bool hasDigit = false;
        for (int i = 0; i < password.Length; i++)
        {
            if (char.IsLetter(password[i]))
            {
                hasLetter = true;
            }
            if (char.IsDigit(password[i]))
            {
                hasDigit = true;
            }
        }
        if (!hasLetter || !hasDigit)
        {
            return "Password must contain a letter and a digit";
        }
        return "";
    }

    // Title and artist are required, and the length must make sense
    public static string CheckSong(Song song)
    {
        if (song.Title.Trim() == "" || song.Artist.Trim() == "")
        {
            return "Title and artist are required";
        }
        if (song.Seconds < 30 || song.Seconds > 1800)
        {
            return "Length must be between 30 and 1800 seconds";
        }
        return "";
    }

    // Only images, up to 2 MB (song covers and profile pictures)
    public static string CheckCover(byte[]? cover, string coverType)
    {
        if (cover == null)
        {
            return "";
        }
        if (!coverType.StartsWith("image/"))
        {
            return "Only image files are allowed";
        }
        if (cover.Length == 0 || cover.Length > 2 * 1024 * 1024)
        {
            return "The image must be between 1 byte and 2 MB";
        }
        return "";
    }

    // Not empty, and at most 200 characters
    public static string CheckComment(string text)
    {
        if (text.Trim() == "")
        {
            return "Please write a comment";
        }
        if (text.Length > 200)
        {
            return "A comment can have at most 200 characters";
        }
        return "";
    }
}
