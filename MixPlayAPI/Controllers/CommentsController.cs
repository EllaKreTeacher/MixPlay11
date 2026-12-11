using DAL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace MixPlayAPI.Controllers;

// api/comments — read: everyone; write: logged-in users; delete: the writer or an admin
[ApiController]
[Route("api/[controller]")]
public class CommentsController : MixPlayController
{
    private readonly CommentDB commentDB;

    public CommentsController(CommentDB commentDB, UserDB userDB) : base(userDB)
    {
        this.commentDB = commentDB;
    }

    // GET api/comments/song/2
    [HttpGet("song/{songId:int}")]
    public async Task<ActionResult<List<Comment>>> GetBySong(int songId)
    {
        try
        {
            return Ok(await commentDB.GetBySongAsync(songId));
        }
        catch (Exception ex)
        {
            return DatabaseError(ex);
        }
    }

    // POST api/comments — the writer is the calling user, not what the page says
    [HttpPost]
    public async Task<ActionResult<Comment>> Add([FromBody] Comment comment)
    {
        int userId = await GetCallerIdAsync();
        if (userId == 0)
        {
            return Unauthorized("Please log in");
        }
        string error = Validator.CheckComment(comment.Text);
        if (error != "")
        {
            return BadRequest(error);
        }
        comment.UserId = userId;
        try
        {
            await commentDB.AddAsync(comment);
            return Ok(comment);
        }
        catch (Exception ex)
        {
            return DatabaseError(ex);
        }
    }

    // DELETE api/comments/7
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int userId = await GetCallerIdAsync();
        if (userId == 0)
        {
            return Unauthorized("Please log in");
        }
        try
        {
            int owner = await commentDB.GetOwnerAsync(id);
            if (owner == 0)
            {
                return NotFound();
            }
            if (owner != userId && !await IsAdminAsync())
            {
                return StatusCode(403, "Only the writer or an admin can delete a comment");
            }
            await commentDB.DeleteAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return DatabaseError(ex);
        }
    }
}
