namespace API_CurrencyRateSytem.Models.Company
{
	public class CompanyInfo
	{
		public CompanyInfo()
		{
			Status = "204";
		}

		public string Status { get; set; }
		public string TenCongTy { get; set; }
		public string TenQuocTe { get; set; }
		public string TenVietTat { get; set; }
		public string MaSoThue { get; set; }
		public string DiaChi { get; set; }
		public string NguoiDaiDien { get; set; }
		public string SoDienThoai { get; set; }
		public DateTime? NgayHoatDong { get; set; }
		public string QuanLyBoi { get; set; }
		public string TinhTrang { get; set; }
		public string NganhNgheChinh { get; set; }
		public DateTime? LanCapNhatCuoi { get; set; }
	}
}
