using CP;
using Coffee.UIExtensions;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class DeliveryActionButtonInteraction : global::Sekai.UI.ButtonViewInteractionBase
	{
		private static readonly string ParticleName = "fx_mysekai_delivery_action_pt";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _onPressImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _particleParent;

		private global::Coffee.UIExtensions.UIParticle _particle;

		private global::UnityEngine.GameObject _particleObj;

		public override void OnPressed()
		{
			global::DG.Tweening.Tweener tweener = _onPressImage.DOFade(1f, 0.2f);
			if (_particle != null)
			{
				_particle.gameObject.SetActive(value: true);
				_particle.Play();
			}
		}

		public override void OnReleased()
		{
			global::DG.Tweening.Tweener tweener = _onPressImage.DOFade(0f, 0.2f);
			if (_particle != null)
			{
				_particle.Stop();
				_particle.gameObject.SetActive(value: false);
			}
		}

		private void Start()
		{
			CreateParticle();
		}

		private void CreateParticle()
		{
			_particleParent.DestroyAllChildren();
			_particleObj = null;
			_particle = null;
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(global::Sekai.MysekaiSiteType.festival_garden);
			if (masterMysekaiSite != null)
			{
				string text = "mysekai/site/field/" + masterMysekaiSite.assetbundleName;
				global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(text);
				string formatMessage;
				if (assetBundleLoader != null)
				{
					global::UnityEngine.GameObject gameObject = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(ParticleName);
					if (!(gameObject == null))
					{
						_particleObj = global::UnityEngine.Object.Instantiate(gameObject, transform, worldPositionStays: true);
						_particle = _particleObj.GetComponentInChildren<global::Coffee.UIExtensions.UIParticle>();
						_particle.gameObject.SetActive(value: false);
						_particleObj.transform.localPosition = global::UnityEngine.Vector3.zero;
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(assetBundleLoader);
						return;
					}
					formatMessage = "パーティクルが取得できません assetBundleName = " + text + " particleName = " + ParticleName;
				}
				else
				{
					formatMessage = "アセットバンドルが取得できません assetBundleName = " + text;
				}
				global::CP.LogUtility.LogError(formatMessage);
			}
			else
			{
				global::CP.LogUtility.LogError($"マスタが取得できません siteType = {(global::Sekai.MysekaiSiteType.festival_garden)}");
			}
		}

		private void OnDestroy()
		{
			if (_particleObj != null)
			{
				global::UnityEngine.Object.Destroy(_particleObj);
				_particleObj = null;
				_particle = null;
			}
		}
	}
}
