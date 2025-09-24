using API_CurrencyRateSytem.Models;
using API_CurrencyRateSytem.Repositories.Interfaces;
using Npgsql;

namespace API_CurrencyRateSytem.Repositories.ImplementInterfaces
{
	public class MB_ExchangeRateRepository : BaseRepository, I_MB_ExchangeRateRepository
	{
		public MB_ExchangeRateRepository(IConfiguration configuration) : base(configuration) { }

		public List<MB_ExchangeRate> GetAll()
		{
			string sql = $@"SELECT
														{MB_ExchangeRate.Column.bank_code},
														{MB_ExchangeRate.Column.currency_code},
														{MB_ExchangeRate.Column.buy_cash},
														{MB_ExchangeRate.Column.buy_bank_transfer},
														{MB_ExchangeRate.Column.sell_bank_transfer},
														{MB_ExchangeRate.Column.sell_Cash},
														{MB_ExchangeRate.Column.date_created},
											FROM {MB_ExchangeRate.Table.name}";

			OpenConnection();
			var cmd = new NpgsqlCommand(sql, con);
			NpgsqlDataReader reader = cmd.ExecuteReader();
			List<MB_ExchangeRate> MB_ExchangeRates = new List<MB_ExchangeRate>();
			while (reader.Read())
			{
				var bankCode = reader.GetString(reader.GetOrdinal(MB_ExchangeRate.Column.bank_code));
				var currentCode = reader.GetString(reader.GetOrdinal(MB_ExchangeRate.Column.currency_code));

				var buy_cashOrdinal = reader.GetOrdinal(MB_ExchangeRate.Column.buy_cash);
				var buy_cash = !reader.IsDBNull(buy_cashOrdinal) ? reader[buy_cashOrdinal].ToString() : "0";

				var buy_bank_transferOrdinal = reader.GetOrdinal(MB_ExchangeRate.Column.buy_bank_transfer);
				var buy_bank_transfer = !reader.IsDBNull(buy_bank_transferOrdinal) ? reader[buy_bank_transferOrdinal].ToString() : "0";

				var sell_bank_transferOrdinal = reader.GetOrdinal(MB_ExchangeRate.Column.sell_bank_transfer);
				var sell_bank_transfer = !reader.IsDBNull(sell_bank_transferOrdinal) ? reader[sell_bank_transferOrdinal].ToString() : "0";

				var sell_CashOrdinal = reader.GetOrdinal(MB_ExchangeRate.Column.sell_Cash);
				var sell_Cash = !reader.IsDBNull(sell_CashOrdinal) ? reader[sell_CashOrdinal].ToString() : "0";

				var date_createdordinal = reader.GetOrdinal(MB_ExchangeRate.Column.date_created);
				var date_created = !reader.IsDBNull(date_createdordinal) ? reader.GetDateTime(date_createdordinal).ToString("yyyy-MM-dd HH:mm:ss") : "";

				MB_ExchangeRate result = new MB_ExchangeRate(
																																														bankCode,
																																														currentCode,
																																														buy_cash,
																																														buy_bank_transfer,
																																														sell_bank_transfer,
																																														sell_Cash,
																																														date_created
																																												);
				MB_ExchangeRates.Add(result);
			}
			CloseConnection();
			return MB_ExchangeRates;
		}
	}
}
