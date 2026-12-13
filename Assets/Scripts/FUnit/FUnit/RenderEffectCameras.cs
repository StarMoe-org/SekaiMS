using UnityEngine;

namespace FUnit
{
	public class RenderEffectCameras : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private OffsetShadowCamera offsetShadowCamera;

		[global::UnityEngine.TooltipAttribute("毎フレーム自動的に描画されるか")]
		public bool renderAutomatically = true;

		private bool hasOffsetShadowCamera;

		public OffsetShadowCamera OffsetShadowCamera
		{
			get
			{
				return offsetShadowCamera;
			}
			set
			{
				offsetShadowCamera = value;
				hasOffsetShadowCamera = offsetShadowCamera != null;
			}
		}

		public void RenderCameras()
		{
			if (hasOffsetShadowCamera)
			{
				OffsetShadowCamera offsetShadowCamera = this.offsetShadowCamera;
				offsetShadowCamera.castTiming = OffsetShadowCamera.CastTiming.Manual;
				offsetShadowCamera.CastShadows();
			}
		}

		[global::UnityEngine.ContextMenu("OffsetShadowCameraをシーンから検出")]
		public void FindOffsetShadowCameras()
		{
			OffsetShadowCamera componentInChildren = GetComponentInChildren<OffsetShadowCamera>(includeInactive: true);
			if (componentInChildren != null)
			{
				offsetShadowCamera = componentInChildren;
			}
			hasOffsetShadowCamera = offsetShadowCamera != null;
		}

		private void OnValidate()
		{
			hasOffsetShadowCamera = offsetShadowCamera != null;
		}

		private void Awake()
		{
			if (offsetShadowCamera == null)
			{
				FindOffsetShadowCameras();
			}
			hasOffsetShadowCamera = offsetShadowCamera != null;
		}

		private void Start()
		{
			if (offsetShadowCamera == null)
			{
				FindOffsetShadowCameras();
			}
			hasOffsetShadowCamera = offsetShadowCamera != null;
		}

		private void OnPreCull()
		{
			if (renderAutomatically)
			{
				RenderCameras();
			}
		}
	}
}
