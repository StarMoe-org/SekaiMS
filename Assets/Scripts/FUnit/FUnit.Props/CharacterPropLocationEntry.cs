using System;
using System.IO;
using FUnit.PathUtilExtensions;
using UnityEngine;

namespace FUnit.Props
{
	[global::System.SerializableAttribute]
	public class CharacterPropLocationEntry
	{
		public const string ResourceParentDirectory = "Prefab/Prop/Chara";

		[global::UnityEngine.SerializeField]
		private string characterName;

		[global::UnityEngine.SerializeField]
		private string costumeName;

		[global::UnityEngine.SerializeField]
		private string propName;

		[global::UnityEngine.SerializeField]
		private string sourcePrefabPath;

		public string CharacterName => characterName;

		public string CostumeName => costumeName;

		public string PropName => propName;

		public string SourcePrefabPath => sourcePrefabPath;

		public CharacterPropLocationEntry(string characterName, string costumeName, string propName, string sourcePrefabPath)
		{
			string text = characterName?.Trim();
			this.characterName = ((text != null) ? text : "");
			string text2 = costumeName?.Trim();
			this.costumeName = ((text2 != null) ? text2 : "");
			string text3 = propName?.Trim();
			this.propName = ((text3 != null) ? text3 : "");
			string text4 = sourcePrefabPath?.Trim();
			this.sourcePrefabPath = ((text4 != null) ? text4 : "");
		}

		public static string SourcePrefabPathToAssetPath(string sourcePrefabPath)
		{
			return global::FUnit.PathUtil.CombinePaths("Assets/FU/Game/Resources", "Prefab/Prop/Chara", sourcePrefabPath);
		}

		public bool MatchesAllCharacters()
		{
			return "*".Equals(characterName);
		}

		public bool MatchesCharacterProp(string characterToCheck, string costumeToCheck, string propToCheck)
		{
			if (MatchesAllCharacters() || characterName.Equals(characterToCheck?.Trim(), global::System.StringComparison.OrdinalIgnoreCase))
			{
				if (!costumeName.Equals(costumeToCheck?.Trim(), global::System.StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
				return propName.Equals(propToCheck?.Trim(), global::System.StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}

		public string GetResourcePath()
		{
			return "Prefab/Prop/Chara".AppendPath(global::System.IO.Path.ChangeExtension(sourcePrefabPath, null));
		}

		public string GetAssetPath()
		{
			return SourcePrefabPathToAssetPath(sourcePrefabPath);
		}

		public override string ToString()
		{
			return characterName + "," + costumeName + "," + propName + "," + sourcePrefabPath;
		}
	}
}
