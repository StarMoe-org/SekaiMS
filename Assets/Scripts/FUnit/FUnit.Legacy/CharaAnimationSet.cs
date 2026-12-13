using System;
using UnityEngine;

namespace FUnit.Legacy
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/CharaAnimationSet")]
	public class CharaAnimationSet : global::UnityEngine.ScriptableObject, global::FUnit.IAssetSet<global::FUnit.Legacy.CharaAnimationAsset>
	{
		public CharaAnimationAsset[] animations;

		public global::UnityEngine.RuntimeAnimatorController animatorController;

		public string GetName()
		{
			return name;
		}

		public int GetAssetCount()
		{
			return animations.Length;
		}

		public string GetAssetName(int index)
		{
			return animations[index].skinAnimation.name;
		}

		public CharaAnimationAsset GetAsset(int index)
		{
			return animations[index];
		}
	}
}
