namespace BusinessModelLayer.EntityDto
{
    public sealed class ApiConfigurationDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ApiUrl { get; set; } = string.Empty;
        public string? ApiKey { get; set; }
    }
}
