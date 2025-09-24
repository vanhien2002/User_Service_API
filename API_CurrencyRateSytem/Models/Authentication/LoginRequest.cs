namespace API_CurrencyRateSytem.Models.Authentication
{
	public class LoginRequest
	{
		public LoginRequest(string userName, string password)
		{
			this.UserName = userName;
			this.Password = password;
		}
		public int UserId { get; set; }
		public string? UserName { get; set; }
		public string? Password { get; set; }
		public string? RefreshToken { get; set; }
	}
}
