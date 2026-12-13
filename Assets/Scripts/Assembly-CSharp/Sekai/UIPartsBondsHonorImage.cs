using System;
using System.Collections;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UIPartsBondsHonorImage : global::UnityEngine.MonoBehaviour, IUIPartsHonor
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage leftBgImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage rightBgImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage leftCharaIconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage rightCharaIconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage wordImage;

		[global::UnityEngine.SerializeField]
		private UIPartsHonorLevel levelView;

		[global::UnityEngine.SerializeField]
		private UIPartsHonorMedal _medalView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage patternImage;

		[global::UnityEngine.SerializeField]
		private float subSlotCharaScaleFactor = 0.77f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Mask[] subSlotMasks;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 mainSlotCharacterIconAnchoredPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 subSlotCharacterIconAnchoredPosition;

		private global::System.Collections.IEnumerator loadHandle;

		private global::System.Collections.IEnumerator medalLoadHandle;

		private HonorSlot slotType;

		public MasterBondsHonor MasterData { get; private set; }

		public global::UnityEngine.GameObject Obj => gameObject;

		public int Id => MasterData?.id ?? 0;

		public HonorType Type => HonorType.bonds;

		public bool IsLoading => loadHandle != null;

		public global::UnityEngine.Vector2 SizeDelta => (transform as global::UnityEngine.RectTransform).sizeDelta;

		public int WordId { get; private set; }

		public HonorViewType ViewType { get; private set; }

		public bool Enabled
		{
			get
			{
				return enabled;
			}
			set
			{
				enabled = value;
				bool flag = enabled;
				global::Sekai.UI.CustomImage customImage = frameImage;
				UIPartsHonorMedal medalView;
				float a;
				float b;
				float g;
				float r;
				if (flag)
				{
					customImage.color = ColorUtility.WHITE_ALPHA_1;
					levelView.Color = ColorUtility.WHITE_ALPHA_1;
					if (!(_medalView != null))
					{
						return;
					}
					medalView = _medalView;
					a = ColorUtility.WHITE_ALPHA_1.a;
					b = ColorUtility.WHITE_ALPHA_1.b;
					g = ColorUtility.WHITE_ALPHA_1.g;
					r = ColorUtility.WHITE_ALPHA_1.r;
				}
				else
				{
					customImage.color = HonorUtility.COLOR_DISABLE;
					levelView.Color = HonorUtility.COLOR_DISABLE;
					if (!(_medalView != null))
					{
						return;
					}
					medalView = _medalView;
					b = HonorUtility.COLOR_DISABLE.b;
					a = HonorUtility.COLOR_DISABLE.a;
					r = HonorUtility.COLOR_DISABLE.r;
					g = HonorUtility.COLOR_DISABLE.g;
				}
				medalView.Color = new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(MasterBondsHonor master, HonorViewType viewType, int wordId, int level, HonorSlot slotType, UIPartsHonorImage.Size size = UIPartsHonorImage.Size.L, bool emitEffect = false)
		{
			try
			{
				gameObject.SetActive(value: false);
				MasterData = master;
				WordId = wordId;
				ViewType = viewType;
				SetSlot(slotType);
				SetScale(size);
				if (MasterData != null)
				{
					KillIfLoading();
					loadHandle = LoadAsync(master, wordId, level, (viewType == HonorViewType.reverse) | (viewType == HonorViewType.reverse_unit_virtual_singer), viewType, emitEffect: false);
					global::UnityEngine.Coroutine coroutine = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loadHandle);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void KillIfLoading()
		{
			if (loadHandle != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StopCoroutine(loadHandle);
			}
			loadHandle = null;
			if (medalLoadHandle != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StopCoroutine(medalLoadHandle);
			}
			medalLoadHandle = null;
		}

		public void SetSlot(HonorSlot slotType)
		{
			global::UnityEngine.Vector2 slotSize = HonorUtility.GetSlotSize(slotType);
			(transform as global::UnityEngine.RectTransform).sizeDelta = slotSize;
			leftBgImage.rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = slotSize.x * 0.5f + 3f,
				y = slotSize.y
			};
			this.slotType = slotType;
			if (slotType == HonorSlot.main)
			{
				patternImage.SpriteName = "degree_bgTexture_main";
				leftCharaIconImage.rectTransform.localScale = global::UnityEngine.Vector3.one;
				rightCharaIconImage.rectTransform.localScale = global::UnityEngine.Vector3.one;
				leftCharaIconImage.rectTransform.anchoredPosition = mainSlotCharacterIconAnchoredPosition;
				global::UnityEngine.RectTransform rectTransform = rightCharaIconImage.rectTransform;
				global::UnityEngine.Vector2 vector = mainSlotCharacterIconAnchoredPosition;
				global::UnityEngine.Vector2 down = global::UnityEngine.Vector2.down;
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = down.x * vector.x,
					y = down.y * vector.y
				};
				wordImage.gameObject.SetActive(value: true);
			}
			else
			{
				global::Sekai.UI.CustomImage customImage = patternImage;
				if ((uint)slotType >> 1 << 1 == 2)
				{
					customImage.SpriteName = "degree_bgTexture_sub";
					global::UnityEngine.RectTransform rectTransform2 = leftCharaIconImage.rectTransform;
					float num = subSlotCharaScaleFactor;
					float y = global::UnityEngine.Vector3.one.y;
					float z = global::UnityEngine.Vector3.one.z;
					float x = global::UnityEngine.Vector3.one.x;
					rectTransform2.localScale = new global::UnityEngine.Vector3
					{
						x = num * x,
						y = num * y,
						z = num * z
					};
					global::UnityEngine.RectTransform rectTransform3 = rightCharaIconImage.rectTransform;
					float num2 = subSlotCharaScaleFactor;
					float y2 = global::UnityEngine.Vector3.one.y;
					float z2 = global::UnityEngine.Vector3.one.z;
					float x2 = global::UnityEngine.Vector3.one.x;
					rectTransform3.localScale = new global::UnityEngine.Vector3
					{
						x = num2 * x2,
						y = num2 * y2,
						z = num2 * z2
					};
					leftCharaIconImage.rectTransform.anchoredPosition = subSlotCharacterIconAnchoredPosition;
					rightCharaIconImage.rectTransform.anchoredPosition = subSlotCharacterIconAnchoredPosition;
					wordImage.gameObject.SetActive(value: false);
				}
				else
				{
					customImage.SpriteName = string.Empty;
				}
			}
			global::UnityEngine.UI.Mask[] array = subSlotMasks;
			int num3 = 4;
			long num4 = 4L;
			while (true)
			{
				int num5 = array.Length;
				if (num3 + -4 >= num5)
				{
					break;
				}
				if ((uint)(num3 + -4) >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)(num4 + -4L)].enabled = slotType != HonorSlot.main;
				global::UnityEngine.UI.Mask[] array2 = subSlotMasks;
				if ((uint)(num3 + -4) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)(num4 + -4L)].graphic.enabled = slotType != HonorSlot.main;
				array = subSlotMasks;
				num3++;
				num4++;
			}
			MasterBondsHonor masterBondsHonor = MasterData;
			frameImage.SpriteName = HonorUtility.GetFrameSpriteName(masterBondsHonor.Rarity, slotType);
			if (_medalView != null)
			{
				_medalView.SetSlot(slotType);
			}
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

		public void SetActive(bool acitve)
		{
			if (gameObject.activeSelf != acitve)
			{
				gameObject.SetActive(acitve);
			}
		}

		private global::System.Collections.IEnumerator LoadAsync(MasterBondsHonor masterHonor, int level, bool inverse, HonorViewType viewType, bool emitEffect)
		{
			yield return LoadAsync(masterHonor, 0, level, inverse, viewType, emitEffect: false);
		}

		private global::System.Collections.IEnumerator LoadAsync(MasterBondsHonor masterHonor, int wordId, int level, bool inverse, HonorViewType viewType, bool emitEffect)
		{
			bool flag = inverse;
			int gameCharacterUnitId = masterHonor.gameCharacterUnitId1;
			int gameCharacterUnitId2 = masterHonor.gameCharacterUnitId2;
			leftBgImage.color = CharacterUtility.GetCharacterUnitColor(flag ? gameCharacterUnitId2 : gameCharacterUnitId);
			rightBgImage.color = CharacterUtility.GetCharacterUnitColor(flag ? gameCharacterUnitId : gameCharacterUnitId2);
			int gameCharacterUnitId3;
			int gameCharacterUnitId4;
			if ((uint)(viewType + -1) > 1u)
			{
				int num = (flag ? gameCharacterUnitId2 : gameCharacterUnitId);
				gameCharacterUnitId3 = (flag ? gameCharacterUnitId : gameCharacterUnitId2);
				gameCharacterUnitId4 = num;
			}
			else
			{
				UnitType characterUnitType = CharacterUtility.GetCharacterUnitType(flag ? gameCharacterUnitId2 : gameCharacterUnitId);
				UnitType characterUnitType2 = CharacterUtility.GetCharacterUnitType(flag ? gameCharacterUnitId : gameCharacterUnitId2);
				gameCharacterUnitId4 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(flag ? gameCharacterUnitId2 : gameCharacterUnitId, (characterUnitType >= UnitType.theme_park) ? characterUnitType : ((characterUnitType2 >= UnitType.theme_park) ? characterUnitType2 : characterUnitType)).id;
				gameCharacterUnitId3 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(flag ? gameCharacterUnitId : gameCharacterUnitId2, (characterUnitType >= UnitType.theme_park) ? characterUnitType : characterUnitType2).id;
			}
			int loadCount = 1;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(BondsUtility.GetCharacterIconAssetBundleName(gameCharacterUnitId4), (AssetBundleLoader _loader) =>
			{
				if (_loader != null)
				{
					AssetBundleResource assetBundleResource = _loader.AssetBundleResource;
					if (assetBundleResource == null)
					{
						loadCount += -1;
						return;
					}
					string[] allAssetNames = assetBundleResource.Bundle.GetAllAssetNames();
					UIPartsBondsHonorImage uIPartsBondsHonorImage = this;
					if (uIPartsBondsHonorImage is null)
					{
						throw new global::System.NullReferenceException();
					}
					AssetBundleResource assetBundleResource2 = _loader.AssetBundleResource;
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
					uIPartsBondsHonorImage.leftCharaIconImage.texture = bundle.LoadAsset<global::UnityEngine.Texture>(allAssetNames[0]);
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(_loader);
				}
				loadCount += -1;
			});
			loadCount++;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(BondsUtility.GetCharacterIconAssetBundleName(gameCharacterUnitId3), (AssetBundleLoader _loader) =>
			{
				if (_loader != null)
				{
					AssetBundleResource assetBundleResource = _loader.AssetBundleResource;
					if (assetBundleResource == null)
					{
						loadCount += -1;
						return;
					}
					string[] allAssetNames = assetBundleResource.Bundle.GetAllAssetNames();
					UIPartsBondsHonorImage uIPartsBondsHonorImage = this;
					if (uIPartsBondsHonorImage is null)
					{
						throw new global::System.NullReferenceException();
					}
					AssetBundleResource assetBundleResource2 = _loader.AssetBundleResource;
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
					uIPartsBondsHonorImage.rightCharaIconImage.texture = bundle.LoadAsset<global::UnityEngine.Texture>(allAssetNames[0]);
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(_loader);
				}
				loadCount += -1;
			});
			int num2 = wordId;
			if (num2 > 0)
			{
				MasterBondsHonorWord masterHonorWord = BondsUtility.GetMasterHonorWord(num2);
				if (masterHonorWord != null)
				{
					loadCount++;
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(AssetBundleNames.GetBondsHonorWordAssetBundleName(masterHonorWord.assetbundleName, (int)(masterHonor.Rarity + 1)), (AssetBundleLoader _loader) =>
					{
						if (_loader != null)
						{
							AssetBundleResource assetBundleResource = _loader.AssetBundleResource;
							if (assetBundleResource == null)
							{
								loadCount += -1;
								return;
							}
							string[] allAssetNames = assetBundleResource.Bundle.GetAllAssetNames();
							UIPartsBondsHonorImage uIPartsBondsHonorImage = this;
							if (uIPartsBondsHonorImage is null)
							{
								throw new global::System.NullReferenceException();
							}
							AssetBundleResource assetBundleResource2 = _loader.AssetBundleResource;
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
							uIPartsBondsHonorImage.wordImage.texture = bundle.LoadAsset<global::UnityEngine.Texture>(allAssetNames[0]);
							wordImage.SetNativeSize();
							wordImage.gameObject.SetActive(slotType == HonorSlot.main);
							global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(_loader);
						}
						loadCount += -1;
					});
				}
				else
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "MasterBondsHonorWordがない. wordId:" + wordId);
				}
			}
			else
			{
				wordImage.gameObject.SetActive(value: false);
			}
			if (_medalView != null)
			{
				if (masterHonor.ExistLevels)
				{
					loadCount++;
					medalLoadHandle = LoadMedalAsync(level, () =>
					{
						loadCount += -1;
					});
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(medalLoadHandle);
				}
				else
				{
					_medalView.Active = false;
				}
			}
			while (loadCount > 0)
			{
				yield return null;
			}
			levelView.gameObject.SetActive(masterHonor.ExistLevels);
			if (masterHonor.ExistLevels)
			{
				levelView.SetValue(level);
			}
			gameObject.SetActive(value: true);
			loadHandle = null;
		}

		private global::System.Collections.IEnumerator LoadMedalAsync(int level, global::System.Action onCompleted)
		{
			yield return _medalView.LoadAsync(level);
			medalLoadHandle = null;
			onCompleted?.Invoke();
		}

		public void SetLeftImageSize(global::UnityEngine.Vector2 sizeDelta)
		{
			leftBgImage.rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeDelta.x * 0.5f + 3f,
				y = sizeDelta.y
			};
			wordImage.rectTransform.sizeDelta = sizeDelta;
		}

		public UIPartsBondsHonorImage()
		{
			mainSlotCharacterIconAnchoredPosition.x = 0f;
			mainSlotCharacterIconAnchoredPosition.y = -12f;
			subSlotCharacterIconAnchoredPosition.x = 1f;
			subSlotCharacterIconAnchoredPosition.y = 0f;
		}
	}
}
