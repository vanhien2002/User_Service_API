namespace API_CurrencyRateSytem.Models
{
	public class ServiceResult<T>
	{
		public bool Success { get; set; }
		public string? Messagese { get; set; }
		public T? Data { get; set; }
	}
}
