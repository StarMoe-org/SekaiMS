using System;
using System.Collections.Generic;
using FUnit.Costumes;
using FUnit.GameAssetLoading;
using FUnit.ListUtilExtensions;
using UnityEngine;

namespace FUnit
{
	public class CharacterInfoRecord
	{
		private readonly string[] searchTokens;

		private string[] dynamicSearchTokens;

		private readonly global::System.Collections.Generic.List<string> allSearchTokens = new global::System.Collections.Generic.List<string>();

		public string Id { get; }

		public string DisplayName { get; }

		public string Reading { get; }

		public string Unit { get; }

		public string LastMatchingToken { get; private set; }

		public void SetDynamicSearchTokens(global::System.Collections.Generic.IList<string> newTokens)
		{
			dynamicSearchTokens = newTokens.CopyToArray();
			UpdateAllSearchTokens();
		}

		public global::System.Collections.Generic.IList<string> GetAllSearchTokens()
		{
			return allSearchTokens;
		}

		public bool TryToMatchToken(string subToken, global::System.StringComparison comparison)
		{
			LastMatchingToken = "";
			global::System.Collections.Generic.List<string> list = allSearchTokens;
			if (list != null)
			{
				LastMatchingToken = list.Find((string token) => token.Contains(subToken, comparison));
				string text = LastMatchingToken;
				if (text != null)
				{
					return text != null;
				}
				LastMatchingToken = "";
				return false;
			}
			return false;
		}

		public static global::System.Collections.Generic.Dictionary<string, global::FUnit.CharacterInfoRecord> LoadDefaultDatabase()
		{
			string[] array = new string[2] { "Assets/FU/Viewer/Core/Data/CharaInfo.csv", "Assets/FU/Viewer/Core/Data/ExtraCharaInfo.csv" };
			global::System.Collections.Generic.Dictionary<string, global::FUnit.CharacterInfoRecord> dictionary = new global::System.Collections.Generic.Dictionary<string, global::FUnit.CharacterInfoRecord>();
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					foreach (global::System.Collections.Generic.KeyValuePair<string, global::FUnit.CharacterInfoRecord> item in LoadDatabase(array[(nint)num]))
					{
						dictionary[item.Key] = item.Value;
					}
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			return dictionary;
			static global::System.Collections.Generic.Dictionary<string, global::FUnit.CharacterInfoRecord> LoadDatabase(string path)
			{
				global::System.StringComparer comparer = global::System.StringComparer.OrdinalIgnoreCase;
				global::UnityEngine.TextAsset textAsset = global::FUnit.GameAssetLoading.GameAssets.Load<global::UnityEngine.TextAsset>(path);
				if (textAsset == null)
				{
					global::UnityEngine.Debug.LogError("読み込み失敗: <b>" + path + "</b>");
					return new global::System.Collections.Generic.Dictionary<string, global::FUnit.CharacterInfoRecord>(comparer);
				}
				global::System.Collections.Generic.List<global::System.Collections.Generic.List<string>> list = CSVUtilities.ReadCSVText(textAsset.text);
				int count = list.Count;
				global::System.Collections.Generic.Dictionary<string, global::FUnit.CharacterInfoRecord> dictionary2 = new global::System.Collections.Generic.Dictionary<string, global::FUnit.CharacterInfoRecord>(count + -1, comparer);
				if (count < 2)
				{
					return dictionary2;
				}
				int num2 = 1;
				while (true)
				{
					global::System.Collections.Generic.List<string> list2 = list[num2];
					int count2 = list2.Count;
					if (count2 >= 4)
					{
						global::System.Collections.Generic.List<string> list3 = new global::System.Collections.Generic.List<string>(count2);
						if (count2 != 4)
						{
							int num3 = 4;
							while (true)
							{
								list3.Add(list2[num3]);
								if (count2 == num3 + 1)
								{
									break;
								}
								num3++;
							}
						}
						CharacterInfoRecord characterInfoRecord = new CharacterInfoRecord(list2[0], list2[1], list2[2], list2[3], list3);
						dictionary2[characterInfoRecord.Id] = characterInfoRecord;
					}
					if (num2 + 1 == count)
					{
						break;
					}
					num2++;
				}
				return dictionary2;
			}
		}

		public static global::System.Collections.Generic.Dictionary<string, global::FUnit.CharacterInfoRecord> LoadDefaultDatabaseWithCostumes()
		{
			global::System.Collections.Generic.IList<string> characterNames = GamePathUtil.GetCharacterNames();
			global::System.Collections.Generic.Dictionary<string, global::FUnit.CharacterInfoRecord> dictionary = LoadDefaultDatabase();
			global::FUnit.Costumes.CostumeLocationDatabase database = global::FUnit.Costumes.CostumeLocationDatabase.LoadDefaultDatabase();
			foreach (string item in characterNames)
			{
				CharacterInfoRecord characterInfoRecord = FindRecord(dictionary, item);
				characterInfoRecord.SetDynamicSearchTokens(global::FUnit.Costumes.ViewerCostumeLister.GetCostumeNames(database, characterInfoRecord.Id).CopyToArray());
				dictionary[characterInfoRecord.Id] = characterInfoRecord;
			}
			return dictionary;
		}

		public static CharacterInfoRecord FindRecord(global::System.Collections.Generic.IDictionary<string, global::FUnit.CharacterInfoRecord> map, string id)
		{
			if (map.TryGetValue(id, out var value))
			{
				return value;
			}
			return new CharacterInfoRecord(id);
		}

		private CharacterInfoRecord(string id)
		{
			Id = id;
			DisplayName = id;
			Reading = id;
			Unit = "";
			searchTokens = global::System.Array.Empty<string>();
			dynamicSearchTokens = global::System.Array.Empty<string>();
			LastMatchingToken = "";
			UpdateAllSearchTokens();
		}

		private CharacterInfoRecord(string id, string displayName, string reading, string unit, global::System.Collections.Generic.IList<string> searchTokens = null)
		{
			Id = id;
			DisplayName = displayName;
			Reading = reading;
			Unit = unit;
			this.searchTokens = searchTokens.CopyToArray();
			dynamicSearchTokens = global::System.Array.Empty<string>();
			LastMatchingToken = "";
			UpdateAllSearchTokens();
		}

		private void UpdateAllSearchTokens()
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>(global::System.StringComparer.CurrentCultureIgnoreCase);
			bool flag = hashSet.Add(Id);
			bool flag2 = hashSet.Add(DisplayName);
			bool flag3 = hashSet.Add(Reading);
			bool flag4 = hashSet.Add(Unit);
			string[] array = searchTokens;
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					bool flag5 = hashSet.Add(array[(nint)num]);
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			string[] array2 = dynamicSearchTokens;
			if (array2.Length >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					bool flag6 = hashSet.Add(array2[(nint)num2]);
					if (num2 + 1L >= array2.Length)
					{
						break;
					}
					num2++;
				}
			}
			global::System.Collections.Generic.List<string> list = allSearchTokens;
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list = allSearchTokens;
			}
			list.Capacity = hashSet.Count;
			allSearchTokens.AddRange(hashSet);
		}
	}
}
