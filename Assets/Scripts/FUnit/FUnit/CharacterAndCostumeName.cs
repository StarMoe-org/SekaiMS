using System;

namespace FUnit
{
	public struct CharacterAndCostumeName
	{
		public string characterName;

		public string costumeName;

		public static CharacterAndCostumeName BuildFromTrackName(string trackName)
		{
			int num = trackName.LastIndexOf(" ", global::System.StringComparison.Ordinal);
			string[] array = ((num != -1) ? trackName.Substring(0, num) : trackName).Split("/".ToCharArray());
			int num2 = array.Length;
			string text = ((num2 <= 0) ? "" : array[0]);
			string text2 = ((num2 <= 0) ? "" : ((num2 != 1) ? array[1] : ""));
			return (num2 <= 0) ? new CharacterAndCostumeName
			{
				characterName = "",
				costumeName = ""
			} : new CharacterAndCostumeName
			{
				characterName = array[0],
				costumeName = ((num2 != 1) ? array[1] : "")
			};
		}

		public CharacterAndCostumeName(string characterName, string costumeName)
		{
			this.characterName = characterName;
			this.costumeName = costumeName;
		}

		public bool IsCostumeRequired()
		{
			return !string.IsNullOrWhiteSpace(costumeName);
		}

		public bool DoesCharacterMatch(string targetCharacterName, string targetCostumeName)
		{
			if (string.Equals(characterName, targetCharacterName, global::System.StringComparison.OrdinalIgnoreCase))
			{
				if (string.IsNullOrWhiteSpace(costumeName))
				{
					return true;
				}
				return string.Equals(costumeName, targetCostumeName, global::System.StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}

		public override string ToString()
		{
			return "Character: " + characterName + "  Costume: " + costumeName;
		}
	}
}
