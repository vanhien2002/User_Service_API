using API_CurrencyRateSytem.Models.Linkedin;

namespace API_CurrencyRateSytem.Services.LinkedinService
{
	public class LinkedinDownloadService
	{
		private readonly LinkedHttpClient _httpClient;
		private readonly ExtractVideoSources extractVideoSources;
		public LinkedinDownloadService(LinkedHttpClient client, ExtractVideoSources extractVideo)
		{
			this.extractVideoSources = extractVideo;
			_httpClient = client;
		}
		public async Task<List<VideoSource>> GetHTMLVideoLinked(string url)
		{
			var videoHtml = await _httpClient.GetSearchHtmlAsync(url);

			var listSrc = extractVideoSources.ExtractVideoHTML(videoHtml);
			return listSrc;
		}
	}
}
