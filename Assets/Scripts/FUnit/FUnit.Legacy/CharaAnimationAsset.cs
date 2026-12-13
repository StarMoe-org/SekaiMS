using System;
using UnityEngine;

namespace FUnit.Legacy
{
	[global::System.SerializableAttribute]
	public class CharaAnimationAsset
	{
		public global::UnityEngine.AnimationClip skinAnimation;

		public MorphAnimation blendShapeAnimation;

		public OnOffPartsAnimation onOffPartsAnimation;

		public CharaCameraAnimation cameraAnimation;

		public global::FUnit.CharaAnimatedDynamicsBonesList animatedDynamicsBones;

		public string Name => skinAnimation.name;
	}
}
