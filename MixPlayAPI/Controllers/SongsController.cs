using DAL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace MixPlayAPI.Controllers;

// api/songs — everyone can read; likes need a logged-in user; add/edit/delete are for admins
[ApiController]
[Route("api/[controller]")]
public class SongsController : MixPlayController
{
    private readonly SongDB songDB;

    public SongsController(SongDB songDB, UserDB userDB) : base(userDB)
    {
        this.songDB = songDB;
    }

    // GET api/songs?search=cold&sort=Likes&asc=false
    [HttpGet]
    public async Task<ActionResult<List<Song>>> GetSongs(string search = "", string sort = "Title", bool asc = true)
    {
        try
        {
            return Ok(await songDB.GetSongsAsync(search, sort, asc));
        }
        catch (Exception ex)
        {
            return DatabaseError(ex);
        }
    }

    // GET api/songs/2
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Song>> GetById(int id)
    {
        try
        {
            Song? song = await songDB.GetByIdAsync(id);
            if (song == null)
            {
                return NotFound();
            }
            return Ok(song);
        }
        catch (Exception ex)
        {
            return DatabaseError(ex);
        }
    }

    // POST api/songs — admins only
    [HttpPost]
    public async Task<ActionResult<Song>> Add([FromBody] Song song)
    {
        if (!await IsAdminAsync())
        {
            return StatusCode(403, "Admins only");
        }
        string error = Validate(song);
        if (error != "")
        {
            return BadRequest(error);
        }
        try
        {
            await songDB.AddAsync(song);
            return Ok(song);
        }
        catch (Exception ex)
        {
            return DatabaseError(ex);
        }
    }

    // PUT api/songs/2 — admins only
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Song song)
    {
        if (!await IsAdminAsync())
        {
            return StatusCode(403, "Admins only");
        }
        string error = Validate(song);
        if (error != "")
        {
            return BadRequest(error);
        }
        song.Id = id;
        try
        {
            if (await songDB.UpdateAsync(song))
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

    // DELETE api/songs/2 — admins only
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await IsAdminAsync())
        {
            return StatusCode(403, "Admins only");
        }
        try
        {
            if (await songDB.DeleteAsync(id))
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

    // POST api/songs/2/like — like or unlike (logged-in users). Returns true if now liked.
    [HttpPost("{id:int}/like")]
    public async Task<ActionResult<bool>> ToggleLike(int id)
    {
        int userId = await GetCallerIdAsync();
        if (userId == 0)
        {
            return Unauthorized("Please log in");
        }
        try
        {
            return Ok(await songDB.ToggleLikeAsync(id, userId));
        }
        catch (Exception ex)
        {
            return DatabaseError(ex);
        }
    }

    // GET api/songs/2/liked — did the calling user like this song?
    [HttpGet("{id:int}/liked")]
    public async Task<ActionResult<bool>> HasLiked(int id)
    {
        int userId = await GetCallerIdAsync();
        if (userId == 0)
        {
            return Ok(false);
        }
        try
        {
            return Ok(await songDB.HasLikedAsync(id, userId));
        }
        catch (Exception ex)
        {
            return DatabaseError(ex);
        }
    }

    // GET api/songs/stats/artists?minSongs=2 — GROUP BY + HAVING
    [HttpGet("stats/artists")]
    public async Task<ActionResult<List<ArtistStat>>> ArtistStats(int minSongs = 1)
    {
        try
        {
            return Ok(await songDB.GetArtistStatsAsync(minSongs));
        }
        catch (Exception ex)
        {
            return DatabaseError(ex);
        }
    }

    // GET api/songs/stats/above-average?genre=Pop — subquery
    [HttpGet("stats/above-average")]
    public async Task<ActionResult<List<Song>>> AboveAverage(string genre = "")
    {
        try
        {
            return Ok(await songDB.GetAboveAverageAsync(genre));
        }
        catch (Exception ex)
        {
            return DatabaseError(ex);
        }
    }

    private string Validate(Song song)
    {
        string error = Validator.CheckSong(song);
        if (error == "")
        {
            error = Validator.CheckCover(song.Cover, song.CoverType);
        }
        return error;
    }
}
