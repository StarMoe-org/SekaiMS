using System;
using System.Collections;
using Beebyte.Obfuscator;
using CP;
using CP.Extensions;
using Sekai.ApiData;
using Sekai.Honor;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsHonorImage : global::UnityEngine.MonoBehaviour, IUIPartsHonor
	{
		public enum Size
		{
			S,
			M,
			L,
			LL,
			Manual
		}

		private const int EFFECT_BASE_ORDER_IN_LAYER = 200;

		private const string CORE_IMAGE_MAIN = "degree_main.png";

		private const string CORE_IMAGE_SUB = "degree_sub.png";

		private const string CORE_IMAGE_SCROLL = "scroll.png";

		private const string RANK_IMAGE_MAIN = "rank_main.png";

		private const string RANK_IMAGE_SUB = "rank_sub.png";

		private const string EFFECT_MAIN = "effect_main.prefab";

		private const string EFFECT_SUB = "effect_sub.prefab";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage coreImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage wordImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameSprite;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage rankImage;

		[global::UnityEngine.SerializeField]
		private UIPartsHonorLevel levelView;

		[global::UnityEngine.SerializeField]
		private UIPartsHonorMedal _medalView;

		[global::UnityEngine.SerializeField]
		private UIPartsUniqueHonorLevel _uniqueLevelView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Honor.UIPartsLiveMasterHonorLevel _liveMasterLevel;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _liveMasterLevelMainPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _liveMasterLevelSubPosition;

		private global::UnityEngine.GameObject effectObject;

		private MasterHonor masterData;

		private int level;

		private int _clearCount;

		private bool enable = true;

		private Size imageSize;

		private HonorCustomize _customize;

		private global::Sekai.Honor.UIPartsHonorImageViewModel _viewModel;

		private global::System.Collections.IEnumerator loadSlotHandle;

		public bool IsLoading => loadSlotHandle != null;

		public global::UnityEngine.Vector2 SizeDelta => (transform as global::UnityEngine.RectTransform).sizeDelta;

		public MasterHonor MasterData => masterData;

		public int Id => masterData?.id ?? 0;

		public global::UnityEngine.GameObject Obj => gameObject;

		public HonorType Type => HonorType.normal;

		public bool Enabled
		{
			get
			{
				return enable;
			}
			set
			{
				enable = value;
				if (coreImage == null)
				{
					return;
				}
				bool flag = enable;
				global::Sekai.UI.CustomRawImage customRawImage = coreImage;
				UIPartsHonorMedal medalView;
				float a;
				float b;
				float g;
				float r;
				if (flag)
				{
					customRawImage.color = ColorUtility.WHITE_ALPHA_1;
					frameSprite.color = ColorUtility.WHITE_ALPHA_1;
					levelView.Color = ColorUtility.WHITE_ALPHA_1;
					_liveMasterLevel.SetColor(ColorUtility.WHITE_ALPHA_1);
					if (wordImage != null)
					{
						wordImage.color = ColorUtility.WHITE_ALPHA_1;
					}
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
					customRawImage.color = HonorUtility.COLOR_DISABLE;
					frameSprite.color = HonorUtility.COLOR_DISABLE;
					levelView.Color = HonorUtility.COLOR_DISABLE;
					_liveMasterLevel.SetColor(HonorUtility.COLOR_DISABLE);
					if (wordImage != null)
					{
						wordImage.color = HonorUtility.COLOR_DISABLE;
					}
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
		public void Refresh(MasterHonor master, int level, int clearCount, HonorSlot slotType, Size size = Size.L, bool emitEffect = true, HonorCustomize customize = default(HonorCustomize))
		{
			try
			{
				if (master != null)
				{
					_viewModel = new global::Sekai.Honor.UIPartsHonorImageViewModel(master, (uint)level);
				}
				_customize = customize;
				this.level = level;
				_clearCount = clearCount;
				gameObject.SetActive(value: false);
				masterData = master;
				imageSize = size;
				SetSlot(slotType);
				SetScale(imageSize);
				_liveMasterLevel.Initialize();
				if (master != null)
				{
					KillIfLoading();
					loadSlotHandle = LoadAsync(_viewModel.GetAssetBundleName(), _viewModel.MasterHonorAssetBundleName, _viewModel.GetMasterHonorGroupType(), slotType, emitEffect);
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
			_viewModel?.KillIfLoading();
		}

		public void SetSlot(HonorSlot slotType)
		{
			(transform as global::UnityEngine.RectTransform).sizeDelta = HonorUtility.GetSlotSize(slotType);
			if (_medalView != null)
			{
				_medalView.SetSlot(slotType);
			}
			if (masterData.IsLiveMasterHonor())
			{
				global::Sekai.Honor.UIPartsLiveMasterHonorLevel liveMasterLevel = _liveMasterLevel;
				global::UnityEngine.RectTransform parent = ((slotType != HonorSlot.main) ? _liveMasterLevelSubPosition : _liveMasterLevelMainPosition);
				liveMasterLevel.transform.SetParent(parent, worldPositionStays: false);
				_liveMasterLevel.transform.localPosition = global::UnityEngine.Vector3.zero;
			}
		}

		public void SetScale(Size size)
		{
			global::UnityEngine.Transform transform = base.transform;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float scaleFactorValue = HonorUtility.GetScaleFactorValue(size);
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
			_viewModel.UnloadAssetBundle();
			UnityEngine.Object.Destroy(gameObject);
		}

		public void SetActive(bool active)
		{
			if (gameObject.activeSelf != active)
			{
				gameObject.SetActive(active);
			}
		}

		private global::System.Collections.IEnumerator LoadAsync(string honorAssetBundleName, string honorRankAssetBundleName, string honorType, HonorSlot slotType, bool emitEffect)
		{
			string abName = GetCoreImageAssetBundleName(honorAssetBundleName, honorType);
			string fallbackAbName = AssetBundleNames.GetHonorBundleName(honorAssetBundleName);
			AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(abName, null);
			yield return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loader.WaitForLoadedAssetBundle());
			if (loader.AssetBundleResource == null && abName != fallbackAbName)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(loader);
				loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(fallbackAbName, null);
				yield return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loader.WaitForLoadedAssetBundle());
			}
			if (coreImage == null)
			{
				yield break;
			}
			effectObject = null;
			global::UnityEngine.GameObject effectPrefab = null;
			string text;
			if (slotType == HonorSlot.main)
			{
				coreImage.texture = loader.LoadResource<global::UnityEngine.Texture>("degree_main.png");
				if (emitEffect && loader.ExistsAsset("effect_main.prefab"))
				{
					text = "effect_main.prefab";
					effectPrefab = loader.LoadResource<global::UnityEngine.GameObject>(text);
				}
			}
			else if ((uint)slotType >> 1 << 1 == 2)
			{
				coreImage.texture = loader.LoadResource<global::UnityEngine.Texture>("degree_sub.png");
				if (emitEffect && loader.ExistsAsset("effect_sub.prefab"))
				{
					text = "effect_sub.prefab";
					effectPrefab = loader.LoadResource<global::UnityEngine.GameObject>(text);
				}
			}
			IL_0ec5:
			yield return _viewModel.LoadAssetBundle();
			SetHonorFrame(slotType);
			yield return LoadWordAsync(honorType, slotType);
			if (!honorRankAssetBundleName.IsNullOrEmpty() && honorType == "event")
			{
				string honorBundleName = AssetBundleNames.GetHonorBundleName(honorRankAssetBundleName);
				AssetBundleLoader honorRankLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(honorBundleName, null);
				yield return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(honorRankLoader.WaitForLoadedAssetBundle());
				if (!global::CP.GameObjectUtility.IsNull(rankImage))
				{
					HonorUtility.UpdateRankView(ref rankImage, honorRankLoader, slotType);
				}
			}
			else
			{
				rankImage.gameObject.gameObject.SetActive(value: false);
			}
			if (this == null)
			{
				yield break;
			}
			SetupLevelView(masterData, honorType, slotType, loader, emitEffect);
			yield return LoadMedalAsync(masterData);
			if (effectPrefab != null)
			{
				effectObject = global::CP.GameObjectUtility.Instantiate(effectPrefab, transform);
				global::UnityEngine.Canvas componentInParent = GetComponentInParent<global::UnityEngine.Canvas>();
				if (componentInParent != null)
				{
					global::UnityEngine.ParticleSystem[] componentsInChildren = effectObject.GetComponentsInChildren<global::UnityEngine.ParticleSystem>(includeInactive: true);
					if (componentsInChildren != null)
					{
						float scaleFactorValue = HonorUtility.GetScaleFactorValue(imageSize);
						if (componentsInChildren.Length >= 1)
						{
							long num = 0L;
							int num2 = 0;
							while (true)
							{
								global::UnityEngine.ParticleSystem particleSystem = componentsInChildren[(nint)num];
								global::UnityEngine.ParticleSystemRenderer component = particleSystem.GetComponent<global::UnityEngine.ParticleSystemRenderer>();
								component.sortingOrder = component.sortingOrder + componentInParent.sortingOrder + -200;
								global::UnityEngine.ParticleSystem.ShapeModule shape = particleSystem.shape;
								global::UnityEngine.Vector3 scale = particleSystem.shape.scale;
								shape.scale = new global::UnityEngine.Vector3
								{
									x = scaleFactorValue * scale.x,
									y = scaleFactorValue * scale.y,
									z = scaleFactorValue * scale.z
								};
								shape.radius = scaleFactorValue * shape.radius;
								global::UnityEngine.Vector3 position = shape.position;
								shape.position = new global::UnityEngine.Vector3
								{
									x = scaleFactorValue * position.x,
									y = scaleFactorValue * position.y,
									z = scaleFactorValue * position.z
								};
								global::UnityEngine.ParticleSystem.MainModule main = particleSystem.main;
								global::UnityEngine.ParticleSystemCurveMode mode = main.startSize.mode;
								if ((uint)mode <= 3u)
								{
									switch (mode)
									{
									case global::UnityEngine.ParticleSystemCurveMode.TwoConstants:
										main.startSize = new global::UnityEngine.ParticleSystem.MinMaxCurve(scaleFactorValue * main.startSize.constantMin, scaleFactorValue * main.startSize.constantMax);
										break;
									case global::UnityEngine.ParticleSystemCurveMode.TwoCurves:
										main.startSize = new global::UnityEngine.ParticleSystem.MinMaxCurve(scaleFactorValue * main.startSize.curveMultiplier, main.startSize.curveMin, main.startSize.curveMax);
										break;
									case global::UnityEngine.ParticleSystemCurveMode.Curve:
										main.startSize = new global::UnityEngine.ParticleSystem.MinMaxCurve(scaleFactorValue * main.startSize.curveMultiplier, main.startSize.curve);
										break;
									default:
										main.startSize = new global::UnityEngine.ParticleSystem.MinMaxCurve(scaleFactorValue * main.startSize.constant);
										break;
									}
								}
								if (num2 + 1 >= componentsInChildren.Length)
								{
									break;
								}
								num++;
								num2++;
							}
						}
					}
					global::UnityEngine.SpriteMask[] componentsInChildren2 = effectObject.GetComponentsInChildren<global::UnityEngine.SpriteMask>(includeInactive: true);
					if (componentsInChildren2 != null && componentsInChildren2.Length >= 1)
					{
						long num3 = 0L;
						int num4 = 0;
						while (true)
						{
							global::UnityEngine.SpriteMask spriteMask = componentsInChildren2[(nint)num3];
							spriteMask.frontSortingOrder = spriteMask.frontSortingOrder + componentInParent.sortingOrder + -200;
							spriteMask.backSortingOrder = spriteMask.backSortingOrder + componentInParent.sortingOrder + -200;
							spriteMask.sortingOrder = spriteMask.sortingOrder + componentInParent.sortingOrder + -200;
							if (num4 + 1 >= componentsInChildren2.Length)
							{
								break;
							}
							num3++;
							num4++;
						}
					}
				}
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(loader);
			_viewModel.UnloadAssetBundle();
			gameObject.SetActive(value: true);
			loadSlotHandle = null;
			yield break;
			effectPrefab = loader.LoadResource<global::UnityEngine.GameObject>(text);
			goto IL_0ec5;
		}

		private string GetCoreImageAssetBundleName(string honorAssetBundleName, string honorType)
		{
			if (honorType == "character")
			{
				global::Sekai.ApiData.MasterHonorBackground masterHonorBackground;
				if (_customize.HasBackground)
				{
					masterHonorBackground = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorBackground(_customize.BackgroundId);
					if (masterHonorBackground != null)
					{
						return AssetBundleNames.GetHonorBackgroundAssetBundleName(masterHonorBackground.assetbundleName);
					}
				}
				global::Sekai.ApiData.MasterHonorBackground[] array = HonorUtility.FindMasterHonorBackgrounds(masterData.groupId);
				if (array.Length == 0)
				{
					return AssetBundleNames.GetHonorBundleName(honorAssetBundleName);
				}
				masterHonorBackground = array[0];
				if (masterHonorBackground != null)
				{
					return AssetBundleNames.GetHonorBackgroundAssetBundleName(masterHonorBackground.assetbundleName);
				}
				return AssetBundleNames.GetHonorBundleName(honorAssetBundleName);
			}
			return AssetBundleNames.GetHonorBundleName(honorAssetBundleName);
		}

		private global::System.Collections.IEnumerator LoadWordAsync(string honorType, HonorSlot slotType)
		{
			if (wordImage == null)
			{
				yield break;
			}
			if (!(honorType != "character") && slotType == HonorSlot.main)
			{
				global::Sekai.ApiData.MasterHonorWord masterHonorWord;
				if (_customize.HasWord)
				{
					masterHonorWord = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorWord(_customize.WordId);
				}
				else
				{
					global::Sekai.ApiData.MasterHonorWord[] array = HonorUtility.FindMasterHonorWords(masterData.groupId);
					if (array.Length == 0)
					{
						goto IL_03bc;
					}
					masterHonorWord = array[0];
				}
				if (masterHonorWord == null)
				{
					goto IL_03bc;
				}
				string bundleName = AssetBundleNames.GetHonorWordAssetBundleName(masterHonorWord.assetbundleName, (int)(_viewModel.GetHonorRarity() + 1));
				AssetBundleLoader wordLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(bundleName, null);
				if (wordLoader != null)
				{
					try
					{
						yield return global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(wordLoader.WaitForLoadedAssetBundle());
						if (!(wordImage == null))
						{
							AssetBundleResource assetBundleResource = wordLoader.AssetBundleResource;
							if (assetBundleResource != null)
							{
								string[] allAssetNames = assetBundleResource.Bundle.GetAllAssetNames();
								int num = allAssetNames.Length;
								global::Sekai.UI.CustomRawImage customRawImage = wordImage;
								if (num != 0)
								{
									AssetBundleResource assetBundleResource2 = wordLoader.AssetBundleResource;
									if (assetBundleResource2 == null)
									{
										throw new global::System.NullReferenceException();
									}
									if (num == 0)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									global::UnityEngine.AssetBundle bundle = assetBundleResource2.Bundle;
									if (bundle is null)
									{
										throw new global::System.NullReferenceException();
									}
									customRawImage.texture = bundle.LoadAsset<global::UnityEngine.Texture>(allAssetNames[0]);
									wordImage.SetNativeSize();
									wordImage.gameObject.SetActive(value: true);
								}
								else
								{
									customRawImage.gameObject.SetActive(value: false);
								}
							}
							else
							{
								wordImage.gameObject.SetActive(value: false);
							}
						}
						yield break;
					}
					finally
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeWaitOfFrame(wordLoader);
					}
				}
				wordImage.gameObject.SetActive(value: false);
				yield break;
			}
			wordImage.gameObject.SetActive(value: false);
			yield break;
			IL_03bc:
			wordImage.gameObject.SetActive(value: false);
		}

		private void SetHonorFrame(HonorSlot slotType)
		{
			if (_viewModel.EnableDedicatedFrame())
			{
				global::Sekai.Honor.UIPartsHonorImageViewModel viewModel = _viewModel;
				AssetBundleLoader frameLoader = viewModel.FrameLoader;
				if (frameLoader != null)
				{
					frameSprite.sprite = frameLoader.LoadResource<global::UnityEngine.Sprite>(HonorUtility.GetFrameSpriteName(viewModel.GetHonorRarity(), slotType));
				}
				else
				{
					global::CP.LogUtility.LogError("Honor frame loader is null. Frame name: " + viewModel.GetMasterHonorGroup().frameName);
				}
			}
			else
			{
				global::Sekai.Honor.UIPartsHonorImageViewModel viewModel2 = _viewModel;
				frameSprite.SpriteName = HonorUtility.GetFrameSpriteName(viewModel2.GetHonorRarity(), slotType);
			}
		}

		private void SetupLevelView(MasterHonor masterHonor, string honorType, HonorSlot slotType, AssetBundleLoader assetBundleLoader, bool emitEffect)
		{
			_uniqueLevelView.gameObject.SetActive(value: false);
			if (masterHonor == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (honorType == "birthday")
			{
				levelView.gameObject.SetActive(value: false);
				global::Sekai.Honor.UIPartsHonorImageViewModel viewModel = _viewModel;
				AssetBundleLoader frameLoader = viewModel.FrameLoader;
				if (frameLoader != null)
				{
					global::UnityEngine.Texture texture = frameLoader.LoadResource<global::UnityEngine.Texture>(HonorUtility.GetUniqueLevelTextureName(viewModel.GetHonorRarity()));
					_uniqueLevelView.SetTexture(texture);
					_uniqueLevelView.SetValue(level);
					_uniqueLevelView.gameObject.SetActive(value: true);
				}
				else
				{
					global::CP.LogUtility.LogError("Honor frame loader is null. Frame name: " + viewModel.GetMasterHonorGroup().frameName);
				}
				return;
			}
			global::Sekai.Honor.UIPartsLiveMasterHonorLevel liveMasterLevel;
			bool active;
			if (masterHonor.ExistsLevels && (honorType == null || !(honorType == "event")))
			{
				bool flag = masterHonor.IsLiveMasterHonor();
				global::UnityEngine.GameObject gameObject = levelView.gameObject;
				if (!flag)
				{
					gameObject.SetActive(value: true);
					levelView.SetValue(level);
					return;
				}
				gameObject.SetActive(value: false);
				if (assetBundleLoader.ExistsAsset("scroll.png"))
				{
					global::UnityEngine.Texture scrollTexture = assetBundleLoader.LoadResource<global::UnityEngine.Texture>("scroll.png");
					_liveMasterLevel.SetScrollTexture(scrollTexture);
				}
				_liveMasterLevel.Setup((uint)level, _clearCount, slotType, emitLusterEffect: false);
				liveMasterLevel = _liveMasterLevel;
				active = true;
			}
			else
			{
				levelView.gameObject.SetActive(value: false);
				liveMasterLevel = _liveMasterLevel;
				active = false;
			}
			liveMasterLevel.SetActive(active);
		}

		private global::System.Collections.IEnumerator LoadMedalAsync(MasterHonor masterHonor)
		{
			UIPartsHonorImage uIPartsHonorImage = this;
			if (!(uIPartsHonorImage._medalView == null))
			{
				if (masterHonor != null && masterHonor.ExistsLevels && uIPartsHonorImage._viewModel.IsMedalDisplayed())
				{
					yield return uIPartsHonorImage._medalView.LoadAsync(uIPartsHonorImage.level);
				}
				else
				{
					uIPartsHonorImage._medalView.Active = false;
				}
			}
		}
	}
}
