using UnityEngine;

namespace FUnit
{
	public static class ShaderOverrides
	{
		public enum ShaderType
		{
			Original,
			Constant,
			Facet,
			DisableOutline,
			DisableOutlineAndCastShadow,
			SolidColorNoOutline,
			RenderOutlineOnly,
			RenderOutlineAlphaOnly,
			CastShadowColorOnly,
			CastShadowMaskOnly
		}

		private const string ForceConstantOption = "_ForceConstant";

		private const string ForceNoOutlineOption = "_ForceNoOutline";

		private const string RenderAsSolidColorOption = "_RenderAsSolidColor";

		private const string RenderOutlineOnlyOption = "_RenderOutlineOnly";

		private const string RenderOutlineAsSolidColorOption = "_RenderOutlineAsSolidColor";

		private const string CastShadowColorOnlyOption = "_RenderDropShadowColor";

		private const string CastShadowMaskOnlyOption = "_RenderDropShadowMask";

		private const string DisableCastShadowOption = "_DisableDropShadow";

		private static readonly int ForceConstantProperty = global::UnityEngine.Shader.PropertyToID("_ForceConstant");

		private static readonly int ForceNoOutlineProperty = global::UnityEngine.Shader.PropertyToID("_ForceNoOutline");

		private static readonly int DisableDropShadowProperty = global::UnityEngine.Shader.PropertyToID("_DisableDropShadow");

		private static readonly int RenderAsSolidColorProperty = global::UnityEngine.Shader.PropertyToID("_RenderAsSolidColor");

		private static readonly int RenderOutlineOnlyProperty = global::UnityEngine.Shader.PropertyToID("_RenderOutlineOnly");

		private static readonly int RenderOutlineAsSolidColorProperty = global::UnityEngine.Shader.PropertyToID("_RenderOutlineAsSolidColor");

		private static readonly int RenderDropShadowColorProperty = global::UnityEngine.Shader.PropertyToID("_RenderDropShadowColor");

		private static readonly int RenderDropShadowMaskProperty = global::UnityEngine.Shader.PropertyToID("_RenderDropShadowMask");

		public static void OverrideShaders(ShaderType shaderType)
		{
			OverrideShaders(shaderType, new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			});
		}

		public static void OverrideShaders(ShaderType shaderType, global::UnityEngine.Color renderColor)
		{
			global::UnityEngine.Shader.SetGlobalColor("_OverrideColor", renderColor);
			if ((uint)shaderType <= 9u)
			{
				int nameID;
				switch (shaderType)
				{
				case ShaderType.Facet:
					break;
				case ShaderType.CastShadowMaskOnly:
					ResetShaders();
					global::UnityEngine.Shader.SetGlobalInt(ForceNoOutlineProperty, 1);
					nameID = RenderDropShadowMaskProperty;
					goto IL_01be;
				case ShaderType.CastShadowColorOnly:
					ResetShaders();
					global::UnityEngine.Shader.SetGlobalInt(ForceNoOutlineProperty, 1);
					nameID = RenderDropShadowColorProperty;
					goto IL_01be;
				case ShaderType.RenderOutlineAlphaOnly:
					ResetShaders();
					global::UnityEngine.Shader.SetGlobalInt(RenderOutlineOnlyProperty, 1);
					nameID = RenderOutlineAsSolidColorProperty;
					goto IL_01be;
				case ShaderType.RenderOutlineOnly:
					ResetShaders();
					nameID = RenderOutlineOnlyProperty;
					goto IL_01be;
				case ShaderType.SolidColorNoOutline:
					ResetShaders();
					global::UnityEngine.Shader.SetGlobalInt(RenderAsSolidColorProperty, 1);
					nameID = ForceNoOutlineProperty;
					goto IL_01be;
				case ShaderType.DisableOutlineAndCastShadow:
					ResetShaders();
					global::UnityEngine.Shader.SetGlobalInt(ForceNoOutlineProperty, 1);
					nameID = DisableDropShadowProperty;
					goto IL_01be;
				case ShaderType.DisableOutline:
					ResetShaders();
					nameID = ForceNoOutlineProperty;
					goto IL_01be;
				case ShaderType.Constant:
					ResetShaders();
					nameID = ForceConstantProperty;
					goto IL_01be;
				default:
					{
						ResetShaders();
						break;
					}
					IL_01be:
					global::UnityEngine.Shader.SetGlobalInt(nameID, 1);
					break;
				}
			}
		}

		private static void ResetShaders()
		{
			string[] array = new string[8] { "_ForceConstant", "_ForceNoOutline", "_RenderAsSolidColor", "_RenderOutlineOnly", "_RenderOutlineAsSolidColor", "_RenderDropShadowColor", "_RenderDropShadowMask", "_DisableDropShadow" };
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::UnityEngine.Shader.SetGlobalInt(array[(nint)num], 0);
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}
