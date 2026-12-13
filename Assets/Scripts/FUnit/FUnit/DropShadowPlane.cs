using UnityEngine;

namespace FUnit
{
	public class DropShadowPlane : global::UnityEngine.MonoBehaviour
	{
		public ShadowCamera shadowCamera;

		private global::UnityEngine.Renderer rendererComponent;

		private void Update()
		{
			if (null != this.shadowCamera)
			{
				AcquireRenderer();
				ShadowCamera shadowCamera = this.shadowCamera;
				rendererComponent.enabled = shadowCamera.IsInitialized;
			}
			void AcquireRenderer()
			{
				if (null == rendererComponent)
				{
					rendererComponent = gameObject.GetComponent<global::UnityEngine.Renderer>();
				}
			}
		}
	}
}
