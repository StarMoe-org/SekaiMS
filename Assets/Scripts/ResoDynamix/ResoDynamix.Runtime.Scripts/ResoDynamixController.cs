using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

namespace ResoDynamix.Runtime.Scripts
{
	public class ResoDynamixController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.RangeAttribute(0.1f, 1f)]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("renderScale")]
		private float baseCameraRenderScale = 1f;

		[global::UnityEngine.RangeAttribute(0.1f, 1f)]
		[global::UnityEngine.SerializeField]
		private float resultRenderScale = 1f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera _baseCamera;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera _finalBlitCamera;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("useDepthTextureWithOverrayCamera")]
		private bool useDepthTextureWithOverlayCamera;

		private const int maxOverlayCameraCount = 32;

		private global::System.Collections.Generic.List<global::UnityEngine.Camera> _overlayCameras = new global::System.Collections.Generic.List<global::UnityEngine.Camera>(32);

		private global::System.Collections.Generic.List<global::UnityEngine.LayerMask> _overlayCameraCullingMasks = new global::System.Collections.Generic.List<global::UnityEngine.LayerMask>(32);

		internal float UrpRenderScale { get; private set; }

		[global::System.ObsoleteAttribute("Use BaseCameraRenderScale instead.")]
		public float RenderScale
		{
			get
			{
				return baseCameraRenderScale;
			}
			set
			{
				baseCameraRenderScale = value;
			}
		}

		public float BaseCameraRenderScale
		{
			get
			{
				return baseCameraRenderScale;
			}
			set
			{
				baseCameraRenderScale = value;
			}
		}

		public float ResultRenderScale
		{
			get
			{
				return resultRenderScale;
			}
			set
			{
				resultRenderScale = value;
			}
		}

		public bool IsEnable
		{
			get
			{
				if (isActiveAndEnabled)
				{
					if (!(_baseCamera != null))
					{
						return false;
					}
					if (!_baseCamera.isActiveAndEnabled)
					{
						return false;
					}
					if (baseCameraRenderScale < 1f)
					{
						return true;
					}
					return resultRenderScale < 1f;
				}
				return false;
			}
		}

		public global::UnityEngine.Camera BaseCamera
		{
			get
			{
				return _baseCamera;
			}
			set
			{
				_baseCamera = value;
			}
		}

		internal global::UnityEngine.RenderTexture ResultTexture { get; set; }

		public global::UnityEngine.Camera FinalBlitCamera => _finalBlitCamera;

		private static global::UnityEngine.Experimental.Rendering.GraphicsFormat MakeRenderTextureGraphicsFormat(bool isHdrEnabled, bool needsAlpha)
		{
			global::UnityEngine.Experimental.Rendering.DefaultFormat format;
			if (isHdrEnabled)
			{
				if (!needsAlpha && global::UnityEngine.Rendering.Universal.RenderingUtils.SupportsGraphicsFormat(global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32, global::UnityEngine.Experimental.Rendering.FormatUsage.Blend))
				{
					return global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32;
				}
				if (global::UnityEngine.Rendering.Universal.RenderingUtils.SupportsGraphicsFormat(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat, global::UnityEngine.Experimental.Rendering.FormatUsage.Blend))
				{
					return global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat;
				}
				format = global::UnityEngine.Experimental.Rendering.DefaultFormat.HDR;
			}
			else
			{
				format = global::UnityEngine.Experimental.Rendering.DefaultFormat.LDR;
			}
			return global::UnityEngine.SystemInfo.GetGraphicsFormat(format);
		}

		internal bool IsBaseCamera(global::UnityEngine.Camera camera)
		{
			return _baseCamera == camera;
		}

		internal bool IsOverlayCamera(global::UnityEngine.Camera camera)
		{
			return _overlayCameras.Contains(camera);
		}

		internal global::UnityEngine.LayerMask GetOverlayCameraCullingMask(global::UnityEngine.Camera camera)
		{
			global::System.Collections.Generic.List<global::UnityEngine.LayerMask> overlayCameraCullingMasks = _overlayCameraCullingMasks;
			int num = 0;
			while (num < overlayCameraCullingMasks.Count)
			{
				if (!(_overlayCameras[num] == camera))
				{
					overlayCameraCullingMasks = _overlayCameraCullingMasks;
					num++;
					continue;
				}
				return _overlayCameraCullingMasks[num];
			}
			return 0;
		}

		internal bool IsOverlayCamerasEmpty()
		{
			return _overlayCameras.Count == 0;
		}

		private void ReleaseTemporaryTextures()
		{
			if (ResultTexture != null)
			{
				global::UnityEngine.RenderTexture.ReleaseTemporary(ResultTexture);
				ResultTexture = null;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Camera> overlayCameras = _overlayCameras;
			for (int num = 0; num < overlayCameras.Count; num++)
			{
				if ((bool)overlayCameras[num] && _overlayCameras[num] != null)
				{
					_overlayCameras[num].targetTexture = null;
				}
				overlayCameras = _overlayCameras;
			}
		}

		private void OnDisable()
		{
			Disable();
		}

		private void Disable()
		{
			ReleaseTemporaryTextures();
			if (UrpRenderScale != 0f)
			{
				(global::UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset).renderScale = UrpRenderScale;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Camera> overlayCameras;
			int num;
			if ((bool)_finalBlitCamera)
			{
				if (!(_finalBlitCamera != null))
				{
					overlayCameras = _overlayCameras;
					num = 0;
				}
				else
				{
					_finalBlitCamera.enabled = false;
					overlayCameras = _overlayCameras;
					num = 0;
				}
			}
			else
			{
				overlayCameras = _overlayCameras;
				num = 0;
			}
			while (num < overlayCameras.Count)
			{
				if ((bool)overlayCameras[num])
				{
					_overlayCameras[num].cullingMask = _overlayCameraCullingMasks[num];
				}
				overlayCameras = _overlayCameras;
				num++;
			}
			overlayCameras.Clear();
			_overlayCameraCullingMasks.Clear();
		}

		private void Update()
		{
			Disable();
			if (_baseCamera == null || _overlayCameras == null)
			{
				return;
			}
			global::UnityEngine.Rendering.Universal.UniversalAdditionalCameraData universalAdditionalCameraData = _baseCamera.GetUniversalAdditionalCameraData();
			if (universalAdditionalCameraData.renderType == global::UnityEngine.Rendering.Universal.CameraRenderType.Overlay || (resultRenderScale >= 1f && baseCameraRenderScale >= 1f))
			{
				return;
			}
			global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset universalRenderPipelineAsset = global::UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
			float renderScale = universalRenderPipelineAsset.renderScale;
			float renderScale2 = baseCameraRenderScale;
			UrpRenderScale = renderScale;
			universalRenderPipelineAsset.renderScale = renderScale2;
			float num = resultRenderScale;
			int width = global::UnityEngine.Screen.width;
			int height = global::UnityEngine.Screen.height;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = default;
			int width2;
			if ((float)global::System.Math.Floor(num * (float)width) == float.PositiveInfinity)
			{
				width2 = int.MinValue;
			}
			else
			{
				float num2 = (float)global::System.Math.Floor(num * (float)width);
				width2 = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			int height2;
			if ((float)global::System.Math.Floor(num * (float)height) == float.PositiveInfinity)
			{
				height2 = int.MinValue;
			}
			else
			{
				float num3 = (float)global::System.Math.Floor(num * (float)height);
				height2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			renderTextureDescriptor = new global::UnityEngine.RenderTextureDescriptor(width2, height2);
			renderTextureDescriptor.graphicsFormat = MakeRenderTextureGraphicsFormat(_baseCamera.allowHDR, needsAlpha: false);
			renderTextureDescriptor.depthBufferBits = (int)((useDepthTextureWithOverlayCamera ? 1u : 0u) << 5);
			global::UnityEngine.Rendering.Universal.MsaaQuality msaaSampleCount = (global::UnityEngine.Rendering.Universal.MsaaQuality)universalRenderPipelineAsset.msaaSampleCount;
			global::UnityEngine.ColorSpace activeColorSpace = global::UnityEngine.QualitySettings.activeColorSpace;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.msaaSamples = (int)msaaSampleCount;
			global::UnityEngine.RenderTextureDescriptor desc = renderTextureDescriptor2;
			desc.sRGB = activeColorSpace == global::UnityEngine.ColorSpace.Linear;
			desc.useMipMap = false;
			ResultTexture = global::UnityEngine.RenderTexture.GetTemporary(desc);
			int count = universalAdditionalCameraData.cameraStack.Count;
			if (count >= 1)
			{
				int num4 = 0;
				while (true)
				{
					global::UnityEngine.Camera camera = universalAdditionalCameraData.cameraStack[num4];
					if (camera.isActiveAndEnabled)
					{
						_overlayCameras.Add(camera);
						_overlayCameraCullingMasks.Add(camera.cullingMask);
						camera.cullingMask = 0;
					}
					if (count == num4 + 1)
					{
						break;
					}
					num4++;
				}
			}
			global::UnityEngine.Camera baseCamera = _baseCamera;
			_finalBlitCamera.enabled = baseCamera.enabled;
			global::UnityEngine.Camera baseCamera2 = _baseCamera;
			_finalBlitCamera.depth = baseCamera2.depth + 1f;
		}
	}
}
