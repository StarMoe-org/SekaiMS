using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Rendering.Mysekai;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai
{
	public sealed class MysekaiScreenshotController
	{
		private const string SCREEN_SHOT_COPY_SHADER = "Hidden/Sekai/ScreenShotCopy";

		private readonly global::UnityEngine.Camera _camera;

		private readonly global::UnityEngine.Material _screenshotCopyMaterial;

		private bool _isEndFrameRendering;

		public MysekaiScreenshotController(global::UnityEngine.Camera camera)
		{
			_camera = camera;
			_screenshotCopyMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial("Hidden/Sekai/ScreenShotCopy");
		}

		public async global::Cysharp.Threading.Tasks.UniTask TakeMysekaiScreenshotAsync(global::System.Threading.CancellationToken ct)
		{
			// SekaiMS: the panel's screenshot scale (n×) for the frame the capture takes.
			int n = global::Sekai.MSPlayer.MSQuality.ShotScale(global::UnityEngine.Screen.width, global::UnityEngine.Screen.height);
			global::UnityEngine.RenderTexture rt = global::UnityEngine.RenderTexture.GetTemporary(global::UnityEngine.Screen.width * n, global::UnityEngine.Screen.height * n, 24, global::UnityEngine.RenderTextureFormat.ARGB32);
			global::Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.StartCapture(_camera, rt);
			float savedScale = global::Sekai.MSPlayer.MSShot.BeginScale(n);
			bool rendered = await WaitEndFrameRendering(ct);
			global::Sekai.MSPlayer.MSShot.EndScale(savedScale, n);
			if (!rendered)
			{
				return;
			}
			global::Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.EndCaptureAll();
			byte[] data = await ScreenShotUtility.EncodeToPNGAsync(await ScreenShotUtility.ReadbackFromRenderTextureAsync(rt, ct), (uint)rt.width, (uint)rt.height);
			bool isSaving = true;
			try
			{
				ScreenShotUtility.SaveToNativeGallery(data, () =>
				{
					isSaving = false;
				}, () =>
				{
					isSaving = false;
				});
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => isSaving, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			}
			catch (global::System.Exception)
			{
			}
			global::UnityEngine.RenderTexture.ReleaseTemporary(rt);
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> WaitEndFrameRendering(global::System.Threading.CancellationToken ct)
		{
			_isEndFrameRendering = false;
			global::UnityEngine.Rendering.RenderPipelineManager.endFrameRendering += OnEndFrameRendering;
			await global::Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool();
			bool result;
			while (true)
			{
				if (!_isEndFrameRendering)
				{
					if (!ct.IsCancellationRequested)
					{
						continue;
					}
					await global::Cysharp.Threading.Tasks.UniTask.SwitchToMainThread();
					global::UnityEngine.Rendering.RenderPipelineManager.endFrameRendering -= OnEndFrameRendering;
					result = false;
					break;
				}
				await global::Cysharp.Threading.Tasks.UniTask.SwitchToMainThread();
				global::UnityEngine.Rendering.RenderPipelineManager.endFrameRendering -= OnEndFrameRendering;
				result = true;
				break;
			}
			return result;
		}

		private void OnEndFrameRendering(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera[] cameras)
		{
			_isEndFrameRendering = true;
		}
	}
}
