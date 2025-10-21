using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.IO.Image;

namespace WebAPI.Services
{
    public interface IPdfService
    {
        Task<(byte[] PdfBytes, string Filename)> GenerateFrontendSubmissionPdf(
            string title,
            string subtitle1,
            string subtitle2,
            IEnumerable<KeyValuePair<string, string>> pairs);
        Task<(byte[] PdfBytes, string Filename)> GenerateMemoPdf(
            string memoText,
            string orgName,
            string outputName,
            int submissionVersionId,
            string? logoImageUrl = null,
            string? signatureImageUrl = null,
            string? signatureName = null,
            string? signatureTitle = null,
            string? officeName = null,
            string? phoneNumber = null,
            string? address = null,
            string? contactInfo = null);
    }

    public class PdfService : IPdfService
    {
        private readonly ILogger<PdfService> _logger;
        private readonly HttpClient _httpClient;

        public PdfService(ILogger<PdfService> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClient = httpClientFactory.CreateClient("default");
        }

        private string SanitizeFilename(string filename)
        {
            // Replace spaces with underscores
            filename = filename.Replace(" ", "_");
            // replace [] and () with underscores
            filename = filename.Replace("[", "_");
            filename = filename.Replace("]", "_");
            filename = filename.Replace("(", "_");
            filename = filename.Replace(")", "_");
            // Replace invalid filename characters with underscores
            filename = string.Join("_", filename.Split(Path.GetInvalidFileNameChars()));
            // Remove any double underscores that may have been created
            filename = filename.Replace("__", "_");
            // Lowercase the filename
            filename = filename.ToLower();
            // Ensure filename isn't too long
            if (filename.Length > 255)
            {
                filename = filename.Substring(0, 255);
            }
            return filename;
        }

        private string GenerateFrontendSubmissionPdfFilename(string title)
        {
            var filename = $"{SanitizeFilename(title)}_submission_{DateTime.UtcNow:dd_MM_yyyy}.pdf";
            return filename;
        }

        public async Task<(byte[] PdfBytes, string Filename)> GenerateFrontendSubmissionPdf(
            string title,
            string subtitle1,
            string subtitle2,
            IEnumerable<KeyValuePair<string, string>> pairs)
        {
            byte[] pdfBytes;
            using (var ms = new MemoryStream())
            {
                var writer = new PdfWriter(ms);
                var pdf = new PdfDocument(writer);
                var document = new Document(pdf);

                // Title
                document.Add(new Paragraph(title)
                    .SetFontSize(16)
                    .SetBold()
                    .SetMarginBottom(20));

                // Subtitles
                if (!string.IsNullOrWhiteSpace(subtitle1))
                {
                    document.Add(new Paragraph(subtitle1));
                }
                if (!string.IsNullOrWhiteSpace(subtitle2))
                {
                    document.Add(new Paragraph(subtitle2));
                }
                document.Add(new Paragraph("").SetMarginBottom(20));

                foreach (var kv in pairs)
                {
                    if (string.IsNullOrWhiteSpace(kv.Key) && string.IsNullOrWhiteSpace(kv.Value))
                        continue;

                    document.Add(new Paragraph(kv.Key)
                        .SetFontSize(12)
                        .SetBold()
                        .SetMarginTop(10));

                    document.Add(new Paragraph(kv.Value ?? string.Empty)
                        .SetMarginBottom(10));
                }

                document.Close();
                pdfBytes = ms.ToArray();
            }

            var filename = GenerateFrontendSubmissionPdfFilename(title);
            return (pdfBytes, filename);
        }


        /// <summary>
        /// Generates a PDF for a memo with customization options.
        /// </summary>
        /// <param name="memoText">The memo content text.</param>
        /// <param name="orgName">The organization name.</param>
        /// <param name="outputName">The output name.</param>
        /// <param name="submissionVersionId">The submission version ID.</param>
        /// <param name="signatureImageUrl">Custom signature image URL.</param>
        /// <param name="signatureName">Custom signature name.</param>
        /// <param name="signatureTitle">Custom signature title.</param>
        /// <param name="officeName">Custom office name.</param>
        /// <param name="phoneNumber">Custom phone number.</param>
        /// <param name="address">Custom address.</param>
        /// <param name="contactInfo">Custom contact info.</param>
        /// <returns>A tuple containing the PDF bytes and filename.</returns>
        public async Task<(byte[] PdfBytes, string Filename)> GenerateMemoPdf(
            string memoText, 
            string orgName, 
            string outputName, 
            int submissionVersionId,
            string? logoImageUrl = null,
            string? signatureImageUrl = null,
            string? signatureName = null,
            string? signatureTitle = null,
            string? officeName = null,
            string? phoneNumber = null,
            string? address = null,
            string? contactInfo = null)
        {
            // Download images once
            ImageData? logoImageData = null;
            ImageData? signatureImageData = null;

            try
            {
                var resolvedLogoUrl = !string.IsNullOrEmpty(logoImageUrl)
                    ? logoImageUrl
                    : "https://upload.wikimedia.org/wikipedia/commons/d/d2/Kalifikazioak_zenbakiekin_eta_koloreekin.png";
                var logoBytes = await _httpClient.GetByteArrayAsync(resolvedLogoUrl);
                logoImageData = ImageDataFactory.Create(logoBytes);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Could not download logo: {Error}", ex.Message);
            }

            try
            {
                // Use custom signature URL if provided, otherwise use default
                var signatureUrl = !string.IsNullOrEmpty(signatureImageUrl) 
                    ? signatureImageUrl 
                    : "https://upload.wikimedia.org/wikipedia/commons/9/91/Signature_example.png";
                
                var signatureBytes = await _httpClient.GetByteArrayAsync(signatureUrl);
                signatureImageData = ImageDataFactory.Create(signatureBytes);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Could not download signature image from {SignatureUrl}: {Error}", 
                    !string.IsNullOrEmpty(signatureImageUrl) ? signatureImageUrl : "default", ex.Message);
            }

            byte[] pdfBytes;
            using (var ms = new MemoryStream())
            {
                var writer = new PdfWriter(ms);
                var pdf = new PdfDocument(writer);
                var document = new Document(pdf);

                // Add logo at the top
                if (logoImageData != null)
                {
                    var logoImage = new Image(logoImageData)
                        .SetMaxWidth(300)
                        .SetMarginBottom(20);
                    document.Add(logoImage);
                }

                // Add memo content
                var memoLines = memoText.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in memoLines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        document.Add(new Paragraph(line.Trim()).SetMarginBottom(10));
                    }
                }

                // Add spacing before signature
                document.Add(new Paragraph("").SetMarginBottom(20));

                // Add signature image
                if (signatureImageData != null)
                {
                    var signatureImage = new Image(signatureImageData)
                        .SetMaxWidth(200)
                        .SetMarginBottom(4);
                    document.Add(signatureImage);
                }

                // Add signature section with custom or default values
                var name = !string.IsNullOrEmpty(signatureName) ? signatureName : "Firstname Lastname, Credential";
                var title = !string.IsNullOrEmpty(signatureTitle) ? signatureTitle : "Title | Unit Name";
                var office = !string.IsNullOrEmpty(officeName) ? officeName : "Office Name";
                var phone = !string.IsNullOrEmpty(phoneNumber) ? phoneNumber : "Cell: (333) 333-3333";
                var addr = !string.IsNullOrEmpty(address) ? address : "123 N Main St, City, State, ZIP";
                var contact = !string.IsNullOrEmpty(contactInfo) ? contactInfo : "email@example.com | department.example.com | website.example.com";

                document.Add(new Paragraph(name)
                    .SetBold()
                    .SetMarginBottom(5));

                document.Add(new Paragraph(title));
                document.Add(new Paragraph(office).SetMarginBottom(10));

                document.Add(new Paragraph(phone));
                document.Add(new Paragraph(addr));
                document.Add(new Paragraph(contact));

                // Add logo at the bottom
                if (logoImageData != null)
                {
                    var logoImage = new Image(logoImageData)
                        .SetMaxWidth(200)
                        .SetMarginTop(20);
                    document.Add(logoImage);
                }

                document.Close();
                pdfBytes = ms.ToArray();
            }

            var filename = "output.pdf";
            _logger.LogInformation("Memo PDF generated");
            return (pdfBytes, filename);
        }

    }
}