using API_CurrencyRateSytem.Services.ExtentionService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Events;
using System.Net;
using System.Text;


Log.Logger = new LoggerConfiguration()
		.Enrich.FromLogContext()
		.WriteTo.File(
				"Logs/log-.txt",
				rollingInterval: RollingInterval.Day,
				restrictedToMinimumLevel: LogEventLevel.Information // Ghi tất cả các mức độ log
		)
		.CreateLogger();


var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog(); // Sử dụng Serilog cho ứng dụng

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#region Add DependencyInjection 
builder.Services.AddApplicationServices();
#endregion


#region DependenciInjection			 JWT Token
builder.Services.AddAuthentication(option =>
{
	option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
	option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
	option.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}
			).AddJwtBearer(option =>
			{
				option.RequireHttpsMetadata = false;
				option.SaveToken = true;
				option.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
				{
					//ValidIssuer = builder.Configuration["AuthConfig:Issuer"],
					//ValidAudience = builder.Configuration["AuthConfig:Audience"]
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["AuthConfig:Key"])),
					ValidateIssuer = true,
					ValidateAudience = true,
					ValidateLifetime = true,
					ValidateIssuerSigningKey = true,
				};
			});
builder.Services.AddAuthentication();
#endregion

#region ScheduledTask
//builder.Services.AddHostedService<ScheduledTask>();
#endregion

builder.Services.AddControllers()
		.AddJsonOptions(options =>
		{
			options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
		});


builder.WebHost.ConfigureKestrel(serverOptions =>
{
	serverOptions.Listen(IPAddress.Loopback, 4000);
});

var app = builder.Build();
#region Authencation 
app.UseAuthentication();
app.UseAuthorization();
#endregion

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();

	app.UseHttpsRedirection();
}
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
