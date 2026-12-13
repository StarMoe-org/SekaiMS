using System;
using System.Collections.Generic;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;

using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiMenuDialog : global::Sekai.SubWindowDialog
	{
		public class ViewData
		{
			public readonly bool ShouldEnableInventoryButton;

			public readonly bool ShouldEnableInfoButton;

			public global::System.Action OnChangeSite { get; }

			public bool IsMysekaiOwner { get; }

			public ViewData(global::System.Action onChangeSite, bool isMysekaiOwner = true, bool shouldEnableInventoryButton = true, bool shouldEnableInfoButton = true)
			{
				OnChangeSite = onChangeSite;
				IsMysekaiOwner = isMysekaiOwner;
				ShouldEnableInventoryButton = shouldEnableInventoryButton;
				ShouldEnableInfoButton = shouldEnableInfoButton;
			}
		}

		[global::UnityEngine.SerializeField]
		private MysekaiStaminaView _staminaView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _recoverStaminaButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _recoverStaminaLabel;

		[global::UnityEngine.SerializeField]
		private UIPartsMysekaiRankGauge _mysekaiRankGauge;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _chestButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _mysekaiInfoButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _mysekaiAvtarChangeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _transitionToTitleButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _exitMysekaiButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _photoShotButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _photoAlbumButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _crystalShopButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _whiteBlueprintSketchButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _exchangeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _mysekaiAvtarChangeButtonImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _photoAlbumButtonImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _exitMysekaiButtonImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _chestButtonImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _crystalShopButtonImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _whiteBlueprintSketchButtonImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _photoShotButtonImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _mysekaiInfoButtonImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _exchangeButtonImage;

		private ViewData _viewData;

		private global::Sekai.AssetBundleLoader _assetBundleLoader;

		private bool _isTransitionOutGame;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(ViewData viewData)
		{
			_viewData = viewData;
			_isTransitionOutGame = false;
			LoadAssetBundle();
			await HarvestUserDataManager.Instance.WaitHarvestSync();
			SetupAvatarChangeButton();
			SetupChestButton();
			SetupMysekaiInfoButton();
			SetupRecoverStaminaButton();
			SetupCrystalShopButton();
			SetupMysekaiPhotoShotButton();
			SetupMysekaiPhotoAlbumButton();
			SetupMysekaiWhiteBluePrintSketchButton();
			_exitMysekaiButton.enabled = true;
			SetupRawImage();
			SetupMysekaiRankGauge();
			UpdateStaminaGateView();
			_transitionToTitleButton.RemoveAllAndAddListener(TransitionToTitle);
			_exitMysekaiButton.RemoveAllAndAddListener(TransitionToOutGame);
			_exchangeButton.RemoveAllAndAddListener(OnClickExchangeButton);
			// SekaiMS: everything is owned and nothing is bought, so no crystal shop, memoria exchange or stamina recovery;
			// sketching copies fixtures in someone else's MySEKAI, and there are no visits.
			_crystalShopButton.gameObject.SetActive(value: false);
			_whiteBlueprintSketchButton.gameObject.SetActive(value: false);
			_transitionToTitleButton.gameObject.SetActive(value: false);
			_exchangeButton.gameObject.SetActive(value: false);
			_recoverStaminaButton.gameObject.SetActive(value: false);
			if (MysekaiTutorialManager.IsTutorial)
			{
				SetupTutorial();
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.Birthday))
			{
				SetupForBirthday();
			}
		}

		private void SetupAvatarChangeButton()
		{
			_mysekaiAvtarChangeButton.RemoveAllAndAddListener(OnClickAvtarChangeButton);
			_mysekaiAvtarChangeButton.enabled = true;
		}

		private void SetupChestButton()
		{
			_chestButton.gameObject.SetActive(value: true);
			ViewData viewData = _viewData;
			_chestButton.enabled = viewData.ShouldEnableInventoryButton;
			_chestButton.RemoveAllAndAddListener(OnClickChestButton);
		}

		private void LoadAssetBundle()
		{
			_assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui/mysekai_menu");
			if (_assetBundleLoader != null)
			{
				return;
			}
			throw new global::System.ArgumentNullException("AssetBundle:mysekai/ui/mysekai_menuのロードに失敗しました。");
		}

		private void SetupRawImage()
		{
			if (_assetBundleLoader != null)
			{
				global::System.Collections.Generic.Dictionary<string, global::System.Action<global::UnityEngine.Texture2D>> dictionary = new global::System.Collections.Generic.Dictionary<string, global::System.Action<global::UnityEngine.Texture2D>>();
				dictionary.Add(MysekaiMenuUtility.AvatarChangeTextureName, (global::UnityEngine.Texture2D tex) =>
				{
					_mysekaiAvtarChangeButtonImage.texture = tex;
				});
				dictionary.Add(MysekaiMenuUtility.AlbumTextureName, (global::UnityEngine.Texture2D tex) =>
				{
					_photoAlbumButtonImage.texture = tex;
				});
				dictionary.Add(MysekaiMenuUtility.HomeTextureName, (global::UnityEngine.Texture2D tex) =>
				{
					_exitMysekaiButtonImage.texture = tex;
				});
				dictionary.Add(MysekaiMenuUtility.ItemTextureName, (global::UnityEngine.Texture2D tex) =>
				{
					_chestButtonImage.texture = tex;
				});
				dictionary.Add(MysekaiMenuUtility.CrystalShopTextureName, (global::UnityEngine.Texture2D tex) =>
				{
					_crystalShopButtonImage.texture = tex;
				});
				dictionary.Add(MysekaiMenuUtility.SettingTextureName, (global::UnityEngine.Texture2D tex) =>
				{
					_mysekaiInfoButtonImage.texture = tex;
				});
				dictionary.Add(MysekaiMenuUtility.SketchTextureName, (global::UnityEngine.Texture2D tex) =>
				{
					_whiteBlueprintSketchButtonImage.texture = tex;
				});
				dictionary.Add(MysekaiMenuUtility.PhotoTextureName, (global::UnityEngine.Texture2D tex) =>
				{
					_photoShotButtonImage.texture = tex;
				});
				dictionary.Add(MysekaiMenuUtility.ExchangeTextureName, (global::UnityEngine.Texture2D tex) =>
				{
					_exchangeButtonImage.texture = tex;
				});
				{
					foreach (global::System.Collections.Generic.KeyValuePair<string, global::System.Action<global::UnityEngine.Texture2D>> item in dictionary)
					{
						global::UnityEngine.Texture2D texture2D = _assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(item.Key);
						if (texture2D != null)
						{
							item.Value(texture2D);
						}
					}
					return;
				}
			}
			global::CP.LogUtility.LogError("AssetBundleLoader is null.");
		}

		private void UpdateStaminaGateView()
		{
			if (!(gameObject == null))
			{
				(StaminaData, int) staminaData = HarvestUtility.GetStaminaData();
				(float, float, float) staminaGageRate = HarvestUtility.GetStaminaGageRate(staminaData.Item1);
				_staminaView.UpdateStaminaView(staminaData.Item1, staminaData.Item2);
				_staminaView.UpdateStaminaGageRate(staminaData.Item1, staminaGageRate.Item1, staminaGageRate.Item2, staminaGageRate.Item3);
				_recoverStaminaLabel.SetActive(((StaminaData)staminaData.Item1).IsEmptyStamina);
			}
		}

		private void SetupMysekaiRankGauge()
		{
			MysekaiRankGaugeViewDataModel viewDataModel = new MysekaiRankGaugeViewDataModel(new MysekaiRankModel());
			_mysekaiRankGauge.Setup(viewDataModel);
		}

		private void OnClickRecoverBoostStaminaButton()
		{
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<MysekaiRecoverBoostStaminaDialog>(global::Sekai.DialogType.MysekaiRecoverBoostStaminaDialog, null, null).Setup(UpdateStaminaGateView);
			Close();
		}

		private void OnClickAvtarChangeButton()
		{
			if (!global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MysekaiAvatarCostumeSetting))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenAvatarDressUp);
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiAvatarCostumeSetting);
			}
			Close();
		}

		private void OnClickChestButton()
		{
			if (!global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MysekaiInventory))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenChest);
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiInventory);
			}
			Close();
		}

		private void SetupRecoverStaminaButton()
		{
			_recoverStaminaButton.enabled = true;
			_recoverStaminaButton.RemoveAllAndAddListener(OnClickRecoverBoostStaminaButton);
		}

		private void SetupMysekaiInfoButton()
		{
			_mysekaiInfoButton.gameObject.SetActive(value: true);
			ViewData viewData = _viewData;
			_mysekaiInfoButton.enabled = viewData.ShouldEnableInfoButton;
			_mysekaiInfoButton.RemoveAllAndAddListener(OnClickMysekaiInfoButton);
		}

		private void SetupCrystalShopButton()
		{
			_crystalShopButton.enabled = MysekaiUtility.IsAllowedToOpenCrystalShop();
			_crystalShopButton.RemoveAllAndAddListener(OnClickMysekaiCrystalShopButton);
		}

		private void OnClickMysekaiInfoButton()
		{
			if (MysekaiInfoUtility.TryMoveScreenLayerMysekaiInfo())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.OpenMysekaiInfo);
			}
			Close();
		}

		private void SetupMysekaiPhotoShotButton()
		{
			_photoShotButton.enabled = MysekaiPhotoShotUtility.IsAllowedToPhotoShotInCurrentSite();
			_photoShotButton.RemoveAllAndAddListener(OnClickMysekaiPhotoShotButton);
		}

		private void SetupMysekaiPhotoAlbumButton()
		{
			_photoAlbumButton.RemoveAllAndAddListener(OnClickMysekaiPhotoAlbumButton);
		}

		private void SetupMysekaiWhiteBluePrintSketchButton()
		{
			_whiteBlueprintSketchButton.RemoveAllAndAddListener(OnClickMysekaiWhiteBluePrintSketchButton);
			bool flag = SketchUtility.IsSketchAvailable();
			_whiteBlueprintSketchButton.enabled = flag;
		}

		private void OnClickMysekaiPhotoShotButton()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.PhotoShot)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.PhotoShot);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.PhotoShot);
			}
			Close();
		}

		private void OnClickMysekaiCrystalShopButton()
		{
			if (global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.CrystalShop))
			{
				Close();
				return;
			}
			
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CrystalShop);
			Close();
		}

		private void OnClickMysekaiPhotoAlbumButton()
		{
			bool flag = MysekaiPhotoAlbumUtility.TryShowPhotoAlbumScreen();
			Close();
		}

		private void OnClickMysekaiWhiteBluePrintSketchButton()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType != GameStateType.Sketch)
			{
				PlayerAvatarPresenter playerAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId);
				if (playerAvatarPresenter != null && playerAvatarPresenter.AudienceAvatarInfo.Place.Value == global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.AudienceAvatarInfo.Place.Value && playerAvatarPresenter.CurrentState == PlayerActionState.Edit)
				{
					global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("MSG_SKETCH_WARNING_OWNER_EDIT_MODE"), null, allowCloseExternal: true, global::Sekai.DialogType.SubWindowDialog, global::Sekai.DisplayLayerType.Layer_Overlay);
					return;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.SelectSketchItem);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Sketch);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.Sketch);
			}
			Close();
		}

		private void SetSketchButtonState(bool state)
		{
			_whiteBlueprintSketchButton.enabled = state;
		}

		private void SetMysekaiButtonState(bool state)
		{
			_exitMysekaiButton.enabled = state;
		}

		private void SetAvatarChangeButtonState(bool state)
		{
			_mysekaiAvtarChangeButton.enabled = state;
		}

		private void SetSettingButtonState(bool state)
		{
			_mysekaiInfoButton.enabled = state;
		}

		private void SetChestButtonState(bool state)
		{
			_chestButton.enabled = state;
		}

		private void SetPhotoButtonState(bool state)
		{
			_photoShotButton.enabled = state;
		}

		private void SetPhotoAlbumButtonState(bool state)
		{
			_photoAlbumButton.enabled = state;
		}

		private void SetCrystalShopButtonState(bool state)
		{
			_crystalShopButton.enabled = state;
		}

		private void SetChestButtonImage(bool state)
		{
			_chestButton.enabled = state;
		}

		private void SetExchangeButtonState(bool state)
		{
			_exchangeButton.enabled = state;
		}

		private void TransitionToTitle()
		{
			MysekaiUtility.TransitionToTitle();
		}

		private void TransitionToOutGame()
		{
			if (_isTransitionOutGame)
			{
				return;
			}
			_isTransitionOutGame = true;
			global::System.Threading.CancellationToken ct = gameObject.GetCancellationTokenOnDestroy();
			global::Cysharp.Threading.Tasks.UniTask.Create(async () =>
			{
				global::Sekai.ScreenManager.Instance.DisableTapScreen(this);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopBGM(0.25f);
				bool flag = await global::Sekai.ScreenManager.Instance.FadeOutAsync(0.25f, ct).SuppressCancellationThrow();
				bool flag2 = await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.LastPostLateUpdate, ct).SuppressCancellationThrow();
				bool flag3 = flag;
				if (global::Sekai.ScreenManager.ExistsInstance)
				{
					global::Sekai.ScreenManager.Instance.EnableTapScreen(this);
					if (flag3 | flag2)
					{
						global::Sekai.ScreenManager.Instance.SetScreenCoverDirect(default);
						return;
					}
				}
				else if (flag3 | flag2)
				{
					return;
				}
				MysekaiUtility.TransitionToOutGame();
			}).Forget();
		}

		private void OnClickExchangeButton()
		{
			if (!global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MasterLessonMaterialExchange))
			{
				
				
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MasterLessonMaterialExchange);
			}
			Close();
		}

		protected override void CloseProcess()
		{
			HideAsync().Forget();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_SUBWINDOW_CLOSE");
			DisposeAssetBundle();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Close()
		{
			CloseProcess();
		}

		private void DisposeAssetBundle()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("mysekai/ui/mysekai_menu");
		}

		private void SetupTutorial()
		{
			_recoverStaminaButton.enabled = false;
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.IsOpenChest();
			_chestButton.enabled = flag;
			_photoShotButton.enabled = false;
			_photoAlbumButton.enabled = false;
			_crystalShopButton.enabled = false;
			_whiteBlueprintSketchButton.enabled = false;
			_exchangeButton.enabled = false;
		}

		private void SetupForBirthday()
		{
			_whiteBlueprintSketchButton.enabled = false;
			_chestButton.enabled = false;
			_crystalShopButton.enabled = false;
			_mysekaiInfoButton.enabled = false;
			_mysekaiAvtarChangeButton.enabled = false;
			_exitMysekaiButton.enabled = false;
			_chestButton.enabled = false;
			_exchangeButton.enabled = false;
			_recoverStaminaButton.enabled = false;
		}
	}
}
