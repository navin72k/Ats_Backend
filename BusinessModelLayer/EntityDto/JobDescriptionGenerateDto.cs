using System.Text.Json.Serialization;

namespace BusinessModelLayer.EntityDto
{
    public sealed class JobDescriptionGenerateDto
    {
        public string? ExternalJobId { get; set; } = string.Empty;
        public string? CompanyId { get; set; }
        public string? DepartmentId { get; set; }
        public string? DesignationId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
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
        public string? CreatedBy { get; set; }
    }

    public sealed class JobDescriptionApiPayload
    {
        [JsonPropertyName("external_job_id")]
        public string? ExternalJobId { get; set; } = string.Empty;

        [JsonPropertyName("company_name")]
        public string? CompanyName { get; set; } = string.Empty;

        [JsonPropertyName("department_name")]
        public string? DepartmentName { get; set; } = string.Empty;

        [JsonPropertyName("designation_name")]
        public string? DesignationName { get; set; } = string.Empty;

        [JsonPropertyName("job_title")]
        public string? JobTitle { get; set; } = string.Empty;

        [JsonPropertyName("section_name")]
        public string? SectionName { get; set; } = string.Empty;

        [JsonPropertyName("critical_skills")]
        public IReadOnlyCollection<string?> CriticalSkills { get; set; } = [];

        [JsonPropertyName("soft_skills")]
        public IReadOnlyCollection<string?> SoftSkills { get; set; } = [];

        [JsonPropertyName("optional_skills")]
        public IReadOnlyCollection<string?> OptionalSkills { get; set; } = [];

        [JsonPropertyName("experience_min")]
        public decimal? ExperienceMin { get; set; }

        [JsonPropertyName("experience_max")]
        public decimal? ExperienceMax { get; set; }

        [JsonPropertyName("qualification")]
        public string? Qualification { get; set; } = string.Empty;

        [JsonPropertyName("location")]
        public string? Location { get; set; } = string.Empty;

        [JsonPropertyName("employment_type")]
        public string? EmploymentType { get; set; } = string.Empty;

        [JsonPropertyName("work_mode")]
        public string? WorkMode { get; set; } = string.Empty;

        [JsonPropertyName("additional_instructions")]
        public string? AdditionalInstructions { get; set; }

        [JsonPropertyName("created_by")]
        public string? CreatedBy { get; set; }
    }
}
