using System.ComponentModel.DataAnnotations;

namespace AtsProject.Controllers.Module.ResumeParser.Request
{
    public sealed class ParseResumeRequest
    {
        [Required]
        public IFormFile File { get; set; } = default!;

        public string Language { get; set; } = "en";
        public bool IncludeRawText { get; set; }
    }
}
