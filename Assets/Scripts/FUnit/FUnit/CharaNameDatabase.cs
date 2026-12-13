using System;
using System.Collections.Generic;
using System.Linq;
using FUnit.PathUtilExtensions;

namespace FUnit
{
	public class CharaNameDatabase
	{
		public class Entry
		{
			public readonly string entryID;

			public readonly string japaneseName;

			public readonly string alphabetName;

			public Entry(string id, string inputJapaneseName, string inputAlphabetName)
			{
				entryID = id;
				japaneseName = inputJapaneseName;
				alphabetName = inputAlphabetName;
			}
		}

		private readonly global::System.Collections.Generic.Dictionary<string, global::FUnit.CharaNameDatabase.Entry> entries;

		public Entry FindEntryByID(string id)
		{
			string[] array = id.Split("_".ToCharArray());
			string key = ((array.Length >= 3) ? string.Join("_", array.Take(2).ToArray()) : id);
			Entry value;
			return (!entries.TryGetValue(key, out value)) ? null : value;
		}

		public static string GetCharaDatabaseFilePath()
		{
			return ProjectPaths.GetCharaModelSystemDirectory().AppendPath("CharaList.csv");
		}

		public static CharaNameDatabase LoadDefaultDatabase()
		{
			return LoadFromDatabase(SectionalDatabase.FromFile(GetCharaDatabaseFilePath()));
		}

		public static CharaNameDatabase LoadFromCSVFile(string csvPath)
		{
			return LoadFromDatabase(SectionalDatabase.FromFile(csvPath));
		}

		public static CharaNameDatabase LoadFromCSVText(string csvText)
		{
			return LoadFromDatabase(SectionalDatabase.FromText(csvText));
		}

		private CharaNameDatabase(global::System.Collections.Generic.IDictionary<string, global::FUnit.CharaNameDatabase.Entry> initialEntries)
		{
			entries = new global::System.Collections.Generic.Dictionary<string, global::FUnit.CharaNameDatabase.Entry>(initialEntries, global::System.StringComparer.OrdinalIgnoreCase);
		}

		private static CharaNameDatabase LoadFromDatabase(SectionalDatabase sourceData)
		{
			if (sourceData != null)
			{
				global::System.Collections.Generic.IEnumerable<global::FUnit.SectionalDatabase.SectionEntry> enumerable = sourceData.GetRootSection().Entries.Where((SectionalDatabase.SectionEntry record) => !record.Name.Trim().StartsWith("//") && record.Values.Count > 1);
				global::System.Collections.Generic.Dictionary<string, global::FUnit.CharaNameDatabase.Entry> dictionary = new global::System.Collections.Generic.Dictionary<string, global::FUnit.CharaNameDatabase.Entry>(global::System.StringComparer.OrdinalIgnoreCase);
				foreach (SectionalDatabase.SectionEntry item in enumerable)
				{
					string text = item.Name.Trim();
					dictionary[text] = new Entry(text, item.Values[0].Trim(), item.Values[1].Trim());
				}
				return new CharaNameDatabase(dictionary);
			}
			return null;
		}
	}
}
