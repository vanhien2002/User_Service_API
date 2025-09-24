using API_CurrencyRateSytem.Common;
using API_CurrencyRateSytem.Services.LinkedinService;
using Microsoft.AspNetCore.Mvc;

namespace API_CurrencyRateSytem.Controllers.LinkedinDownload
{
	public class LinkedinController : Controller
	{
		private readonly LinkedinDownloadService _service;
		public LinkedinController(LinkedinDownloadService linkedDownload) { _service = linkedDownload; }
		[HttpPost]
		[Route(RouterCommon.LinkedinDownload.Index)]
		public async Task<IActionResult> Index(string url)
		{
			var result = await _service.GetHTMLVideoLinked(url);
			return Ok(result);
		}
	}
}
