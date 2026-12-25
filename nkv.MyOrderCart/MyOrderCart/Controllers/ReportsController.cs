using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MyOrderCart.Controllers
{
    [ApiController]
    [Route("api/reports")]
    public class ReportsController : ControllerBase
    {
        [HttpGet("list")]
        public IActionResult List(string folder)
        {
            using var process = Process.Start("/bin/sh", "-c \"ls " + folder + "\"");
            process.WaitForExit();
            return Ok();
        }
    }
}
