using MessagePack;
using UnityEngine;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct Vec4D
	{
		[global::MessagePack.KeyAttribute("X")]
		public float x;

		[global::MessagePack.KeyAttribute("Y")]
		public float y;

		[global::MessagePack.KeyAttribute("Z")]
		public float z;

		[global::MessagePack.KeyAttribute("W")]
		public float w;

		public Vec4D(float x, float y, float z, float w)
		{
			this.x = x;
			this.y = y;
			this.z = z;
			this.w = w;
		}

		public Vec4D(Vec4D vec)
		{
			this = vec;
		}

		public Vec4D(global::UnityEngine.Quaternion quaternion)
		{
			this.x = quaternion.x;
			this.y = quaternion.y;
			this.z = quaternion.z;
			this.w = quaternion.w;
		}

		public void Set(float x, float y, float z, float w)
		{
			this = new Vec4D
			{
				x = x,
				y = y,
				z = z,
				w = w
			};
		}

		public void Set(global::UnityEngine.Quaternion quaternion)
		{
			this = new Vec4D
			{
				x = quaternion.x,
				y = quaternion.y,
				z = quaternion.z,
				w = quaternion.w
			};
		}
	}
}
