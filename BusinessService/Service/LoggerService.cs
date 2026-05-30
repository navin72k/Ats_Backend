using BusinessService.IService;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessService.Service
{
    public class LoggerService: ILoggerService
    {
        public async Task Add(string message)
        {
            await Add("INFO", message);
        }

        public async Task Add(string statuscode, string message)
        {
            var virtualPath = "~/AtsProject/AtsProject/Logs";
            var cleanPath = virtualPath.Replace("~/", "").Replace("~", "");
            var filepath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, cleanPath);

            // 2. Generate the safe filename (adding a .txt or .log extension)
            var Tdate = DateOnly.FromDateTime(DateTime.Now);
            var filename = $"Logs_{Tdate.ToString("yyyy-MM-dd")}.txt";

            // 3. Ensure the folder exists on the hard drive
            if (!Directory.Exists(filepath))
            {
                Directory.CreateDirectory(filepath);
            }

            // 4. Combine the folder path with the FILENAME (not the message text)
            var fileFullpath = Path.Combine(filepath, filename);

            // 5. Example: If you want to write your 'message' variable to that file now:
            // var message = "Error: Something went wrong!";
            // File.AppendAllText(fileFullpath, message + Environment.NewLine);
            // 3. Format the log line with current time stamp: "2026-05-30 01:14:25: Error getting"
            // Using DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") ensures a precise timestamp for the log entry.
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string logEntry = $"{timestamp} : {statuscode} : {message}{Environment.NewLine}";

            // 4. Append the message to the file without overwriting existing data
            await File.AppendAllTextAsync(fileFullpath, logEntry);
        }
    }
}
