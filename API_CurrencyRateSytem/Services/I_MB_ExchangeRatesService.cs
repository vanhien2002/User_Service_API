using API_CurrencyRateSytem.Models;

namespace API_CurrencyRateSytem.Services
{
	public interface I_MB_ExchangeRatesService
	{
		public List<MB_ExchangeRate> GetAll();
	}
}
