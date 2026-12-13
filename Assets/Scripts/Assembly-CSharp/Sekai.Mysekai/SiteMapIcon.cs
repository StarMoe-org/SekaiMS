using System;
using System.Linq;
using System.Threading;
using CP;
using Coffee.UIExtensions;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SiteMapIcon : SiteMapIconBase
	{
		[global::UnityEngine.SerializeField]
		private UIPartsReleaseSiteBalloon _uiPartsReleaseSiteBalloon;

		private SiteMapHideCloud _siteMapHideCloud;

		private global::UnityEngine.GameObject _siteMapOpenCloud;

		private global::UnityEngine.Animator _siteMapOpenCloudAnimator;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _siteMapIconLine;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _hereIconImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _siteNameObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _InEase;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _siteIconIdleEase;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _siteIconScaleEase;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _siteIconShadow;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _buttonGroupRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _buttonAndColoudRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _siteName;

		[global::UnityEngine.SerializeField]
		private SiteMapBirthdayPlantIconCell[] _birthdayPlantIconCells;

		private global::DG.Tweening.Sequence _buttonTweener;

		private global::DG.Tweening.Sequence _hideCloudTweener;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 _initPosition;

		private const float ICON_MOVE_DISTANCE = 30f;

		private const float OPEN_SITE_ICON_TIME = 3f;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private readonly int IsOpen = global::UnityEngine.Animator.StringToHash("isOpen");

		private global::UnityEngine.Vector3 siteIconButtonInitScale;

		private const float ICON_SCALE = 1.25f;

		private const float ICON_SCALE_TIME = 0.3f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _siteIconFadeOutEase;

		private global::DG.Tweening.Tweener _floatingAnimationTweener;

		private global::System.Action<global::Sekai.MysekaiSiteType> _onMoveSiteMap;

		private global::UnityEngine.GameObject _siteIconSekaiEffectObject;

		private global::Sekai.ApiData.MasterMysekaiSite _masterMysekaiSite;

		private global::Sekai.ApiData.MasterBirthdayParty[] _plantBirthdayParties;

		public global::Sekai.UI.CustomButton ButtonObject => _mysekaiCustomButton.Button;

		public override void Setup(global::System.Action<global::Sekai.MysekaiSiteType> onMoveSiteMap)
		{
			_masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(MysekaiSiteType);
			if (_masterMysekaiSite != null)
			{
				_onMoveSiteMap = onMoveSiteMap;
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
				global::UnityEngine.Vector3 position = transform.position;
				MysekaiCustomButton mysekaiCustomButton = _mysekaiCustomButton;
				_initPosition = position;
				siteIconButtonInitScale = mysekaiCustomButton.transform.localScale;
				SetImage();
				global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/site/sitemap/prefab");
				if (_siteIconSekaiEffectObject == null)
				{
					SetupSekaiEffect(assetBundleLoader);
				}
				if (_siteMapHideCloud == null)
				{
					SetupHideCloud(assetBundleLoader);
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(assetBundleLoader);
				_siteMapHideCloud.transform.localPosition = _mysekaiCustomButton.transform.localPosition;
				_siteMapHideCloud.transform.SetAsLastSibling();
				_mysekaiCustomButton.Button.RemoveAllAndAddListener(OnClickButtonFeedback);
				global::UnityEngine.Transform target = _mysekaiCustomButton.transform;
				float x = global::UnityEngine.Vector3.one.x;
				float y = global::UnityEngine.Vector3.one.y;
				float z = global::UnityEngine.Vector3.one.z;
				global::DG.Tweening.Tweener tweener = target.DOScale(new global::UnityEngine.Vector3
				{
					x = x * 0.95f,
					y = y * 0.95f,
					z = z * 0.95f
				}, 0.3f).SetEase(global::DG.Tweening.Ease.OutBack);
				global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = _masterMysekaiSite;
				_siteName.text = masterMysekaiSite.name;
				UIPartsReleaseSiteViewData uiPartsReleaseSiteBalloonViewData = new UIPartsReleaseSiteViewData(_masterMysekaiSite.id);
				_uiPartsReleaseSiteBalloon.Setup(uiPartsReleaseSiteBalloonViewData);
				_siteMapHideCloud.SetupCloud(() =>
				{
					SiteMapIcon siteMapIcon = this;
					UIPartsReleaseSiteViewData uIPartsReleaseSiteViewData = uiPartsReleaseSiteBalloonViewData;
					siteMapIcon._uiPartsReleaseSiteBalloon.Setup(uIPartsReleaseSiteViewData.Description);
				});
				SetupBirthdayHarvestIcon();
			}
			else
			{
				object[] array = new object[1];
				string text = $"SiteMapIconの初期化に失敗しました。対象のMasterMysekaiSiteが存在しません。SiteId:{MysekaiSiteType}";
				if (text != null)
				{
					array[0] = text;
					global::CP.LogUtility.LogError("SiteMapIcon", array);
				}
				else
				{
					array[0] = text;
					global::CP.LogUtility.LogError("SiteMapIcon", array);
				}
			}
		}

		private void SetupSekaiEffect(global::Sekai.AssetBundleLoader assetBundleLoader)
		{
			global::UnityEngine.GameObject gameObject = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>("sekai_effect");
			if (global::CP.GameObjectUtility.IsNull(gameObject))
			{
				return;
			}
			_siteIconSekaiEffectObject = global::CP.GameObjectUtility.Instantiate(gameObject, _mysekaiCustomButton.transform);
			if (!global::CP.GameObjectUtility.IsNull(_siteIconSekaiEffectObject))
			{
				global::Coffee.UIExtensions.UIParticle component = _siteIconSekaiEffectObject.GetComponent<global::Coffee.UIExtensions.UIParticle>();
				if (component != null)
				{
					component.scale *= transform.localScale.x;
				}
			}
		}

		private void SetupHideCloud(global::Sekai.AssetBundleLoader assetBundleLoader)
		{
			global::UnityEngine.GameObject gameObject = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>("hide_cloud");
			if (global::CP.GameObjectUtility.IsNull(gameObject))
			{
				return;
			}
			_siteMapHideCloud = global::CP.GameObjectUtility.Instantiate<SiteMapHideCloud>(gameObject.gameObject, _buttonAndColoudRoot);
			if (!global::CP.GameObjectUtility.IsNull(_siteMapHideCloud))
			{
				return;
			}
			object[] array = new object[1];
			string text;
			if ("SiteMapIconの雲の生成に失敗しました" != null)
			{
				if (!("SiteMapIconの雲の生成に失敗しました" is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				text = "SiteMapIconの雲の生成に失敗しました";
			}
			else
			{
				text = null;
			}
			array[0] = text;
			global::CP.LogUtility.LogError("SiteMapIcon", array);
		}

		private void SetupBirthdayHarvestIcon()
		{
			SiteMapBirthdayPlantIconCell[] birthdayPlantIconCells = _birthdayPlantIconCells;
			if (birthdayPlantIconCells.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					birthdayPlantIconCells[(nint)num].SetActive(isActive: false);
					if (num2 + 1 >= birthdayPlantIconCells.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			_plantBirthdayParties = GetMasterBirthdayPartiesByPlant();
			if (!_plantBirthdayParties.Any())
			{
				return;
			}
			SiteMapBirthdayPlantIconCell[] birthdayPlantIconCells2 = _birthdayPlantIconCells;
			int num3 = 4;
			long num4 = 4L;
			while (true)
			{
				if (num3 + -4 >= global::System.Math.Min(birthdayPlantIconCells2.Length, _plantBirthdayParties.Length))
				{
					return;
				}
				SiteMapBirthdayPlantIconCell[] birthdayPlantIconCells3 = _birthdayPlantIconCells;
				if ((uint)(num3 + -4) >= (uint)birthdayPlantIconCells3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.ApiData.MasterBirthdayParty[] plantBirthdayParties = _plantBirthdayParties;
				if ((uint)(num3 + -4) >= (uint)plantBirthdayParties.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				SiteMapBirthdayPlantIconCell siteMapBirthdayPlantIconCell = birthdayPlantIconCells3[(nint)(num4 + -4L)];
				if (siteMapBirthdayPlantIconCell is null)
				{
					throw new global::System.NullReferenceException();
				}
				siteMapBirthdayPlantIconCell.Setup(plantBirthdayParties[(nint)(num4 + -4L)]);
				SiteMapBirthdayPlantIconCell[] birthdayPlantIconCells4 = _birthdayPlantIconCells;
				if ((uint)(num3 + -4) >= (uint)birthdayPlantIconCells4.Length)
				{
					break;
				}
				birthdayPlantIconCells4[(nint)(num4 + -4L)].SetActive(isActive: true);
				birthdayPlantIconCells2 = _birthdayPlantIconCells;
				num3++;
				num4++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		[global::JetBrains.Annotations.NotNullAttribute]
		private global::Sekai.ApiData.MasterBirthdayParty[] GetMasterBirthdayPartiesByPlant()
		{
			global::Sekai.ApiData.UserMysekaiHarvestMap mysekaiHarvestMap = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiHarvestMaps.FirstOrDefault((global::Sekai.ApiData.UserMysekaiHarvestMap x) =>
			{
				global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = _masterMysekaiSite;
				return x.mysekaiSiteId == masterMysekaiSite.id;
			});
			global::Sekai.ApiData.MasterBirthdayParty[] array = ((mysekaiHarvestMap != null) ? global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayParties()?.Where((global::Sekai.ApiData.MasterBirthdayParty birthdayParty) => mysekaiHarvestMap.userMysekaiSiteHarvestFixtures.Any((global::Sekai.ApiData.UserMysekaiSiteHarvestFixture x) =>
			{
				global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty = birthdayParty;
				return x.mysekaiSiteHarvestFixtureId == masterBirthdayParty.mysekaiSiteHarvestFixtureId;
			})).ToArray() : null);
			if (array == null)
			{
				array = global::System.Array.Empty<global::Sekai.ApiData.MasterBirthdayParty>();
			}
			return array;
		}

		private void OnClickButtonFeedback()
		{
			_onMoveSiteMap?.Invoke(MysekaiSiteType);
		}

		public override async global::Cysharp.Threading.Tasks.UniTask PlayButtonAnimationAsync()
		{
			_canvasGroup.DOFade(0f, 0.3f).SetEase(_siteIconFadeOutEase);
			global::UnityEngine.Transform target = _mysekaiCustomButton.transform;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			await target.DOScale(new global::UnityEngine.Vector3
			{
				x = x * 1.25f,
				y = y * 1.25f,
				z = z * 1.25f
			}, 0.3f).SetEase(_siteIconScaleEase).ToAwaiter(_cancellationTokenSource.Token);
		}

		public override async global::Cysharp.Threading.Tasks.UniTask OpenSiteAsync(global::System.Threading.CancellationToken ct)
		{
			global::System.Threading.CancellationTokenSource linkedCts = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(ct, _cancellationTokenSource.Token);
			global::UnityEngine.GameObject siteMapOpenCloud = _siteMapOpenCloud;
			try
			{
				if (!global::CP.GameObjectUtility.IsNull(siteMapOpenCloud))
				{
					UnityEngine.Object.DestroyImmediate(_siteMapOpenCloud.gameObject);
				}
				global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>("mysekai/site/sitemap/prefab", "open_cloud", disposeAssetBundle: true);
				if (global::CP.GameObjectUtility.IsNull(gameObject))
				{
					return;
				}
				_siteMapOpenCloud = global::CP.GameObjectUtility.Instantiate(gameObject, _buttonAndColoudRoot);
				if (global::CP.GameObjectUtility.IsNull(_siteMapOpenCloud))
				{
					object[] array = new object[1];
					string text;
					if ("SiteMapIconの雲の生成に失敗しました" != null)
					{
						if (!("SiteMapIconの雲の生成に失敗しました" is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text = "SiteMapIconの雲の生成に失敗しました";
					}
					else
					{
						text = null;
					}
					array[0] = text;
					global::CP.LogUtility.LogError("SiteMapIcon", array);
				}
				else
				{
					StopFloatingAnimation();
					_siteMapOpenCloudAnimator = ((!_siteMapOpenCloudAnimator) ? _siteMapOpenCloud.GetComponent<global::UnityEngine.Animator>() : _siteMapOpenCloudAnimator);
					_siteMapOpenCloud.transform.localPosition = _mysekaiCustomButton.transform.position;
					_siteMapHideCloud.gameObject.SetActive(value: false);
					_mysekaiCustomButton.gameObject.SetActive(value: true);
					_siteMapIconLine.gameObject.SetActive(value: true);
					global::UnityEngine.CanvasGroup component = _mysekaiCustomButton.GetComponent<global::UnityEngine.CanvasGroup>();
					component.alpha = 0f;
					component.DOFade(1f, 3f).SetEase(global::DG.Tweening.Ease.OutSine);
					_siteMapOpenCloudAnimator.SetTrigger(IsOpen);
					await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(3.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, linkedCts.Token);
					_siteNameObject.SetActive(value: true);
					global::UnityEngine.CanvasGroup component2 = _siteNameObject.GetComponent<global::UnityEngine.CanvasGroup>();
					component2.alpha = 0f;
					component2.DOFade(1f, 1.5f).SetEase(global::DG.Tweening.Ease.OutSine);
					_siteMapOpenCloud.SetActive(value: false);
					PlayFloatingAnimation();
				}
			}
			finally
			{
				((global::System.IDisposable)linkedCts)?.Dispose();
			}
		}

		public override void ResetIconState()
		{
			transform.position = _initPosition;
			if (_siteMapHideCloud != null)
			{
				_siteMapHideCloud.transform.position = _initPosition;
				_siteMapHideCloud.gameObject.SetActive(value: false);
				_siteMapHideCloud.transform.SetAsLastSibling();
			}
			_hereIconImage.SetActive(value: false);
			_mysekaiCustomButton.gameObject.SetActive(value: false);
			_siteNameObject.SetActive(value: false);
			if (_siteMapIconLine != null)
			{
				_siteMapIconLine.gameObject.SetActive(value: false);
			}
			_mysekaiCustomButton.transform.localScale = siteIconButtonInitScale;
			_canvasGroup.alpha = 0f;
		}

		public override void SiteIconIn(global::Sekai.MysekaiSiteType currentSiteType, global::Sekai.ApiData.MasterMysekaiRankRelease[] currentRankRelease, bool isSiteReleaseTopic, global::UnityEngine.Vector3 movePosition)
		{
			int id = _masterMysekaiSite.id;
			int siteLevelId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiSiteLevels(id)[0].id;
			bool isSiteRelease = currentRankRelease.Any((global::Sekai.ApiData.MasterMysekaiRankRelease x) => x.externalId == siteLevelId);
			if (isSiteReleaseTopic)
			{
				if (!SiteMapUtility.IsReleasedMysekaiSiteOnNow(MysekaiSiteType))
				{
					ShowSiteIcon(isSiteRelease);
				}
				else
				{
					_siteMapHideCloud.gameObject.SetActive(value: true);
				}
			}
			else
			{
				ShowSiteIcon(isSiteRelease);
			}
			global::Sekai.MysekaiSiteType mysekaiSiteType = MysekaiSiteType;
			transform.position = movePosition;
			global::DG.Tweening.Sequence sequence = PlayInAnimation();
			_hereIconImage.SetActive(mysekaiSiteType == currentSiteType);
		}

		public void PlayFloatingAnimation()
		{
			if (_floatingAnimationTweener == null)
			{
				global::UnityEngine.Transform buttonAndColoudRoot = _buttonAndColoudRoot;
				buttonAndColoudRoot.transform.localPosition = global::UnityEngine.Vector3.zero;
				_floatingAnimationTweener = buttonAndColoudRoot.DOLocalMove(new global::UnityEngine.Vector3
				{
					y = 30f
				}, 3f).SetLoops(-1, global::DG.Tweening.LoopType.Yoyo).SetEase(_siteIconIdleEase);
				_floatingAnimationTweener.Play();
			}
		}

		public void StopFloatingAnimation()
		{
			global::DG.Tweening.Tweener floatingAnimationTweener = _floatingAnimationTweener;
			if (floatingAnimationTweener != null)
			{
				floatingAnimationTweener.Kill();
				_floatingAnimationTweener = null;
			}
		}

		private global::DG.Tweening.Sequence PlayInAnimation()
		{
			global::UnityEngine.Transform transform = _buttonGroupRoot.transform;
			float x = global::UnityEngine.Vector3.zero.x;
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			float y = global::UnityEngine.Vector3.zero.y;
			float z = global::UnityEngine.Vector3.zero.z;
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = x,
				y = y + 80f,
				z = z
			};
			_canvasGroup.alpha = 0f;
			global::DG.Tweening.Sequence sequence2 = sequence.Append(transform.DOLocalMove(zero, 0.5f).SetEase(_InEase));
			global::DG.Tweening.Sequence sequence3 = sequence.Join(_canvasGroup.DOFade(1f, 0.5f));
			global::DG.Tweening.Sequence sequence4 = sequence.AppendCallback(PlayFloatingAnimation);
			global::DG.Tweening.Sequence sequence5 = sequence.Play();
			return sequence;
		}

		private void ShowSiteIcon(bool isSiteRelease)
		{
			if (isSiteRelease)
			{
				_mysekaiCustomButton.gameObject.SetActive(value: true);
				global::DG.Tweening.Tweener tweener = _iconImage.DOFade(1f, 0f);
				if (_siteMapIconLine != null)
				{
					_siteMapIconLine.gameObject.SetActive(value: true);
				}
				_siteNameObject.SetActive(value: true);
			}
			else
			{
				_siteMapHideCloud.gameObject.SetActive(value: true);
				if (_siteMapIconLine != null)
				{
					_siteMapIconLine.gameObject.SetActive(value: true);
					_siteMapIconLine.DOFade(1f, 0.2f).SetEase(global::DG.Tweening.Ease.Linear);
				}
			}
		}

		private void SetImage()
		{
			int id = _masterMysekaiSite.id;
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/site/sitemap/texture");
			_iconImage.sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>($"img_map_site_{id}");
			if (_siteMapIconLine != null)
			{
				_siteMapIconLine.sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>("img_map_site_line");
			}
			_siteIconShadow.sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>("img_map_shadow");
		}

		private void SetHereIcon(bool isHere)
		{
			_hereIconImage.SetActive(isHere);
		}

		protected override void OnDestroy()
		{
			Dispose();
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
		}

		public override void Dispose()
		{
			if (!global::CP.GameObjectUtility.IsNull(_siteIconSekaiEffectObject))
			{
				UnityEngine.Object.Destroy(_siteIconSekaiEffectObject);
				_siteIconSekaiEffectObject = null;
			}
			if (!global::CP.GameObjectUtility.IsNull(_siteMapHideCloud))
			{
				UnityEngine.Object.Destroy(_siteMapHideCloud.gameObject);
				_siteMapHideCloud = null;
			}
			if (!global::CP.GameObjectUtility.IsNull(_siteMapOpenCloud))
			{
				UnityEngine.Object.Destroy(_siteMapOpenCloud);
				_siteMapOpenCloud = null;
			}
			if (!global::CP.GameObjectUtility.IsNull(_iconImage))
			{
				global::UnityEngine.Resources.UnloadAsset(_iconImage.sprite);
				_iconImage.sprite = null;
			}
			if (!global::CP.GameObjectUtility.IsNull(_siteMapIconLine))
			{
				global::UnityEngine.Resources.UnloadAsset(_siteMapIconLine.sprite);
				_siteMapIconLine.sprite = null;
			}
			if (!global::CP.GameObjectUtility.IsNull(_siteIconShadow))
			{
				global::UnityEngine.Resources.UnloadAsset(_siteIconShadow.sprite);
				_siteIconShadow.sprite = null;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("mysekai/site/sitemap/prefab", unloadLoadedAssets: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("mysekai/site/sitemap/texture", unloadLoadedAssets: true);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
		}
	}
}
