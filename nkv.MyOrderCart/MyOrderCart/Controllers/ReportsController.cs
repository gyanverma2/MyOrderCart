using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.IO;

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

        [HttpPost("export")]
        public IActionResult Export([FromQuery] string format)
        {
            if (format != "csv" && format != "pdf") return BadRequest();
            Process.Start("cmd.exe", format == "csv" ? "/c export.bat csv" : "/c export.bat pdf");
            return Accepted();
        }
    }
}
