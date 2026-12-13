using System;
using System.Collections;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.RankLive
{
	public class UIPartsRankLiveHonorImage : global::UnityEngine.MonoBehaviour, global::Sekai.IUIPartsHonor
	{
		private const string CORE_IMAGE_MAIN = "degree_main.png";

		private const string CORE_IMAGE_SUB = "degree_sub.png";

		private const string CORE_TIER_IMAGE_MAIN = "main.png";

		private const string CORE_TIER_IMAGE_SUB = "sub.png";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage coreImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameSprite;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage mainTierImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage subTierImage;

		private global::Sekai.MasterHonor cachedMasterHonor;

		private bool enable = true;

		private global::Sekai.UIPartsHonorImage.Size imageSize;

		private global::System.Collections.IEnumerator loadSlotHandle;

		public bool IsLoading => loadSlotHandle != null;

		public global::UnityEngine.Vector2 SizeDelta => (transform as global::UnityEngine.RectTransform).sizeDelta;

		public global::Sekai.MasterHonor CachedMasterHonor => cachedMasterHonor;

		public int Id => cachedMasterHonor?.id ?? 0;

		public global::UnityEngine.GameObject Obj => gameObject;

		public global::Sekai.HonorType Type => global::Sekai.HonorType.normal;

		public bool Enabled
		{
			get
			{
				return enable;
			}
			set
			{
				enable = value;
				if (!(coreImage == null))
				{
					bool flag = enable;
					global::Sekai.UI.CustomRawImage customRawImage = coreImage;
					if (flag)
					{
						customRawImage.color = global::Sekai.ColorUtility.WHITE_ALPHA_1;
						frameSprite.color = global::Sekai.ColorUtility.WHITE_ALPHA_1;
						mainTierImage.color = global::Sekai.ColorUtility.WHITE_ALPHA_1;
						subTierImage.color = global::Sekai.ColorUtility.WHITE_ALPHA_1;
					}
					else
					{
						customRawImage.color = global::Sekai.HonorUtility.COLOR_DISABLE;
						frameSprite.color = global::Sekai.HonorUtility.COLOR_DISABLE;
						mainTierImage.color = global::Sekai.HonorUtility.COLOR_DISABLE;
						subTierImage.color = global::Sekai.HonorUtility.COLOR_DISABLE;
					}
				}
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(global::Sekai.MasterHonor masterHonor, global::Sekai.MasterRankMatchTier masterTier, global::Sekai.HonorSlot slotType, global::Sekai.UIPartsHonorImage.Size size = global::Sekai.UIPartsHonorImage.Size.L)
		{
			try
			{
				gameObject.SetActive(value: false);
				cachedMasterHonor = masterHonor;
				imageSize = size;
				SetSlot(slotType);
				SetScale(imageSize);
				if (masterHonor != null)
				{
					KillIfLoading();
					loadSlotHandle = LoadAsync(null, slotType);
					global::UnityEngine.Coroutine coroutine = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loadSlotHandle);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void KillIfLoading()
		{
			if (loadSlotHandle != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StopCoroutine(loadSlotHandle);
			}
			loadSlotHandle = null;
		}

		public void SetSlot(global::Sekai.HonorSlot slotType)
		{
			(transform as global::UnityEngine.RectTransform).sizeDelta = global::Sekai.HonorUtility.GetSlotSize(slotType);
			global::Sekai.MasterHonor masterHonor = cachedMasterHonor;
			frameSprite.SpriteName = global::Sekai.HonorUtility.GetFrameSpriteName(masterHonor.Rarity.Value, slotType);
		}

		public void SetScale(global::Sekai.UIPartsHonorImage.Size size)
		{
			global::UnityEngine.Transform transform = base.transform;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float scaleFactorValue = global::Sekai.HonorUtility.GetScaleFactorValue(size);
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = x * scaleFactorValue,
				y = y * scaleFactorValue,
				z = z * scaleFactorValue
			};
		}

		public void Release()
		{
			KillIfLoading();
			UnityEngine.Object.Destroy(gameObject);
		}

		public void SetActive(bool acitve)
		{
			if (gameObject.activeSelf != acitve)
			{
				gameObject.SetActive(acitve);
			}
		}

		private global::System.Collections.IEnumerator LoadAsync(global::Sekai.MasterRankMatchTier masterTier, global::Sekai.HonorSlot slotType)
		{
			UIPartsRankLiveHonorImage uIPartsRankLiveHonorImage = this;
			string rankLiveHonorBundleName = global::Sekai.AssetBundleNames.GetRankLiveHonorBundleName(uIPartsRankLiveHonorImage.cachedMasterHonor.assetbundleName);
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(rankLiveHonorBundleName);
			if (!(uIPartsRankLiveHonorImage.coreImage == null))
			{
				global::Sekai.MasterHonorGroup masterHonorGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorGroup(uIPartsRankLiveHonorImage.cachedMasterHonor.groupId);
				global::Sekai.AssetBundleLoader assetBundleLoader2;
				if (string.IsNullOrEmpty(masterHonorGroup.backgroundAssetbundleName))
				{
					assetBundleLoader2 = null;
				}
				else
				{
					string rankLiveHonorBundleName2 = global::Sekai.AssetBundleNames.GetRankLiveHonorBundleName(masterHonorGroup.backgroundAssetbundleName);
					assetBundleLoader2 = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(rankLiveHonorBundleName2);
				}
				string text = ((slotType != global::Sekai.HonorSlot.main) ? "degree_sub.png" : "degree_main.png");
				string text2 = ((slotType != global::Sekai.HonorSlot.main) ? "sub.png" : "main.png");
				uIPartsRankLiveHonorImage.mainTierImage.gameObject.SetActive(slotType == global::Sekai.HonorSlot.main);
				uIPartsRankLiveHonorImage.subTierImage.gameObject.SetActive(slotType != global::Sekai.HonorSlot.main);
				bool flag = string.IsNullOrEmpty(masterHonorGroup.backgroundAssetbundleName);
				uIPartsRankLiveHonorImage.coreImage.texture = ((!flag) ? assetBundleLoader2.LoadResource<global::UnityEngine.Texture>(text) : assetBundleLoader.LoadResource<global::UnityEngine.Texture>(text));
				((!uIPartsRankLiveHonorImage.mainTierImage.gameObject.activeSelf) ? uIPartsRankLiveHonorImage.subTierImage : uIPartsRankLiveHonorImage.mainTierImage).texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture>(text2);
				global::Sekai.MasterHonor masterHonor = uIPartsRankLiveHonorImage.cachedMasterHonor;
				uIPartsRankLiveHonorImage.frameSprite.SpriteName = global::Sekai.HonorUtility.GetFrameSpriteName(masterHonor.Rarity.Value, slotType);
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(assetBundleLoader);
				if (assetBundleLoader2 != null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(assetBundleLoader2);
				}
				uIPartsRankLiveHonorImage.gameObject.SetActive(value: true);
				uIPartsRankLiveHonorImage.loadSlotHandle = null;
			}
			yield break;
		}
	}
}
