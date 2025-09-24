using API_CurrencyRateSytem.Models.Company;
using API_CurrencyRateSytem.Services.Company;

namespace API_CurrencyRateSytem.Services
{
	public class HealthService : IHealthService
	{
		public HealthService()
		{
		}
		public async Task<(CompanyInfo, int)> CheckAPICompany()
		{
			string textError = "";
			string url = "https://kkhh.online/api/company?search=8633&type=auto";

			CompanyHttpClient client = new CompanyHttpClient();
			var result = await client.GetSearchHtmlAsync(url);
			CompanyInfo companyInfo = CompanyParse.ParseHTML_EnterpriseTaxCode_Detail(result);
			return (companyInfo, 200);
		}
	}
}
