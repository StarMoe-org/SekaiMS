using System;
using FUnit.Legacy;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/BlendShapeLipSyncData")]
	public class BlendShapeLipSyncData : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public struct LipSyncAnimationSet
		{
			public string baseAnimation;

			public global::FUnit.Legacy.MorphAnimation[] lipSyncAnimations;

			public LipSyncAnimationSet(string baseAnimation, global::FUnit.Legacy.MorphAnimation[] lipSyncAnimations)
			{
				this.baseAnimation = baseAnimation;
				this.lipSyncAnimations = lipSyncAnimations;
			}
		}

		[global::UnityEngine.HeaderAttribute("Analysis")]
		public float analyzeInterval = 0.1f;

		public float startFadeTime = 0.125f;

		public float endFadeTime = 0.25f;

		[global::UnityEngine.HeaderAttribute("BlendShape")]
		public string mouthPartPattern = ".*_Mth.*";

		public int blendShapeMouthLayer = 2;

		[global::UnityEngine.HeaderAttribute("Animation Sets")]
		public int defaultSet;

		public LipSyncAnimationSet[] lipSyncAnimationSets;
	}
}
