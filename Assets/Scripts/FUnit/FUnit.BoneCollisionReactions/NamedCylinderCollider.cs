using System;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit.BoneCollisionReactions
{
	[global::System.SerializableAttribute]
	public struct NamedCylinderCollider
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("相手のコリジョンボーン名（例：Spine1）")]
		internal string boneName;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("相手のコリジョンの原点")]
		private global::UnityEngine.Vector3 center;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("相手のコリジョン円柱の半径")]
		private float radius;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("相手のコリジョン円柱の長さ")]
		private float height;

		public NamedCylinderCollider(string boneName, global::UnityEngine.Vector3 center, float radius, float height)
		{
			this.boneName = boneName;
			this.center = center;
			this.radius = radius;
			this.height = height;
		}

		public static NamedCylinderCollider CreateDefault()
		{
			return new NamedCylinderCollider
			{
				boneName = "Spine1",
				center = 
				{
					y = 0.2f
				},
				radius = 0.2f,
				height = 1f
			};
		}

		public readonly global::UnityEngine.Transform FindBone(global::UnityEngine.GameObject root)
		{
			return root.FindChildByName(boneName);
		}

		public readonly global::UnityEngine.Vector3 GetWorldSpaceOrigin(global::UnityEngine.Transform bone)
		{
			return bone.TransformPoint(center);
		}

		public readonly bool CheckForCollision(global::UnityEngine.Transform cylinderTransform, global::UnityEngine.Vector3 cylinderWorldPosition, global::UnityEngine.Vector3 colliderBoneWorldPosition, float colliderBoneRadius)
		{
			float num = radius;
			float num2 = height;
			if (!((cylinderWorldPosition.z - colliderBoneWorldPosition.z) * (cylinderWorldPosition.z - colliderBoneWorldPosition.z) + ((cylinderWorldPosition.x - colliderBoneWorldPosition.x) * (cylinderWorldPosition.x - colliderBoneWorldPosition.x) + (cylinderWorldPosition.y - colliderBoneWorldPosition.y) * (cylinderWorldPosition.y - colliderBoneWorldPosition.y)) >= (num + colliderBoneRadius + num2) * 1.5f * ((num + colliderBoneRadius + num2) * 1.5f)))
			{
				global::UnityEngine.Vector3 vector = cylinderTransform.InverseTransformPoint(colliderBoneWorldPosition);
				float y = center.y;
				float num3 = height;
				if (((!(vector.y - y < 0f)) ? (vector.y - y) : (-(vector.y - y))) >= num3 + colliderBoneRadius)
				{
					return false;
				}
				float x = center.x;
				float z = center.z;
				return (vector.x - x) * (vector.x - x) + (vector.z - z) * (vector.z - z) < (num + colliderBoneRadius) * (num + colliderBoneRadius);
			}
			return false;
		}

		public override readonly string ToString()
		{
			string text = boneName;
			object[] array = new object[4];
			if (((text != null) ? text : "<No name>") == null || ((text != null) ? text : "<No name>") is object)
			{
				array[0] = ((text != null) ? text : "<No name>");
				array[1] = center;
				array[2] = radius;
				object obj = height;
				if (obj != null)
				{
					array[3] = obj;
					return string.Format("{0} center: {1} radius: {2} height: {3}", array);
				}
				array[3] = obj;
				return string.Format("{0} center: {1} radius: {2} height: {3}", array);
			}
			throw new global::System.ArrayTypeMismatchException();
		}
	}
}
