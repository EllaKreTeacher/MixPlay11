using Microsoft.AspNetCore.Mvc;

namespace MixPlayAPI.Controllers;

// The first controller: proves that the API runs. Open http://localhost:5214/api/hello
[ApiController]
[Route("api/[controller]")]
public class HelloController : ControllerBase
{
    [HttpGet]
    public string Get()
    {
        return "MixPlay API is running";
    }
}
