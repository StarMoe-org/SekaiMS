using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiSecretShopView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private const string OVERLAY_SHADOW_SPRITE_NAME = "tex_mysekai_secret_shop_overlay_secretshop_screen";

		private static readonly string AnimationStartUpStateName = "StartUp";

		private static readonly string AnimationConnectingStateName = "Connecting";

		private static readonly string AnimationResultStateName = "Result";

		private static readonly string AnimationCloseWhenHasPassStateName = "CloseWhenHasPass";

		private static readonly string AnimationCloseWhenHasNotPassStateName = "CloseWhenHasNotPass";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		[global::UnityEngine.SerializeField]
		private global::Sekai.AnimationClipSoundEvent _resultAnimationClipSoundEvent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _overlayShadowImage;

		[global::UnityEngine.SerializeField]
		private SecretShopStartUpView _startUpView;

		[global::UnityEngine.SerializeField]
		private SecretShopSiteView _siteView;

		[global::UnityEngine.SerializeField]
		private SecretShopListView _listView;

		[global::UnityEngine.SerializeField]
		private SecretShopItemDetailView _itemDetailView;

		[global::UnityEngine.SerializeField]
		private SecretShopResultView _resultView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _skipAnimationButton;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private uint _playingResultSeId;

		public void Setup()
		{
			_overlayShadowImage.sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_secret_shop", "tex_mysekai_secret_shop_overlay_secretshop_screen");
			_overlayShadowImage.type = global::UnityEngine.UI.Image.Type.Sliced;
			_startUpView.Setup();
			_siteView.Setup();
			_listView.Setup();
			_itemDetailView.Setup();
			_resultView.Setup();
			SetupSkipAnimationButton();
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayStartUpAnimationAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ScreenManager.Instance.DisableTapScreen(this);
			EnableSkipAnimationButton();
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			_cancellationTokenSource = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(_cancellationTokenSource.Token, cancellationToken);
			uint seId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE("se_secret_shop_enter");
			await _animator.PlayAsync(stateName: AnimationStartUpStateName, ctx: _cancellationTokenSource.Token, skipAnimationOnCancel: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(seId);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
			DisableSkipAnimationButton();
			global::Sekai.ScreenManager.Instance.EnableTapScreen(this);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayConnectingAnimationAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ScreenManager.Instance.DisableTapScreen(this);
			EnableSkipAnimationButton();
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			_cancellationTokenSource = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(_cancellationTokenSource.Token, cancellationToken);
			uint seId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE("se_secret_shop_login");
			await _animator.PlayAsync(stateName: AnimationConnectingStateName, ctx: _cancellationTokenSource.Token, skipAnimationOnCancel: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(seId);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
			DisableSkipAnimationButton();
			global::Sekai.ScreenManager.Instance.EnableTapScreen(this);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayCloseAnimationAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			uint seId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE("se_secret_shop_exit");
			await _animator.PlayAsync((!MysekaiUtility.HasMysekaiColorfulPass()) ? AnimationCloseWhenHasNotPassStateName : AnimationCloseWhenHasPassStateName, cancellationToken);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(seId);
		}

		public void SkipConnectingAnimation()
		{
			_animator.Skip(AnimationConnectingStateName);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayResultAnimationAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.ScreenManager.Instance.DisableTapScreen(this);
			EnableSkipAnimationButton();
			_resultAnimationClipSoundEvent.OnPlaySeAction = (string _) =>
			{
				PlayResultSe();
			};
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			_cancellationTokenSource = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(_cancellationTokenSource.Token, cancellationToken);
			await _animator.PlayAsync(stateName: AnimationResultStateName, ctx: _cancellationTokenSource.Token, skipAnimationOnCancel: true);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
			StopResultSe();
			DisableSkipAnimationButton();
			global::Sekai.ScreenManager.Instance.EnableTapScreen(this);
		}

		private void PlayResultSe()
		{
			_playingResultSeId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE("se_secret_shop_purchase");
		}

		private void StopResultSe()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(_playingResultSeId);
		}

		public void RefreshListView(SecretShopListViewModel listViewModel)
		{
			_listView.Refresh(listViewModel);
		}

		public void RefreshItemDetailView(SecretShopItemDetailViewModel viewModel)
		{
			_itemDetailView.Refresh(viewModel);
		}

		public async global::Cysharp.Threading.Tasks.UniTask RefreshResultViewAsync(SecretShopResultViewModel viewModel, global::System.Threading.CancellationToken cancellationToken)
		{
			await _resultView.RefreshAsync(viewModel, cancellationToken);
		}

		public void ShowListView()
		{
			_listView.Show();
		}

		public void HideListView()
		{
			_listView.Hide();
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowListViewAsync(global::System.Threading.CancellationToken cancellationToken)
		{
			await _listView.ShowFadeAsync(cancellationToken);
		}

		public async global::Cysharp.Threading.Tasks.UniTask HideListViewAsync(global::System.Threading.CancellationToken cancellationToken)
		{
			await _listView.HideFadeAsync(cancellationToken);
		}

		public void ShowItemDetailView()
		{
			_itemDetailView.Show();
		}

		public void HideItemDetailView()
		{
			_itemDetailView.Hide();
		}

		public void DisposePreviewInDetailView()
		{
			_itemDetailView.DisposePreview();
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowItemDetailViewAsync(global::System.Threading.CancellationToken cancellationToken)
		{
			await _itemDetailView.ShowFadeAsync(cancellationToken);
		}

		public async global::Cysharp.Threading.Tasks.UniTask HideItemDetailViewAsync(global::System.Threading.CancellationToken cancellationToken)
		{
			await _itemDetailView.HideFadeAsync(cancellationToken);
		}

		private void SetupSkipAnimationButton()
		{
			_skipAnimationButton.RemoveAllAndAddListener(OnSkipAnimation);
			DisableSkipAnimationButton();
		}

		private void OnSkipAnimation()
		{
			_cancellationTokenSource.SafeCancel();
		}

		private void EnableSkipAnimationButton()
		{
			_skipAnimationButton.SetActive(isActive: true);
		}

		private void DisableSkipAnimationButton()
		{
			_skipAnimationButton.SetActive(isActive: false);
		}

		public void Dispose()
		{
			_overlayShadowImage.sprite = null;
			_startUpView.Dispose();
			_siteView.Dispose();
			_listView.Dispose();
			_itemDetailView.Dispose();
			_resultView.Dispose();
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
		}
	}
}
