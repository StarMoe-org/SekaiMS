using UnityEngine;

namespace FUnit
{
	public static class SolidColorTexture
	{
		public static global::UnityEngine.Texture2D Create(global::UnityEngine.Color32 color)
		{
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(8, 8, global::UnityEngine.TextureFormat.RGBA32, mipChain: false);
			global::UnityEngine.Color32[] array = new global::UnityEngine.Color32[64];
			long num = 0L;
			while (true)
			{
				array[(nint)num] = color;
				if (num + 1L == 64L)
				{
					break;
				}
				num++;
			}
			texture2D.SetPixels32(array);
			texture2D.Apply();
			return texture2D;
		}
	}
}
