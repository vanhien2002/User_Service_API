using API_CurrencyRateSytem.Models.DBContextModel;

namespace API_CurrencyRateSytem.Repositories.Interfaces
{
	public interface IUserRepository
	{
		public User GetByUserId(int id);
		public Task<User> GetByUserName(string userName);
		public Task<int> Add(User user);
		public Task<bool> CheckIsContainByUserName(string userName);
	}
}
