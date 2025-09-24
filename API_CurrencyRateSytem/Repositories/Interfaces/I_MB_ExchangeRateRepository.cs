using API_CurrencyRateSytem.Models;

namespace API_CurrencyRateSytem.Repositories.Interfaces
{
	public interface I_MB_ExchangeRateRepository
	{
		public List<MB_ExchangeRate> GetAll();
	}
}
