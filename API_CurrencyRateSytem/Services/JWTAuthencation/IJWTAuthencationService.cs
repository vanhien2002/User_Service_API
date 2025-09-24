using API_CurrencyRateSytem.Models.Authentication;

namespace API_CurrencyRateSytem.Services.JWTAuthencation
{
	public interface IJWTAuthencationService
	{
		Task<LoginResponse> Authencation(LoginRequest loginRequest);
		string GenerateRefreshToken(int userID);
		public Task<LoginResponse> ValidateRefreshToken(string token);
	}
}
