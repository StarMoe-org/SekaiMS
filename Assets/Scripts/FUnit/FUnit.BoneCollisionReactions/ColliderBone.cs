using System;
using UnityEngine;

namespace FUnit.BoneCollisionReactions
{
	[global::System.SerializableAttribute]
	public struct ColliderBone
	{
		[global::UnityEngine.TooltipAttribute("ボーンのTransform")]
		public global::UnityEngine.Transform transform;

		[global::UnityEngine.TooltipAttribute("球体のローカル中心値")]
		public global::UnityEngine.Vector3 offset;

		[global::UnityEngine.TooltipAttribute("球体の半径")]
		public float radius;

		public ColliderBone(global::UnityEngine.Transform transform, global::UnityEngine.Vector3 offset, float radius)
		{
			this.transform = transform;
			this.offset = offset;
			this.radius = radius;
		}

		public readonly global::UnityEngine.Vector3 GetWorldSpaceOrigin()
		{
			return transform.TransformPoint(offset);
		}

		public override readonly string ToString()
		{
			return string.Format("{0} radius: {1}", (!(transform != null)) ? "<No transform>" : transform.name, radius);
		}
	}
}
