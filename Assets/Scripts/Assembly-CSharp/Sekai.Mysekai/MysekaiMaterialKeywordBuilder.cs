using UnityEngine;

namespace Sekai.Mysekai
{
	public static class MysekaiMaterialKeywordBuilder
	{
		public static void UpdateShaderKeyword(global::UnityEngine.Material material, out bool isModified)
		{
			isModified = false;
			if (material.shader.name == "Mysekai/Object")
			{
				SetUsageKeyword(material, (ObjectShaderUsage)material.GetInt(ShaderPropertyId.ObjectShader.ObjectShaderUsage), ref isModified);
				if (material.TryGetInt(ShaderPropertyId.ObjectShader.DisableDither, out var value))
				{
					SetKeywordActive(material, "_DISABLE_DITHER", value == 1, ref isModified);
				}
			}
			if (material.TryGetInt(ShaderPropertyId.ObjectShader.UseAlphaClip, out var value2))
			{
				SetKeywordActive(material, "_USE_ALPHA_CLIP", value2 == 1, ref isModified);
			}
			if (material.TryGetInt(ShaderPropertyId.UseRare, out var value3))
			{
				SetKeywordActive(material, "_USE_RARE", value3 == 1, ref isModified);
			}
			if (material.TryGetInt(ShaderPropertyId.ObjectShader.UseReflection, out var value4))
			{
				SetKeywordActive(material, "_ENABLE_MODULE_REFLECTION", value4 == 1, ref isModified);
			}
			SetShadowKeyword(material, ref isModified);
		}

		private static void SetShadowKeyword(global::UnityEngine.Material material, ref bool isModified)
		{
			if (material.HasProperty(ShaderPropertyId.ReceiveShadowsOff))
			{
				SetKeywordActive(material, "_RECEIVE_SHADOWS_OFF", material.GetInt(ShaderPropertyId.ReceiveShadowsOff) == 1, ref isModified);
			}
		}

		private static void SetUsageKeyword(global::UnityEngine.Material material, ObjectShaderUsage usage, ref bool isModified)
		{
			string usageKeyword = MysekaiObjectShaderKeyword.GetUsageKeyword(usage);
			if (material.IsKeywordEnabled(usageKeyword))
			{
				return;
			}
			string[] objectShaderUsageKeywords = MysekaiObjectShaderKeyword.ObjectShaderUsageKeywords;
			if (objectShaderUsageKeywords.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					SetKeywordActive(material, objectShaderUsageKeywords[(nint)num], active: false, ref isModified);
					if (num + 1L >= objectShaderUsageKeywords.Length)
					{
						break;
					}
					num++;
				}
				SetKeywordActive(material, usageKeyword, active: true, ref isModified);
			}
			else
			{
				SetKeywordActive(material, usageKeyword, active: true, ref isModified);
			}
		}

		private static void SetKeywordActive(global::UnityEngine.Material material, string keyword, bool active, ref bool isModified)
		{
			bool flag = isModified;
			bool flag2 = material.IsKeywordEnabled(keyword);
			if (active)
			{
				isModified = flag | !flag2;
				material.EnableKeyword(keyword);
			}
			else
			{
				isModified = flag | flag2;
				material.DisableKeyword(keyword);
			}
		}
	}
}
