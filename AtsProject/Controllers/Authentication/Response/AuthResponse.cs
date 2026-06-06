namespace AtsProject.Controllers.Authentication.Response
{
    public class AuthResponse
    {
        public string token { get; set; }
        public DateTime? LoginTime { get; set; }
        // Expiry period in minutes
        public int? ExpiryMinutes { get; set; }
        // Exact expiry timestamp (UTC)
        public DateTime? ExpiryAt { get; set; }
        // Local timestamps with offset for client-friendly display
        public DateTimeOffset? LoginTimeOffset { get; set; }
        public DateTimeOffset? ExpiryAtOffset { get; set; }
        // Server local timezone identifier
        public string? TimeZoneId { get; set; }
    }
}
