namespace API_CurrencyRateSytem.Services.JWTAuthencation
{
	public interface IValidatePasswordService
	{
		public string GeneratePassword(string password);
		public bool VerifyPassword(string password, string hashedPassword);
	}
}
