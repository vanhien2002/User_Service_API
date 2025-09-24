namespace API_CurrencyRateSytem.Models.Authentication
{
	public class LoginResponse
	{
		public LoginResponse() { }
		public LoginResponse(string userName, string accessToken, int ExpiresIn, string refreshToken)
		{
			this.UserName = userName;
			this.AccessToken = accessToken;
			this.ExpiresIn = ExpiresIn;
			this.RefreshToken = refreshToken;

		}
		public string? UserName { get; set; }
		public string? AccessToken { get; set; }
		public int ExpiresIn { get; set; }
		public string? RefreshToken { get; set; }
	}
}
