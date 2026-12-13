using System;

namespace FUnit.Costumes
{
	[global::System.SerializableAttribute]
	public class CostumeLocationEntry
	{
		public string characterName;

		public string costumeName;

		public CostumePartLocation costumeLocation;

		public CostumePartLocation hairstyleLocation;

		public CostumePartLocation accessoryLocation;

		public bool hasOverrideTextures;

		public bool hasAccessory;

		public CostumeLocationEntry(string characterName, string costumeName, CostumePartLocation costumeLocation, CostumePartLocation hairstyleLocation, CostumePartLocation accessoryLocation = null, bool hasOverrideTextures = false, bool hasAccessory = false)
		{
			this.characterName = characterName;
			this.costumeName = costumeName;
			this.costumeLocation = costumeLocation;
			this.hairstyleLocation = hairstyleLocation;
			this.accessoryLocation = accessoryLocation;
			this.hasOverrideTextures = hasOverrideTextures;
			this.hasAccessory = hasAccessory;
		}

		public override string ToString()
		{
			return characterName + " - " + costumeName;
		}
	}
}
