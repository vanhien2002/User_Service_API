using API_CurrencyRateSytem.Models;
using API_CurrencyRateSytem.Repositories.Interfaces;

namespace API_CurrencyRateSytem.Services
{
    public class MB_ExchangeRetesService : I_MB_ExchangeRatesService
	{
		private readonly I_MB_ExchangeRateRepository repository;
		public MB_ExchangeRetesService(I_MB_ExchangeRateRepository i_MB_ExchangeRateRepository)
		{
			repository = i_MB_ExchangeRateRepository;
		}
		public List<MB_ExchangeRate> GetAll()
		{
			return repository.GetAll();
		}
	}
}
