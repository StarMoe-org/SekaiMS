using System;

namespace FUnit.Costumes
{
	[global::System.SerializableAttribute]
	public class CostumePartLocation
	{
		public static class PartTypes
		{
			public const string Base = "Base";

			public const string Costume = "Costume";

			public const string Hairstyle = "Hair";

			public const string Accessory = "Accessory";

			public static bool IsValidPartType(string text)
			{
				if (!"Base".Equals(text, global::System.StringComparison.OrdinalIgnoreCase))
				{
					if ("Costume".Equals(text, global::System.StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					if ("Hair".Equals(text, global::System.StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					return "Accessory".Equals(text, global::System.StringComparison.OrdinalIgnoreCase);
				}
				return true;
			}
		}

		public string characterName;

		public string partType;

		public string partName;

		public CostumePartLocation(string characterName, string partType, string partName)
		{
			this.characterName = characterName;
			this.partType = partType;
			this.partName = partName;
		}

		public string ToModelDirectory()
		{
			return BuildModelDirectory(characterName, partType, partName);
		}

		public string ToViewerResourcePath()
		{
			string[] array = new string[8] { "Prefab/Chara/", null, null, null, null, null, null, null };
			int num = array.Length;
			array[1] = characterName;
			array[2] = "/";
			array[3] = partType;
			array[4] = "/";
			array[5] = partName;
			array[6] = "/";
			array[7] = partName;
			return string.Concat(array);
		}

		public string ToViewerAssetPath()
		{
			return global::FUnit.PathUtil.CombinePath("Assets/FU/Game/Resources", ToViewerResourcePath() + ".prefab");
		}

		public override string ToString()
		{
			return characterName + "/" + partType + "/" + partName;
		}

		public static string BuildModelDirectory(string characterName, string partType, string partName)
		{
			return "Assets/FU/Game/Model/Chara/" + characterName + "/" + partType + "/" + partName;
		}
	}
}
