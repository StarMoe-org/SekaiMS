using System;
using System.Threading;
using CP;
using Coffee.UIExtensions;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class ScreenLayerMysekaiInfo : global::Sekai.ScreenLayer
	{
		private static readonly string NoteTextureName = "img_note_mysekaiInfo";

		private static readonly string FilmTextureName = "img_film_default_info";

		private static readonly string TapeSpriteName = "tape_wh_h40";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _noteImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _noteTabGroup;

		[global::UnityEngine.SerializeField]
		private ScreenLayerMysekaiInfoPage[] _mysekaiInfoPages;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _particleRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.EventSystemGestureListener _pageFlickGestureListener;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _rankInfoButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _leftArrowButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _rightArrowButton;

		[global::UnityEngine.SerializeField]
		private ScreenLayerMysekaiInfoTab[] _infoTabs;

		[global::UnityEngine.SerializeField]
		private MysekaiInfoRankPage _rankPage;

		[global::UnityEngine.SerializeField]
		private MysekaiInfoOption1Page _option1Page;

		private global::Sekai.AssetBundleLoader _bundleLoader;

		private global::Coffee.UIExtensions.UIParticle _prevPageParticle;

		private global::Coffee.UIExtensions.UIParticle _nextPageParticle;

		private float _fadeTime = 0.1f;

		private float _pageInterval = 10f;

		private int _currentPageIndex;

		private global::System.Threading.CancellationTokenSource _cts = new global::System.Threading.CancellationTokenSource();

		private global::Sekai.ScreenLayerMysekaiInfoBootData _bootData;

		private global::Sekai.MysekaiRoomAcceptUserType _mysekaiRoomAcceptUserType;

		private global::Sekai.MysekaiOptionSettingData _mysekaiOptionSettingData;

		private bool IsAbleToMovePrevPage => _currentPageIndex > 0;

		private bool IsAbleToMoveNextPage
		{
			get
			{
				int num = _mysekaiInfoPages.Length;
				return _currentPageIndex < num + -1;
			}
		}

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			if (bootArg != null && bootArg is global::Sekai.ScreenLayerMysekaiInfoBootData)
			{
				_bootData = bootArg as global::Sekai.ScreenLayerMysekaiInfoBootData;
			}
			_mysekaiRoomAcceptUserType = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetMysekaiRoomAcceptUserType();
			OnBootAsync(null).Forget();
		}

		private void SetupBootData(global::Sekai.ScreenLayerMysekaiInfoBootData bootData)
		{
			if (bootData != null)
			{
				_bootData = bootData;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnBootAsync(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			await LoadAssetBundle();
			ScreenBootDone();
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoadAssetBundle()
		{
			_bundleLoader = await global::Sekai.AssetBundleUtility.LoadOrDownload_Old("mysekai/ui/mysekai_info");
		}

		protected override void OnInitComponent()
		{
			Setup();
		}

		protected override void OnFinishStartAnimation()
		{
			base.OnFinishStartAnimation();
			_mysekaiInfoPages.ForEach((ScreenLayerMysekaiInfoPage x) =>
			{
				x.Hide();
			});
			FadeInPage(_currentPageIndex, this.GetCancellationTokenOnDestroy()).Forget();
		}

		private void Setup()
		{
			_mysekaiOptionSettingData = global::Sekai.ApplicationLocalSettings.LoadFromStorage().MysekaiOptionSettingData;
			SetupTexture();
			SetupParticle();
			SetupPageFlick();
			SetupTab();
			SetupRankInfoButton();
			SetupArrowButton();
			SetupPage();
		}

		private void SetupTab()
		{
			_noteTabGroup.OnSelectedIndexChanged = OnNoteTabSelectedIndexChanged;
			RefreshTab();
		}

		private void RefreshTab()
		{
			_noteTabGroup.SetSelectedIndexWithoutNotify(_currentPageIndex);
			_infoTabs.ForEach((ScreenLayerMysekaiInfoTab x) =>
			{
				x.Setup();
			});
		}

		private void SetupRankInfoButton()
		{
			_rankInfoButton.RemoveAllAndAddListener(OnClickRankInfoButton);
		}

		private void SetupArrowButton()
		{
			_leftArrowButton.RemoveAllAndAddListener(MovePrevPage);
			_rightArrowButton.RemoveAllAndAddListener(MoveNextPage);
			RefreshArrowButton();
		}

		private void RefreshArrowButton()
		{
			_leftArrowButton.SetActive(_currentPageIndex > 0);
			ScreenLayerMysekaiInfoPage[] mysekaiInfoPages = _mysekaiInfoPages;
			global::Sekai.UI.CustomButton rightArrowButton = _rightArrowButton;
			int num = mysekaiInfoPages.Length;
			rightArrowButton.SetActive(_currentPageIndex < num + -1);
		}

		private void SetupPage()
		{
			global::Sekai.ScreenLayerMysekaiInfoBootData bootData = _bootData;
			_rankPage.Setup(bootData.RankPageViewDataModel);
			_option1Page.Setup(MysekaiUtility.ShowVoiceDownloadDialog, OnChangeVisitSettingToggle, (int)global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetMysekaiRoomAcceptUserType());
			_option1Page.SetupImageQualityToogle(OnChangeImageQualityToggle, (int)_mysekaiOptionSettingData.MysekaiImageQualityType);
			_option1Page.SetupMysekaiFpsQualityToogle(OnChangeFpsToggle, (int)_mysekaiOptionSettingData.MysekaiFpsQualityType);
			_option1Page.SetupConvertFixtureNotificationToogle(OnChangeMysekaiConvertFixtureNotificationTypeToggle, (int)_mysekaiOptionSettingData.MysekaiConvertFixtureNotificationType);
			_option1Page.SetupBulkHarvestTargetSetting(!MysekaiTutorialManager.IsTutorial, OnClickBulkHarvestTargetSettingButton);
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			_option1Page.SetVoiceDLButtonState(applicationLocalSettings.IsMysekaiVoice);
			_option1Page.HideUnusedSections();
		}

		private void SetupPageFlick()
		{
			_pageFlickGestureListener.OnFlick.RemoveAllListeners();
			_pageFlickGestureListener.OnFlick.AddListener(OnFlick);
		}

		private void OnFlick(global::Sekai.PointerGestureData gestureData)
		{
			if (gestureData.IsFlickLeft)
			{
				MoveNextPage();
			}
			if (gestureData.IsFlickRight)
			{
				MovePrevPage();
			}
		}

		private void SetupTexture()
		{
			_noteImage.texture = _bundleLoader.LoadResource<global::UnityEngine.Texture2D>(NoteTextureName);
			global::UnityEngine.Texture2D filmTexture = _bundleLoader.LoadResource<global::UnityEngine.Texture2D>(FilmTextureName);
			_rankPage.SetupFilmImage(filmTexture);
			global::UnityEngine.Sprite tapeSprite = _bundleLoader.LoadResource<global::UnityEngine.Sprite>(TapeSpriteName);
			_rankPage.SetupTapeImage(tapeSprite);
		}

		private void SetupParticle()
		{
			_nextPageParticle = UnityEngine.Object.Instantiate(_bundleLoader.LoadResource<global::UnityEngine.GameObject>("fx_screen_note_page_01"), _particleRoot).GetComponentInChildren<global::Coffee.UIExtensions.UIParticle>();
			_nextPageParticle.Stop();
			_prevPageParticle = UnityEngine.Object.Instantiate(_bundleLoader.LoadResource<global::UnityEngine.GameObject>("fx_screen_note_page_02"), _particleRoot).GetComponentInChildren<global::Coffee.UIExtensions.UIParticle>();
			_prevPageParticle.Stop();
		}

		private async global::Cysharp.Threading.Tasks.UniTask FadeInPage(int index, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await _mysekaiInfoPages[index].FadeInAsync(_fadeTime, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask FadeOutPage(int index, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await _mysekaiInfoPages[index].FadeOutAsync(_fadeTime, ct);
		}

		private void OnNoteTabSelectedIndexChanged(int index)
		{
			ChangePage(index).Forget();
		}

		private void OnClickRankInfoButton()
		{
			global::Sekai.ScreenManager.Instance.Show1ButtonDialog<MysekaiRankListDialog>(global::Sekai.DialogType.MysekaiRankListDialog, null).Setup();
		}

		private void OnClickBulkHarvestTargetSettingButton()
		{
			BulkHarvestTargetSettingDialog.Show(global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId());
		}

		private void OnChangeVisitSettingToggle(int mysekaiRoomAcceptUserType)
		{
			_mysekaiRoomAcceptUserType = (global::Sekai.MysekaiRoomAcceptUserType)mysekaiRoomAcceptUserType;
		}

		private void OnChangeImageQualityToggle(int quality)
		{
			_mysekaiOptionSettingData.MysekaiImageQualityType = (global::Sekai.MysekaiImageQualityType)quality;
			MysekaiQualitySettings.SetImageQuality((global::Sekai.MysekaiImageQualityType)quality);
		}

		private void OnChangeFpsToggle(int quality)
		{
			_mysekaiOptionSettingData.MysekaiFpsQualityType = (global::Sekai.MysekaiFpsQualityType)quality;
			MysekaiQualitySettings.SetFpsQuality((global::Sekai.MysekaiFpsQualityType)quality);
		}

		private void OnChangeMysekaiConvertFixtureNotificationTypeToggle(int MysekaiConvertFxitureNotificationType)
		{
			_mysekaiOptionSettingData.MysekaiConvertFixtureNotificationType = (global::Sekai.MysekaiConvertFxitureNotificationType)MysekaiConvertFxitureNotificationType;
		}

		private void MovePrevPage()
		{
			if (_currentPageIndex > 0)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_page_return");
				ChangePage(_currentPageIndex + -1).Forget();
			}
			else
			{
				_currentPageIndex = 0;
			}
		}

		private void MoveNextPage()
		{
			int num = _mysekaiInfoPages.Length;
			if (_currentPageIndex < num + -1)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_page_advance");
				ChangePage(_currentPageIndex + 1).Forget();
			}
			else
			{
				_currentPageIndex = num + -1;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ChangePage(int index)
		{
			int currentPageIndex = _currentPageIndex;
			_currentPageIndex = index;
			RefreshTab();
			RefreshArrowButton();
			global::System.Threading.CancellationTokenSource cts = _cts;
			if (cts != null)
			{
				cts.Cancel();
				_cts?.Dispose();
			}
			_cts = new global::System.Threading.CancellationTokenSource();
			global::System.Threading.CancellationTokenSource cts2 = _cts;
			if (index - currentPageIndex >= 1)
			{
				await MoveNextPageAsync(currentPageIndex, index, cts2.Token);
			}
			else
			{
				await MovePrevPageAsync(currentPageIndex, index, cts2.Token);
			}
		}

		private float GetMovePageInterval()
		{
			return (_prevPageParticle.particles.FirstOrDefault()?.duration ?? 0f) / _pageInterval;
		}

		private async global::Cysharp.Threading.Tasks.UniTask MovePrevPageAsync(int prevIndex, int nextIndex, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			float movePageInterval = GetMovePageInterval();
			float interval = movePageInterval;
			_mysekaiInfoPages[prevIndex].FadeOutOnPrevAsync(_fadeTime, movePageInterval, ct).Forget();
			PlayPrevPageParticleAsync(ct).Forget();
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(movePageInterval + movePageInterval), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			_mysekaiInfoPages[nextIndex].FadeInOnPrevAsync(_fadeTime, interval, ct).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask MoveNextPageAsync(int prevIndex, int nextIndex, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			float movePageInterval = GetMovePageInterval();
			float interval = movePageInterval;
			_mysekaiInfoPages[prevIndex].FadeOutOnNextAsync(_fadeTime, movePageInterval, ct).Forget();
			PlayNextPageParticleAsync(ct).Forget();
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(movePageInterval + movePageInterval), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			_mysekaiInfoPages[nextIndex].FadeInOnNextAsync(_fadeTime, interval, ct).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayPrevPageParticleAsync(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await _prevPageParticle.PlayAsync(ct).SuppressCancellationThrow();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayNextPageParticleAsync(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await _nextPageParticle.PlayAsync(ct).SuppressCancellationThrow();
		}

		protected override void OnExitStart()
		{
			FadeOutPage(_currentPageIndex, this.GetCancellationTokenOnDestroy()).Forget();
			base.OnExitStart();
		}

		protected override void OnExited()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("mysekai/ui/mysekai_info");
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			global::Sekai.MysekaiOptionSettingData mysekaiOptionSettingData = _mysekaiOptionSettingData;
			global::Sekai.MysekaiOptionSettingData mysekaiOptionSettingData2 = applicationLocalSettings.MysekaiOptionSettingData;
			if (mysekaiOptionSettingData2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Sekai.MysekaiImageQualityType mysekaiImageQualityType = mysekaiOptionSettingData.MysekaiImageQualityType;
			global::Sekai.MysekaiFpsQualityType mysekaiFpsQualityType = mysekaiOptionSettingData.MysekaiFpsQualityType;
			mysekaiOptionSettingData2.MysekaiImageQualityType = mysekaiImageQualityType;
			mysekaiOptionSettingData2.MysekaiFpsQualityType = mysekaiFpsQualityType;
			mysekaiOptionSettingData2.MysekaiConvertFixtureNotificationType = mysekaiOptionSettingData.MysekaiConvertFixtureNotificationType;
			global::Sekai.ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			_particleRoot.DestroyAllChildren();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.ChangeVisitType(_mysekaiRoomAcceptUserType);
			base.OnExited();
		}
	}
}
