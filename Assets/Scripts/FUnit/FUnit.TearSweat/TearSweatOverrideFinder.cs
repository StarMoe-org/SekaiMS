using UnityEngine;

namespace FUnit.TearSweat
{
	public class TearSweatOverrideFinder : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private TearSweatOverrideSet overrideSet;

		public TearSweatOverrideSet OverrideSet
		{
			get
			{
				return overrideSet;
			}
			set
			{
				overrideSet = value;
			}
		}

		public TearSweatOverride DefaultOverride
		{
			get
			{
				if (!(overrideSet != null))
				{
					return null;
				}
				return overrideSet.DefaultOverride;
			}
		}

		public TearSweatOverride FindCharacterOverride(string characterName, bool useDefaultIfNotFound = true)
		{
			if (overrideSet != null)
			{
				return overrideSet.FindCharacterOverride(characterName, useDefaultIfNotFound);
			}
			return null;
		}
	}
}
