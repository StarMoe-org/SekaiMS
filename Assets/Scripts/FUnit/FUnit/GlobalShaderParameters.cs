using System;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class GlobalShaderParameters : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class BoolParameter
		{
			public string name;

			public bool value;
		}

		[global::System.SerializableAttribute]
		public class FloatParameter
		{
			public string name;

			public float value;
		}

		[global::System.SerializableAttribute]
		public class ColorParameter
		{
			public string name;

			public global::UnityEngine.Color color;
		}

		[global::System.SerializableAttribute]
		public class VectorParameter
		{
			public string name;

			public global::UnityEngine.Vector4 value;
		}

		[global::System.SerializableAttribute]
		public class TextureParameter
		{
			public string name;

			public global::UnityEngine.Texture texture;

			public TextureParameter(string inName = "", global::UnityEngine.Texture inTexture = null)
			{
				name = inName;
				texture = inTexture;
			}
		}

		public BoolParameter[] boolParameters;

		public FloatParameter[] floatParameters;

		public ColorParameter[] colorParameters;

		public VectorParameter[] vectorParameters;

		public TextureParameter[] textureParameters;

		public TextureParameter brdfSpecularLookup = new TextureParameter("_SpecularBRDFMap");

		private void LateUpdate()
		{
			TextureParameter textureParameter = brdfSpecularLookup;
			if (textureParameter != null)
			{
				global::UnityEngine.Shader.SetGlobalTexture(textureParameter.name, textureParameter.texture);
			}
			BoolParameter[] array = boolParameters;
			if (array != null && array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					BoolParameter boolParameter = array[(nint)num];
					global::UnityEngine.Shader.SetGlobalInt(boolParameter.name, boolParameter.value ? 1 : 0);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			FloatParameter[] array2 = floatParameters;
			if (array2 != null && array2.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					FloatParameter floatParameter = array2[(nint)num3];
					global::UnityEngine.Shader.SetGlobalFloat(floatParameter.name, floatParameter.value);
					if (num4 + 1 >= array2.Length)
					{
						break;
					}
					num3++;
					num4++;
				}
			}
			ColorParameter[] array3 = colorParameters;
			if (array3 != null && array3.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					ColorParameter colorParameter = array3[(nint)num5];
					global::UnityEngine.Shader.SetGlobalColor(colorParameter.name, colorParameter.color);
					if (num6 + 1 >= array3.Length)
					{
						break;
					}
					num5++;
					num6++;
				}
			}
			VectorParameter[] array4 = vectorParameters;
			if (array4 != null && array4.Length >= 1)
			{
				long num7 = 0L;
				int num8 = 0;
				while (true)
				{
					VectorParameter vectorParameter = array4[(nint)num7];
					global::UnityEngine.Shader.SetGlobalVector(vectorParameter.name, vectorParameter.value);
					if (num8 + 1 >= array4.Length)
					{
						break;
					}
					num7++;
					num8++;
				}
			}
			TextureParameter[] array5 = textureParameters;
			if (array5 == null || array5.Length < 1)
			{
				return;
			}
			long num9 = 0L;
			int num10 = 0;
			while (true)
			{
				TextureParameter textureParameter2 = array5[(nint)num9];
				global::UnityEngine.Shader.SetGlobalTexture(textureParameter2.name, textureParameter2.texture);
				if (num10 + 1 >= array5.Length)
				{
					break;
				}
				num9++;
				num10++;
			}
		}
	}
}
