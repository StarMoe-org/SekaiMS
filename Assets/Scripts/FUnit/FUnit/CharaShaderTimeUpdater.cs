using UnityEngine;

namespace FUnit
{
	public class CharaShaderTimeUpdater : global::UnityEngine.MonoBehaviour
	{
		public float shaderTimeScale = 1f;

		private int shaderTimeID;

		public bool IsPaused { get; set; }

		public float ShaderTime { get; set; }

		public void ResetShaderTime()
		{
			ShaderTime = 0f;
		}

		private void Start()
		{
			shaderTimeID = global::UnityEngine.Shader.PropertyToID("_CharaShaderTime");
		}

		private void LateUpdate()
		{
			bool flag = IsPaused;
			float num = ShaderTime;
			if (!flag)
			{
				float num2 = shaderTimeScale;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				ShaderTime = num + num2 * deltaTime;
				num += num2 * deltaTime;
			}
			global::UnityEngine.Shader.SetGlobalFloat(shaderTimeID, num);
		}
	}
}
