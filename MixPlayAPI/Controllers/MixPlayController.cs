using DAL;
using Microsoft.AspNetCore.Mvc;

namespace MixPlayAPI.Controllers;

// A base class for our controllers: who is calling, and are they an admin.
// The page sends the logged-in user's Id in the header X-User-Id, and the API checks it in the database.
// Honest note: a header can be faked — real authentication (tokens) is taught in grade 12.
public abstract class MixPlayController : ControllerBase
{
    protected readonly UserDB userDB;

    protected MixPlayController(UserDB userDB)
    {
        this.userDB = userDB;
    }

    // The Id of the calling user, or 0 if the header is missing or the user does not exist
    protected async Task<int> GetCallerIdAsync()
    {
        string header = Request.Headers["X-User-Id"].ToString();
        int userId;
        if (!int.TryParse(header, out userId))
        {
            return 0;
        }
        string role = await userDB.GetRoleNameAsync(userId);
        if (role == "")
        {
            return 0;
        }
        return userId;
    }

    protected async Task<bool> IsAdminAsync()
    {
        int userId = await GetCallerIdAsync();
        if (userId == 0)
        {
            return false;
        }
        return await userDB.GetRoleNameAsync(userId) == "Admin";
    }

    protected ObjectResult DatabaseError(Exception ex)
    {
        return StatusCode(500, "Database error: " + ex.Message);
    }
}
