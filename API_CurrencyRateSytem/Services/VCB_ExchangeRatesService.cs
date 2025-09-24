using API_CurrencyRateSytem.Models;
using API_CurrencyRateSytem.Repositories.Interfaces;

namespace API_CurrencyRateSytem.Services
{
    public class VCB_ExchangeRatesService : I_VCB_ExchangeRatesServicecs
	{
		private readonly I_VCB_ExchangeRatesRepository _repository;
		public VCB_ExchangeRatesService(I_VCB_ExchangeRatesRepository repository)
		{
			this._repository = repository;
		}
		public List<VCB_ExchangeRate> GetAll()
		{
			var result = _repository.GetAll();
			return result;
		}
		public List<VCB_ExchangeRate> GetByDate(DateTime date)
		{
			if (date == null) { return null; }
			List<VCB_ExchangeRate> result = _repository.GetListDate(date);
			return result;
		}
		public void InsertExchangeRates(VCB_ExchangeRate Exchange)
		{
			if (Exchange == null) return;
			_repository.InsertExchangeRates(Exchange);
		}
		public void InsertListExchangeRates(List<VCB_ExchangeRate> Exchanges)
		{
			if (Exchanges.Count == 0) return;
			_repository.InsertListExchangeRates(Exchanges);
		}

	}
}
