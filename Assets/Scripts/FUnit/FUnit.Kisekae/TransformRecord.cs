using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.Kisekae
{
	[global::System.SerializableAttribute]
	public class TransformRecord
	{
		[global::UnityEngine.TooltipAttribute("Transformに適用される項目")]
		[global::System.FlagsAttribute]
		public enum TransformFlags
		{
			[global::UnityEngine.TooltipAttribute("何も適用されません")]
			None = 0,
			[global::UnityEngine.TooltipAttribute("移動値が適用されます")]
			Position = 1,
			[global::UnityEngine.TooltipAttribute("回転値が適用されます")]
			Rotation = 2,
			[global::UnityEngine.TooltipAttribute("スケール値が適用されます")]
			Scale = 4,
			[global::UnityEngine.TooltipAttribute("移動・回転が二つとも適用されます")]
			PositionRotation = Position | Rotation,
			[global::UnityEngine.TooltipAttribute("移動・回転・スケール値が三つとも適用されます")]
			PositionRotationScale = PositionRotation | Scale
		}

		[global::UnityEngine.TooltipAttribute("Transform名")]
		public string name;

		[global::UnityEngine.TooltipAttribute("移動値")]
		public global::UnityEngine.Vector3 position;

		[global::UnityEngine.TooltipAttribute("回転値")]
		public global::UnityEngine.Quaternion rotation;

		[global::UnityEngine.TooltipAttribute("スケール値")]
		public global::UnityEngine.Vector3 scale;

		[global::UnityEngine.TooltipAttribute("有効な項目")]
		public TransformFlags flags;

		public TransformRecord(global::UnityEngine.Transform transform, TransformFlags flags = TransformFlags.PositionRotationScale)
		{
			name = transform.name;
			transform.GetLocalPositionAndRotation(out position, out rotation);
			scale = transform.localScale;
			this.flags = flags;
		}

		public TransformRecord(string name, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation, global::UnityEngine.Vector3 scale, TransformFlags flags = TransformFlags.PositionRotationScale)
		{
			this.name = name;
			this.position = position;
			this.rotation = rotation;
			this.scale = scale;
			this.flags = flags;
		}

		public TransformRecord(string name, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation, TransformFlags flags = TransformFlags.PositionRotation)
		{
			this.name = name;
			this.position = position;
			this.rotation = rotation;
			global::UnityEngine.Vector3 one = global::UnityEngine.Vector3.one;
			this.flags = flags;
			scale = one;
		}

		public TransformRecord(string name, global::UnityEngine.Vector3 position, TransformFlags flags = TransformFlags.Position)
		{
			this.name = name;
			this.position = position;
			rotation = global::UnityEngine.Quaternion.identity;
			global::UnityEngine.Vector3 one = global::UnityEngine.Vector3.one;
			this.flags = flags;
			scale = one;
		}

		public TransformRecord(string name, global::UnityEngine.Quaternion rotation, TransformFlags flags = TransformFlags.Rotation)
		{
			this.name = name;
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			this.rotation.y = rotation.y;
			this.rotation.z = rotation.z;
			this.rotation.w = rotation.w;
			position = zero;
			this.rotation.x = rotation.x;
			global::UnityEngine.Vector3 one = global::UnityEngine.Vector3.one;
			this.flags = flags;
			scale = one;
		}

		public static global::System.Collections.Generic.IList<global::FUnit.Kisekae.TransformRecord> BuildFromTransforms(global::System.Collections.Generic.IList<global::UnityEngine.Transform> transforms, TransformFlags flags = TransformFlags.PositionRotationScale)
		{
			if (transforms != null)
			{
				if (transforms.Count == 0)
				{
					return global::System.Array.Empty<TransformRecord>();
				}
				int count = transforms.Count;
				global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecord> list = new global::System.Collections.Generic.List<global::FUnit.Kisekae.TransformRecord>(count);
				if (count < 1)
				{
					return list;
				}
				int num = 0;
				while (true)
				{
					global::UnityEngine.Transform transform = transforms[num];
					if (!(transform == null))
					{
						list.Add(new TransformRecord(transform, flags));
					}
					if (num + 1 == count)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return global::System.Array.Empty<TransformRecord>();
		}

		public void Apply(global::UnityEngine.Transform target)
		{
			TransformFlags transformFlags = flags;
			if ((~(transformFlags & TransformFlags.PositionRotation) & TransformFlags.PositionRotation) == 0)
			{
				target.SetLocalPositionAndRotation(position, rotation);
			}
			else
			{
				bool flag;
				if ((transformFlags & TransformFlags.Position) == 0)
				{
					flag = (((uint)transformFlags >> 1) & 1) != 0;
				}
				else
				{
					target.localPosition = position;
					flag = (((uint)flags >> 1) & 1) != 0;
				}
				if (flag)
				{
					target.localRotation = rotation;
				}
			}
			if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)flags >> (2 & 7)) & (byte)1) << 2 != 0)
			{
				target.localScale = scale;
			}
		}

		public override string ToString()
		{
			return name;
		}
	}
}
