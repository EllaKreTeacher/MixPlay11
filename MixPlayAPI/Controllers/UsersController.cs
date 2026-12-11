using DAL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace MixPlayAPI.Controllers;

// api/users — for now only registration
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserDB userDB;

    public UsersController(UserDB userDB)
    {
        this.userDB = userDB;
    }

    // POST api/users/register — validation again here, so nobody can skip the page's checks
    [HttpPost("register")]
    public async Task<ActionResult<User>> Register([FromBody] User user)
    {
        string error = Validator.CheckFullName(user.FullName);
        if (error == "")
        {
            error = Validator.CheckUserName(user.UserName);
        }
        if (error == "")
        {
            error = Validator.CheckEmail(user.Email);
        }
        if (error == "")
        {
            error = Validator.CheckPassword(user.Password);
        }
        if (error != "")
        {
            return BadRequest(error);
        }
        try
        {
            if (await userDB.ExistsAsync("UserName", user.UserName))
            {
                return Conflict("This user name is taken");
            }
            if (await userDB.ExistsAsync("Email", user.Email))
            {
                return Conflict("This email is already registered");
            }
            await userDB.AddAsync(user);
            user.Password = "";
            return Ok(user);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Database error: " + ex.Message);
        }
    }
}
