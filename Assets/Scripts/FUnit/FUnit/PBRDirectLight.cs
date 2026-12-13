using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class PBRDirectLight : global::UnityEngine.MonoBehaviour
	{
		public int lightNumber = 1;

		public bool useLightComponent = true;

		public global::UnityEngine.Color color = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public float intensity = 1f;

		private string lightDirParameter;

		private string lightColorParameter;

		private int actualLightNumber = -1;

		private global::UnityEngine.Light lightComponent;

		private global::UnityEngine.Color ComputeLightColor()
		{
			float num = this.color.r;
			float num2 = this.color.g;
			float num3 = this.color.b;
			float a = this.color.a;
			bool flag = useLightComponent;
			float num4 = intensity;
			if (flag)
			{
				if (null == lightComponent)
				{
					lightComponent = GetComponent<global::UnityEngine.Light>();
				}
				if (!(null != lightComponent))
				{
					return new global::UnityEngine.Color
					{
						r = num4 * num,
						g = num4 * num2,
						b = num4 * num3,
						a = num4 * a
					};
				}
				global::UnityEngine.Color color = lightComponent.color;
				num4 = lightComponent.intensity;
				float r = color.r;
				float g = color.g;
				float b = color.b;
				a = color.a;
				num3 = b;
				num2 = g;
				num = r;
			}
			return new global::UnityEngine.Color
			{
				r = num4 * num,
				g = num4 * num2,
				b = num4 * num3,
				a = num4 * a
			};
		}

		private void UpdateLightParameterNames()
		{
			int num = actualLightNumber;
			int num2 = lightNumber;
			if (num != num2)
			{
				actualLightNumber = num2;
				string text = actualLightNumber.ToString();
				lightDirParameter = "_LightDir" + text;
				lightColorParameter = "_LightColor" + text;
			}
		}

		private void OnDisable()
		{
			UpdateLightParameterNames();
			global::UnityEngine.Shader.SetGlobalColor(lightColorParameter, new global::UnityEngine.Color
			{
				a = 1f
			});
		}

		private void LateUpdate()
		{
			global::UnityEngine.Vector3 forward = transform.forward;
			global::UnityEngine.Color value = ComputeLightColor();
			UpdateLightParameterNames();
			global::UnityEngine.Shader.SetGlobalVector(lightDirParameter, new global::UnityEngine.Vector4
			{
				x = -forward.x,
				y = -forward.y,
				z = -forward.z
			});
			global::UnityEngine.Shader.SetGlobalColor(lightColorParameter, value);
		}
	}
}
