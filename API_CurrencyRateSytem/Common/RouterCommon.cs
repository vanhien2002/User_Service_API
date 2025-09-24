namespace API_CurrencyRateSytem.Common
{
	public class RouterCommon
	{
		public static class Bank
		{
			public const string GetAll = "/bank-get-all";
			public const string Insert = "/bank-insert";
		}
		public static class VCB_ExchangeRates
		{
			public const string GetAll = "vcb-exchange-rates/get-all";
			public const string GetByDate = "vcb-exchange-rates/get-by-date";
			public const string Insert_To_API_VBC = "vcb-exchange-rates/insert-to-vcb";
		}
		public static class Health
		{
			public const string GetTime_VN = "health/get-time-vn";
		}
		public static class Company
		{
			public const string GetBy_MST = "api/company";
			public const string Doc = "api/company/doc";
		}
		public static class LinkedinDownload
		{
			public const string Index = "api/linkedin/download";
		}
	}
}
