using API_CurrencyRateSytem.Models;

namespace API_CurrencyRateSytem.Repositories.Interfaces
{
	public interface IBanksRepository
	{
		List<Bank> GetAll();
		Task<int> InsertBankAsync(Bank bank);
		Task<Bank> GetBankByBankCode(string bankCode);
	}
}
