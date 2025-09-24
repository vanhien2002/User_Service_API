using API_CurrencyRateSytem.Models;
using API_CurrencyRateSytem.Repositories.Interfaces;

namespace API_CurrencyRateSytem.Services
{
    public class BankService : IBankService
	{
		private readonly IBanksRepository _bankRepository;
		public BankService(IBanksRepository bankRepository)
		{
			_bankRepository = bankRepository;
		}
		public List<Bank> getAll()
		{
			return _bankRepository.GetAll();
		}
		public Task<int> InsertBankAsync(string BankCode, string BankName)
		{
			var bank = _bankRepository.GetBankByBankCode(BankCode);
			if (bank != null)
			{
				//bank đã tồn tại
				return Task.FromResult(0);
			}
			//Insert bank thành công
			return Task.FromResult(1);
		}
	}
}
