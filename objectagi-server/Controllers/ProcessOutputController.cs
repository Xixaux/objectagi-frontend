using Microsoft.AspNetCore.Mvc;
using FrontEndObjectAGI.Server.BusinessLogic;

namespace FrontEndObjectAGI.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProcessOutputController : ControllerBase
    {
        [HttpGet("process-output")]
        public IActionResult GetProcessOutput([FromQuery] string userMessage = "")
        {
            var processFunctions = new UI_SystemDataReporting();
            processFunctions.DER(userMessage);

            string output = string.Join("\n", Declarations.ProcessOutput ?? Enumerable.Empty<string>());

            return Ok(new { output });
        }

        [HttpGet("process-output-status")]
        public IActionResult GetProcessOutputStatus()
        {
            return Ok(new { isReady = Declarations.IsProcessOutputReady });
        }

        [HttpGet("cognitive-summary")]
        public IActionResult GetCognitiveSummary()
        {
            // Make sure we actually generate the summary
            new UI_CognitiveSummary().ChatCS();

            return Ok(new 
            { 
                summary = UI_CognitiveSummary.temp_cognitive_summary 
                          ?? "No cognitive summary available yet." 
            });
        }

        [HttpGet("thought-stream")]
        public IActionResult GetThoughtStream()
        {
            // Make sure we actually generate the thought stream
            new UI_ThoughtStream().ChatTS();

            return Ok(new 
            { 
                stream = UI_ThoughtStream.temp_thought_stream 
                         ?? "Awaiting thought stream..." 
            });
        }
    }
}