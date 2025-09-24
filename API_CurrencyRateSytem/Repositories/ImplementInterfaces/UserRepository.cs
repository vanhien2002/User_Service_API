using API_CurrencyRateSytem.Models.DBContextModel;
using API_CurrencyRateSytem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API_CurrencyRateSytem.Repositories.ImplementInterfaces
{
	public class UserRepository : IUserRepository
	{
		private readonly CurrencyRateSystemContext context;
		public UserRepository(CurrencyRateSystemContext context) { this.context = context; }
		public User GetByUserId(int id)
		{
			var user = context.Users.FirstOrDefault(user => user.Id == id);
			return user!;
		}
		public async Task<User?> GetByUserName(string userName)
		{
			var result = context.Users.FirstOrDefault(item => item.UserName == userName);
			return result ?? new User();
		}
		public async Task<int> Add(User user)
		{
			try
			{
				await context.Users.AddAsync(user);
				await context.SaveChangesAsync();
				return 1;
			}
			catch (Exception ex) { return 0; }
		}
		public async Task<bool> CheckIsContainByUserName(string userName)
		{
			var isContain = await context.Users.FirstOrDefaultAsync(item => item.UserName.Equals(userName));

			return isContain != null; // true is contain: false is not contain
		}
	}
}
