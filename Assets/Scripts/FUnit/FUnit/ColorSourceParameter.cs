using UnityEngine;

namespace FUnit
{
	public class ColorSourceParameter : global::UnityEngine.MonoBehaviour
	{
		public string shaderParameter = "";

		private ColorSource colorSource;

		private int shaderPropertyId;

		private void Start()
		{
			colorSource = new ColorSource(gameObject);
			shaderPropertyId = global::UnityEngine.Shader.PropertyToID(shaderParameter);
		}

		private void LateUpdate()
		{
			ColorSource colorSource = this.colorSource;
			int nameID = shaderPropertyId;
			float intensity = colorSource.GetIntensity();
			global::UnityEngine.Color color = this.colorSource.GetColor();
			global::UnityEngine.Shader.SetGlobalColor(nameID, new global::UnityEngine.Color
			{
				r = intensity * color.r,
				g = intensity * color.g,
				b = intensity * color.b,
				a = intensity * color.a
			});
		}
	}
}
