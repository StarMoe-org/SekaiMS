using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using NaughtyAttributes;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai;
using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai
{
	public class ScreenLayerMysekaiSiteMap : ScreenLayer, global::System.IDisposable
	{
		private const int HOME_SITE_ICON_INDEX = 0;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.SiteMapIconBase> _siteMapIcons;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _secretSiteMapIconPosition;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Transform> _siteMapIconPositions;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _siteMapOpenBackgroundImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.SiteMapPhenomenaView _siteMapPhenomenaView;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_weatherButtonr")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _weatherButton;

		[global::NaughtyAttributes.BoxGroupAttribute("背景環境画像")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _siteMapBackgroundImage;

		[global::NaughtyAttributes.BoxGroupAttribute("グラデーション背景")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _siteMapBackgroundGradientImage;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.BoxGroupAttribute("地形ハイライト")]
		private global::Sekai.UI.CustomImage _siteMapGroundHighlightImage;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.BoxGroupAttribute("右角グラデーション")]
		private global::Sekai.UI.CustomImage _siteMapRightGradientImage;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.BoxGroupAttribute("左角グラデーション")]
		private global::Sekai.UI.CustomImage _siteMapLeftGradientImage;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.BoxGroupAttribute("サイトの球体画像")]
		private global::Sekai.UI.CustomImage _siteMapSphereImage;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		protected override void OnBoot(BootArgBase bootArg)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			ScreenBootDone();
		}

		private void SetEvent()
		{
			foreach (global::Sekai.Mysekai.SiteMapIconBase siteMapIcon2 in _siteMapIcons)
			{
				global::Sekai.Mysekai.SiteMapIconBase siteMapIcon = siteMapIcon2;
				siteMapIcon.Setup((MysekaiSiteType x) =>
				{
					global::Sekai.Mysekai.SiteMapIconBase siteMapIconBase = siteMapIcon;
					OnPushSiteMapIcon(x, siteMapIconBase.PlayButtonAnimationAsync);
				});
				siteMapIcon.ResetIconState();
			}
			_weatherButton.RemoveAllAndAddListener(OnClickWeatherButton);
		}

		private void OnPushSiteMapIcon(MysekaiSiteType nextSiteType, global::System.Func<global::Cysharp.Threading.Tasks.UniTask> onPlayAnimationAsync)
		{
			if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == nextSiteType)
			{
				ScreenManager.Instance.BackUIScreen();
			}
			else if (nextSiteType == MysekaiSiteType.festival_garden) // SekaiMS: deliveries need the event's server data; always "no party"
			{
				DialogUtility.ShowCommon1ButtonDialog("MSG_NOTHING_BIRTHDAY_DIALOG_BODY");
			}
			else
			{
				global::Sekai.Mysekai.MysekaiUtility.ChangeSiteProcessAsync(nextSiteType, onPlayAnimationAsync, _cancellationTokenSource.Token, this).Forget();
			}
		}

		private void ChangeSiteMapColor()
		{
			global::Sekai.ApiData.MasterMysekaiPhenomena mysekaiPhenomena = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomena(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TodayMysekaiPhenomenaId);
			object arg;
			string format;
			if (mysekaiPhenomena != null)
			{
				global::Sekai.ApiData.MasterMysekaiPhenomenaBackgroundColor mysekaiPhenomenaBackgroundColor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomenaBackgroundColor(mysekaiPhenomena.mysekaiPhenomenaBackgroundColorId);
				if (mysekaiPhenomenaBackgroundColor != null)
				{
					_siteMapBackgroundImage.color = ColorUtility.ColorCodeToColor(mysekaiPhenomenaBackgroundColor.baseColor);
					string gradationColor = mysekaiPhenomenaBackgroundColor.gradationColor;
					_siteMapBackgroundGradientImage.color = ColorUtility.ColorCodeToColor(gradationColor);
					string groundHighlightColor = mysekaiPhenomenaBackgroundColor.groundHighlightColor;
					_siteMapGroundHighlightImage.color = ColorUtility.ColorCodeToColor(groundHighlightColor);
					string cornerColor = mysekaiPhenomenaBackgroundColor.cornerColor;
					_siteMapRightGradientImage.color = ColorUtility.ColorCodeToColor(cornerColor);
					string cornerColor2 = mysekaiPhenomenaBackgroundColor.cornerColor;
					_siteMapLeftGradientImage.color = ColorUtility.ColorCodeToColor(cornerColor2);
					string groundColor = mysekaiPhenomenaBackgroundColor.groundColor;
					_siteMapSphereImage.color = ColorUtility.ColorCodeToColor(groundColor);
					return;
				}
				arg = mysekaiPhenomena.mysekaiPhenomenaBackgroundColorId;
				format = "{0}の環境の背景色がマスターデータに存在しません。";
			}
			else
			{
				arg = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TodayMysekaiPhenomenaId;
				format = "{0}の環境がマスターデータに存在しません。";
			}
			global::CP.LogUtility.LogError(string.Format(format, arg));
		}

		protected override void OnInitComponent()
		{
			SetEvent();
			_siteMapPhenomenaView.Setup();
			LoadSprite();
			ResetSiteIcon();
			SetupAsync().Forget();
			if (global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial)
			{
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.TryExecuteProcess(2, 2);
				bool flag2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.TryExecuteProcess(15, 2);
				bool flag3 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.TryExecuteProcess(19, 2);
				bool flag4 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.TryExecuteProcess(23, 2);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_open_map");
		}

		private void LoadSprite()
		{
			AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/site/sitemap/texture");
			global::UnityEngine.Sprite sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>("bg_corner");
			if (sprite == null)
			{
				global::CP.LogUtility.LogError("bg_cornerのアイコンがassetbundleに存在しません。");
			}
			_siteMapRightGradientImage.sprite = sprite;
			_siteMapLeftGradientImage.sprite = sprite;
			global::UnityEngine.Sprite sprite2 = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>("bg_map_ground");
			if (sprite2 == null)
			{
				global::CP.LogUtility.LogError("bg_map_groundのアイコンがassetbundleに存在しません。");
			}
			_siteMapSphereImage.sprite = sprite2;
			global::UnityEngine.Sprite sprite3 = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>("img_map_shadow");
			if (sprite3 == null)
			{
				global::CP.LogUtility.LogError("bg_map_ground_highlightのアイコンがassetbundleに存在しません。");
			}
			_siteMapGroundHighlightImage.sprite = sprite3;
		}

		private void ResetSiteIcon()
		{
			foreach (global::Sekai.Mysekai.SiteMapIconBase siteMapIcon in _siteMapIcons)
			{
				siteMapIcon.ResetIconState();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupAsync()
		{
			global::Sekai.ApiData.MasterMysekaiPhenomena mysekaiPhenomena = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomena(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TodayMysekaiPhenomenaId);
			if (mysekaiPhenomena != null)
			{
				_siteMapPhenomenaView.UpdatePhenomena(mysekaiPhenomena);
				global::Sekai.UI.CustomButton weatherButton = _weatherButton;
				if (global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial)
				{
					weatherButton.enabled = false;
				}
				else
				{
					weatherButton.enabled = true;
				}
				_siteMapOpenBackgroundImage.enabled = false;
				ChangeSiteMapColor();
				bool hasHarvestSiteReleaseTopic = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.HasTopic(global::Sekai.Mysekai.MysekaiTopicEnum.HarvestSiteMapReleased);
				int mysekaiRank = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiRank;
				bool hasTopic = hasHarvestSiteReleaseTopic;
				int currentSiteLv = mysekaiRank;
				await SiteMapInAnimation(hasTopic, mysekaiRank);
				if (hasHarvestSiteReleaseTopic)
				{
					PlaySiteOpenDirection(currentSiteLv).Forget();
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"{(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TodayMysekaiPhenomenaId)}の環境がマスターデータに存在しません。");
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SiteMapInAnimation(bool hasTopic, int currentSiteLv)
		{
			MysekaiSiteType currentSiteType = global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType;
			global::Sekai.ApiData.MasterMysekaiRankRelease[] currentRankRelease = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiRankReleases.Where((global::Sekai.ApiData.MasterMysekaiRankRelease x) => x.MysekaiRankReleaseType == MysekaiRankReleaseType.mysekai_site_level && x.mysekaiRank <= currentSiteLv).ToArray();
			global::System.Collections.Generic.List<(global::Sekai.Mysekai.SiteMapIconBase, int)> list = _siteMapIcons.Select((global::Sekai.Mysekai.SiteMapIconBase _siteMapIcons, int item2) =>
			{
				(global::Sekai.Mysekai.SiteMapIconBase, int) tuple3 = default;
				return (_siteMapIcons: _siteMapIcons, index: item2);
			}).ToList();
			foreach (var item2Local2 in list)
			{
				item2Local2.Item1.ResetIconState();
			}
			(global::Sekai.Mysekai.SiteMapIconBase, int) tuple = list[0];
			global::System.Collections.Generic.List<global::UnityEngine.Transform> siteMapIconPositions = _siteMapIconPositions;
			MysekaiSiteType currentSiteType2 = currentSiteType;
			global::Sekai.ApiData.MasterMysekaiRankRelease[] currentRankRelease2 = currentRankRelease;
			bool flag = hasTopic;
			global::UnityEngine.Vector3 position = siteMapIconPositions[tuple.Item2].position;
			tuple.Item1.SiteIconIn(currentSiteType2, currentRankRelease2, flag, position);
			list.RemoveAt(0);
			int num = list.FindIndex(((global::Sekai.Mysekai.SiteMapIconBase _siteMapIcons, int index) x) => x._siteMapIcons.MysekaiSiteType == MysekaiSiteType.festival_garden);
			if (num != -1)
			{
				(global::Sekai.Mysekai.SiteMapIconBase, int) tuple2 = list[num];
				global::UnityEngine.Transform secretSiteMapIconPosition = _secretSiteMapIconPosition;
				MysekaiSiteType currentSiteType3 = currentSiteType;
				global::Sekai.ApiData.MasterMysekaiRankRelease[] currentRankRelease3 = currentRankRelease;
				bool flag2 = hasTopic;
				global::UnityEngine.Vector3 position2 = secretSiteMapIconPosition.position;
				tuple2.Item1.SiteIconIn(currentSiteType3, currentRankRelease3, flag2, position2);
				list.RemoveAt(num);
			}
			global::System.Collections.Generic.List<(global::Sekai.Mysekai.SiteMapIconBase, int)> list2 = list.OrderBy(((global::Sekai.Mysekai.SiteMapIconBase _siteMapIcons, int index) x) => global::System.Guid.NewGuid()).ToList();
			int loop = 0;
			global::System.Collections.Generic.List<(global::Sekai.Mysekai.SiteMapIconBase _siteMapIcons, int index)>.Enumerator enumerator2 = list2.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					global::Sekai.Mysekai.SiteMapIconBase siteMapIcon = ((global::System.Collections.Generic.List<(global::Sekai.Mysekai.SiteMapIconBase, int)>.Enumerator)enumerator2).Current.Item1;
					int item = ((global::System.Collections.Generic.List<(global::Sekai.Mysekai.SiteMapIconBase, int)>.Enumerator)enumerator2).Current.Item2;
					int num2 = loop;
					int index = item;
					loop = num2 + 1;
					await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds((float)(num2 + 1) * 0.04f), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
					siteMapIcon.SiteIconIn(currentSiteType, currentRankRelease, hasTopic, _siteMapIconPositions[index].position);
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlaySiteOpenDirection(int currentSiteLv)
		{
			global::Sekai.ApiData.MasterMysekaiRankRelease releasedHarvestSite = global::Sekai.Mysekai.SiteMapUtility.GetReleasedHarvestSite(currentSiteLv);
			if (releasedHarvestSite != null)
			{
				await PlaySiteUnlockAnimation(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteLevel(releasedHarvestSite.externalId).mysekaiSiteId);
			}
		}

		private void Update()
		{
			if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.A))
			{
				PlaySiteUnlockAnimation(8);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlaySiteUnlockAnimation(int siteId)
		{
			try
			{
				ScreenManager.Instance.DisableTapScreen(this);
				MysekaiSiteType targetSiteType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteId).SiteType;
				global::Sekai.Mysekai.SiteMapIconBase siteMapIconBase = _siteMapIcons.Find((global::Sekai.Mysekai.SiteMapIconBase x) => x.MysekaiSiteType == targetSiteType);
				global::Sekai.Mysekai.SiteMapIcon icon = siteMapIconBase.GetComponent<global::Sekai.Mysekai.SiteMapIcon>();
				if (icon != null)
				{
					icon.PlayFloatingAnimation();
				}
				_siteMapOpenBackgroundImage.enabled = true;
				_siteMapOpenBackgroundImage.transform.SetAsLastSibling();
				global::UnityEngine.CanvasGroup component = _siteMapOpenBackgroundImage.GetComponent<global::UnityEngine.CanvasGroup>();
				component.alpha = 0f;
				component.DOFade(1f, 0.4f);
				siteMapIconBase.transform.SetAsLastSibling();
				await siteMapIconBase.OpenSiteAsync(_cancellationTokenSource.Token);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.6000000238418579), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token);
				icon.PlayFloatingAnimation();
				_siteMapOpenBackgroundImage.enabled = false;
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
			finally
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTopicsManager>.Instance.RemoveTopic(global::Sekai.Mysekai.MysekaiTopicEnum.HarvestSiteMapReleased);
				ScreenManager.Instance.EnableTapScreen(this);
			}
		}

		private void OnClickWeatherButton()
		{
			ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Mysekai.MysekaiWeatherDialog>(DialogType.MysekaiWeatherDialog, null).Setup();
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			Dispose();
		}

		protected override void OnExitScene()
		{
			Dispose();
		}

		public void Dispose()
		{
			if (!global::CP.GameObjectUtility.IsNull(_siteMapRightGradientImage.sprite))
			{
				global::UnityEngine.Resources.UnloadAsset(_siteMapRightGradientImage.sprite);
				_siteMapRightGradientImage.sprite = null;
			}
			if (!global::CP.GameObjectUtility.IsNull(_siteMapLeftGradientImage.sprite))
			{
				global::UnityEngine.Resources.UnloadAsset(_siteMapLeftGradientImage.sprite);
				_siteMapLeftGradientImage.sprite = null;
			}
			if (!global::CP.GameObjectUtility.IsNull(_siteMapSphereImage.sprite))
			{
				global::UnityEngine.Resources.UnloadAsset(_siteMapSphereImage.sprite);
				_siteMapSphereImage.sprite = null;
			}
			if (!global::CP.GameObjectUtility.IsNull(_siteMapGroundHighlightImage.sprite))
			{
				global::UnityEngine.Resources.UnloadAsset(_siteMapGroundHighlightImage.sprite);
				_siteMapGroundHighlightImage.sprite = null;
			}
			_siteMapIcons.ForEach((global::Sekai.Mysekai.SiteMapIconBase x) =>
			{
				x.Dispose();
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("mysekai/site/sitemap/texture", unloadLoadedAssets: true);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
		}

		public global::Sekai.Mysekai.SiteMapIconBase GetSiteObject(MysekaiSiteType siteType)
		{
			foreach (global::Sekai.Mysekai.SiteMapIconBase siteMapIcon in _siteMapIcons)
			{
				if (siteMapIcon.MysekaiSiteType != siteType)
				{
					continue;
				}
				return siteMapIcon;
			}
			return null;
		}
	}
}
