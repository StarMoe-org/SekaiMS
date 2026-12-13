using System.Collections.Generic;

namespace FUnit
{
	public class LocalizationMap : ILocalizer
	{
		private readonly global::System.Collections.Generic.Dictionary<string, string> map;

		public string this[string key]
		{
			get
			{
				global::System.Collections.Generic.Dictionary<string, string> dictionary = map;
				if (dictionary != null)
				{
					if (!dictionary.TryGetValue(key, out var value))
					{
						return "<" + key + ">";
					}
					return value;
				}
				return "<" + key + ">";
			}
		}

		public void AddEntriesFromText(string sourceText, char separator = '\t')
		{
			string[] array = sourceText.Split("\r\n".ToCharArray());
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				string text = array[(nint)num].Trim();
				int num3 = text.IndexOf(separator);
				if (num3 != -1)
				{
					int length = text.Length;
					if (length + ~num3 >= 1)
					{
						string text2 = text.Substring(0, num3).Trim();
						string text3 = text.Substring(num3 + 1, length + ~num3).Trim();
						if (text2.Length >= 1 && text3.Length >= 1)
						{
							map[text2] = text3;
						}
					}
				}
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public static LocalizationMap ParseFromText(string sourceText, char separator = '\t')
		{
			LocalizationMap localizationMap = new LocalizationMap(new global::System.Collections.Generic.Dictionary<string, string>());
			localizationMap.AddEntriesFromText(sourceText, separator);
			return localizationMap;
		}

		private LocalizationMap(global::System.Collections.Generic.Dictionary<string, string> inMap)
		{
			map = inMap;
		}
	}
}
