using API_CurrencyRateSytem.Models.DBContextModel;

namespace API_CurrencyRateSytem.Repositories.Interfaces
{
	public interface IRefreshTokenRepository
	{
		public Task<List<RefreshToken>> GetAll();
		public Task Add(RefreshToken refreshToken);
		public RefreshToken GetToken(string token);
		public void Delete(string token);
	}
}
