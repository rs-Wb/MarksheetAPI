using MarksheetAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarksheetAPI.Controllers
{
    // --- MODIFICATION 1: Define a class to represent the incoming request ---
    // This makes the expected data explicit and avoids binding issues.
    public class UploadRequest
    {
        // The property names 'File' and 'CollegeUrl' will automatically bind to the
        // form fields 'file' and 'collegeUrl' sent by the frontend (it's case-insensitive).
        public IFormFile File { get; set; }
        public string CollegeUrl { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class MarksheetsController : ControllerBase
    {
        private readonly PdfProcessorService _pdfProcessorService;

        public MarksheetsController(PdfProcessorService pdfProcessorService)
        {
            _pdfProcessorService = pdfProcessorService;
        }

        [HttpPost("upload")]
        [Authorize]
        // --- MODIFICATION 2: The method now accepts the single request model ---
        public async Task<IActionResult> Upload([FromForm] UploadRequest request)
        {
            // We now access the data through the 'request' object.
            if (request.File == null || request.File.Length == 0)
            {
                return BadRequest(new { message = "No file uploaded or file is empty." });
            }

            if (string.IsNullOrEmpty(request.CollegeUrl))
            {
                return BadRequest(new { message = "College URL is required." });
            }

            try
            {
                // Pass the data from the request object to the service.
                var mergedFileName = await _pdfProcessorService.ProcessMarksheetPdfAsync(request.File, request.CollegeUrl);

                if (string.IsNullOrEmpty(mergedFileName))
                {
                    return BadRequest(new { message = "PDF processing resulted in an empty file. No pages could be processed." });
                }

                return Ok(new
                {
                    message = "File processed and merged successfully.",
                    filename = mergedFileName
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"An error occurred during file processing: {ex.Message}" });
            }
        }

        [HttpGet("download/processed/{filename}")]
        [Authorize]
        public async Task<IActionResult> DownloadMergedFile(string filename)
        {
            var processedFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "ProcessedMarksheets");
            var filePath = Path.Combine(processedFolderPath, filename);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound(new { message = $"The requested file '{filename}' was not found on the server." });
            }

            var memory = new MemoryStream();
            await using (var stream = new FileStream(filePath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;

            return File(memory, "application/pdf", filename);
        }
    }
}
