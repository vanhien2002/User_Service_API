using API_CurrencyRateSytem.Models;
using Npgsql;

namespace API_CurrencyRateSytem.Repositories.Interfaces
{
	public class BanksRepository : BaseRepository, IBanksRepository
	{
		public BanksRepository(IConfiguration configuration) : base(configuration)
		{
		}

		// Lấy tất cả ngân hàng
		public List<Bank> GetAll()
		{
			var sql = $"SELECT * FROM {Bank.TableName.Name}";

			OpenConnection();
			var cmd = new NpgsqlCommand(sql, con);
			NpgsqlDataReader reader = cmd.ExecuteReader();
			List<Bank> banks = new List<Bank>();
			while (reader.Read())
			{
				var SWIFT_CODE = reader.GetString(reader.GetOrdinal(Bank.Column.SWIFT_CODE));
				var bankCode = reader.GetString(reader.GetOrdinal(Bank.Column.BANK_CODE));
				var bankName = reader.GetString(reader.GetOrdinal(Bank.Column.BANK_NAME));
				Bank bank = new Bank(SWIFT_CODE, bankCode, bankName);
				banks.Add(bank);
			}
			CloseConnection();
			return banks;
		}

		// Lấy ngân hàng theo mã ngân hàng
		public async Task<Bank> GetBankByBankCode(string bankCode)
		{
			var sql = $"SELECT {Bank.Column.SWIFT_CODE}, {Bank.Column.BANK_CODE}, {Bank.Column.BANK_NAME} " +
													$"FROM {Bank.TableName.Name} WHERE {Bank.Column.BANK_CODE} = @BANK_CODE";

			OpenConnection();
			await using var cmd = new NpgsqlCommand(sql, con);

			// Sử dụng tham số đúng cách
			cmd.Parameters.AddWithValue("@BANK_CODE", bankCode);

			NpgsqlDataReader reader = await cmd.ExecuteReaderAsync();
			var _bank = new Bank();
			while (reader.Read())
			{
				_bank.SWIFT_CODE = reader.GetString(reader.GetOrdinal(Bank.Column.SWIFT_CODE));
				_bank.BANK_CODE = reader.GetString(reader.GetOrdinal(Bank.Column.BANK_CODE));
				_bank.BANK_NAME = reader.GetString(reader.GetOrdinal(Bank.Column.BANK_NAME));
			}
			CloseConnection();
			return _bank;
		}

		// Thêm ngân hàng vào cơ sở dữ liệu
		public async Task<int> InsertBankAsync(Bank bank)
		{
			try
			{
				var sql = $@"
                    INSERT INTO {Bank.TableName.Name} ({Bank.Column.BANK_CODE}, {Bank.Column.BANK_NAME}) 
                    VALUES (@BANK_CODE, @BANK_NAME) 
                    RETURNING {Bank.Column.BANK_CODE};";

				OpenConnection();
				await using var cmd = new NpgsqlCommand(sql, con);

				// Thêm tham số vào câu lệnh SQL
				cmd.Parameters.AddWithValue("@BANK_CODE", bank.BANK_CODE);
				cmd.Parameters.AddWithValue("@BANK_NAME", bank.BANK_NAME);

				// Lấy kết quả trả về
				var result = await cmd.ExecuteScalarAsync();
				return Convert.ToInt32(result); // Ép kiểu về int và trả kết quả
			}
			catch (Exception ex)
			{
				// Ghi log lỗi (có thể thêm log vào file hoặc hệ thống khác)
				Console.WriteLine($"Error in InsertBankAsync: {ex.Message}");
				return -1; // Trả về -1 nếu có lỗi
			}
			finally
			{
				// Đảm bảo đóng kết nối
				CloseConnection();
			}
		}
	}
}
