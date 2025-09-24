using API_CurrencyRateSytem.Models;
using API_CurrencyRateSytem.Repositories.Interfaces;
using Npgsql;
using System.Diagnostics;

namespace API_CurrencyRateSytem.Repositories.ImplementInterfaces
{
    public class VCB_ExchangeRatesRepository : BaseRepository, I_VCB_ExchangeRatesRepository
    {
        public VCB_ExchangeRatesRepository(IConfiguration configuration) : base(configuration)
        {
        }
        public List<VCB_ExchangeRate> GetAll()
        {
            var sql = $"SELECT * FROM {VCB_ExchangeRate.Table.Name}";

            OpenConnection();
            var cmd = new NpgsqlCommand(sql, con);
            NpgsqlDataReader reader = cmd.ExecuteReader();
            List<VCB_ExchangeRate> exchangeRate = new List<VCB_ExchangeRate>();
            while (reader.Read())
            {
                var bankCode = reader.GetString(reader.GetOrdinal(VCB_ExchangeRate.Column.BANK_CODE));
                var currentCode = reader.GetString(reader.GetOrdinal(VCB_ExchangeRate.Column.CURRENCY_CODE));

                var cashBuyOrdinal = reader.GetOrdinal(VCB_ExchangeRate.Column.CASHBUY);
                var cashBuy = !reader.IsDBNull(cashBuyOrdinal) ? reader[cashBuyOrdinal].ToString() : "0";

                var transferBuyOrdinal = reader.GetOrdinal(VCB_ExchangeRate.Column.TRANSFERBUY);
                var transferBuy = !reader.IsDBNull(transferBuyOrdinal) ? reader[transferBuyOrdinal].ToString() : "0";

                var sellOrdinal = reader.GetOrdinal(VCB_ExchangeRate.Column.SELL);
                var sell = !reader.IsDBNull(sellOrdinal) ? reader[sellOrdinal].ToString() : "0";

                var ordinal = reader.GetOrdinal(VCB_ExchangeRate.Column.DATE_CREATEED);
                var dateCreated = !reader.IsDBNull(ordinal) ? reader.GetDateTime(ordinal).ToString("yyyy-MM-dd HH:mm:ss") : "";

                VCB_ExchangeRate result = new VCB_ExchangeRate(
                                                                                                bankCode,
                                                                                                currentCode,
                                                                                                cashBuy,
                                                                                                transferBuy,
                                                                                                sell,
                                                                                                dateCreated
                                                                                                );
                exchangeRate.Add(result);
            }
            CloseConnection();
            return exchangeRate;
        }

        public List<VCB_ExchangeRate> GetListDate(DateTime date)
        {
            DateTime date1 = DateTime.Now; // Hoặc bạn có thể gán ngày bất kỳ
            string formattedDate = date1.ToString("yyyy-MM-dd");
            string form = date.ToString("yyyy-dd-MM");

            var sql = $"SELECT * FROM {VCB_ExchangeRate.Table.Name} WHERE DATE({VCB_ExchangeRate.Column.DATE_CREATEED}) = '{form}'";

            Debugger.Launch();
            OpenConnection();
            var cmd = new NpgsqlCommand(sql, con);
            NpgsqlDataReader reader = cmd.ExecuteReader();
            List<VCB_ExchangeRate> exchangeRate = new List<VCB_ExchangeRate>();
            while (reader.Read())
            {
                var bankCode = reader.GetString(reader.GetOrdinal(VCB_ExchangeRate.Column.BANK_CODE));
                var currentCode = reader.GetString(reader.GetOrdinal(VCB_ExchangeRate.Column.CURRENCY_CODE));

                var cashBuyOrdinal = reader.GetOrdinal(VCB_ExchangeRate.Column.CASHBUY);
                var cashBuy = !reader.IsDBNull(cashBuyOrdinal) ? reader[cashBuyOrdinal].ToString() : "0";

                var transferBuyOrdinal = reader.GetOrdinal(VCB_ExchangeRate.Column.TRANSFERBUY);
                var transferBuy = !reader.IsDBNull(transferBuyOrdinal) ? reader[transferBuyOrdinal].ToString() : "0";

                var sellOrdinal = reader.GetOrdinal(VCB_ExchangeRate.Column.SELL);
                var sell = !reader.IsDBNull(sellOrdinal) ? reader[sellOrdinal].ToString() : "0";

                var ordinal = reader.GetOrdinal(VCB_ExchangeRate.Column.DATE_CREATEED);
                var dateCreated = !reader.IsDBNull(ordinal) ? reader.GetDateTime(ordinal).ToString("yyyy-MM-dd HH:mm:ss") : "";

                VCB_ExchangeRate result = new VCB_ExchangeRate(
                                                                                                bankCode,
                                                                                                currentCode,
                                                                                                cashBuy,
                                                                                                transferBuy,
                                                                                                sell,
                                                                                                dateCreated
                                                                                                );
                exchangeRate.Add(result);
            }
            CloseConnection();
            return exchangeRate;
        }

        public void InsertExchangeRates(VCB_ExchangeRate exchange)
        {
            OpenConnection();

            var sql = $@"
                INSERT INTO ${VCB_ExchangeRate.Table.Name} (
                    {VCB_ExchangeRate.Column.BANK_CODE},
                    {VCB_ExchangeRate.Column.CURRENCY_CODE},
                    {VCB_ExchangeRate.Column.CASHBUY},
                    {VCB_ExchangeRate.Column.TRANSFERBUY},
                    {VCB_ExchangeRate.Column.SELL},
                    {VCB_ExchangeRate.Column.DATE_CREATEED}
                )
                VALUES (
                    @{VCB_ExchangeRate.Column.BANK_CODE},
                    @{VCB_ExchangeRate.Column.CURRENCY_CODE},
                    @{VCB_ExchangeRate.Column.CASHBUY},
                    @{VCB_ExchangeRate.Column.TRANSFERBUY},
                    @{VCB_ExchangeRate.Column.SELL},
                    @{VCB_ExchangeRate.Column.DATE_CREATEED}
                )";

            using var cmd = new NpgsqlCommand(sql, con);
            cmd.Parameters.AddWithValue(VCB_ExchangeRate.Column.BANK_CODE, exchange.BankCode);
            cmd.Parameters.AddWithValue(VCB_ExchangeRate.Column.CURRENCY_CODE, exchange.CurrencyCode);
            cmd.Parameters.AddWithValue(VCB_ExchangeRate.Column.CASHBUY, exchange.CashBuy);
            cmd.Parameters.AddWithValue(VCB_ExchangeRate.Column.TRANSFERBUY, exchange.TransferBuy);
            cmd.Parameters.AddWithValue(VCB_ExchangeRate.Column.SELL, exchange.Sell);
            cmd.Parameters.AddWithValue(VCB_ExchangeRate.Column.DATE_CREATEED, exchange.datecreate);

            cmd.ExecuteNonQuery();
            CloseConnection();
        }

        public void InsertListExchangeRates(List<VCB_ExchangeRate> exchanges)
        {
            OpenConnection();
            var sql = $@"
                INSERT INTO {VCB_ExchangeRate.Table.Name} (
                    {VCB_ExchangeRate.Column.BANK_CODE},
                    {VCB_ExchangeRate.Column.CURRENCY_CODE},
                    {VCB_ExchangeRate.Column.CASHBUY},
                    {VCB_ExchangeRate.Column.TRANSFERBUY},
                    {VCB_ExchangeRate.Column.SELL},
                    {VCB_ExchangeRate.Column.DATE_CREATEED}
                )
                VALUES (
                    @{VCB_ExchangeRate.Column.BANK_CODE},
                    @{VCB_ExchangeRate.Column.CURRENCY_CODE},
                    @{VCB_ExchangeRate.Column.CASHBUY},
                    @{VCB_ExchangeRate.Column.TRANSFERBUY},
                    @{VCB_ExchangeRate.Column.SELL},
                    @{VCB_ExchangeRate.Column.DATE_CREATEED}
                )";

            using var cmd = new NpgsqlCommand(sql, con);

            cmd.Parameters.Add(new NpgsqlParameter(VCB_ExchangeRate.Column.BANK_CODE, NpgsqlTypes.NpgsqlDbType.Varchar));
            cmd.Parameters.Add(new NpgsqlParameter(VCB_ExchangeRate.Column.CURRENCY_CODE, NpgsqlTypes.NpgsqlDbType.Char));
            cmd.Parameters.Add(new NpgsqlParameter(VCB_ExchangeRate.Column.CASHBUY, NpgsqlTypes.NpgsqlDbType.Numeric));
            cmd.Parameters.Add(new NpgsqlParameter(VCB_ExchangeRate.Column.TRANSFERBUY, NpgsqlTypes.NpgsqlDbType.Numeric));
            cmd.Parameters.Add(new NpgsqlParameter(VCB_ExchangeRate.Column.SELL, NpgsqlTypes.NpgsqlDbType.Numeric));
            cmd.Parameters.Add(new NpgsqlParameter(VCB_ExchangeRate.Column.DATE_CREATEED, NpgsqlTypes.NpgsqlDbType.Timestamp));

            foreach (var exchange in exchanges)
            {
                if (IsExchangeRateValid(exchange))
                {
                    cmd.Parameters[VCB_ExchangeRate.Column.BANK_CODE].Value = exchange.BankCode;
                    cmd.Parameters[VCB_ExchangeRate.Column.CURRENCY_CODE].Value = exchange.CurrencyCode;
                    cmd.Parameters[VCB_ExchangeRate.Column.CASHBUY].Value = exchange.CashBuy;
                    cmd.Parameters[VCB_ExchangeRate.Column.TRANSFERBUY].Value = exchange.TransferBuy;
                    cmd.Parameters[VCB_ExchangeRate.Column.SELL].Value = exchange.Sell;
                    cmd.Parameters[VCB_ExchangeRate.Column.DATE_CREATEED].Value = exchange.datecreate;

                    cmd.ExecuteNonQuery();
                }
            }

            CloseConnection();
        }

        public bool IsExchangeRateValid(VCB_ExchangeRate exchange)
        {
            if (exchange == null)
                return false;

            if (string.IsNullOrWhiteSpace(exchange.BankCode) ||
                    string.IsNullOrWhiteSpace(exchange.CurrencyCode) ||
                    exchange.CashBuy == null ||
                    exchange.TransferBuy == null ||
                    exchange.Sell == null)
            {
                return false;
            }

            return true;
        }
    }
}
