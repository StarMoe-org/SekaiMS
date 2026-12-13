using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class HonorRenderStudio : global::UnityEngine.MonoBehaviour
	{
		private const int HONOR_TEXTURE_WIDTH = 380;

		private const int HONOR_TEXTURE_HEIGHT = 80;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera _camera;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _honorRoot;

		private IUIPartsHonor iHonor;

		public static global::UnityEngine.RenderTexture CreateToSetupToStartCapture(MasterHonor master, int level, int missionProgress, HonorCustomize customize = default(HonorCustomize))
		{
			HonorRenderStudio honorRenderStudio = Create();
			honorRenderStudio.Setup(master, level, missionProgress, customize);
			return honorRenderStudio.StartCapture();
		}

		public static global::UnityEngine.RenderTexture CreateToSetupToStartCapture(MasterBondsHonor master, HonorViewType viewType, int level, int bondsHonorWordId)
		{
			HonorRenderStudio honorRenderStudio = Create();
			honorRenderStudio.SetupBonds(master, viewType, level, bondsHonorWordId);
			return honorRenderStudio.StartCapture();
		}

		private static HonorRenderStudio Create()
		{
			HonorRenderStudio honorRenderStudio = global::UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<HonorRenderStudio>("Mysekai/Prefabs/HonorRenderStudio"), (UnityEngine.Transform)null);
			honorRenderStudio.name = "HonorRenderStudio";
			return honorRenderStudio;
		}

		private void Setup(MasterHonor master, int level, int missionProgress, HonorCustomize customize = default(HonorCustomize))
		{
			global::CP.GameObjectUtility.DestroyInTransform(_honorRoot);
			iHonor = HonorUtility.Instantiate(master, level, missionProgress, HonorSlot.main, _honorRoot, UIPartsHonorImage.Size.L, emitEffect: false, customize);
		}

		private void SetupBonds(MasterBondsHonor master, HonorViewType viewType, int level, int bondsHonorWordId)
		{
			global::CP.GameObjectUtility.DestroyInTransform(_honorRoot);
			iHonor = HonorUtility.Instantiate(master, viewType, level, bondsHonorWordId, HonorSlot.main, _honorRoot, UIPartsHonorImage.Size.L, emitEffect: false);
		}

		private global::UnityEngine.RenderTexture StartCapture()
		{
			gameObject.SetActive(value: true);
			global::UnityEngine.RenderTexture renderTexture = new global::UnityEngine.RenderTexture(380, 80, 0);
			if (iHonor != null)
			{
				_camera.targetTexture = renderTexture;
				_camera.Render();
				FinishCaptureAsync().Forget();
			}
			return renderTexture;
		}

		private async global::Cysharp.Threading.Tasks.UniTask FinishCaptureAsync()
		{
			await WaitForRendering();
			CaptureFinish();
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitForRendering()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !iHonor.IsLoading), WaitForEndOfFrameAsync());
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitForEndOfFrameAsync()
		{
			await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.LastPostLateUpdate);
		}

		private void CaptureFinish()
		{
			_camera.targetTexture = null;
			iHonor?.Release();
			iHonor = null;
			global::UnityEngine.Object.Destroy(gameObject);
		}
	}
}
