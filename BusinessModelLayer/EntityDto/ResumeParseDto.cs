namespace BusinessModelLayer.EntityDto
{
    public sealed class ResumeParseDto
    {
        public Stream FileStream { get; set; } = Stream.Null;
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = "application/octet-stream";
        public long FileLength { get; set; }
        public string Language { get; set; } = "en";
        public bool IncludeRawText { get; set; }
    }
}
