namespace WebAPI.Data.DataTransferObjects
{
    public class SubmissionPdfRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Subtitle1 { get; set; } = string.Empty;
        public string Subtitle2 { get; set; } = string.Empty;
        public List<KeyValuePair<string, string>> Pairs { get; set; } = new();
    }
}


