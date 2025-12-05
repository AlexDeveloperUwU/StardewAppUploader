using Microsoft.AspNetCore.Mvc;

namespace StardewUploader.Controllers
{
    public class StardewController : Controller
    {
        // Serve the client-side JavaScript for uploading Stardew Valley saves
        [HttpGet("/client.js")]
        public async Task<IActionResult> GetClientScript()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Assets", "Uploader.js");

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            var content = await System.IO.File.ReadAllTextAsync(filePath);
            return Content(content, "application/javascript");
        }
    }
}
