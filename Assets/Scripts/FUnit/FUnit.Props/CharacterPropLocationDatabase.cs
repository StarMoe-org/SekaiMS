using System;
using System.Collections.Generic;
using System.IO;
using FUnit.GameAssetLoading;
using FUnit.ListUtilExtensions;
using FUnit.PathUtilExtensions;
using UnityEngine;

namespace FUnit.Props
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/CharacterPropLocationDatabase")]
	public class CharacterPropLocationDatabase : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private CharacterPropLocationEntry[] propEntries;

		public static CharacterPropLocationDatabase CreateInstance(global::System.Collections.Generic.IList<global::FUnit.Props.CharacterPropLocationEntry> entries)
		{
			CharacterPropLocationDatabase characterPropLocationDatabase = global::UnityEngine.ScriptableObject.CreateInstance<CharacterPropLocationDatabase>();
			characterPropLocationDatabase.propEntries = entries.CopyToArray();
			return characterPropLocationDatabase;
		}

		public static string GetDefaultPrefabChildPath(string characterName, string costumeName, string propPrefix)
		{
			string text = ((!"default".Equals(costumeName, global::System.StringComparison.OrdinalIgnoreCase)) ? (costumeName + propPrefix) : propPrefix);
			return characterName + "/" + costumeName + "/" + text + characterName + ".prefab";
		}

		public static string GetDefaultPrefabResourcePath(string characterName, string costumeName, string propPrefix)
		{
			return "Prefab/Prop/Chara".AppendPath(global::System.IO.Path.ChangeExtension(GetDefaultPrefabChildPath(characterName, costumeName, propPrefix), null));
		}

		public static CharacterPropLocationDatabase LoadDefaultDatabase()
		{
			return global::FUnit.GameAssetLoading.GameAssets.Load<CharacterPropLocationDatabase>("CharacterPropDatabase");
		}

		public CharacterPropLocationEntry FindEntry(string characterName, string costumeName, string propName)
		{
			CharacterPropLocationEntry[] array = propEntries;
			CharacterPropLocationEntry characterPropLocationEntry;
			if (array != null)
			{
				if (array.Length < 1)
				{
					characterPropLocationEntry = null;
				}
				else
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						characterPropLocationEntry = array[(nint)num];
						if (characterPropLocationEntry.MatchesCharacterProp(characterName, costumeName, propName))
						{
							break;
						}
						if (num2 + 1 < array.Length)
						{
							num++;
							num2++;
							continue;
						}
						characterPropLocationEntry = null;
						break;
					}
				}
			}
			else
			{
				characterPropLocationEntry = null;
			}
			return characterPropLocationEntry;
		}

		public string FindPrefabResourcePath(string characterName, string costumeName, string propName)
		{
			CharacterPropLocationEntry characterPropLocationEntry = FindEntry(characterName, costumeName, propName);
			if (characterPropLocationEntry != null)
			{
				return characterPropLocationEntry.GetResourcePath();
			}
			return GetDefaultPrefabResourcePath(characterName, costumeName, propName);
		}
	}
}
