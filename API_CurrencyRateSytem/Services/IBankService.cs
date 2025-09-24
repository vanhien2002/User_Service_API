using API_CurrencyRateSytem.Models;

namespace API_CurrencyRateSytem.Services
{
	public interface IBankService
	{
		public List<Bank> getAll();
		public Task<int> InsertBankAsync(string BankCode, string BankName);
	}
}
