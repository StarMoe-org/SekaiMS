namespace FUnit
{
	public interface ILocalizer
	{
		string this[string key] { get; }

		void AddEntriesFromText(string sourceText, char separator = '\t');
	}
}
