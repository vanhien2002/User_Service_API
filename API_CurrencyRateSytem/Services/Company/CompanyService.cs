using API_CurrencyRateSytem.Common.Company;
using API_CurrencyRateSytem.Common.Lib;
using API_CurrencyRateSytem.Models.Company;
namespace API_CurrencyRateSytem.Services.Company
{
	public class CompanyService
	{

		private readonly ILogger<CompanyService> _logger;
		private readonly CompanyHttpClient companyHttpClient;
		public CompanyService(ILogger<CompanyService> logger)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			companyHttpClient = new CompanyHttpClient();
		}
		public async Task<CompanyInfo> Main_GetAutoAsync(string search)
		{

			var result = await Main_GetCompanyAsync(search, CompanyCommon.TypeRequest.Auto, 1);
			if (result.Status.Equals("204"))
			{
				result = await Main_GetCompanyAsync(search, CompanyCommon.TypeRequest.Auto, null);
			}
			if (result.Status.Equals("200"))
			{
				return result;
			}

			return new CompanyInfo();
		}

		public async Task<CompanyInfo> Main_GetCompanyAsync(string search, string typeRequest, int? index)
		{
			#region ràng buộc không phải số thì return 
			if (!MainHepper.IsAllDigits(search))
			{
				CompanyInfo company = new CompanyInfo();
				company.Status = "204";
				return company;
			}
			#endregion
			var urlRequest = GetUrlByType(search, typeRequest);

			if (String.IsNullOrEmpty(urlRequest))
			{
				CompanyInfo company = new CompanyInfo();
				company.Status = "204";
				return company;
			}

			if (string.IsNullOrWhiteSpace(search))
			{
				CompanyInfo company = new CompanyInfo();
				company.Status = "204";
				return company;
			}

			if (string.IsNullOrWhiteSpace(typeRequest))
			{
				CompanyInfo company = new CompanyInfo();
				company.Status = "204";
				return company;
			}

			switch (typeRequest)
			{
				case CompanyCommon.TypeRequest.CCCD:
					return await Get_CCCD_DetailAsync(urlRequest);

				case CompanyCommon.TypeRequest.TaxCodeEnterprise:
					return await Get_EnterpriseTaxCode_DetailAsync(urlRequest);

				case CompanyCommon.TypeRequest.TaxCodeProfile:
					return await Get_ProfileTaxCode_DetailAsync(urlRequest);

				case CompanyCommon.TypeRequest.Auto:
					{
						if (index == 1)
						{
							return await Get_ProfileTaxCode_DetailAsync(urlRequest);
						}
						else
						{
							return await Get_EnterpriseTaxCode_DetailAsync(urlRequest);
						}
					}
				default:
					_logger.LogWarning("Unknown typeRequest: {Type}", typeRequest);
					CompanyInfo company = new CompanyInfo();
					company.Status = "204";
					return company;
			}
		}
		public async Task<List<ItemInList_Company>> Main_GetListCompanyAsync(string search, string typeRequest)
		{
			var urlRequest = GetUrlByType(search, typeRequest);

			if (String.IsNullOrEmpty(urlRequest)) return new List<ItemInList_Company>();

			if (string.IsNullOrWhiteSpace(search))
				return new List<ItemInList_Company>();

			if (string.IsNullOrWhiteSpace(typeRequest))
				return new List<ItemInList_Company>();

			switch (typeRequest)
			{
				case CompanyCommon.TypeRequest.DirectorName:
					return await GetListCompanyAsync(urlRequest);

				case CompanyCommon.TypeRequest.CompanyName:
					return await GetListCompanyAsync(urlRequest);

				default:
					_logger.LogWarning("Unknown typeRequest: {Type}", typeRequest);
					return new List<ItemInList_Company>();
			}
		}
		private CompanyInfo Get_CompanyName_Detail(string url)
		{
			var HTMLContent = companyHttpClient.GetSearchHtmlAsync(url);
			if (String.IsNullOrEmpty(HTMLContent.ToString()))
			{
				CompanyInfo company = new CompanyInfo();
				company.Status = "204";
				return company;
			}

			CompanyInfo companyInfo = CompanyParse.ParseHTML_ProfileTaxCode_Detail(HTMLContent.ToString());
			return companyInfo;
		}
		private async Task<CompanyInfo> Get_CCCD_DetailAsync(string url)
		{
			var HTMLContent = await companyHttpClient.GetSearchHtmlAsync(url);
			if (String.IsNullOrEmpty(HTMLContent.ToString()))
			{
				CompanyInfo company = new CompanyInfo();
				company.Status = "204";
				return company;
			}

			CompanyInfo companyInfo = CompanyParse.ParseHTML_ProfileTaxCode_Detail(HTMLContent.ToString());
			return companyInfo;
		}
		private List<ItemInList_Company> Get_ListCompanyByCompanyName(string url)
		{
			var HTMLContent = companyHttpClient.GetSearchHtmlAsync(url);
			if (String.IsNullOrEmpty(HTMLContent.ToString()))
			{
				return new List<ItemInList_Company>();
			}

			List<ItemInList_Company> companyInfo = CompanyParse.ParseHTML_ListCompanyByCompanyName(HTMLContent.ToString());
			return companyInfo;
		}
		private async Task<CompanyInfo> Get_ProfileTaxCode_DetailAsync(string url)
		{
			var HTMLContent = await companyHttpClient.GetSearchHtmlAsync(url);
			if (String.IsNullOrEmpty(HTMLContent.ToString()))
			{
				CompanyInfo company = new CompanyInfo();
				company.Status = "204";
				return company;
			}

			CompanyInfo companyInfo = CompanyParse.ParseHTML_ProfileTaxCode_Detail(HTMLContent.ToString());
			return companyInfo;
		}
		private async Task<CompanyInfo> Get_EnterpriseTaxCode_DetailAsync(string url)
		{
			var HTMLContent = await companyHttpClient.GetSearchHtmlAsync(url);
			if (String.IsNullOrEmpty(HTMLContent.ToString()))
			{
				CompanyInfo company = new CompanyInfo();
				company.Status = "204";
				return company;
			}

			CompanyInfo companyInfo = CompanyParse.ParseHTML_EnterpriseTaxCode_Detail(HTMLContent.ToString());
			return companyInfo;
		}
		private async Task<List<ItemInList_Company>> GetListCompanyAsync(string url)
		{
			var allCompanies = new List<ItemInList_Company>();

			int currentPage = 1;
			int lastMaxPage = 0;

			while (true)
			{
				url = $"{url}&page={currentPage}";

				// Lấy html content
				var htmlContent = await companyHttpClient.GetSearchHtmlAsync(url);
				if (string.IsNullOrEmpty(htmlContent))
					break;

				// Lấy danh sách công ty trang hiện tại
				var companies = CompanyParse.ParseHTML_ListCompanyByCompanyName(htmlContent);
				if (companies != null && companies.Count > 0)
				{
					allCompanies.AddRange(companies);
				}

				// Phân tích HTML để lấy max page hiện tại
				var doc = new HtmlAgilityPack.HtmlDocument();
				doc.LoadHtml(htmlContent);

				var ulNode = doc.DocumentNode.SelectSingleNode("//ul[contains(@class,'page-numbers')]");
				if (ulNode == null)
					break;

				var liNodes = ulNode.SelectNodes(".//li");
				if (liNodes == null || liNodes.Count == 0)
					break;

				var pageNumbers = liNodes
						.Select(li => li.InnerText.Trim())
						.Where(text => int.TryParse(text, out _))
						.Select(int.Parse);

				if (!pageNumbers.Any())
					break;

				int currentMaxPage = pageNumbers.Max();

				// Nếu max page không tăng => đã đến cuối
				if (currentMaxPage <= lastMaxPage && currentPage > lastMaxPage)
				{
					break;
				}

				lastMaxPage = currentMaxPage;
				currentPage++;
			}

			return allCompanies;
		}
		private string GetUrlByType(string search, string typeRequest)
		{
			string replaced;
			switch (typeRequest)
			{
				case CompanyCommon.TypeRequest.CCCD:
					return $"https://masothue.com/Search/?q={search}&type=identity";

				case CompanyCommon.TypeRequest.TaxCodeProfile:
					return $"https://masothue.com/Search/?q={search}&type=personalTax";

				case CompanyCommon.TypeRequest.TaxCodeEnterprise:
					return $"https://masothue.com/Search/?q={search}&type=enterpriseTax";

				case CompanyCommon.TypeRequest.CompanyName
				:
					replaced = search.Replace(" ", "+");
					return $"https://masothue.com/Search/?q={replaced}&type=enterpriseName&force-search=1";

				case CompanyCommon.TypeRequest.DirectorName:
					replaced = search.Replace(" ", "+");
					return $"https://masothue.com/Search/?q={replaced}&type=legalName&force-search=1";

				case CompanyCommon.TypeRequest.Auto:
					replaced = search.Replace(" ", "+");
					return $"https://masothue.vn/Search/?q={search}&type=auto&Token=hPRep5qONi";

				default:
					return null;
			}
		}
	}
}
