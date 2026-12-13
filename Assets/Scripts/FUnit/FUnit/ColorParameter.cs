using UnityEngine;

namespace FUnit
{
	public class ColorParameter : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.RangeAttribute(0f, 20f)]
		[global::UnityEngine.SerializeField]
		private float intensity = 1f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color color;

		[global::UnityEngine.SerializeField]
		private string shaderParameter;

		private int colorPropertyId;

		private void Start()
		{
			colorPropertyId = global::UnityEngine.Shader.PropertyToID(shaderParameter);
		}

		private void LateUpdate()
		{
			int nameID = colorPropertyId;
			float num = intensity;
			float r = color.r;
			float g = color.g;
			float b = color.b;
			float a = color.a;
			global::UnityEngine.Shader.SetGlobalColor(nameID, new global::UnityEngine.Color
			{
				r = num * r,
				g = num * g,
				b = num * b,
				a = num * a
			});
		}

		public ColorParameter()
		{
			color.r = 1f;
			color.g = 1f;
			color.b = 1f;
			color.a = 1f;
			shaderParameter = "";
		}
	}
}
