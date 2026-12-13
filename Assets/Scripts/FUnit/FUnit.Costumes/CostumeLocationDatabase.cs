using System;
using System.Collections.Generic;
using FUnit.GameAssetLoading;
using FUnit.ListUtilExtensions;
using UnityEngine;

namespace FUnit.Costumes
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/CostumeLocationDatabase")]
	public class CostumeLocationDatabase : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private CostumeLocationEntry[] costumeEntries;

		public const string DefaultDatabaseName = "CostumeDatabase";

		private global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.IDictionary<string, global::FUnit.Costumes.CostumeLocationEntry>> map;

		private global::System.Collections.Generic.List<string> orderedCharacterNames;

		private global::System.Collections.Generic.List<global::FUnit.Costumes.CostumeLocationEntry> allCostumeEntryCache;

		public global::System.Collections.Generic.IList<global::FUnit.Costumes.CostumeLocationEntry> CostumeEntries => costumeEntries;

		public void SetCostumeEntries(global::System.Collections.Generic.IList<global::FUnit.Costumes.CostumeLocationEntry> newEntries)
		{
			costumeEntries = newEntries.CopyToArray();
			RebuildMap();
		}

		public static CostumeLocationDatabase LoadDefaultDatabase()
		{
			CostumeLocationDatabase costumeLocationDatabase = global::FUnit.GameAssetLoading.GameAssets.Load<CostumeLocationDatabase>("CostumeDatabase");
			if (costumeLocationDatabase != null)
			{
				costumeLocationDatabase.RebuildMap();
			}
			return costumeLocationDatabase;
		}

		public global::System.Collections.Generic.IList<string> GetAllCharacterNames()
		{
			global::System.Collections.Generic.List<string> list = orderedCharacterNames;
			while (true)
			{
				if (list != null)
				{
					if (list.Count == 0)
					{
						list = null;
						continue;
					}
					break;
				}
				RebuildMap();
				list = orderedCharacterNames;
				break;
			}
			return list;
		}

		public global::System.Collections.Generic.IList<string> GetCostumeNames(string characterName)
		{
			global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.IDictionary<string, global::FUnit.Costumes.CostumeLocationEntry>> dictionary = map;
			if (dictionary != null)
			{
				if (dictionary.Count == 0)
				{
					RebuildMap();
				}
			}
			else
			{
				RebuildMap();
			}
			if (map.TryGetValue(characterName, out var value))
			{
				global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>(value.Keys);
				list.Sort();
				return list;
			}
			return global::System.Array.Empty<string>();
		}

		public CostumeLocationEntry FindEntry(string characterName, string costumeName)
		{
			global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.IDictionary<string, global::FUnit.Costumes.CostumeLocationEntry>> dictionary = map;
			if (dictionary != null)
			{
				if (dictionary.Count == 0)
				{
					RebuildMap();
				}
			}
			else
			{
				RebuildMap();
			}
			CostumeLocationEntry value2;
			if (map.TryGetValue(characterName, out var value))
			{
				return (!value.TryGetValue(costumeName, out value2)) ? null : value2;
			}
			return null;
		}

		public static CostumeLocationEntry FindEntry(global::System.Collections.Generic.IList<global::FUnit.Costumes.CostumeLocationEntry> entries, string characterName, string costumeName)
		{
			global::System.Collections.Generic.IEnumerator<global::FUnit.Costumes.CostumeLocationEntry> enumerator;
			CostumeLocationEntry costumeLocationEntry;
			global::System.Exception ex2;
			if (entries != null)
			{
				enumerator = entries.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						costumeLocationEntry = enumerator.Current;
						if (string.Equals(characterName, costumeLocationEntry.characterName, global::System.StringComparison.OrdinalIgnoreCase) && string.Equals(costumeName, costumeLocationEntry.costumeName, global::System.StringComparison.OrdinalIgnoreCase))
						{
							goto IL_00e3;
						}
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					goto IL_0119;
				}
				ex2 = null;
				goto IL_0119;
			}
			return null;
			IL_014a:
			if (ex2 == null)
			{
				return costumeLocationEntry;
			}
			throw ex2;
			IL_0119:
			if (enumerator != null)
			{
				costumeLocationEntry = null;
				enumerator.Dispose();
				goto IL_014a;
			}
			costumeLocationEntry = null;
			goto IL_014a;
			IL_00e3:
			if (enumerator != null)
			{
				ex2 = null;
				enumerator.Dispose();
				goto IL_014a;
			}
			ex2 = null;
			goto IL_014a;
		}

		public global::System.Collections.Generic.IList<global::FUnit.Costumes.CostumeLocationEntry> GetAllCostumeEntries(string characterName)
		{
			global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.IDictionary<string, global::FUnit.Costumes.CostumeLocationEntry>> dictionary = map;
			if (dictionary != null)
			{
				if (dictionary.Count == 0)
				{
					RebuildMap();
				}
			}
			else
			{
				RebuildMap();
			}
			if (map.TryGetValue(characterName, out var value))
			{
				global::System.Collections.Generic.List<global::FUnit.Costumes.CostumeLocationEntry> list = new global::System.Collections.Generic.List<global::FUnit.Costumes.CostumeLocationEntry>(value.Values);
				list.Sort((CostumeLocationEntry a, CostumeLocationEntry b) => string.Compare(a.costumeName, b.costumeName, global::System.StringComparison.OrdinalIgnoreCase));
				return list;
			}
			return global::System.Array.Empty<CostumeLocationEntry>();
		}

		public global::System.Collections.Generic.IList<global::FUnit.Costumes.CostumeLocationEntry> GetAllCostumeEntries()
		{
			global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.IDictionary<string, global::FUnit.Costumes.CostumeLocationEntry>> dictionary = map;
			if (dictionary != null)
			{
				if (dictionary.Count == 0)
				{
					RebuildMap();
				}
			}
			else
			{
				RebuildMap();
			}
			global::System.Collections.Generic.List<global::FUnit.Costumes.CostumeLocationEntry> list = allCostumeEntryCache;
			if (list == null || list.Count == 0)
			{
				allCostumeEntryCache = RebuildEntryCache(map, list);
				list = allCostumeEntryCache;
			}
			return list;
			static global::System.Collections.Generic.List<global::FUnit.Costumes.CostumeLocationEntry> RebuildEntryCache(global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.IDictionary<string, global::FUnit.Costumes.CostumeLocationEntry>> map, global::System.Collections.Generic.List<global::FUnit.Costumes.CostumeLocationEntry> output)
			{
				global::System.Collections.Generic.List<global::FUnit.Costumes.CostumeLocationEntry> list2 = ((output == null) ? new global::System.Collections.Generic.List<global::FUnit.Costumes.CostumeLocationEntry>() : output);
				int count = list2.Count;
				list2.Clear();
				foreach (global::System.Collections.Generic.IDictionary<string, global::FUnit.Costumes.CostumeLocationEntry> value in map.Values)
				{
					list2.AddRange(value.Values);
				}
				return list2;
			}
		}

		private void RebuildMap()
		{
			global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.IDictionary<string, global::FUnit.Costumes.CostumeLocationEntry>> dictionary = map;
			if (dictionary == null)
			{
				map = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IDictionary<string, global::FUnit.Costumes.CostumeLocationEntry>>(global::System.StringComparer.OrdinalIgnoreCase);
				dictionary = map;
			}
			dictionary.Clear();
			global::System.Collections.Generic.List<global::FUnit.Costumes.CostumeLocationEntry> list = allCostumeEntryCache;
			if (list == null)
			{
				allCostumeEntryCache = new global::System.Collections.Generic.List<global::FUnit.Costumes.CostumeLocationEntry>();
				list = allCostumeEntryCache;
			}
			int count = list.Count;
			list.Clear();
			CostumeLocationEntry[] array = costumeEntries;
			if (array != null && array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					CostumeLocationEntry costumeLocationEntry = array[(nint)num];
					global::System.Collections.Generic.IDictionary<string, global::FUnit.Costumes.CostumeLocationEntry> dictionary2 = GetCostumeMap(map, costumeLocationEntry.characterName);
					dictionary2[costumeLocationEntry.costumeName] = costumeLocationEntry;
					map[costumeLocationEntry.characterName] = dictionary2;
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::System.Collections.Generic.List<string> list2 = orderedCharacterNames;
			if (list2 == null)
			{
				orderedCharacterNames = new global::System.Collections.Generic.List<string>();
				list2 = orderedCharacterNames;
			}
			int count2 = list2.Count;
			list2.Clear();
			if (count2 > 0)
			{
				list2 = orderedCharacterNames;
			}
			list2.AddRange(map.Keys);
			orderedCharacterNames.Sort();
			static global::System.Collections.Generic.IDictionary<string, global::FUnit.Costumes.CostumeLocationEntry> GetCostumeMap(global::System.Collections.Generic.IDictionary<string, global::System.Collections.Generic.IDictionary<string, global::FUnit.Costumes.CostumeLocationEntry>> map, string characterName)
			{
				if (map.TryGetValue(characterName, out var value))
				{
					return value;
				}
				return new global::System.Collections.Generic.Dictionary<string, global::FUnit.Costumes.CostumeLocationEntry>(global::System.StringComparer.OrdinalIgnoreCase);
			}
		}
	}
}
