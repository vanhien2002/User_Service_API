using API_CurrencyRateSytem.Models.DBContextModel;
using API_CurrencyRateSytem.Repositories.Interfaces;

namespace API_CurrencyRateSytem.Repositories.ImplementInterfaces
{
	public class RefreshTokenRepository : IRefreshTokenRepository
	{
		private readonly CurrencyRateSystemContext context;
		public RefreshTokenRepository(CurrencyRateSystemContext context)
		{
			this.context = context;
		}
		public async Task<List<RefreshToken>> GetAll()
		{
			return context.RefreshTokens.ToList();
		}
		public Task Add(RefreshToken refreshToken)
		{
			context.RefreshTokens.Add(refreshToken);
			context.SaveChanges();
			return Task.CompletedTask;
		}
		public RefreshToken GetToken(string token)
		{
			return context.RefreshTokens.FirstOrDefault(item => item.Token.Equals(token)) ?? new RefreshToken();
		}
		public void Delete(string token)
		{
			var refreshToken = context.RefreshTokens.FirstOrDefault(item => item.Token.Equals(token));
			if (refreshToken is not null)
			{
				context.RefreshTokens.Remove(refreshToken);
				context.SaveChanges();
			}
		}
	}
}
