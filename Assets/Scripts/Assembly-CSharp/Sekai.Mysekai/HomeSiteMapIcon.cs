using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HomeSiteMapIcon : SiteMapIconBase
	{
		private global::UnityEngine.GameObject _siteMapHideCloud;

		private global::UnityEngine.GameObject _siteMapOpenCloud;

		private global::UnityEngine.Animator _siteMapOpenCloudAnimator;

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

		private global::DG.Tweening.Sequence _buttonTweener;

		private global::DG.Tweening.Sequence _hideCloudTweener;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 _initPosition;

		private const float OPEN_SITE_ICON_TIME = 3f;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private readonly int IsOpen = global::UnityEngine.Animator.StringToHash("isOpen");

		private global::UnityEngine.Vector3 siteIconButtonInitScale;

		private const float IconScale = 1.25f;

		private const float IconScaleTime = 0.3f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _siteIconFadeOutEase;

		private global::System.Action<global::Sekai.MysekaiSiteType> _onMoveSiteMap;

		private global::UnityEngine.GameObject _siteIconSekaiEffectObject;

		public global::Sekai.UI.CustomButton ButtonObject => _mysekaiCustomButton.Button;

		public override void Setup(global::System.Action<global::Sekai.MysekaiSiteType> onMoveSiteMap)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			_onMoveSiteMap = onMoveSiteMap;
			global::UnityEngine.Vector3 position = transform.position;
			MysekaiCustomButton mysekaiCustomButton = _mysekaiCustomButton;
			_initPosition = position;
			siteIconButtonInitScale = mysekaiCustomButton.transform.localScale;
			SetImage();
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/site/sitemap/prefab");
			global::UnityEngine.GameObject gameObject = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>("sekai_effect");
			if (global::CP.GameObjectUtility.IsNull(gameObject))
			{
				return;
			}
			if (_siteIconSekaiEffectObject == null)
			{
				_siteIconSekaiEffectObject = global::CP.GameObjectUtility.Instantiate(gameObject, _mysekaiCustomButton.transform);
				if (global::CP.GameObjectUtility.IsNull(_siteIconSekaiEffectObject))
				{
					return;
				}
			}
			global::UnityEngine.GameObject gameObject2 = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>("hide_cloud");
			if (global::CP.GameObjectUtility.IsNull(gameObject2))
			{
				return;
			}
			if (_siteMapHideCloud == null)
			{
				_siteMapHideCloud = global::CP.GameObjectUtility.Instantiate(gameObject2, _buttonAndColoudRoot);
				if (global::CP.GameObjectUtility.IsNull(_siteMapHideCloud))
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
					return;
				}
			}
			_siteMapHideCloud.transform.localPosition = _mysekaiCustomButton.transform.localPosition;
			_siteMapHideCloud.transform.SetAsLastSibling();
			_mysekaiCustomButton.Button.RemoveAllAndAddListener(OnClickButtonFeedback);
			global::UnityEngine.Transform target = _mysekaiCustomButton.transform;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			target.DOScale(new global::UnityEngine.Vector3
			{
				x = x * 0.95f,
				y = y * 0.95f,
				z = z * 0.95f
			}, 0.3f).SetEase(global::DG.Tweening.Ease.OutBack);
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
				global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>("mysekai/site/sitemap/prefab", "open_cloud");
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
					_siteMapOpenCloudAnimator = ((!_siteMapOpenCloudAnimator) ? _siteMapOpenCloud.GetComponent<global::UnityEngine.Animator>() : _siteMapOpenCloudAnimator);
					_siteMapOpenCloud.transform.localPosition = _mysekaiCustomButton.transform.position;
					_siteMapHideCloud.SetActive(value: false);
					_mysekaiCustomButton.gameObject.SetActive(value: true);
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
				_siteMapHideCloud.SetActive(value: false);
				_siteMapHideCloud.transform.SetAsLastSibling();
			}
			_hereIconImage.SetActive(value: false);
			_mysekaiCustomButton.gameObject.SetActive(value: false);
			_siteNameObject.SetActive(value: false);
			_mysekaiCustomButton.transform.localScale = siteIconButtonInitScale;
			_canvasGroup.alpha = 0f;
		}

		public override void SiteIconIn(global::Sekai.MysekaiSiteType currentSiteType, global::Sekai.ApiData.MasterMysekaiRankRelease[] currentRankRelease, bool isSiteReleaseTopic, global::UnityEngine.Vector3 movePosition)
		{
			int id = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(MysekaiSiteType).id;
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
					_siteMapHideCloud.SetActive(value: true);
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
			global::DG.Tweening.Sequence sequence2 = sequence.Append(transform.DOLocalMove(zero, 0f).SetEase(_InEase));
			global::DG.Tweening.Sequence sequence3 = sequence.Join(_canvasGroup.DOFade(1f, 0.5f));
			global::DG.Tweening.Sequence sequence4 = sequence.Play();
			return sequence;
		}

		private void ShowSiteIcon(bool isSiteRelease)
		{
			global::UnityEngine.GameObject gameObject;
			if (isSiteRelease)
			{
				_mysekaiCustomButton.gameObject.SetActive(value: true);
				global::DG.Tweening.Tweener tweener = _iconImage.DOFade(1f, 0f);
				gameObject = _siteNameObject;
			}
			else
			{
				gameObject = _siteMapHideCloud;
			}
			gameObject.SetActive(value: true);
		}

		private void SetImage()
		{
			int id = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(MysekaiSiteType).id;
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/site/sitemap/texture");
			_iconImage.sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>($"img_map_site_{id}");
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
				UnityEngine.Object.Destroy(_siteMapHideCloud);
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
