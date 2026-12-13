using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class ColorMultiplyParameter : global::UnityEngine.MonoBehaviour, IColorSource
	{
		[global::UnityEngine.RangeAttribute(0f, 20f)]
		[global::UnityEngine.HeaderAttribute("Color")]
		public float intensity = 1f;

		[global::UnityEngine.ContextMenuItemAttribute("Reset Color", "ResetColorToDefault")]
		public global::UnityEngine.Color color;

		[global::UnityEngine.HeaderAttribute("Shader Properties")]
		public string colorProperty;

		private int colorPropertyId;

		public global::UnityEngine.Color GetColor()
		{
			return color;
		}

		public float GetIntensity()
		{
			return intensity;
		}

		public void SetColor(global::UnityEngine.Color newColor)
		{
			color = newColor;
		}

		public void SetIntensity(float newIntensity)
		{
			intensity = newIntensity;
		}

		[global::UnityEngine.ContextMenu("Reset Color")]
		public void ResetColorToDefault()
		{
			color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
		}

		private void OnValidate()
		{
			colorPropertyId = global::UnityEngine.Shader.PropertyToID(colorProperty);
		}

		private void Start()
		{
			colorPropertyId = global::UnityEngine.Shader.PropertyToID(colorProperty);
		}

		private void LateUpdate()
		{
			float r = color.r;
			int nameID = colorPropertyId;
			float num = global::UnityEngine.Mathf.GammaToLinearSpace(r);
			float num2 = global::UnityEngine.Mathf.GammaToLinearSpace(color.g);
			float num3 = global::UnityEngine.Mathf.GammaToLinearSpace(color.b);
			float num4 = intensity;
			float a = color.a;
			global::UnityEngine.Shader.SetGlobalVector(nameID, new global::UnityEngine.Vector4
			{
				x = num * num4,
				y = num2 * num4,
				z = num3 * num4,
				w = a * num4
			});
		}

		public ColorMultiplyParameter()
		{
			color.r = 1f;
			color.g = 1f;
			color.b = 1f;
			color.a = 1f;
			colorProperty = "_LightColor";
		}
	}
}
