namespace FUnit
{
	public class NullLocalizer : ILocalizer
	{
		public string this[string key] => key;

		public void AddEntriesFromText(string sourceText, char separator = '\t')
		{
		}
	}
}
