using MessagePack;
using UnityEngine;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct Vec3D
	{
		[global::MessagePack.KeyAttribute("X")]
		public float x;

		[global::MessagePack.KeyAttribute("Y")]
		public float y;

		[global::MessagePack.KeyAttribute("Z")]
		public float z;

		public Vec3D(float x, float y, float z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		public Vec3D(Vec3D vec)
		{
			this = vec;
		}

		public Vec3D(global::UnityEngine.Vector3 vec)
		{
			this.x = vec.x;
			this.y = vec.y;
			this.z = vec.z;
		}

		public void Set(float x, float y, float z)
		{
			this = new Vec3D
			{
				x = x,
				y = y,
				z = z
			};
		}

		public void Set(global::UnityEngine.Vector3 vec)
		{
			this = new Vec3D
			{
				x = vec.x,
				y = vec.y,
				z = vec.z
			};
		}
	}
}
