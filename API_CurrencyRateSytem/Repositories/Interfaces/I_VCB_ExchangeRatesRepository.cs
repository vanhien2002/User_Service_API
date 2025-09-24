using API_CurrencyRateSytem.Models;

namespace API_CurrencyRateSytem.Repositories.Interfaces
{
    public interface I_VCB_ExchangeRatesRepository
    {
        public void InsertExchangeRates(VCB_ExchangeRate Exchange);
        public void InsertListExchangeRates(List<VCB_ExchangeRate> Exchanges);
        public List<VCB_ExchangeRate> GetAll();
        public List<VCB_ExchangeRate> GetListDate(DateTime date);
    }
}
