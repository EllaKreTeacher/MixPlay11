using DAL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace MixPlayAPI.Controllers;

// api/users — register, login, and managing users (admins only)
[ApiController]
[Route("api/[controller]")]
public class UsersController : MixPlayController
{
    public UsersController(UserDB userDB) : base(userDB)
    {
    }

    // POST api/users/register — validation again here, so nobody can skip the page's checks
    [HttpPost("register")]
    public async Task<ActionResult<User>> Register([FromBody] User user)
    {
        string error = Validator.CheckUserName(user.UserName);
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
            return DatabaseError(ex);
        }
    }

    // POST api/users/login — the user, or 401
    [HttpPost("login")]
    public async Task<ActionResult<User>> Login([FromBody] User login)
    {
        try
        {
            User? user = await userDB.LoginAsync(login.UserName, login.Password);
            if (user == null)
            {
                return Unauthorized("Wrong user name or password");
            }
            return Ok(user);
        }
        catch (Exception ex)
        {
            return DatabaseError(ex);
        }
    }

    // GET api/users/5 — used by the page to restore the logged-in user after F5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<User>> GetById(int id)
    {
        try
        {
            User? user = await userDB.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }
        catch (Exception ex)
        {
            return DatabaseError(ex);
        }
    }

    // GET api/users — admins only
    [HttpGet]
    public async Task<ActionResult<List<User>>> GetAll()
    {
        if (!await IsAdminAsync())
        {
            return StatusCode(403, "Admins only");
        }
        try
        {
            return Ok(await userDB.GetAllAsync());
        }
        catch (Exception ex)
        {
            return DatabaseError(ex);
        }
    }

    // PUT api/users/5/role — admins only, and not on yourself
    [HttpPut("{id:int}/role")]
    public async Task<IActionResult> UpdateRole(int id, [FromBody] string roleName)
    {
        if (!await IsAdminAsync())
        {
            return StatusCode(403, "Admins only");
        }
        if (id == await GetCallerIdAsync())
        {
            return BadRequest("You cannot change your own role");
        }
        try
        {
            if (await userDB.UpdateRoleAsync(id, roleName))
            {
                return NoContent();
            }
            return NotFound();
        }
        catch (Exception ex)
        {
            return DatabaseError(ex);
        }
    }

    // DELETE api/users/5 — admins only, and not yourself
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await IsAdminAsync())
        {
            return StatusCode(403, "Admins only");
        }
        if (id == await GetCallerIdAsync())
        {
            return BadRequest("You cannot delete yourself");
        }
        try
        {
            if (await userDB.DeleteAsync(id))
            {
                return NoContent();
            }
            return NotFound();
        }
        catch (Exception ex)
        {
            return DatabaseError(ex);
        }
    }
}
