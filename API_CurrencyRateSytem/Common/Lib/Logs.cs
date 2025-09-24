namespace API_CurrencyRateSytem.Common.Lib
{
	public class Logs
	{
		private static readonly object _lock = new object();
		private static readonly string logFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

		static Logs()
		{
			if (!Directory.Exists(logFolder))
			{
				Directory.CreateDirectory(logFolder);
			}
		}

		private static string GetLogFilePath()
		{
			string fileName = $"Logs-{DateTime.Now:dd-MM-yyyy}.txt";
			return Path.Combine(logFolder, fileName);
		}

		public static void Write(string message, string level = "INFO")
		{
			lock (_lock)
			{
				string logEntry = $"[{DateTime.Now:HH:mm:ss}] [{level.ToUpper()}] {message}";
				File.AppendAllText(GetLogFilePath(), logEntry + Environment.NewLine);
			}
		}

		public static void Info(string message) => Write(message, "INFO");
		public static void Warning(string message) => Write(message, "WARNING");
		public static void Error(string message) => Write(message, "ERROR");
		public static void Debug(string message) => Write(message, "DEBUG");

	}
}
