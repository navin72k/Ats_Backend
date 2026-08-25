using BusinessModelLayer.EntityDto;
using BusinessService.IService;
using System.Text.Json;

namespace BaseApplication.ResumeParser
{
    public sealed class ResumeParserBase
    {
        private const long MaximumFileSize = 10 * 1024 * 1024;
        private static readonly HashSet<string> AllowedExtensions =
            new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".doc", ".docx" };

        private readonly IResumeParserService _resumeParserService;

        public ResumeParserBase(IResumeParserService resumeParserService)
        {
            _resumeParserService = resumeParserService;
        }

        public Task<JsonElement> ParseAsync(
            ResumeParseDto request,
            CancellationToken cancellationToken = default)
        {
            if (request.FileLength <= 0)
            {
                throw new ArgumentException("A non-empty resume file is required.");
            }

            if (request.FileLength > MaximumFileSize)
            {
                throw new ResumeFileTooLargeException(MaximumFileSize);
            }

            var extension = Path.GetExtension(request.FileName);
            if (!AllowedExtensions.Contains(extension))
            {
                throw new ArgumentException("Only PDF, DOC, and DOCX resume files are supported.");
            }

            if (string.IsNullOrWhiteSpace(request.Language))
            {
                request.Language = "en";
            }

            return _resumeParserService.ParseAsync(request, cancellationToken);
        }
    }

    public sealed class ResumeFileTooLargeException : Exception
    {
        public ResumeFileTooLargeException(long maximumFileSize)
            : base($"Resume file exceeds the maximum size of {maximumFileSize / 1024 / 1024} MB.")
        {
        }
    }
}
