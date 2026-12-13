using System;
using System.Threading;
using CP;
using Coffee.UIExtensions;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class BirthdayDeliverySiteMapIcon : SiteMapIconBase
	{
		private const float ICON_MOVE_DISTANCE = 30f;

		private const float ICON_DEFAULT_SCALE = 0.95f;

		private const float ICON_ANIMATION_SCALE = 1.25f;

		private const float ICON_SCALE_TIME = 0.3f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _siteMapIconLine;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _hereIconImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _siteNameObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _siteName;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _InEase;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _siteIconIdleEase;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _siteIconScaleEase;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _siteIconFadeOutEase;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _buttonGroupRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 _initPosition;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _leftDecorationImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _rightDecorationImage;

		private global::DG.Tweening.Tweener _floatingAnimationTweener;

		private global::DG.Tweening.Sequence _siteInAnimationSequence;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private global::UnityEngine.GameObject _siteIconSekaiEffectObject;

		private readonly global::UnityEngine.Vector3 _iconDefaultScaleVector;

		private readonly global::UnityEngine.Vector3 _iconAnimationScaleVector;

		public override void Setup(global::System.Action<global::Sekai.MysekaiSiteType> onMoveSiteMap)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			if (!MysekaiTutorialManager.IsTutorial)
			{
				if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteCategory != global::Sekai.MysekaiSiteCategory.delivery && global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayPartiesInSession().IsNullOrEmpty())
				{
					gameObject.SetActive(value: false);
					return;
				}
				if (!gameObject.activeSelf)
				{
					gameObject.SetActive(value: true);
				}
				_initPosition = transform.position;
				SetImage();
				global::DG.Tweening.Tweener tweener = _mysekaiCustomButton.transform.DOScale(_iconDefaultScaleVector, 0.3f).SetEase(global::DG.Tweening.Ease.OutBack);
				global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(MysekaiSiteType);
				_siteName.text = masterMysekaiSite?.name;
				_mysekaiCustomButton.Button.RemoveAllAndAddListener(() =>
				{
					onMoveSiteMap?.Invoke(MysekaiSiteType);
				});
				if (_siteIconSekaiEffectObject == null)
				{
					SetupSekaiEffect();
				}
			}
			else
			{
				gameObject.SetActive(value: false);
			}
		}

		public override void SiteIconIn(global::Sekai.MysekaiSiteType currentSiteType, global::Sekai.ApiData.MasterMysekaiRankRelease[] currentRankRelease, bool isSiteReleaseTopic, global::UnityEngine.Vector3 movePosition)
		{
			_mysekaiCustomButton.gameObject.SetActive(value: true);
			global::DG.Tweening.Tweener tweener = _iconImage.DOFade(1f, 0f);
			if (_siteMapIconLine != null)
			{
				_siteMapIconLine.gameObject.SetActive(value: true);
			}
			_siteNameObject.SetActive(value: true);
			global::Sekai.MysekaiSiteType mysekaiSiteType = MysekaiSiteType;
			transform.position = movePosition;
			_siteInAnimationSequence = PlayInAnimation();
			_hereIconImage.SetActive(mysekaiSiteType == currentSiteType);
		}

		public override void ResetIconState()
		{
			transform.position = _initPosition;
			_hereIconImage.SetActive(value: false);
			_mysekaiCustomButton.gameObject.SetActive(value: false);
			_siteNameObject.SetActive(value: false);
			if (_siteMapIconLine != null)
			{
				_siteMapIconLine.gameObject.SetActive(value: false);
			}
			_mysekaiCustomButton.transform.localScale = _iconDefaultScaleVector;
			_canvasGroup.alpha = 0f;
		}

		public override global::Cysharp.Threading.Tasks.UniTask OpenSiteAsync(global::System.Threading.CancellationToken ct)
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask PlayButtonAnimationAsync()
		{
			_canvasGroup.DOFade(0f, 0.3f).SetEase(_siteIconFadeOutEase);
			await _mysekaiCustomButton.transform.DOScale(_iconAnimationScaleVector, 0.3f).SetEase(_siteIconScaleEase).ToAwaiter(_cancellationTokenSource.Token);
		}

		public override void Dispose()
		{
			StopFloatingAnimation();
			StopSiteInSequence();
			if (!global::CP.GameObjectUtility.IsNull(_siteIconSekaiEffectObject))
			{
				UnityEngine.Object.Destroy(_siteIconSekaiEffectObject);
				_siteIconSekaiEffectObject = null;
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
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("mysekai/site/sitemap/prefab", unloadLoadedAssets: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("mysekai/site/sitemap/texture", unloadLoadedAssets: true);
		}

		private void SetupSekaiEffect()
		{
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/site/sitemap/prefab");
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
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(assetBundleLoader);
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

		private void StopSiteInSequence()
		{
			global::DG.Tweening.Sequence siteInAnimationSequence = _siteInAnimationSequence;
			if (siteInAnimationSequence != null)
			{
				siteInAnimationSequence.Kill();
				_siteInAnimationSequence = null;
			}
		}

		private void PlayFloatingAnimation()
		{
			if (_floatingAnimationTweener == null)
			{
				global::UnityEngine.Transform buttonGroupRoot = _buttonGroupRoot;
				buttonGroupRoot.transform.localPosition = global::UnityEngine.Vector3.zero;
				_floatingAnimationTweener = buttonGroupRoot.DOLocalMove(new global::UnityEngine.Vector3
				{
					y = 28.5f
				}, 3f).SetLoops(-1, global::DG.Tweening.LoopType.Yoyo).SetEase(_siteIconIdleEase);
				_floatingAnimationTweener.Play();
			}
		}

		private void StopFloatingAnimation()
		{
			global::DG.Tweening.Tweener floatingAnimationTweener = _floatingAnimationTweener;
			if (floatingAnimationTweener != null)
			{
				floatingAnimationTweener.Kill();
				_floatingAnimationTweener = null;
			}
		}

		private void SetImage()
		{
			int id = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(MysekaiSiteType).id;
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/site/sitemap/texture");
			_iconImage.sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>($"img_map_site_{id}");
			if (_siteMapIconLine != null)
			{
				_siteMapIconLine.sprite = assetBundleLoader.LoadResource<global::UnityEngine.Sprite>("img_map_site_line");
			}
			_leftDecorationImage.transform.localScale = _iconDefaultScaleVector;
			_rightDecorationImage.transform.localScale = _iconDefaultScaleVector;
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

		public BirthdayDeliverySiteMapIcon()
		{
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			_iconDefaultScaleVector = new global::UnityEngine.Vector3
			{
				x = x * 0.95f,
				y = y * 0.95f,
				z = z * 0.95f
			};
			float x2 = global::UnityEngine.Vector3.one.x;
			float y2 = global::UnityEngine.Vector3.one.y;
			float z2 = global::UnityEngine.Vector3.one.z;
			_iconAnimationScaleVector = new global::UnityEngine.Vector3
			{
				x = x2 * 1.25f,
				y = y2 * 1.25f,
				z = z2 * 1.25f
			};
		}
	}
}
