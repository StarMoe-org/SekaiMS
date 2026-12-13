using UnityEngine;

namespace Sekai.Mysekai
{
	public static class TextureTilingOffsetLibrary
	{
		private static readonly global::UnityEngine.Vector4 X = new global::UnityEngine.Vector4
		{
			x = 0.5f,
			y = 0.5f,
			w = 0.5f
		};

		private static readonly global::UnityEngine.Vector4 Y = new global::UnityEngine.Vector4
		{
			x = 0.5f,
			y = 0.5f,
			z = 0.5f,
			w = 0.5f
		};

		private static readonly global::UnityEngine.Vector4 XY = new global::UnityEngine.Vector4
		{
			x = 0.5f,
			y = 0.5f,
			z = 0.5f
		};

		private static readonly global::UnityEngine.Vector4 None = new global::UnityEngine.Vector4
		{
			x = 0.5f,
			y = 0.5f
		};

		public static global::UnityEngine.Vector4 Get(bool xFill, bool yFill)
		{
			float w;
			float z;
			float x;
			float y;
			if (xFill)
			{
				if (yFill)
				{
					w = XY.w;
					z = XY.z;
					x = XY.x;
					y = XY.y;
				}
				else
				{
					w = X.w;
					z = X.z;
					x = X.x;
					y = X.y;
				}
			}
			else if (yFill)
			{
				w = Y.w;
				z = Y.z;
				x = Y.x;
				y = Y.y;
			}
			else
			{
				w = None.w;
				z = None.z;
				x = None.x;
				y = None.y;
			}
			return new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z,
				w = w
			};
		}
	}
}
