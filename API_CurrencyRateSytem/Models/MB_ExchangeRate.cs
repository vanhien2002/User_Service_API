namespace API_CurrencyRateSytem.Models
{
	public class MB_ExchangeRate
	{
		public MB_ExchangeRate(string bankCode, string currencyCode, string buyCash, string buyBankTransfer, string sellBankTransfer, string sellCash, string dateCreated)
		{
			Bank_Code = bankCode;
			Currency_Code = currencyCode;
			Buy_Cash = decimal.TryParse(buyCash, out var bc) ? bc : 0;
			Buy_Bank_Transfer = decimal.TryParse(buyBankTransfer, out var bbt) ? bbt : 0;
			Sell_Bank_Transfer = decimal.TryParse(sellBankTransfer, out var sbt) ? sbt : 0;
			Sell_Cash = decimal.TryParse(sellCash, out var sc) ? sc : 0;
			Date_created = DateTime.TryParse(dateCreated, out var dc) ? dc : DateTime.MinValue;
		}
		public static class Table
		{
			public const string name = "mb_exchangerates";
		}
		public static class Column
		{
			public const string id = "id";
			public const string bank_code = "bank_code";
			public const string currency_code = "currency_code";
			public const string buy_cash = "buy_cash";
			public const string buy_bank_transfer = "buy_bank_transfer";
			public const string sell_bank_transfer = "sell_bank_transfer";
			public const string sell_Cash = "sell_Cash";
			public const string date_created = "date_created";
		}
		public string Id { get; set; }
		public string Bank_Code { get; set; }
		public string Currency_Code { get; set; }
		public decimal Buy_Cash { get; set; }
		public decimal Buy_Bank_Transfer { get; set; }
		public decimal Sell_Bank_Transfer { get; set; }
		public decimal Sell_Cash { get; set; }
		public DateTime Date_created { get; set; }
	}
}
