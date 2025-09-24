namespace API_CurrencyRateSytem.Common.Company
{
	public class CompanyCommon
	{
		public static class TypeRequest
		{

			public const string Auto = "auto";
			public const string CCCD = "identity";
			public const string CompanyName = "companyName";
			public const string TaxCodeEnterprise = "taxCode";
			public const string TaxCodeProfile = "taxCodeProfile";
			public const string DirectorName = "directorName";
			public static readonly HashSet<string> AllType = new HashSet<string>
			{
				Auto, CCCD, CompanyName, TaxCodeEnterprise, TaxCodeProfile, DirectorName
			};
		}
	}
}
