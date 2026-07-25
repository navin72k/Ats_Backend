using System.Globalization;
using BusinessModelLayer.NonEntity;

namespace BaseApplication.Dashboard
{
    public class DashboardDateRangeResolver
    {
        private const int MaximumRangeDays = 366;
        private const string DateFormat = "yyyy-MM-dd";

        public DashboardAnalyticsRange Resolve(
            string? fromDate,
            string? toDate,
            string? timeZone,
            DateTime utcNow)
        {
            var resolvedTimeZone = ResolveTimeZone(timeZone);
            var localToday = DateOnly.FromDateTime(
                TimeZoneInfo.ConvertTimeFromUtc(
                    DateTime.SpecifyKind(utcNow, DateTimeKind.Utc),
                    resolvedTimeZone));

            var resolvedFromDate = ParseDate(fromDate, "fromDate") ?? localToday.AddDays(-30);
            var resolvedToDate = ParseDate(toDate, "toDate") ?? localToday;

            if (resolvedFromDate > resolvedToDate)
            {
                throw new DashboardAnalyticsValidationException(
                    "DASHBOARD_INVALID_DATE_RANGE",
                    "The selected dashboard date range is invalid.",
                    new Dictionary<string, string[]>
                    {
                        ["fromDate"] = ["fromDate must be on or before toDate."]
                    });
            }

            if (resolvedToDate.DayNumber - resolvedFromDate.DayNumber + 1 > MaximumRangeDays)
            {
                throw new DashboardAnalyticsValidationException(
                    "DASHBOARD_DATE_RANGE_TOO_LARGE",
                    "The selected dashboard date range exceeds the allowed maximum.",
                    new Dictionary<string, string[]>
                    {
                        ["fromDate"] = [$"The inclusive date range cannot exceed {MaximumRangeDays} days."]
                    });
            }

            return new DashboardAnalyticsRange
            {
                FromDate = resolvedFromDate,
                ToDate = resolvedToDate,
                TimeZone = resolvedTimeZone.Id
            };
        }

        private static DateOnly? ParseDate(string? value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            if (DateOnly.TryParseExact(
                value,
                DateFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsedDate))
            {
                return parsedDate;
            }

            throw new DashboardAnalyticsValidationException(
                "DASHBOARD_INVALID_DATE",
                "One or more dashboard dates are invalid.",
                new Dictionary<string, string[]>
                {
                    [fieldName] = [$"{fieldName} must use the format {DateFormat}."]
                });
        }

        private static TimeZoneInfo ResolveTimeZone(string? timeZone)
        {
            var requestedTimeZone = string.IsNullOrWhiteSpace(timeZone)
                ? TimeZoneInfo.Utc.Id
                : timeZone.Trim();

            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(requestedTimeZone);
            }
            catch (TimeZoneNotFoundException)
            {
                throw InvalidTimeZone();
            }
            catch (InvalidTimeZoneException)
            {
                throw InvalidTimeZone();
            }
        }

        private static DashboardAnalyticsValidationException InvalidTimeZone()
        {
            return new DashboardAnalyticsValidationException(
                "DASHBOARD_INVALID_TIME_ZONE",
                "The selected dashboard time zone is invalid.",
                new Dictionary<string, string[]>
                {
                    ["timeZone"] = ["timeZone must be a valid time-zone identifier."]
                });
        }
    }
}
