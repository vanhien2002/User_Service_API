using API_CurrencyRateSytem.Common;
using API_CurrencyRateSytem.Common.Company;
using API_CurrencyRateSytem.Common.Lib;
using API_CurrencyRateSytem.Services.Company;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace API_CurrencyRateSytem.Controllers
{
	public class CompanyController : Controller
	{
		private readonly CompanyService _companyService;
		private readonly IConfiguration _config;
		private SearchValidatorService _validate;

		public CompanyController(CompanyService companyService, IConfiguration _config, SearchValidatorService searchValidate)
		{
			_companyService = companyService;
			this._config = _config;
			this._validate = searchValidate;
		}

		[HttpGet]
		[Route(RouterCommon.Company.GetBy_MST)]
		public async Task<IActionResult> Index(string search, string type)
		{
			#region Ghi log
			string textLog = $"search: {search} - type: {type}";
			Logs.Info(textLog);
			#endregion

			#region Validatetor
			var (isValidate, ErrorMessage) = _validate.Validate(search, type);
			if (!isValidate)
			{
				return BadRequest(ErrorMessage);
			}
			#endregion

			#region call service
			switch (type)
			{
				case CompanyCommon.TypeRequest.Auto:
					{
						var result = await _companyService.Main_GetAutoAsync(search);
						return Ok(result);
					}
				case CompanyCommon.TypeRequest.CCCD:
				case CompanyCommon.TypeRequest.TaxCodeEnterprise:
				case CompanyCommon.TypeRequest.TaxCodeProfile:
					{
						var result = await _companyService.Main_GetCompanyAsync(search, type, null);
						return Ok(result);
					}
				case CompanyCommon.TypeRequest.CompanyName:
				case CompanyCommon.TypeRequest.DirectorName:
					{
						var result = await _companyService.Main_GetListCompanyAsync(search, type);
						return Ok(result);
					}
				default:
					return BadRequest(ErrorMessage);
			}
			#endregion
		}
		[HttpGet]
		[Route(RouterCommon.Company.Doc)]
		public async Task<IActionResult> Document()
		{
			string doc = @"
API Hướng dẫn sử dụng

GET /[controller]/Index

Tham số truy vấn:
- search (bắt buộc): Từ khóa tìm kiếm (ví dụ: mã số thuế, tên công ty, CCCD,...)
- type (bắt buộc): Loại tìm kiếm, có các giá trị:
    + identity: Tìm theo CCCD
    + taxCode: Tìm theo mã số thuế doanh nghiệp
    + taxCodeProfile: Tìm theo mã số thuế hồ sơ
    + companyName: Tìm theo tên công ty
    + directorName: Tìm theo tên người đại diện

Phản hồi:
- Nếu type = identity, taxCode, taxCodeProfile: Trả về thông tin chi tiết một công ty.
- Nếu type = companyName, directorName: Trả về danh sách các công ty phù hợp.

Ví dụ:
GET https://kkhh.online/api/company?search=0123456789&type=identity
GET https://kkhh.online/api/company?search=Công ty phần mềm&type=companyName
";

			return Content(doc, "text/plain; charset=utf-8");
		}
		[HttpGet, HttpHead]
		[Route("api/company/check")]
		public async Task<IActionResult> Health()
		{
			bool c_cpu = true;
			try
			{
				double cpuUse = 0;
				string msg = "";
				string cpuStatus = "0";
				if (c_cpu)
				{
					var cpu = GetCpuUsageForProcess();
					cpuUse = Math.Round(cpu);
					cpuStatus = cpuUse.ToString();
				}
				if (cpuUse > 50)
				{
					msg = "Higth CPU";
					Response.StatusCode = 500;
				}
				var result = await _companyService.Main_GetAutoAsync(_config["CompanySetting:DefaultTaxCode"]);
				if (!result.Status.Equals("200"))
				{
					Response.StatusCode = 500;
					msg = "Không có dữ liệu";
				}
				return new JsonResult(new { Success = true, Data = msg, CPU_USE = cpuStatus });
			}
			catch (Exception ex)
			{
				Response.StatusCode = 500;
				return new JsonResult(new { Success = false, Message = ex.Message });//500: loi ngoai le
			}
		}
		[NonAction]
		private static double GetCpuUsageForProcess()
		{
			var startTime = DateTime.UtcNow;
			var startCpuUsage = Process.GetCurrentProcess().TotalProcessorTime;
			Thread.Sleep(1000);
			var endTime = DateTime.UtcNow;
			var endCpuUsage = Process.GetCurrentProcess().TotalProcessorTime;
			var cpuUsedMs = (endCpuUsage - startCpuUsage).TotalMilliseconds;
			var totalMsPassed = (endTime - startTime).TotalMilliseconds;
			var cpuUsageTotal = cpuUsedMs / (Environment.ProcessorCount * totalMsPassed);
			return cpuUsageTotal * 100;
		}
	}
}
