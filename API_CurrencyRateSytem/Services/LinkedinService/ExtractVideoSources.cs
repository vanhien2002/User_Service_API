using API_CurrencyRateSytem.Models.Linkedin;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace API_CurrencyRateSytem.Services.LinkedinService
{
	public class ExtractVideoSources
	{
		public List<VideoSource> ExtractVideoHTML(string html)
		{
			var match = Regex.Match(html, "data-sources=\"(.*?)\"");
			if (match.Success)
			{
				var row = match.Groups[1].Value;
				string decodeValue = WebUtility.HtmlDecode(row);
				var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
				List<VideoSource> scrource = JsonSerializer.Deserialize<List<VideoSource>>(decodeValue, options);

				var match_data_poster_url = Regex.Match(html, "data-poster-url=\"(.*?)\"");
				if (match_data_poster_url.Success)
				{
					var poster_url = match_data_poster_url.Groups[1].Value;
					foreach (var item in scrource)
					{
						item.PosterImage = poster_url;
					}
				}
				return scrource;
			}
			return new List<VideoSource>();
		}
	}
}
