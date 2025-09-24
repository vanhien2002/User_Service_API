namespace API_CurrencyRateSytem.Models
{
	public class VCB_ExchangeRate
	{
		public VCB_ExchangeRate(string bankCode, string currentCode, string cashBuy, string transferBuy, string sell, string dateCreate)
		{
			BankCode = bankCode;
			CurrencyCode = currentCode;
			CashBuy = decimal.TryParse(cashBuy, out var cb) ? cb : (decimal?)0;
			TransferBuy = decimal.TryParse(transferBuy, out var tb) ? tb : (decimal?)0;
			Sell = decimal.TryParse(sell, out var s) ? s : (decimal?)0;
			this.datecreate = DateTime.Parse(dateCreate);
		}

		public static class Table
		{
			public static string Name = "vcb_exchangerates";
		}
		public static class Column
		{
			public static string ID = "ID";
			public static string BANK_CODE = "BANK_CODE";
			public static string CURRENCY_CODE = "CURRENCY_CODE";
			public static string CASHBUY = "CASHBUY";
			public static string TRANSFERBUY = "TRANSFERBUY";
			public static string SELL = "SELL";
			public static string DATE_CREATEED = "date_created";
		}
		public int Id { get; set; }
		public string BankCode { get; set; }
		public string CurrencyCode { get; set; }
		public decimal? CashBuy { get; set; }
		public decimal? TransferBuy { get; set; }
		public decimal? Sell { get; set; }
		public DateTime datecreate { get; set; }
	}
}
