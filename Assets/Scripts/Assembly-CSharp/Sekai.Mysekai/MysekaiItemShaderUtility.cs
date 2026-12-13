using UnityEngine;

namespace Sekai.Mysekai
{
	public static class MysekaiItemShaderUtility
	{
		private static class ShaderKeywordStrings
		{
			public const string USE_INDEX_COLOR = "_USE_INDEX_COLOR";
		}

		public static void EnableRamp(global::UnityEngine.Material material, global::UnityEngine.Texture2D texture)
		{
			SetRampTexture(material, texture);
			material.SetInt(global::Sekai.ShaderPropertyID.USE_RAMP_ID, 1);
			material.EnableKeyword("_USE_INDEX_COLOR");
		}

		public static void DisableRamp(global::UnityEngine.Material material)
		{
			SetRampTexture(material, null);
			material.SetInt(global::Sekai.ShaderPropertyID.USE_RAMP_ID, 0);
			material.DisableKeyword("_USE_INDEX_COLOR");
		}

		private static void SetRampTexture(global::UnityEngine.Material material, global::UnityEngine.Texture2D texture)
		{
			material.SetTexture(global::Sekai.ShaderPropertyID.RAMP_TEXTURE_ID, texture);
		}
	}
}
