using System;
using UnityEngine;

namespace FUnit.BoneCollisionReactions
{
	[global::System.SerializableAttribute]
	public struct ReactorBone
	{
		[global::UnityEngine.TooltipAttribute("コリジョンが当たった時に移動するボーン")]
		public global::UnityEngine.Transform transform;

		[global::UnityEngine.TooltipAttribute("当たった時の移動先の回転値")]
		public global::UnityEngine.Quaternion hideRotation;

		public ReactorBone(global::UnityEngine.Transform transform)
		{
			this.transform = transform;
			hideRotation = transform.localRotation;
		}

		public ReactorBone(global::UnityEngine.Transform transform, global::UnityEngine.Quaternion hideRotation)
		{
			this.transform = transform;
			this.hideRotation = hideRotation;
		}

		public readonly void ApplyHideRotation()
		{
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			transform.localRotation = hideRotation;
			transform.localPosition = localPosition;
		}

		public readonly void InterpolateFromHideRotation(float interpolationFactor)
		{
			global::UnityEngine.Vector3 localPosition = this.transform.localPosition;
			global::UnityEngine.Transform transform = this.transform;
			transform.localRotation = global::UnityEngine.Quaternion.Lerp(hideRotation, transform.localRotation, interpolationFactor);
			this.transform.localPosition = localPosition;
		}

		public readonly void InterpolateToHideRotation(global::UnityEngine.Quaternion startRotation, float interpolationFactor)
		{
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			global::UnityEngine.Quaternion b = hideRotation;
			transform.localRotation = global::UnityEngine.Quaternion.Lerp(startRotation, b, interpolationFactor);
			transform.localPosition = localPosition;
		}

		public override readonly string ToString()
		{
			if (transform != null)
			{
				return transform.name;
			}
			return "<No transform>";
		}
	}
}
