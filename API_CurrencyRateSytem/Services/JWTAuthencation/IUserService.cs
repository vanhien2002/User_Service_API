using API_CurrencyRateSytem.Models;
using API_CurrencyRateSytem.Models.DBContextModel;

namespace API_CurrencyRateSytem.Services.JWTAuthencation
{
	public interface IUserService
	{
		public Task<ServiceResult<User>> Add(string userName, string passWord);
	}
}
