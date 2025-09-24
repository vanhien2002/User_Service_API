using API_CurrencyRateSytem.Models;
using System.Text.Json;

namespace API_CurrencyRateSytem.ExternalApis
{
	public class API_Vietcombank
	{
		private readonly HttpClient _httpClient;
		private readonly string _api = "https://www.vietcombank.com.vn/api/exchangerates?date=";

		public API_Vietcombank()
		{
			_httpClient = new HttpClient();
		}

		public async Task<List<VCB_ExchangeRate>> GetExchangeRatesAsync()
		{

			List<VCB_ExchangeRate> result = new List<VCB_ExchangeRate>();
			return result;
		}
		public async Task<List<VCB_ExchangeRate>> GetExchangeRatesAsync(DateTime date)
		{

			var url = _api + date.ToString("yyyy-dd-MM");
			var response = await _httpClient.GetStringAsync(url);

			var exchangeRates = new List<VCB_ExchangeRate>();

			var jsonDoc = JsonDocument.Parse(response);
			var data = jsonDoc.RootElement.GetProperty("Data");

			foreach (var item in data.EnumerateArray())
			{
				var exchangeRate = new VCB_ExchangeRate(
						"VCB",
						item.GetProperty("currencyCode").GetString() ?? "",
						item.GetProperty("cash").GetString() ?? "0",
						item.GetProperty("transfer").GetString() ?? "0",
						item.GetProperty("sell").GetString() ?? "0",
						DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
				);

				exchangeRates.Add(exchangeRate);
			}

			return exchangeRates;
		}
	}
}
