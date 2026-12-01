using Model;

namespace MixPlayMobile.Services;

// Who is logged in, while the app is open. (An app has no F5, so memory is enough here.)
public class MobileSession
{
    private User? currentUser;

    public void LogIn(User user)
    {
        currentUser = user;
    }

    public void LogOut()
    {
        currentUser = null;
    }

    public bool IsLoggedIn()
    {
        return currentUser != null;
    }

    public bool IsAdmin()
    {
        if (currentUser == null)
        {
            return false;
        }
        return currentUser.RoleName == "Admin";
    }

    public string GetUserName()
    {
        if (currentUser == null)
        {
            return "";
        }
        return currentUser.UserName;
    }

    // Same as the website: the API checks permissions by the header X-User-Id
    public HttpRequestMessage CreateRequest(HttpMethod method, string url)
    {
        HttpRequestMessage request = new HttpRequestMessage(method, url);
        int id = 0;
        if (currentUser != null)
        {
            id = currentUser.Id;
        }
        request.Headers.Add("X-User-Id", id.ToString());
        return request;
    }
}
