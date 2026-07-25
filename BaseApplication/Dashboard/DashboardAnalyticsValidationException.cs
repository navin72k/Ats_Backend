namespace BaseApplication.Dashboard
{
    public class DashboardAnalyticsValidationException : Exception
    {
        public DashboardAnalyticsValidationException(
            string code,
            string message,
            Dictionary<string, string[]> errors)
            : base(message)
        {
            Code = code;
            Errors = errors;
        }

        public string Code { get; }
        public Dictionary<string, string[]> Errors { get; }
    }
}
