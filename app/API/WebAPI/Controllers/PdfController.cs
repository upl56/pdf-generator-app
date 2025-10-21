using WebAPI.Data.DataTransferObjects;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    /// <summary>
    /// Controller for handling PDF generation
    /// </summary>
    [Route("v1/pdf")]
    [ApiController]
    public class PdfController : ControllerBase
    {
        private readonly ILogger<PdfController> _logger;
        private readonly IPdfService _pdfService;

        /// <summary>
        /// Sets up the config for the controller.
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="pdfService"></param>
        public PdfController(
            ILogger<PdfController> logger,
            IPdfService pdfService
        )
        {
            _logger = logger;
            _pdfService = pdfService;
        }
        /// <summary>
        /// Generates a submission-style PDF entirely from frontend-provided fields.
        /// </summary>
        [HttpPost("submission-fe")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DownloadFrontendSubmissionPdf([FromBody] SubmissionPdfRequest request)
        {
            try
            {
                var (pdfBytes, filename) = await _pdfService.GenerateFrontendSubmissionPdf(
                    request.Title,
                    request.Subtitle1,
                    request.Subtitle2,
                    request.Pairs ?? new List<KeyValuePair<string, string>>()
                );

                return File(pdfBytes, "application/pdf", filename);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating FE submission PDF");
                return StatusCode(500, "Error generating FE submission PDF");
            }
        }

        // Removed endpoints that interact with submission versions

        /// <summary>
        /// Downloads a PDF of a custom memo with customizable fields without requiring a submission version ID.
        /// This endpoint allows customization of signature fields and signature image.
        /// </summary>
        /// <param name="request">The memo request containing custom fields and signature URL.</param>
        /// <returns>A PDF file of the memo.</returns>
        [HttpPost("memo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DownloadMemoPdf([FromBody] MemoPDFRequest request)
        {
            try
            {
                _logger.LogInformation("Public memo PDF download requested (no submission version)");

                // Use generic identifiers since no submission version is provided
                var orgName = "My Organization Name";
                var outputName = "Custom Memo";

                var (pdfBytes, filename) = await _pdfService.GenerateMemoPdf(
                    request.MemoText,
                    orgName,
                    outputName,
                    0, // no submission version id
                    request.LogoImageUrl,
                    request.SignatureImageUrl,
                    request.SignatureName,
                    request.SignatureTitle,
                    request.OfficeName,
                    request.PhoneNumber,
                    request.Address,
                    request.ContactInfo
                );

                _logger.LogInformation("Successfully generated memo PDF (no submission version)");
                return File(pdfBytes, "application/pdf", filename);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating memo PDF (no submission version)");
                return StatusCode(500, "Error generating memo PDF");
            }
        }
    }
}
