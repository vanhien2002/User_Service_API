using API_CurrencyRateSytem.Common.Company;

namespace API_CurrencyRateSytem.Services.Company
{
	public class SearchValidatorService
	{
		public (bool IsValidate, string? ErrorMessage) Validate(string search, string type)
		{
			if (search.Trim().Length < 5)
			{
				return (IsValidate: false, ErrorMessage: "Tìm kiếm phải lớn hơn 4 ký tự");
			}
			if (String.IsNullOrEmpty(search))
			{
				return (IsValidate: false, ErrorMessage: "Từ khóa không được để trống");
			}
			if (String.IsNullOrEmpty(type))
			{
				return (IsValidate: false, ErrorMessage: "Type không được null");
			}
			if (!CompanyCommon.TypeRequest.AllType.Contains(type))
			{
				return (IsValidate: false, ErrorMessage: "Type không họp lệ");
			}
			if (String.IsNullOrWhiteSpace(search))
			{
				return (IsValidate: false, ErrorMessage: "Chuổi không được rỗng");
			}
			return (IsValidate: true, ErrorMessage: null);
		}
	}
}
