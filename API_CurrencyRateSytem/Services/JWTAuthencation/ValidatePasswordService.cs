using System.Security.Cryptography;

namespace API_CurrencyRateSytem.Services.JWTAuthencation
{
	public class ValidatePasswordService : IValidatePasswordService
	{
		private const int SaltSize = 16;
		private const int KeySize = 32;
		private const int Iterations = 10000;
		public string GeneratePassword(string password)
		{
			using var rng = RandomNumberGenerator.Create();
			byte[] salt = new byte[SaltSize];
			rng.GetBytes(salt);

			using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
			byte[] key = pbkdf2.GetBytes(KeySize);

			byte[] hashBytes = new byte[1 + SaltSize + KeySize];
			hashBytes[0] = 0x01;
			Buffer.BlockCopy(salt, 0, hashBytes, 1, SaltSize);
			Buffer.BlockCopy(key, 0, hashBytes, 1 + SaltSize, KeySize);

			return Convert.ToBase64String(hashBytes);
		}
		public bool VerifyPassword(string password, string hashedPassword)
		{
			byte[] hashBytes = Convert.FromBase64String(hashedPassword);

			if (hashBytes[0] != 0x01)
				throw new NotSupportedException("Hash version not supported");

			byte[] salt = new byte[SaltSize];
			byte[] key = new byte[KeySize];

			Buffer.BlockCopy(hashBytes, 1, salt, 0, SaltSize);
			Buffer.BlockCopy(hashBytes, 1 + SaltSize, key, 0, KeySize);

			using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
			byte[] keyToCheck = pbkdf2.GetBytes(KeySize);

			return CryptographicOperations.FixedTimeEquals(key, keyToCheck);
		}
	}
}
