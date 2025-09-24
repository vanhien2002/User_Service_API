using API_CurrencyRateSytem.Common.Lib;
using API_CurrencyRateSytem.Models.DBContextModel;
using API_CurrencyRateSytem.Repositories.ImplementInterfaces;
using API_CurrencyRateSytem.Repositories.Interfaces;
using API_CurrencyRateSytem.Services.Company;
using API_CurrencyRateSytem.Services.JWTAuthencation;
using API_CurrencyRateSytem.Services.LinkedinService;
using Microsoft.OpenApi.Models;

namespace API_CurrencyRateSytem.Services.ExtentionService
{
	public static class DependencyInjectionService
	{
		public static IServiceCollection AddApplicationServices(this IServiceCollection service)
		{
			#region DependenciInjection Service
			service.AddScoped<IBankService, BankService>();
			service.AddScoped<IBankService, BankService>();
			service.AddScoped<CompanyService>();
			service.AddScoped<I_VCB_ExchangeRatesServicecs, VCB_ExchangeRatesService>();
			service.AddSingleton<IHealthService, HealthService>();
			service.AddSingleton<SearchValidatorService>();
			service.AddScoped<IUserService, UserService>();
			#endregion

			#region DependenciInjection Reponsitory
			service.AddScoped<IBanksRepository, BanksRepository>();
			service.AddScoped<I_VCB_ExchangeRatesRepository, VCB_ExchangeRatesRepository>();
			service.AddScoped<IUserRepository, UserRepository>();
			#endregion

			#region Extention 
			service.AddSingleton<Logs>();
			#endregion

			#region Linkedin Service
			service.AddScoped<LinkedinDownloadService>();
			service.AddScoped<LinkedHttpClient>();
			service.AddScoped<ExtractVideoSources>();
			#endregion

			#region JWT Token
			service.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
			service.AddScoped<IValidatePasswordService, ValidatePasswordService>();
			service.AddScoped<IJWTAuthencationService, JWTAuthencationService>();

			#endregion

			#region Login Dependency Injection
			service.AddScoped<CurrencyRateSystemContext>();
			#endregion

			#region 	 Hiển thị input nhập token
			service.AddSwaggerGen(c =>
			{
				c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

				c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
				{
					Name = "Authorization",
					Type = SecuritySchemeType.Http,
					Scheme = "bearer",
					BearerFormat = "JWT",
					In = ParameterLocation.Header,
					Description = "Nhập JWT token theo dạng: Bearer {token}"
				});

				c.AddSecurityRequirement(new OpenApiSecurityRequirement
	{
		{
			new OpenApiSecurityScheme
			{
				Reference = new OpenApiReference
				{
					Type = ReferenceType.SecurityScheme,
					Id = "Bearer"
				}
			},
			Array.Empty<string>()
		}
	});
			});
			#endregion
			return service;
		}
	}
}
