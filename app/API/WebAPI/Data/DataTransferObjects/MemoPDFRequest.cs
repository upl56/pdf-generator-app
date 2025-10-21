using System.ComponentModel.DataAnnotations;

namespace WebAPI.Data.DataTransferObjects
{
    /// <summary>
    /// Request model for memo PDF generation with prefilled fields and custom signature
    /// </summary>
    public class MemoPDFRequest
    {
        /// <summary>
        /// The memo text content
        /// </summary>
        public string MemoText { get; set; } = string.Empty;

        /// <summary>
        /// Custom logo image URL. If not provided, defaults to logo image from the public folder.
        /// </summary>
        public string? LogoImageUrl { get; set; }

        /// <summary>
        /// Custom signature image URL. If not provided, defaults to signature image from the public folder.
        /// </summary>
        public string? SignatureImageUrl { get; set; }

        /// <summary>
        /// Custom name for the signature section. 
        /// </summary>
        public string? SignatureName { get; set; }

        /// <summary>
        /// Custom title for the signature section.
        /// </summary>
        public string? SignatureTitle { get; set; }

        /// <summary>
        /// Custom office name.
        /// </summary>
        public string? OfficeName { get; set; }

        /// <summary>
        /// Custom phone number. 
        /// </summary>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Custom address. 
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Custom email and website links.
        /// </summary>
        public string? ContactInfo { get; set; }
    }
}
