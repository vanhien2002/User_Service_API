using System.Net;
using System.Net.Http.Headers;

namespace API_CurrencyRateSytem.Services.LinkedinService
{
	public class LinkedHttpClient
	{
		private readonly string _proxyHost = "hndc25.proxyxoay.net";
		private readonly int _proxyPort = 27972;
		private readonly string proxy_url_port = "http://hndc25.proxyxoay.net:27972";
		private readonly string username = "viproxy";
		private readonly string password = "mkproxy579";

		public async Task<string> GetSearchHtmlAsync(string url)
		{
			if (String.IsNullOrEmpty(url))
			{
				return null;
			}
			// Cấu hình proxy
			var proxy = new WebProxy
			{
				Address = new Uri(proxy_url_port),
				BypassProxyOnLocal = false,
				UseDefaultCredentials = false,
				Credentials = new NetworkCredential(username, password)
			};

			var handler = new HttpClientHandler
			{
				Proxy = proxy,
				UseProxy = true,
				AllowAutoRedirect = true,
				AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
			};

			using var client = new HttpClient(handler);

			// Cấu hình headers
			client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
			client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/html"));
			client.DefaultRequestHeaders.AcceptLanguage.ParseAdd("en-US,en;q=0.9");
			client.DefaultRequestHeaders.Connection.Add("keep-alive");

			// Gửi request
			try
			{
				var response = await client.GetAsync(url);
				var finalUrl = response.RequestMessage?.RequestUri?.ToString();
				Console.WriteLine($"Final URL: {finalUrl}");

				if (response.IsSuccessStatusCode)
				{
					var htmlContent = await response.Content.ReadAsStringAsync();
					return htmlContent;
				}
				else
				{
					return $"Request failed with status: {response.StatusCode}";
				}
			}
			catch (Exception ex)
			{
				return $"Error occurred: {ex.Message}";
			}
		}
	}
}
