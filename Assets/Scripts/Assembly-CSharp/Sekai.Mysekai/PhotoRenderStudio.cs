using System;
using System.Collections;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	public class PhotoRenderStudio : global::UnityEngine.MonoBehaviour
	{
		private const int PHOTO_TEXTURE_WIDTH = 364;

		private const int PHOTO_TEXTURE_HEIGHT = 350;

		private static PhotoRenderStudio _instance;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera _camera;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_honorRoot")]
		private global::UnityEngine.RectTransform _photoRoot;

		private global::UnityEngine.RenderTexture renderTexture;

		private bool _isExecuting;

		public static PhotoRenderStudio Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<PhotoRenderStudio>("Mysekai/Prefabs/PhotoRenderStudio"));
				}
				return _instance;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.RenderTexture> ExecuteAsync(global::Sekai.UIPartsPhotoThumbnail.ViewData viewData)
		{
			global::UnityEngine.RenderTexture result;
			try
			{
				try
				{
					if (_isExecuting)
					{
						await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !_isExecuting, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy());
					}
					_isExecuting = true;
					await SetupPhoto(viewData);
					await CaptureAsync();
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
					result = null;
					goto end_IL_001a;
				}
				result = renderTexture;
				end_IL_001a:;
			}
			finally
			{
				_isExecuting = false;
			}
			return result;
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupPhoto(global::Sekai.UIPartsPhotoThumbnail.ViewData viewData)
		{
			global::CP.GameObjectUtility.DestroyInTransform(_photoRoot);
			await global::CP.GameObjectUtility.Instantiate<global::Sekai.UIPartsPhotoThumbnail>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Mysekai/Prefabs/Photo/PhotoRenderStudioThumbnail"), _photoRoot).SetupAsync(viewData);
		}

		private async global::Cysharp.Threading.Tasks.UniTask CaptureAsync()
		{
			gameObject.SetActive(value: true);
			renderTexture = new global::UnityEngine.RenderTexture(364, 350, 0);
			_camera.targetTexture = renderTexture;
			_camera.Render();
			await WaitForRendering();
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitForRendering()
		{
			await WaitForEndOfFrame();
		}

		private global::System.Collections.IEnumerator WaitForEndOfFrame()
		{
			yield return new global::UnityEngine.WaitForEndOfFrame();
		}

		public void CaptureFinish()
		{
			_camera.targetTexture = null;
			gameObject.SetActive(value: false);
		}

		private void OnDestroy()
		{
			_instance = null;
		}
	}
}
