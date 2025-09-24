using API_CurrencyRateSytem.Models.Authentication;
using API_CurrencyRateSytem.Services.JWTAuthencation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_CurrencyRateSytem.Controllers.Authentication
{
	[Authorize]
	public class LoginController : Controller
	{
		private readonly IJWTAuthencationService jwtAuthencationService;
		private readonly IUserService userService;
		public LoginController(IJWTAuthencationService jwtAuthencationService, IUserService userService)
		{
			this.jwtAuthencationService = jwtAuthencationService;
			this.userService = userService;
		}

		[HttpPost]
		[AllowAnonymous]
		[Route("/api/login")]
		public async Task<ActionResult<LoginResponse>> Index(string usre, string pass)
		{

			LoginResponse result = await jwtAuthencationService.Authencation(new LoginRequest(usre, pass));
			return result is not null ? result : BadRequest();
		}
		[HttpPost]
		[AllowAnonymous]
		[Route("api/createUser")]
		public async Task<IActionResult> CreateUser(string userName, string password)
		{
			var result = await userService.Add(userName, password);
			if (result.Success)
			{
				return Ok(result.Messagese);
			}
			return BadRequest(result.Messagese);
		}
		[HttpPost]
		[Route("api/refresh-token")]
		public async Task<ActionResult<LoginResponse>> RefreshToken(RefreshRequestModel refreshRequestModel)
		{
			var result = await jwtAuthencationService.ValidateRefreshToken(refreshRequestModel.Token);
			return Ok(result);
		}
	}
}
