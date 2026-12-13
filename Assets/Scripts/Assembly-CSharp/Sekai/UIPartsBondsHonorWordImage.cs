using System;
using System.Collections;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsBondsHonorWordImage : global::UnityEngine.MonoBehaviour
	{
		private enum Mode
		{
			BondsHonorWord,
			HonorWord,
			HonorBackground
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform contentRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage wordImage;

		private global::System.Collections.IEnumerator loadHandle;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameImage;

		public MasterBondsHonorWord bondsHonorWord;

		public global::Sekai.ApiData.MasterHonorWord honorWord;

		public global::Sekai.ApiData.MasterHonorBackground honorBackground;

		private int rarity;

		private Mode mode;

		public HonorUtility.HonorGroupData GroupData { get; private set; }

		public void Setup(MasterBondsHonorWord bondsHonorWord, HonorSlot honorSlot, int rarity)
		{
			this.rarity = rarity;
			mode = Mode.BondsHonorWord;
			this.bondsHonorWord = bondsHonorWord;
			gameObject.SetActive(value: false);
			SetSlot(honorSlot);
			SetScale(UIPartsHonorImage.Size.L);
			KillIfLoading();
			loadHandle = LoadAsync();
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loadHandle);
		}

		public void Setup(global::Sekai.ApiData.MasterHonorWord honorWord, HonorSlot honorSlot, int rarity)
		{
			this.rarity = rarity;
			mode = Mode.HonorWord;
			this.honorWord = honorWord;
			gameObject.SetActive(value: false);
			SetSlot(honorSlot);
			SetScale(UIPartsHonorImage.Size.L);
			KillIfLoading();
			loadHandle = LoadHonorWordAsync();
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loadHandle);
		}

		public void Setup(global::Sekai.ApiData.MasterHonorBackground honorBackground, HonorSlot honorSlot)
		{
			mode = Mode.HonorBackground;
			this.honorBackground = honorBackground;
			gameObject.SetActive(value: false);
			SetSlot(honorSlot);
			SetScale(UIPartsHonorImage.Size.L);
			KillIfLoading();
			loadHandle = LoadHonorBackgroundAsync(honorSlot);
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loadHandle);
		}

		public void KillIfLoading()
		{
			if (loadHandle != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StopCoroutine(loadHandle);
			}
			loadHandle = null;
		}

		public void SetSlot(HonorSlot slotType)
		{
			contentRect.sizeDelta = HonorUtility.GetSlotSize(slotType);
			frameImage.SpriteName = HonorUtility.GetFrameSpriteName(HonorRarity.low, slotType);
		}

		public void SetScale(UIPartsHonorImage.Size sizeType)
		{
			global::UnityEngine.Transform transform = base.transform;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float scaleFactorValue = HonorUtility.GetScaleFactorValue(sizeType);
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

		private global::System.Collections.IEnumerator LoadAsync()
		{
			AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(AssetBundleNames.GetBondsHonorWordAssetBundleName(bondsHonorWord.assetbundleName, rarity), null);
			if (loader != null)
			{
				try
				{
					yield return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loader.WaitForLoadedAssetBundle());
					AssetBundleResource assetBundleResource = loader.AssetBundleResource;
					if (assetBundleResource != null)
					{
						string[] allAssetNames = assetBundleResource.Bundle.GetAllAssetNames();
						if (this is null)
						{
							throw new global::System.NullReferenceException();
						}
						AssetBundleResource assetBundleResource2 = loader.AssetBundleResource;
						if (assetBundleResource2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (allAssetNames.Length == 0)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.AssetBundle bundle = assetBundleResource2.Bundle;
						if (bundle is null)
						{
							throw new global::System.NullReferenceException();
						}
						wordImage.texture = bundle.LoadAsset<global::UnityEngine.Texture>(allAssetNames[0]);
					}
				}
				finally
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(loader);
				}
				gameObject.SetActive(value: true);
				loadHandle = null;
			}
			else
			{
				gameObject.SetActive(value: true);
				loadHandle = null;
			}
		}

		private global::System.Collections.IEnumerator LoadHonorWordAsync()
		{
			AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(AssetBundleNames.GetHonorWordAssetBundleName(honorWord.assetbundleName, rarity), null);
			if (loader != null)
			{
				try
				{
					yield return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loader.WaitForLoadedAssetBundle());
					AssetBundleResource assetBundleResource = loader.AssetBundleResource;
					if (assetBundleResource != null)
					{
						string[] allAssetNames = assetBundleResource.Bundle.GetAllAssetNames();
						if (this is null)
						{
							throw new global::System.NullReferenceException();
						}
						AssetBundleResource assetBundleResource2 = loader.AssetBundleResource;
						if (assetBundleResource2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (allAssetNames.Length == 0)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.AssetBundle bundle = assetBundleResource2.Bundle;
						if (bundle is null)
						{
							throw new global::System.NullReferenceException();
						}
						wordImage.texture = bundle.LoadAsset<global::UnityEngine.Texture>(allAssetNames[0]);
					}
				}
				finally
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(loader);
				}
				gameObject.SetActive(value: true);
				loadHandle = null;
			}
			else
			{
				gameObject.SetActive(value: true);
				loadHandle = null;
			}
		}

		private global::System.Collections.IEnumerator LoadHonorBackgroundAsync(HonorSlot honorSlot)
		{
			string fileName = ((honorSlot != HonorSlot.main) ? "degree_sub.png" : "degree_main.png");
			AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(AssetBundleNames.GetHonorBackgroundAssetBundleName(honorBackground.assetbundleName), null);
			if (loader != null)
			{
				try
				{
					yield return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loader.WaitForLoadedAssetBundle());
					AssetBundleLoader assetBundleLoader = loader;
					if (assetBundleLoader.AssetBundleResource != null)
					{
						if (assetBundleLoader.ExistsAsset(fileName))
						{
							wordImage.texture = loader.LoadResource<global::UnityEngine.Texture>(fileName);
						}
						else
						{
							string[] allAssetNames = loader.AssetBundleResource.Bundle.GetAllAssetNames();
							if (this is null)
							{
								throw new global::System.NullReferenceException();
							}
							AssetBundleResource assetBundleResource = loader.AssetBundleResource;
							if (assetBundleResource == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (allAssetNames.Length == 0)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.AssetBundle bundle = assetBundleResource.Bundle;
							if (bundle is null)
							{
								throw new global::System.NullReferenceException();
							}
							wordImage.texture = bundle.LoadAsset<global::UnityEngine.Texture>(allAssetNames[0]);
						}
					}
				}
				finally
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(loader);
				}
				gameObject.SetActive(value: true);
				loadHandle = null;
			}
			else
			{
				gameObject.SetActive(value: true);
				loadHandle = null;
			}
		}

		public void ChangeRarity(int rarity)
		{
			if (mode != Mode.HonorBackground)
			{
				this.rarity = rarity;
				KillIfLoading();
				loadHandle = ((mode != Mode.HonorWord) ? LoadAsync() : LoadHonorWordAsync());
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loadHandle);
			}
		}
	}
}
