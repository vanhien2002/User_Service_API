namespace API_CurrencyRateSytem.Common.Lib
{
	public class MainHepper
	{
		public static bool IsAllDigits(string input)
		{
			return !string.IsNullOrEmpty(input) && input.All(char.IsDigit);
		}
	}
}
