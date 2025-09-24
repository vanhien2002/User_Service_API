using API_CurrencyRateSytem.Models.Company;

namespace API_CurrencyRateSytem.Services
{
	public interface IHealthService
	{
		Task<(CompanyInfo, int)> CheckAPICompany();
	}
}
