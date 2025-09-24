using System.Text.Json.Serialization;

namespace API_CurrencyRateSytem.Models.Linkedin
{
	public class VideoSource
	{
		[JsonPropertyName("src")]
		public string Src { get; set; }

		[JsonPropertyName("type")]
		public string Type { get; set; }

		[JsonPropertyName("data-bitrate")]
		public int DataBitrate { get; set; }
		[JsonPropertyName("data-poster-url")]
		public string PosterImage { get; set; }
	}
}
