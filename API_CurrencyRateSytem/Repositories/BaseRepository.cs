using Npgsql;
using System.Data;

namespace API_CurrencyRateSytem.Repositories
{
	public class BaseRepository
	{
		private readonly string ConnectionString;
		public readonly NpgsqlConnection con;
		public BaseRepository(IConfiguration configuration)
		{
			ConnectionString = configuration.GetConnectionString("DefaultConnection");
			con = new NpgsqlConnection(ConnectionString);
		}
		protected void OpenConnection()
		{
			if (con.State != ConnectionState.Open)
			{
				con.Open();
			}
		}
		protected void CloseConnection()
		{
			if (con.State != ConnectionState.Closed)
			{
				con.Close();
			}
		}
	}
}
