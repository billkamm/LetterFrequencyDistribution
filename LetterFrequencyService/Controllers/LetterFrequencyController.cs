using LetterFrequencyService.Models;
using Microsoft.AspNetCore.Mvc;

namespace LetterFrequencyService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LetterFrequencyController : ControllerBase
    {
        [HttpPost]
        public IActionResult LetterFrequency([FromBody] string textToAnalyze)
        {
            return Ok(LetterFrequencyUtilities.GetLetterFrequencies(textToAnalyze));
        }

    }
}
