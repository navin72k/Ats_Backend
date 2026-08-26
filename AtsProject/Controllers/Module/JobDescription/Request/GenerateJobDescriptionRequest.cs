using System.ComponentModel.DataAnnotations;

namespace AtsProject.Controllers.Module.JobDescription.Request
{
    public sealed class GenerateJobDescriptionRequest
    {
        [Required]
        public string? ExternalJobId { get; set; } = string.Empty;
        public string? CompanyId { get; set; }

        public string? DepartmentId { get; set; }

        public string? DesignationId { get; set; }

        public string? JobTitle { get; set; } = string.Empty;

        public string? SectionId { get; set; }

        public IReadOnlyCollection<string?> CriticalSkillIds { get; set; } = [];
        public IReadOnlyCollection<string?> SoftSkillIds { get; set; } = [];
        public IReadOnlyCollection<string?> OptionalSkillIds { get; set; } = [];

        public decimal? ExperienceMin { get; set; }
        public decimal? ExperienceMax { get; set; }

        public string? Qualification { get; set; } = string.Empty;

        public string? LocationId { get; set; }

        public string? EmploymentType { get; set; } = string.Empty;
        public string? WorkMode { get; set; } = string.Empty;

        public string? AdditionalInstructions { get; set; }
    }
}
