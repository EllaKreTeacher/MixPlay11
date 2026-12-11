using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Model;

namespace MixPlayView.Services;

// Who is logged in. Required by the grade-11 requirements doc:
// the user's Id is saved in ProtectedSessionStorage (in the browser tab, encrypted),
// so F5 does not log the user out. After F5 the user is loaded again from the API.
public class UserSession
{
    private User? currentUser;
    private readonly ProtectedSessionStorage storage;
    private readonly HttpClient http;

    public UserSession(ProtectedSessionStorage storage, HttpClient http)
    {
        this.storage = storage;
        this.http = http;
    }

    public async Task LogIn(User user)
    {
        currentUser = user;
        await storage.SetAsync("userId", user.Id);
    }

    public async Task LogOut()
    {
        currentUser = null;
        await storage.DeleteAsync("userId");
    }

    // Called by pages in OnAfterRenderAsync — the browser storage is only available after the page is shown
    public async Task Restore()
    {
        if (currentUser != null)
        {
            return;
        }
        ProtectedBrowserStorageResult<int> saved = await storage.GetAsync<int>("userId");
        if (saved.Success)
        {
            try
            {
                currentUser = await http.GetFromJsonAsync<User>("api/users/" + saved.Value);
            }
            catch (HttpRequestException)
            {
                currentUser = null;
            }
        }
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

    public int GetUserId()
    {
        if (currentUser == null)
        {
            return 0;
        }
        return currentUser.Id;
    }

    public string GetUserName()
    {
        if (currentUser == null)
        {
            return "";
        }
        return currentUser.UserName;
    }

    // A request to the API with the logged-in user's Id in the header X-User-Id.
    // The API checks in the database who this is and what they may do.
    public HttpRequestMessage CreateRequest(HttpMethod method, string url)
    {
        HttpRequestMessage request = new HttpRequestMessage(method, url);
        request.Headers.Add("X-User-Id", GetUserId().ToString());
        return request;
    }
}
