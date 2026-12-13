using UnityEngine;

namespace Sekai.Mysekai
{
	public static class EditorSiteEnvironmentFactory
	{
		public static EnvironmentShaderView CreateShaderView(global::UnityEngine.Transform parent)
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("EnvironmentShaderView");
			gameObject.transform.SetParent(parent, worldPositionStays: false);
			EnvironmentShaderView environmentShaderView = gameObject.AddComponent<EnvironmentShaderView>();
			environmentShaderView.Setup();
			return environmentShaderView;
		}
	}
}
