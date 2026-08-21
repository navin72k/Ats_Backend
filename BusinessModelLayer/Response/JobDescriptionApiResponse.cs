using System.Text.Json.Serialization;

namespace BusinessModelLayer.Response
{
    public sealed class JobDescriptionApiResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public JobDescriptionData? Data { get; set; }
    }

    public sealed class JobDescriptionData
    {
        [JsonPropertyName("job_title")]
        public string JobTitle { get; set; } = string.Empty;

        [JsonPropertyName("job_summary")]
        public string JobSummary { get; set; } = string.Empty;

        [JsonPropertyName("responsibilities")]
        public IReadOnlyCollection<string> Responsibilities { get; set; } = [];

        [JsonPropertyName("required_skills")]
        public IReadOnlyCollection<string> RequiredSkills { get; set; } = [];

        [JsonPropertyName("preferred_skills")]
        public IReadOnlyCollection<string> PreferredSkills { get; set; } = [];

        [JsonPropertyName("soft_skills")]
        public IReadOnlyCollection<string> SoftSkills { get; set; } = [];

        [JsonPropertyName("qualifications")]
        public IReadOnlyCollection<string> Qualifications { get; set; } = [];

        [JsonPropertyName("experience")]
        public string Experience { get; set; } = string.Empty;

        [JsonPropertyName("employment_details")]
        public JobDescriptionEmploymentDetails? EmploymentDetails { get; set; }

        [JsonPropertyName("full_description_markdown")]
        public string FullDescriptionMarkdown { get; set; } = string.Empty;

        [JsonPropertyName("generation_id")]
        public string GenerationId { get; set; } = string.Empty;

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("created_at")]
        public DateTimeOffset CreatedAt { get; set; }
    }

    public sealed class JobDescriptionEmploymentDetails
    {
        [JsonPropertyName("location")]
        public string Location { get; set; } = string.Empty;

        [JsonPropertyName("employment_type")]
        public string EmploymentType { get; set; } = string.Empty;

        [JsonPropertyName("work_mode")]
        public string WorkMode { get; set; } = string.Empty;
    }
}
