using UnityEngine;

namespace FUnit
{
	public class FogController : global::UnityEngine.MonoBehaviour
	{
		public bool enableFog = true;

		public global::UnityEngine.Color color;

		public float minHeight;

		public float maxHeight = 1f;

		public float minDistance = 1f;

		public float maxDistance = 2f;

		private static readonly int fogColorProperty = global::UnityEngine.Shader.PropertyToID("_FogColor");

		private static readonly int fogParametersProperty = global::UnityEngine.Shader.PropertyToID("_FogParameters");

		private void LateUpdate()
		{
			float r = color.r;
			int nameID = fogColorProperty;
			float r2 = global::UnityEngine.Mathf.GammaToLinearSpace(r);
			float g = global::UnityEngine.Mathf.GammaToLinearSpace(color.g);
			float b = global::UnityEngine.Mathf.GammaToLinearSpace(color.b);
			float a = color.a;
			global::UnityEngine.Shader.SetGlobalColor(nameID, new global::UnityEngine.Color
			{
				r = r2,
				g = g,
				b = b,
				a = a
			});
			bool flag = enableFog;
			int nameID2 = fogParametersProperty;
			float x;
			float y;
			float z;
			float w;
			if (flag)
			{
				x = minHeight;
				y = maxHeight;
				z = minDistance;
				w = maxDistance;
			}
			else
			{
				x = -201f;
				y = -200f;
				z = 6000f;
				w = 6001f;
			}
			global::UnityEngine.Shader.SetGlobalVector(nameID2, new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z,
				w = w
			});
		}
	}
}
