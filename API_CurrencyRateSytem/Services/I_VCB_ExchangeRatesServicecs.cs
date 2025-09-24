using API_CurrencyRateSytem.Models;

namespace API_CurrencyRateSytem.Services
{
	public interface I_VCB_ExchangeRatesServicecs
	{
		public void InsertExchangeRates(VCB_ExchangeRate Exchange);
		public void InsertListExchangeRates(List<VCB_ExchangeRate> Exchanges);
		public List<VCB_ExchangeRate> GetAll();
		public List<VCB_ExchangeRate> GetByDate(DateTime date);
	}
}
