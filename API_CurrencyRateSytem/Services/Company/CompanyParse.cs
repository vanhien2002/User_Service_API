using API_CurrencyRateSytem.Models.Company;
using HtmlAgilityPack;
using System.Text.RegularExpressions;

namespace API_CurrencyRateSytem.Services.Company
{
	public static class CompanyParse
	{
		public static CompanyInfo ParseHTML_ProfileTaxCode_Detail(string htmlContent)
		{
			var doc = new HtmlDocument();
			htmlContent = ClearHtml(htmlContent);
			doc.LoadHtml(htmlContent);

			var model = new CompanyInfo();

			// Lấy tên công ty: thẻ <th> có colspan="2" chứa tên công ty
			model.TenCongTy = doc.DocumentNode
					.SelectSingleNode("//th[@colspan='2' and contains(@itemprop, 'name')]//span[contains(@class, 'copy')]")
					?.InnerText.Trim();

			// Hàm lấy <td> bên phải theo nhãn ở <td> bên trái
			HtmlNode GetNodeByLabel(string label)
			{
				var labelNode = doc.DocumentNode.SelectSingleNode($"//td[contains(text(), '{label}')]");
				if (labelNode == null)
					return null;
				var tds = labelNode.ParentNode.SelectNodes("td");
				if (tds == null || tds.Count < 2)
					return null;
				return tds[1];
			}

			model.TenQuocTe = GetNodeByLabel("Tên quốc tế")?.InnerText.Trim();

			model.TenVietTat = GetNodeByLabel("Tên viết tắt")
													?.SelectSingleNode(".//span[contains(@class, 'copy')]")
													?.InnerText.Trim();

			model.MaSoThue = GetNodeByLabel("Mã số thuế cá nhân")?.InnerText.Trim();
			model.DiaChi = GetNodeByLabel("Địa chỉ")?.InnerText.Trim();
			var nguoiDaiDienNode = GetNodeByLabel("Người đại diện");
			model.NguoiDaiDien = nguoiDaiDienNode?.SelectSingleNode(".//a")?.InnerText.Trim();
			model.SoDienThoai = GetNodeByLabel("Điện thoại")?.InnerText.Trim();
			string ngayStr = GetNodeByLabel("Ngày hoạt động")?.InnerText.Trim();
			if (DateTime.TryParse(ngayStr, out var ngay))
				model.NgayHoatDong = ngay;

			model.QuanLyBoi = GetNodeByLabel("Quản lý bởi")?.InnerText.Trim();
			model.TinhTrang = GetNodeByLabel("Tình trạng")?.InnerText.Trim();

			// Nếu có "Ngành nghề chính"
			//model.NganhNgheChinh = GetNodeByLabel("Ngành nghề chính")?.InnerText.Trim();

			// Lấy thông tin cập nhật lần cuối
			var capNhatNode = doc.DocumentNode.SelectSingleNode("//td[contains(text(), 'Cập nhật mã số thuế')]");
			if (capNhatNode != null)
			{
				var ngayCapNhatNode = capNhatNode.SelectSingleNode(".//em");
				if (ngayCapNhatNode != null)
				{
					string ngayCapNhatStr = ngayCapNhatNode.InnerText.Trim();
					if (DateTime.TryParse(ngayCapNhatStr, out var ngayCapNhat))
					{
						model.LanCapNhatCuoi = ngayCapNhat;
					}
				}
			}
			model.Status = model.MaSoThue != null ? "200" : "204";
			return model;
		}
		public static CompanyInfo ParseHTML_EnterpriseTaxCode_Detail(string htmlContent)
		{
			var doc = new HtmlDocument();
			htmlContent = ClearHtml(htmlContent);
			doc.LoadHtml(htmlContent);

			var model = new CompanyInfo();

			// Lấy tên công ty: thẻ <th> có colspan="2" chứa tên công ty
			model.TenCongTy = doc.DocumentNode
												.SelectSingleNode("//th[@colspan='2' and contains(@itemprop, 'name')]//span[contains(@class, 'copy')]")
												?.InnerText.Trim();

			// Hàm lấy <td> bên phải theo nhãn ở <td> bên trái
			HtmlNode GetNodeByLabel(string label)
			{
				var labelNode = doc.DocumentNode.SelectSingleNode($"//td[contains(text(), '{label}')]");
				if (labelNode == null)
					return null;
				var tds = labelNode.ParentNode.SelectNodes("td");
				if (tds == null || tds.Count < 2)
					return null;
				return tds[1];
			}
			model.TenQuocTe = GetNodeByLabel("Tên quốc tế")?.InnerText.Trim();
			model.MaSoThue = GetNodeByLabel("Mã số thuế")?.InnerText.Trim();
			model.DiaChi = GetNodeByLabel("Địa chỉ")?.InnerText.Trim();

			model.TenVietTat = GetNodeByLabel("Tên viết tắt")
												?.SelectSingleNode(".//span[contains(@class, 'copy')]")
												?.InnerText.Trim();

			var nguoiDaiDienNode = GetNodeByLabel("Người đại diện");
			model.NguoiDaiDien = nguoiDaiDienNode?.SelectSingleNode(".//a")?.InnerText.Trim();

			var sdtNode = GetNodeByLabel("Điện thoại");
			model.SoDienThoai = sdtNode?.SelectSingleNode(".//span[contains(@class, 'copy')]")?.InnerText.Trim();

			string ngayStr = GetNodeByLabel("Ngày hoạt động")?.InnerText.Trim();
			if (DateTime.TryParse(ngayStr, out var ngay))
				model.NgayHoatDong = ngay;
			model.QuanLyBoi = GetNodeByLabel("Quản lý bởi")?.InnerText.Trim();
			model.TinhTrang = GetNodeByLabel("Tình trạng")?.InnerText.Trim();
			model.NganhNgheChinh = GetNodeByLabel("Ngành nghề chính")?.InnerText.Trim();
			var capNhatNode = doc.DocumentNode.SelectSingleNode("//td[contains(text(), 'Cập nhật mã số thuế')]");
			if (capNhatNode != null)
			{
				var ngayCapNhatNode = capNhatNode.SelectSingleNode(".//em");
				if (ngayCapNhatNode != null)
				{
					string ngayCapNhatStr = ngayCapNhatNode.InnerText.Trim();
					if (DateTime.TryParse(ngayCapNhatStr, out var ngayCapNhat))
					{
						model.LanCapNhatCuoi = ngayCapNhat;
					}
				}
			}
			model.Status = model.MaSoThue != null ? "200" : "204";
			return model;
		}
		public static List<ItemInList_Company> ParseHTML_ListCompanyByCompanyName(string htmlContent)
		{
			var doc = new HtmlDocument();
			htmlContent = ClearHtml(htmlContent);
			doc.LoadHtml(htmlContent);

			var result = new List<ItemInList_Company>();

			// Mỗi công ty nằm trong thẻ <div data-prefetch="...">
			var companyNodes = doc.DocumentNode.SelectNodes("//div[@data-prefetch]");
			if (companyNodes == null)
				return result;

			foreach (var companyNode in companyNodes)
			{
				var info = new ItemInList_Company();

				// Lấy URL chi tiết từ thuộc tính data-prefetch
				info.UrlChiTiet = companyNode.GetAttributeValue("data-prefetch", "").Trim();

				// Lấy tên công ty từ <h3><a>
				var tenCongTyNode = companyNode.SelectSingleNode(".//h3/a");
				info.TenCongTy = tenCongTyNode?.InnerText.Trim();

				// lấy mã số thuế begin
				var parentNode = companyNode.SelectSingleNode(".//i[@class='fa fa-hashtag']/parent::*");
				var rawText = parentNode.InnerText.Replace("Mã số thuế:", "").Trim();

				// Tách chuỗi theo dấu xuống dòng hoặc ký tự xuống dòng
				var parts = rawText.Split('\n', StringSplitOptions.RemoveEmptyEntries);
				if (parts.Length > 0)
				{
					info.MaSoThue = parts[0].Trim();  // Lấy phần đầu tiên, chính là mã số thuế
				}
				else
				{
					info.MaSoThue = rawText.Trim(); // Dự phòng nếu không có xuống dòng
				}
				//lấy mã số thuế end


				// Lấy người đại diện: nằm trong <i class="fa fa-UserName"> → <em><a>
				var nguoiDDNode = companyNode.SelectSingleNode(".//i[@class='fa fa-UserName']/following-sibling::em/a");
				info.NguoiDaiDien = nguoiDDNode?.InnerText.Trim();

				// Lấy địa chỉ: thẻ <address>
				var diaChiNode = companyNode.SelectSingleNode(".//address");
				info.DiaChi = diaChiNode?.InnerText.Trim();

				result.Add(info);
			}

			return result;
		}

		public static string ClearHtml(string html)
		{
			// Xóa script
			html = Regex.Replace(html, "<script.*?>.*?</script>", "", RegexOptions.Singleline | RegexOptions.IgnoreCase);

			// Xóa style
			html = Regex.Replace(html, "<style.*?>.*?</style>", "", RegexOptions.Singleline | RegexOptions.IgnoreCase);

			// xóa Link
			html = Regex.Replace(html, "<link.*?>", "", RegexOptions.Singleline | RegexOptions.IgnoreCase);

			// xóa cmt
			html = Regex.Replace(html, "<!--.*?-->", "", RegexOptions.Singleline | RegexOptions.IgnoreCase);

			html = Regex.Replace(html, " <meta .*?> ", "", RegexOptions.Singleline | RegexOptions.IgnoreCase);
			return html;
		}

	}
}
