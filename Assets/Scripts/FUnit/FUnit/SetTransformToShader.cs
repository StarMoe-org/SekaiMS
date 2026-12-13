using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class SetTransformToShader : global::UnityEngine.MonoBehaviour
	{
		public string rightDirParam = "_LightRightDir";

		public string upDirParam = "_LightUpDir";

		private global::UnityEngine.Transform cachedTransform;

		private int rightDirParamId;

		private int upDirParamId;

		private void Awake()
		{
			cachedTransform = transform;
			int num = global::UnityEngine.Shader.PropertyToID(rightDirParam);
			string text = upDirParam;
			rightDirParamId = num;
			upDirParamId = global::UnityEngine.Shader.PropertyToID(text);
		}

		private void LateUpdate()
		{
			global::UnityEngine.Vector3 right = cachedTransform.right;
			global::UnityEngine.Vector3 up = cachedTransform.up;
			global::UnityEngine.Shader.SetGlobalVector(rightDirParamId, new global::UnityEngine.Vector4
			{
				x = right.x,
				y = right.y,
				z = right.z
			});
			global::UnityEngine.Shader.SetGlobalVector(upDirParamId, new global::UnityEngine.Vector4
			{
				x = up.x,
				y = up.y,
				z = up.z
			});
		}
	}
}
