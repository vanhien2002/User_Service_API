using API_CurrencyRateSytem.Models.Authentication;
using API_CurrencyRateSytem.Models.DBContextModel;
using API_CurrencyRateSytem.Repositories.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API_CurrencyRateSytem.Services.JWTAuthencation
{
	public class JWTAuthencationService : IJWTAuthencationService
	{
		public readonly IConfiguration configuration;
		private readonly IRefreshTokenRepository refreshTokenRepository;
		private readonly IUserRepository userRepository;
		private readonly IValidatePasswordService validatePasswordService;

		public JWTAuthencationService(IConfiguration configuration,
			IRefreshTokenRepository refreshTokenRepository,
			IUserRepository userRepository,
			IValidatePasswordService validatePasswordService)
		{
			this.configuration = configuration;
			this.refreshTokenRepository = refreshTokenRepository;
			this.userRepository = userRepository;
			this.validatePasswordService = validatePasswordService;
		}
		public async Task<LoginResponse> Authencation(LoginRequest loginRequest)
		{
			#region ValidatePassWord
			var User = await userRepository.GetByUserName(loginRequest.UserName);

			var passwordIsValid = validatePasswordService.VerifyPassword(loginRequest.Password, User.PassWord);

			if (passwordIsValid == false)
			{
				return new LoginResponse();
			}
			#endregion
			loginRequest.UserId = User.Id;
			return await GenerateToken(loginRequest);
		}
		private async Task<LoginResponse> GenerateJWTToken(User user)
		{
			var result = await GenerateToken(new LoginRequest(user.UserName, user.PassWord));
			return result;
		}
		private async Task<LoginResponse> GenerateToken(LoginRequest loginRequest)
		{
			var issuer = configuration["AuthConfig:Issuer"];
			var audience = configuration["AuthConfig:Audience"];
			var key = configuration["AuthConfig:Key"];
			var tokenValidityMins = configuration.GetValue<int>("AuthConfig:AccessTokenExpriaMin");
			var tokenExpiryTimeStamp = DateTime.UtcNow.AddMinutes(tokenValidityMins);

			var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!));
			var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

			var claims = new List<Claim>()
		{
				new Claim(JwtRegisteredClaimNames.Sub, loginRequest.UserName!),
				new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // ID token
        new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString()) // issued at
    };

			var token = new JwtSecurityToken(
					issuer: issuer,
					audience: audience,
					claims: claims,
					expires: tokenExpiryTimeStamp,
					signingCredentials: credentials
			);

			string accessToken = new JwtSecurityTokenHandler().WriteToken(token);
			string refreshToken = GenerateRefreshToken(loginRequest.UserId);

			return new LoginResponse(loginRequest.UserName!, accessToken, tokenValidityMins, refreshToken);
		}
		public string GenerateRefreshToken(int userID)
		{
			var refreshTokenValidateMins = configuration.GetValue<int>("AuthConfig:AccessTokenExpriaMin");
			var refreshToken = new RefreshToken
			{
				Token = Guid.NewGuid().ToString(),
				Axpiri = DateTime.UtcNow.AddMinutes(refreshTokenValidateMins),
				UserId = userID,
			};
			refreshTokenRepository.Add(refreshToken);
			return refreshToken.Token;
		}
		public Task<LoginResponse> ValidateRefreshToken(string token)
		{
			var refreshToken = refreshTokenRepository.GetToken(token);
			if (refreshToken == null)
			{
				return null;
			}
			refreshTokenRepository.Delete(refreshToken.Token);

			var User = userRepository.GetByUserId(refreshToken!.UserId.Value);

			var result = GenerateJWTToken(User);
			return result;
		}
	}
}
