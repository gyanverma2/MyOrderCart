using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace MyOrderCart.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/reports")]
    public class ReportsController : ControllerBase
    {
        private const string Folder = "reports";

        [HttpGet("file")]
        public IActionResult ReportFile([FromQuery] string name)
        {
            return Ok(System.IO.File.ReadAllText(Path.Combine(Folder, Path.GetFileName(name))));
        }

        [HttpGet("remote")]
        public async Task<IActionResult> Remote([FromQuery] string url)
        {
            using var client = new HttpClient();
            return Ok(await client.GetStringAsync(url));
        }

        [HttpPost("export")]
        public IActionResult Export([FromQuery] string format)
        {
            Process.Start("cmd.exe", "/c export.bat " + format);
            return Accepted();
        }
    }
}
