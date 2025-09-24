namespace API_CurrencyRateSytem.Models
{
	public class Bank
	{
		public static class TableName
		{
			public static string Name = "BANKS";
		}
		public static class Column
		{
			public static string BANK_CODE = "BANK_CODE";
			public static string BANK_NAME = "BANK_NAME";
			public static string SWIFT_CODE = "SWIFT_CODE";
		}
		public string SWIFT_CODE { get; set; }
		public string BANK_CODE { get; set; }
		public string BANK_NAME { get; set; }
		public Bank() { }
		public Bank(string bankId, string bankCode, string bankName)
		{
			this.SWIFT_CODE = bankId;
			this.BANK_CODE = bankCode;
			this.BANK_NAME = bankName;
		}
		public Bank(string bankCode, string bankName)
		{
			this.BANK_CODE = bankCode;
			this.BANK_NAME = bankName;
		}
	}
}
