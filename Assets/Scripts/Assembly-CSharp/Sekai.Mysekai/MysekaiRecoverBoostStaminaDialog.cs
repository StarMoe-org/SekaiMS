using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	public class MysekaiRecoverBoostStaminaDialog : global::Sekai.Common2ButtonDialog
	{
		private enum liveBoostConsumptionOrRecoverTabType
		{
			Consumption,
			Recover
		}

		private enum recoverContentSelectTabType
		{
			Item,
			Crystal
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _liveBoostConsumptionOrRecoverTabGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsTabGroup _recoverContentSelectTabGroup;

		[global::UnityEngine.SerializeField]
		private BoostStaminaRecoveryMethodItemContent _boostRecoveryMethodItemContent;

		[global::UnityEngine.SerializeField]
		private BoostStaminaRecoveryMethodJewelContent _boostRecoveryMethodJewelContent;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_boostStaminaConsumptionNumberSettingContent")]
		[global::UnityEngine.SerializeField]
		private ConvertLiveBonusToBoostStaminaView convertLiveBonusToBoostStaminaView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _boostRecoveryContentParentObject;

		private ScreenLayerMysekaiHUD playerHUD;

		private global::System.Action _onRecoverFinish;

		private static void OpenBoostRecoveryDialog()
		{
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<MysekaiRecoverBoostStaminaDialog>(global::Sekai.DialogType.MysekaiRecoverBoostStaminaDialog, null, null).Setup();
		}

		public void Setup(global::System.Action onRecoverFinish = null)
		{
			_onRecoverFinish = onRecoverFinish;
			SetUpBoostRecoveryContents();
			convertLiveBonusToBoostStaminaView.Initialize();
			_liveBoostConsumptionOrRecoverTabGroup.OnSelectedIndexChanged = OnLiveBoostUseOrRecoverTabChangeTab;
			_recoverContentSelectTabGroup.OnSelectCell = OnLiveBoostUseContentTabChangeTab;
			global::System.Delegate obj = global::System.Delegate.Combine(onClickOK, new global::System.Action(OnClickOk));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				onClickOK = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				onClickOK = null;
			}
			_recoverContentSelectTabGroup.Setup(0);
			OnLiveBoostUseContentTabChangeTab(0);
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			_liveBoostConsumptionOrRecoverTabGroup.SelectedIndex = applicationLocalSettings.LastSelectedLiveBoostDialogTabIndex;
		}

		public override void Close()
		{
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			applicationLocalSettings.LastSelectedLiveBoostDialogTabIndex = _liveBoostConsumptionOrRecoverTabGroup.SelectedIndex;
			global::Sekai.ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
			base.Close();
		}

		private void OnLiveBoostUseOrRecoverTabChangeTab(int tabIndex)
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminas().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiStamina x) => x.StaminaType == global::Sekai.MysekaiStaminaType.boost)?.maxStamina ?? 0;
			int boostStamina = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina.boostStamina;
			positiveButton.enabled = tabIndex == 0 && global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentBoost > 0 && boostStamina != num;
			convertLiveBonusToBoostStaminaView.gameObject.SetActive(tabIndex == 0);
			_boostRecoveryContentParentObject.SetActive(tabIndex != 0);
		}

		private void OnLiveBoostUseContentTabChangeTab(int tabIndex)
		{
			SetEnabledPositiveButton((recoverContentSelectTabType)tabIndex);
			global::UnityEngine.GameObject gameObject;
			bool active;
			switch (tabIndex)
			{
			case 0:
				_boostRecoveryMethodJewelContent.gameObject.SetActive(value: false);
				gameObject = _boostRecoveryMethodItemContent.gameObject;
				active = true;
				break;
			default:
				throw new global::System.ArgumentOutOfRangeException($"known recoverContentSelectTabType {tabIndex}");
			case 1:
				_boostRecoveryMethodJewelContent.gameObject.SetActive(value: true);
				gameObject = _boostRecoveryMethodItemContent.gameObject;
				active = false;
				break;
			}
			gameObject.SetActive(active);
		}

		private void SetEnabledPositiveButton(recoverContentSelectTabType tabType)
		{
			global::Sekai.UI.CustomButton customButton;
			bool flag;
			switch (tabType)
			{
			case recoverContentSelectTabType.Item:
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.SendData> selectingItemSendDataList = _boostRecoveryMethodItemContent.GetSelectingItemSendDataList();
				customButton = positiveButton;
				flag = selectingItemSendDataList?.Any((SendData item) => item.Quantity > 0) ?? false;
				break;
			}
			default:
				throw new global::System.ArgumentOutOfRangeException($"known recoverContentSelectTabType {tabType}");
			case recoverContentSelectTabType.Crystal:
			{
				global::Sekai.MasterJewelBehavior masterJewelBehavior = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterJewelBehavior("boost_recovery");
				customButton = positiveButton;
				flag = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentTotalJewel >= masterJewelBehavior.amount;
				break;
			}
			}
			customButton.enabled = flag;
		}

		private void SetUpBoostRecoveryContents()
		{
			global::Sekai.MasterJewelBehavior masterJewelBehavior = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterJewelBehavior("boost_recovery");
			_boostRecoveryMethodItemContent.Setup();
			_boostRecoveryMethodJewelContent.Setup(masterJewelBehavior);
			BoostStaminaRecoveryMethodItemContent boostRecoveryMethodItemContent = _boostRecoveryMethodItemContent;
			global::System.Delegate obj = global::System.Delegate.Combine(boostRecoveryMethodItemContent.OnUpdateItem, (global::System.Action)(() =>
			{
				SetEnabledPositiveButton((recoverContentSelectTabType)_recoverContentSelectTabGroup.CurrentSelectedIndex);
			}));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				boostRecoveryMethodItemContent.OnUpdateItem = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				boostRecoveryMethodItemContent.OnUpdateItem = null;
			}
			BoostStaminaRecoveryMethodJewelContent boostRecoveryMethodJewelContent = _boostRecoveryMethodJewelContent;
			global::System.Delegate obj2 = global::System.Delegate.Combine(boostRecoveryMethodJewelContent.OnUpdateUseJewel, (global::System.Action)(() =>
			{
				SetEnabledPositiveButton((recoverContentSelectTabType)_recoverContentSelectTabGroup.CurrentSelectedIndex);
			}));
			if (obj2 is not null)
			{
				if (!(obj2 is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				boostRecoveryMethodJewelContent.OnUpdateUseJewel = obj2 as global::System.Action;
				if (!(obj2 is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				boostRecoveryMethodJewelContent.OnUpdateUseJewel = null;
			}
		}

		private void SetUpLiveBoostConsumptionNumberSettingContent()
		{
			convertLiveBonusToBoostStaminaView.Initialize();
		}

		private void OnClickOk()
		{
			global::Sekai.ApiData.MasterMysekaiStaminaRecovery masterMysekaiRecoverData = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminaRecovery();
			if (_liveBoostConsumptionOrRecoverTabGroup.SelectedIndex != 0)
			{
				switch (_recoverContentSelectTabGroup.CurrentSelectedIndex)
				{
				case 0:
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.SendData> selectingItemSendDataList = _boostRecoveryMethodItemContent.GetSelectingItemSendDataList();
					global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource> userMysekaiStaminaRecoveryConsumeResources = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource>();
					foreach (SendData item in selectingItemSendDataList)
					{
						if (item.Quantity >= 1)
						{
							global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource userMysekaiStaminaRecoveryConsumeResource = new global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource();
							int resourceId = item.ResourceId;
							int? num4 = null;
							userMysekaiStaminaRecoveryConsumeResource.resourceId = resourceId;
							userMysekaiStaminaRecoveryConsumeResource.quantity = item.Quantity;
							userMysekaiStaminaRecoveryConsumeResources.Add(userMysekaiStaminaRecoveryConsumeResource);
						}
					}
					int boost = global::System.Math.Min(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminas().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiStamina x) => x.StaminaType == global::Sekai.MysekaiStaminaType.boost).maxStamina - global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina.boostStamina, ((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.SendData>)selectingItemSendDataList).Sum((global::System.Func<global::Sekai.Mysekai.SendData, int>)GetSumRecoverBoostStamina));
					BoostStaminaRecoverConfirmDialog boostStaminaRecoverConfirmDialog2 = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<BoostStaminaRecoverConfirmDialog>(global::Sekai.DialogType.BoostStaminaRecoverConfirmDialog, () =>
					{
						OnClickItemRecoverOK(userMysekaiStaminaRecoveryConsumeResources).Forget();
					}, OpenBoostRecoveryDialog);
					StaminaData staminaData2 = default;
					boostStaminaRecoverConfirmDialog2.Initialize(new StaminaData(0, 0, boost));
					break;
				}
				case 1:
				{
					int useCrystalCount = _boostRecoveryMethodJewelContent.UseCrystalCount;
					global::Sekai.MasterJewelBehavior masterJewelBehavior = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterJewelBehavior("boost_recovery");
					global::Sekai.ApiData.MasterMysekaiStaminaRecovery masterMysekaiStaminaRecovery = masterMysekaiRecoverData;
					int jewelBehaviorTypeQuantity = masterJewelBehavior.jewelBehaviorTypeQuantity;
					int boostQuantity = masterMysekaiStaminaRecovery.boostQuantity;
					int recoveryBoostStamina = masterMysekaiStaminaRecovery.recoveryBoostStamina;
					BoostStaminaRecoverConfirmDialog boostStaminaRecoverConfirmDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<BoostStaminaRecoverConfirmDialog>(global::Sekai.DialogType.BoostStaminaRecoverConfirmDialog, () =>
					{
						OnClickJewelRecoverOK().Forget();
					}, OpenBoostRecoveryDialog);
					StaminaData staminaData = default;
					int num = jewelBehaviorTypeQuantity * useCrystalCount * recoveryBoostStamina;
					int num2 = boostQuantity;
					int num3 = num;
					staminaData = new StaminaData(0, 0, num2 switch
					{
						0 => 0, 
						-1 => -num3, 
						_ => num3 / num2, 
					});
					boostStaminaRecoverConfirmDialog.Initialize(staminaData);
					break;
				}
				}
			}
			else
			{
				BoostStaminaRecoverConfirmDialog boostStaminaRecoverConfirmDialog3 = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<BoostStaminaRecoverConfirmDialog>(global::Sekai.DialogType.BoostStaminaRecoverConfirmDialog, () =>
				{
					OnClickLiveBonusConvertBoostStaminaOK().Forget();
				}, OpenBoostRecoveryDialog);
				int selectItemCount = convertLiveBonusToBoostStaminaView.SelectItemCount;
				global::Sekai.ApiData.MasterMysekaiStaminaRecovery masterMysekaiStaminaRecovery2 = masterMysekaiRecoverData;
				int boostQuantity2 = masterMysekaiStaminaRecovery2.boostQuantity;
				int recoveryBoostStamina2 = masterMysekaiStaminaRecovery2.recoveryBoostStamina;
				StaminaData staminaData3 = default;
				int num5 = recoveryBoostStamina2 * selectItemCount;
				int num6 = boostQuantity2;
				int num7 = num5;
				staminaData3 = new StaminaData(0, 0, num6 switch
				{
					0 => 0, 
					-1 => -num7, 
					_ => num7 / num6, 
				});
				boostStaminaRecoverConfirmDialog3.Initialize(staminaData3);
			}
			int GetSumRecoverBoostStamina(SendData sendData)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBoostItem(sendData.ResourceId) == null)
				{
					return 0;
				}
				global::Sekai.MasterBoostItem masterBoostItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBoostItem(sendData.ResourceId);
				global::Sekai.ApiData.MasterMysekaiStaminaRecovery masterMysekaiStaminaRecovery3 = masterMysekaiRecoverData;
				int quantity = sendData.Quantity;
				int recoveryValue = masterBoostItem.recoveryValue;
				int boostQuantity3 = masterMysekaiStaminaRecovery3.boostQuantity;
				int num8 = recoveryValue * quantity * masterMysekaiStaminaRecovery3.recoveryBoostStamina;
				int num9 = boostQuantity3;
				int num10 = num8;
				return num9 switch
				{
					0 => 0, 
					-1 => -num10, 
					_ => num10 / num9, 
				};
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnClickLiveBonusConvertBoostStaminaOK()
		{
			global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource userMysekaiStaminaRecoveryConsumeResource = new global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource();
			userMysekaiStaminaRecoveryConsumeResource.resourceId = null;
			userMysekaiStaminaRecoveryConsumeResource.quantity = convertLiveBonusToBoostStaminaView.SelectItemCount;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource>();
			list.Add(userMysekaiStaminaRecoveryConsumeResource);
			global::Sekai.ApiData.UserMysekaiStaminaRequest userMysekaiStaminaRequest = new global::Sekai.ApiData.UserMysekaiStaminaRequest();
			userMysekaiStaminaRequest.mysekaiBoostStaminaRecoveryType = global::Sekai.MysekaiBoostStaminaRecoveryType.boost.ToString();
			userMysekaiStaminaRequest.userMysekaiStaminaRecoveryConsumeResources = list;
			global::Sekai.Api.PostUserMysekaiBoostStaminaRecoveryApi postUserMysekaiHarvestApi = new global::Sekai.Api.PostUserMysekaiBoostStaminaRecoveryApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiStaminaRequest);
			await new RecoverStamina().Execute(postUserMysekaiHarvestApi);
			UpdateStaminaView();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnClickItemRecoverOK(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource> userMysekaiStaminaRecoveryConsumeResources)
		{
			global::Sekai.ApiData.UserMysekaiStaminaRequest userMysekaiStaminaRequest = new global::Sekai.ApiData.UserMysekaiStaminaRequest();
			userMysekaiStaminaRequest.mysekaiBoostStaminaRecoveryType = global::Sekai.MysekaiBoostStaminaRecoveryType.boost_item.ToString();
			userMysekaiStaminaRequest.userMysekaiStaminaRecoveryConsumeResources = userMysekaiStaminaRecoveryConsumeResources;
			global::Sekai.Api.PostUserMysekaiBoostStaminaRecoveryApi postUserMysekaiHarvestApi = new global::Sekai.Api.PostUserMysekaiBoostStaminaRecoveryApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiStaminaRequest);
			await new RecoverStamina().Execute(postUserMysekaiHarvestApi);
			UpdateStaminaView();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnClickJewelRecoverOK()
		{
			global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource userMysekaiStaminaRecoveryConsumeResource = new global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource();
			userMysekaiStaminaRecoveryConsumeResource.resourceId = 1;
			userMysekaiStaminaRecoveryConsumeResource.quantity = _boostRecoveryMethodJewelContent.UseCrystalCount;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiStaminaRecoveryConsumeResource>();
			list.Add(userMysekaiStaminaRecoveryConsumeResource);
			global::Sekai.ApiData.UserMysekaiStaminaRequest userMysekaiStaminaRequest = new global::Sekai.ApiData.UserMysekaiStaminaRequest();
			userMysekaiStaminaRequest.mysekaiBoostStaminaRecoveryType = global::Sekai.MysekaiBoostStaminaRecoveryType.jewel.ToString();
			userMysekaiStaminaRequest.userMysekaiStaminaRecoveryConsumeResources = list;
			global::Sekai.Api.PostUserMysekaiBoostStaminaRecoveryApi postUserMysekaiHarvestApi = new global::Sekai.Api.PostUserMysekaiBoostStaminaRecoveryApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userMysekaiStaminaRequest);
			await new RecoverStamina().Execute(postUserMysekaiHarvestApi);
			UpdateStaminaView();
		}

		private void UpdateStaminaView()
		{
			if (playerHUD == null)
			{
				playerHUD = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			}
			global::Sekai.ApiData.UserMysekaiStamina userMysekaiStamina = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina;
			int normalStamina = userMysekaiStamina.normalStamina;
			int enhanceStamina = userMysekaiStamina.enhanceStamina;
			int boostStamina = userMysekaiStamina.boostStamina;
			StaminaData staminaData = default;
			staminaData = new StaminaData(normalStamina, enhanceStamina, boostStamina);
			int maxStamina = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminas().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiStamina x) => x.StaminaType == global::Sekai.MysekaiStaminaType.boost).maxStamina;
			(float, float, float) staminaGageRate = HarvestUtility.GetStaminaGageRate(staminaData);
			HarvestPlayerHeadUpDisplay harvestPlayerHeadUpDisplay = playerHUD.HarvestPlayerHeadUpDisplay;
			if (harvestPlayerHeadUpDisplay is null)
			{
				throw new global::System.NullReferenceException();
			}
			StaminaData staminaData2 = staminaData;
			int num = staminaData.boost;
			int num2 = (int)((ulong)(maxStamina * 1717986919L) >> 63) + ((int)((ulong)(maxStamina * 1717986919L) >> 34) << 2 >> 2);
			int num3 = num;
			harvestPlayerHeadUpDisplay.RefreshStamina(staminaData2, num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			});
			playerHUD.HarvestPlayerHeadUpDisplay.UpdateStaminaGateRate(staminaData, staminaGageRate.Item1, staminaGageRate.Item2, staminaGageRate.Item3);
			ScreenLayerMysekaiHUD screenLayerMysekaiHUD;
			float staminaRate;
			if (staminaData.enhance >= 1)
			{
				screenLayerMysekaiHUD = playerHUD;
				staminaRate = ((staminaData.boost <= 0) ? staminaGageRate.Item2 : staminaGageRate.Item3);
			}
			else
			{
				screenLayerMysekaiHUD = playerHUD;
				float num4 = default;
				if (staminaData.boost <= 0)
				{
					(num4, _, _) = staminaGageRate;
				}
				else
				{
					num4 = staminaGageRate.Item3;
				}
				staminaRate = num4;
			}
			screenLayerMysekaiHUD.HarvestPlayerHeadUpDisplay.UpdateStaminaDecreaseGage(staminaRate);
			ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
			if (currentSite != null && currentSite is HarvestSiteController)
			{
				(currentSite as HarvestSiteController).RefreshUI();
			}
			_onRecoverFinish?.Invoke();
		}
	}
}
