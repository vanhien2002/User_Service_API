using API_CurrencyRateSytem.Models;
using System.Text.Json;

namespace API_CurrencyRateSytem.ExternalApis
{
	public class API_MB_Bank
	{
		private readonly HttpClient _httpClient;
		private readonly string api = "https://www.mbbank.com.vn/api/getExchangeRate/";
		public API_MB_Bank()
		{
			_httpClient = new HttpClient();
		}
		public async Task<List<MB_ExchangeRate>> GetValueAPI(DateTime date)
		{
			string strDate = date.ToString("yyyy-dd-MM");

			var strCookie = "_gcl_au=1.1.1768206553.1745073090; ASP.NET_SessionId=ewszbhzu5eil2ks1fi3jonrq; LANG_CODE=VI; __RequestVerificationToken=JocIcLch4GlXUAeHKmOApX6C4rTuoknmSbXtogV5GvQ7fcCh9nYx4FOtaswbkIy3AJouehSAd-65OdKna9lMpHvPYl5I2GwCcnEV_bQco-M1; f5avraaaaaaaaaaaaaaaa_session_=LFCCBMAOOKNIMCJCIAMDIDCDMMKLFNDJBKDNNBPFNPEGMMBPDAAHJAGDGBDBPEHLFJKDIMFLOLLHLGFMOMKAIKPGLFFJOBMHFBAFIGPPJEDJBGKIPLICCACFOIIPFJOF; alias_current=; _gid=GA1.3.1140445601.1746951651; _ga=GA1.1.1287904449.1745073090; f5_cspm=1234; _ga_R3XMN343KH=GS2.1.s1746951178$o8$g1$t1746951876$j60$l0$h0; RT=\"z=1&dm=www.mbbank.com.vn&si=12289cbb-c211-42ec-963d-548b4dd105b3&ss=majdmjag&sl=2&tt=1fq&obo=1&rl=1&nu=4vbqfrz5&cl=f5lu\"";
			var strToken = "M0TwWeiY1PxYh6APMsD9YvHBj5JacVCV2Ge6iQ4nF2VYjtMTEBp4dedfTP1wxCJrJkKrzqwZhsuztERY5w3Z6lMHOp54Y7_CVX1KonWXhAg1";
			_httpClient.DefaultRequestHeaders.Clear();
			_httpClient.DefaultRequestHeaders.Add("cookie", strCookie);
			_httpClient.DefaultRequestHeaders.Add("mb-xsrf-Token-formonline", strToken);

			try
			{
				HttpResponseMessage response = await _httpClient.GetAsync(api);
				response.EnsureSuccessStatusCode();  // Kiểm tra nếu mã trạng thái không thành công thì ném ngoại lệ

				string responseData = await response.Content.ReadAsStringAsync();

				var jsonDoc = JsonDocument.Parse(responseData);
				var data = jsonDoc.RootElement.GetProperty("Data");

				foreach (var item in data.EnumerateArray())
				{
					var exchangeRate = new VCB_ExchangeRate(
							"VCB",
							item.GetProperty("currencyCode").GetString() ?? "",
							item.GetProperty("buy_cash").GetString() ?? "0",
							item.GetProperty("buy_bank_transfer").GetString() ?? "0",
							item.GetProperty("sell").GetString() ?? "0",
							DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
					);
				}
			}
			catch (Exception ex) { }
			return new List<MB_ExchangeRate>();
		}
	}
}
