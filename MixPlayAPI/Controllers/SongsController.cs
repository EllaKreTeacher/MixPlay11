using DAL;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace MixPlayAPI.Controllers;

// api/songs — reading songs. The DAL object comes from Program.cs (dependency injection).
[ApiController]
[Route("api/[controller]")]
public class SongsController : ControllerBase
{
    private readonly SongDB songDB;

    public SongsController(SongDB songDB)
    {
        this.songDB = songDB;
    }

    // GET api/songs
    [HttpGet]
    public async Task<ActionResult<List<Song>>> GetSongs()
    {
        try
        {
            return Ok(await songDB.GetSongsAsync());
        }
        catch (Exception ex)
        {
            return StatusCode(500, "Database error: " + ex.Message);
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
            return StatusCode(500, "Database error: " + ex.Message);
        }
    }
}
