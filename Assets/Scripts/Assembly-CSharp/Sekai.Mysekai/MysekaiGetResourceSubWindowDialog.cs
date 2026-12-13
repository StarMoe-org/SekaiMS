using System;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGetResourceSubWindowDialog : global::Sekai.SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsThumbnailWithBalloon _thumbnailWithBalloonPrefab;

		[global::UnityEngine.SerializeField]
		private MysekaiGetBlueprintView _blueprintView;

		private global::Sekai.UI.UIPartsThumbnailWithBalloon _thumbnailWithBalloon;

		private global::System.Threading.CancellationTokenSource cancellationTokenSource;

		private bool isSetup;

		public override void OpenFromChain()
		{
			Open();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
			OpenAsync().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OpenAsync()
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isSetup);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene == global::Sekai.SceneManager.Scene.Mysekai)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_get_blueprint");
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_REWARD_DIALOG_OPEN");
			}
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			base.Open();
		}

		public async global::Cysharp.Threading.Tasks.UniTask Setup(global::Sekai.UserResource resource, string messageBodyKey = "MSG_RECEIVED_REWARD")
		{
			try
			{
				switch (resource.ResourceType)
				{
				case global::Sekai.Constants.ResourceType.mysekai_music_record:
					SetupRecord(resource);
					break;
				default:
					SetupDefault(resource, messageBodyKey);
					break;
				case global::Sekai.Constants.ResourceType.mysekai_item:
					SetupMysekaiItem(resource, messageBodyKey);
					break;
				case global::Sekai.Constants.ResourceType.mysekai_blueprint:
					await SetupBlueprint(resource);
					break;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			bool isChain = IsChain;
			isSetup = true;
			if (!isChain)
			{
				Open();
			}
		}

		private void SetupThumbnailWithBalloon(global::Sekai.UserResource resource)
		{
			_thumbnailWithBalloon = UnityEngine.Object.Instantiate(_thumbnailWithBalloonPrefab, _thumbnailRoot);
			_thumbnailWithBalloon.Setup(resource);
		}

		private void SetupMysekaiItem(global::Sekai.UserResource resource, string messageBodyKey)
		{
			SetupThumbnailWithBalloon(resource);
			SetMessageBodyText(new MysekaiItemModel(resource.resourceId).MysekaiItemType switch
			{
				global::Sekai.MysekaiItemType.surplus_blueprint => string.Format(global::Sekai.WordingManager.Get("MSG_GET_SURPLUS_BLUEPRINT"), global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource)), 
				global::Sekai.MysekaiItemType.surplus_music_record => global::Sekai.WordingManager.Get("MSG_GET_SURPLUS_RECORD"), 
				_ => global::Sekai.WordingManager.Get(messageBodyKey), 
			});
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupBlueprint(global::Sekai.UserResource resource)
		{
			SetMessageBodyText(string.Format(global::Sekai.WordingManager.Get("MSG_GET_BLUEPRINT"), global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource)));
			await _blueprintView.Setup(resource);
		}

		private void SetupRecord(global::Sekai.UserResource resource)
		{
			SetupThumbnailWithBalloon(resource);
			_thumbnailWithBalloon.SetSizeDelta(new global::UnityEngine.Vector2
			{
				x = 200f,
				y = 200f
			});
			SetMessageBodyText(global::Sekai.WordingManager.Get("MSG_GET_RECORD"));
		}

		private void SetupDefault(global::Sekai.UserResource resource, string messageBodyKey)
		{
			SetupThumbnailWithBalloon(resource);
			SetMessageBodyText(global::Sekai.WordingManager.Get(messageBodyKey));
		}

		private void OnDestroy()
		{
			if (_thumbnailWithBalloon != null)
			{
				UnityEngine.Object.Destroy(_thumbnailWithBalloon.gameObject);
				_thumbnailWithBalloon = null;
			}
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref cancellationTokenSource);
		}
	}
}
