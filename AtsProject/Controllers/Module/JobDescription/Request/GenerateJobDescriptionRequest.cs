using System.ComponentModel.DataAnnotations;

namespace AtsProject.Controllers.Module.JobDescription.Request
{
    public sealed class GenerateJobDescriptionRequest
    {
        [Required]
        public string ExternalJobId { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int CompanyId { get; set; }

        [Range(1, int.MaxValue)]
        public int DepartmentId { get; set; }

        [Range(1, int.MaxValue)]
        public int DesignationId { get; set; }

        [Required]
        public string JobTitle { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int? SectionId { get; set; }

        public IReadOnlyCollection<int> CriticalSkillIds { get; set; } = [];
        public IReadOnlyCollection<int> SoftSkillIds { get; set; } = [];
        public IReadOnlyCollection<int> OptionalSkillIds { get; set; } = [];

        [Range(0, 100)]
        public decimal ExperienceMin { get; set; }

        [Range(0, 100)]
        public decimal ExperienceMax { get; set; }

        [Required]
        public string Qualification { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int LocationId { get; set; }

        [Required]
        public string EmploymentType { get; set; } = string.Empty;

        [Required]
        public string WorkMode { get; set; } = string.Empty;

        public string? AdditionalInstructions { get; set; }
    }
}
