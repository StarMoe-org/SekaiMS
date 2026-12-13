using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public abstract class MysekaiConvertLotterySubWindowDialogBase : global::Sekai.SubWindowDialog, global::System.IDisposable
	{
		protected const string ANIMATION_BOX_OBJECT_NAME = "box";

		protected const string ANIMATION_TOP_OBJECT_NAME = "top";

		protected const string ANIMATION_BOTTOM_OBJECT_NAME = "bottom";

		private const string OPEN_ANIMATION_STATE_NAME = "Open";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _animationRoot;

		private global::UnityEngine.Animator _openAnimator;

		protected int _choiceId;

		protected bool IsAll => _choiceId == 0;

		protected abstract string FxOpenPrefabName { get; }

		protected abstract string BoxAllImageName { get; }

		protected abstract string BoxImageName { get; }

		protected abstract string BoxTopAllImageName { get; }

		protected abstract string BoxTopImageName { get; }

		protected abstract string BoxBottomAllImageName { get; }

		protected abstract string BoxBottomImageName { get; }

		public void Setup(int choiceId = 0)
		{
			_choiceId = choiceId;
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>("mysekai/ui/mysekai_convert_furniture", FxOpenPrefabName);
			string formatMessage;
			object[] args;
			if (gameObject == null)
			{
				formatMessage = "Failed to load " + FxOpenPrefabName;
				args = global::System.Array.Empty<object>();
			}
			else
			{
				_openAnimator = UnityEngine.Object.Instantiate(gameObject, _animationRoot).GetComponent<global::UnityEngine.Animator>();
				if (!(_openAnimator == null))
				{
					SetupImages(_openAnimator.transform.GetComponentsInChildren<global::Sekai.UI.CustomRawImage>(includeInactive: true));
					_openAnimator.gameObject.SetActive(value: false);
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "Failed to get animator";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
			Close();
		}

		protected abstract void SetupImages(global::System.Collections.Generic.IEnumerable<global::Sekai.UI.CustomRawImage> rawImages);

		protected void SetupBox(global::Sekai.UI.CustomRawImage image)
		{
			if (_choiceId != 0)
			{
				SetupRawImage(image, BoxImageName);
			}
			else
			{
				SetupRawImage(image, BoxAllImageName);
			}
		}

		protected void SetupTop(global::Sekai.UI.CustomRawImage image)
		{
			if (_choiceId != 0)
			{
				SetupRawImage(image, BoxTopImageName);
			}
			else
			{
				SetupRawImage(image, BoxTopAllImageName);
			}
		}

		protected void SetupBottom(global::Sekai.UI.CustomRawImage image)
		{
			if (_choiceId != 0)
			{
				SetupRawImage(image, BoxBottomImageName);
			}
			else
			{
				SetupRawImage(image, BoxBottomAllImageName);
			}
		}

		protected void SetupRawImage(global::Sekai.UI.CustomRawImage rawImage, string textureName)
		{
			rawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_convert_furniture", textureName);
		}

		protected override void OnFinishOpenAnimation()
		{
			base.OnFinishOpenAnimation();
			PlayAnimationAsync().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayAnimationAsync()
		{
			_openAnimator.gameObject.SetActive(value: true);
			await _openAnimator.PlayAsync("Open");
			Close();
		}

		public override void Close()
		{
			_animationRoot.DestroyAllChildren();
			base.Close();
		}

		public void Dispose()
		{
			_animationRoot.DestroyAllChildren();
		}
	}
}
