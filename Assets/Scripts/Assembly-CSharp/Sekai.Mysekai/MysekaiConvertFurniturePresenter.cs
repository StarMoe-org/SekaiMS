using System;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;

using Sekai.Extensions;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFurniturePresenter : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private enum ViewType
		{
			Slot,
			ItemSelect
		}

		[global::UnityEngine.SerializeField]
		private MysekaiConvertFurnitureSlotView _slotView;

		[global::UnityEngine.SerializeField]
		private MysekaiConvertFurnitureItemSelectView _itemSelectView;

		private global::Sekai.FSM.StateMachine<global::Sekai.Mysekai.MysekaiConvertFurniturePresenter.ViewType> _viewStateMachine;

		private MysekaiConvertFurnitureSlotStatusState _slotStatusState;

		private MysekaiConvertFurnitureItemSelectState _itemSelectState;

		public void Initialize()
		{
			SetupViewStateMachine();
		}

		private void SetupViewStateMachine()
		{
			_viewStateMachine = new global::Sekai.FSM.StateMachine<global::Sekai.Mysekai.MysekaiConvertFurniturePresenter.ViewType>();
			_slotStatusState = new MysekaiConvertFurnitureSlotStatusState(MysekaiConvertUtility.CreateConvertFurnitureSlotModels(), _slotView, OnSelectedSlot, OnShortenSlot);
			_viewStateMachine.Add(ViewType.Slot, _slotStatusState);
			_itemSelectState = new MysekaiConvertFurnitureItemSelectState(_itemSelectView, ConfirmConvertStart);
			_viewStateMachine.Add(ViewType.ItemSelect, _itemSelectState);
		}

		public void Setup()
		{
			HideAll();
			ChangeView(ViewType.Slot);
		}

		public void LoadAssetBundle()
		{
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui/mysekai_convert_furniture");
			_slotStatusState.SetupAnimation();
		}

		private void UnloadAssetBundle()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("mysekai/ui/mysekai_convert_furniture", unloadLoadedAssets: true);
		}

		private void ChangeView(ViewType viewType)
		{
			_viewStateMachine.ChangeTo(viewType);
			switch (viewType)
			{
			case ViewType.Slot:
				ClearOnBackUIScreenOverride();
				break;
			case ViewType.ItemSelect:
				SetOnBackUIScreenOverride((bool _) =>
				{
					ChangeView(ViewType.Slot);
				});
				break;
			}
		}

		private void SetOnBackUIScreenOverride(global::System.Action<bool> onBackUIScreenOverride)
		{
			if (global::Sekai.ScreenManager.ExistsInstance)
			{
				global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = onBackUIScreenOverride;
			}
		}

		private void ClearOnBackUIScreenOverride()
		{
			if (global::Sekai.ScreenManager.ExistsInstance)
			{
				global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = null;
			}
		}

		private void Update()
		{
			_viewStateMachine.Update();
		}

		private void OnSelectedSlot(MysekaiConvertFurnitureSlotModel slotModel)
		{
			MysekaiConvertSlotState slotState = slotModel.SlotState;
			if ((uint)(slotState + -2) >= 2u)
			{
				switch (slotState)
				{
				case MysekaiConvertSlotState.Locked:
					_slotView.ShowUnlockSlotBalloon(ShowCrystalShop);
					break;
				case MysekaiConvertSlotState.Ready:
					_itemSelectState.Setup(slotModel.SlotId);
					ChangeView(ViewType.ItemSelect);
					break;
				}
			}
			else
			{
				ConvertReceiveProcessAsync(slotModel).Forget();
			}
		}

		private void ShowCrystalShop()
		{
			
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CrystalShop);
		}

		private void ConfirmConvertStart(int convertSlotId, IMysekaiConvertItemModel convertItemModel)
		{
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<MysekaiConvertStartConfirmDialog>(global::Sekai.DialogType.MysekaiConvertStartConfirmDialog, () =>
			{
				ConvertStartProcess(convertSlotId, convertItemModel);
			}, null).Setup(new MysekaiConvertStartConfirmViewModel(convertItemModel));
		}

		private void ConvertStartProcess(int convertSlotId, IMysekaiConvertItemModel convertItemModel)
		{
			if (MysekaiConvertUtility.IsExtendedSlotByMysekaiColorfulPass(convertSlotId))
			{
				int onceConvertibleCount = MysekaiConvertUtility.GetOnceConvertibleCount(convertSlotId, convertItemModel);
				if (onceConvertibleCount > 0)
				{
					if (onceConvertibleCount >= convertItemModel.ConvertCount)
					{
						ConvertStartProcessAsync(convertSlotId, convertItemModel).Forget();
					}
					else
					{
						ShowConvertUpperLimitPassDialog();
					}
				}
				else
				{
					ShowConvertNotExpiredPassDialog();
				}
			}
			else
			{
				ConvertStartProcessAsync(convertSlotId, convertItemModel).Forget();
			}
		}

		private void ShowConvertUpperLimitPassDialog()
		{
			global::Sekai.Common1ButtonDialog common1ButtonDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "MSG_CONVERT_UPPER_LIMIT_PASS", "WORD_OK", _itemSelectView.Refresh, global::Sekai.DisplayLayerType.Layer_Dialog, global::Sekai.DialogSize.Small);
		}

		private void ShowConvertNotExpiredPassDialog()
		{
			global::Sekai.Common1ButtonDialog common1ButtonDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "MSG_CONVERT_NOT_EXPIRED_PASS", "WORD_OK", () =>
			{
				ChangeView(ViewType.Slot);
			}, global::Sekai.DisplayLayerType.Layer_Dialog, global::Sekai.DialogSize.Small);
		}

		private void ShowConvertSlotLockExpiredPassDialog()
		{
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("MSG_CONVERT_SLOT_LOCK_EXPIRED_PASS"));
		}

		private async global::Cysharp.Threading.Tasks.UniTask ConvertStartProcessAsync(int convertSlotId, IMysekaiConvertItemModel convertItemModel)
		{
			if (await MysekaiConvertUtility.ExecuteMysekaiConvertStartAPIAsync(convertSlotId, convertItemModel))
			{
				ChangeView(ViewType.Slot);
				_slotStatusState.SetNeedsUpdateSlot(convertSlotId, needs: false);
				await _slotStatusState.PlayConvertStartAsync(convertSlotId);
				_slotStatusState.SetNeedsUpdateSlot(convertSlotId, needs: true);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ConvertReceiveProcessAsync(MysekaiConvertFurnitureSlotModel slotModel)
		{
			int convertReceivableCount = MysekaiConvertUtility.GetConvertReceivableCount(slotModel);
			int convertReceivableCount2 = convertReceivableCount;
			if (convertReceivableCount > 0)
			{
				global::Sekai.UserResource[] obtainedResources = await MysekaiConvertUtility.ExecuteMysekaiConvertReceiveAPIAsync(slotModel.SlotId, convertReceivableCount);
				if (!obtainedResources.IsNullOrEmpty())
				{
					_slotStatusState.SetNeedsUpdateSlot(slotModel.SlotId, needs: false);
					global::Sekai.ScreenManager.Instance.DisableTapScreen(this);
					int slotId = slotModel.SlotId;
					float normalizedProgressTime = slotModel.NormalizedProgressTime;
					await _slotStatusState.PlaySlotReceiveAsync(slotId, normalizedProgressTime, new MysekaiConvertFurnitureSlotModel(slotId).NormalizedProgressTime);
					global::Sekai.ScreenManager.Instance.EnableTapScreen(this);
					_slotStatusState.SetNeedsUpdateSlot(slotModel.SlotId, needs: true);
					IMysekaiConvertItemModel convertItemModel = slotModel.ConvertItemModel;
					if (convertItemModel != null && convertItemModel is MysekaiConvertBlueprintItemModel && (uint)(convertItemModel as MysekaiConvertBlueprintItemModel).ObtainMysekaiBlueprintType <= 1u)
					{
						await PlayBlueprintLotteryAnimationAsync(slotModel);
					}
					IMysekaiConvertItemModel convertItemModel2 = slotModel.ConvertItemModel;
					if (convertItemModel2 != null && convertItemModel2 is MysekaiConvertRecordItemModel)
					{
						await PlayRecordLotteryAnimationAsync(slotModel);
					}
					await ShowGetResourceDialogAsync(obtainedResources, slotModel.CurrentCompletedConvertCount == convertReceivableCount2);
					if (slotModel.IsExtendedByMysekaiColorfulPass && !MysekaiUtility.HasMysekaiColorfulPass())
					{
						ShowConvertSlotLockExpiredPassDialog();
					}
				}
			}
			else
			{
				MysekaiConvertUtility.ShowPossessionOverLimitDialog();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayBlueprintLotteryAnimationAsync(MysekaiConvertFurnitureSlotModel slotModel)
		{
			bool isFinishedLotteryAnimation = false;
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiConvertBlueprintLotterySubWindowDialog>(null, () =>
			{
				isFinishedLotteryAnimation = true;
			}, allowCloseExternal: true, global::Sekai.DialogType.MysekaiConvertBlueprintLotterySubWindowDialog).Setup(slotModel.ChoiceId);
			global::Sekai.ScreenManager.Instance.DisableTapScreen(this, global::Sekai.DisplayLayerType.Layer_UI);
			global::Sekai.ScreenManager.Instance.DisableTapScreen(this, global::Sekai.DisplayLayerType.Layer_Header);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinishedLotteryAnimation, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
			global::Sekai.ScreenManager.Instance.EnableTapScreen(this, global::Sekai.DisplayLayerType.Layer_UI);
			global::Sekai.ScreenManager.Instance.EnableTapScreen(this, global::Sekai.DisplayLayerType.Layer_Header);
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayRecordLotteryAnimationAsync(MysekaiConvertFurnitureSlotModel slotModel)
		{
			bool isFinishedLotteryAnimation = false;
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiConvertRecordLotterySubWindowDialog>(null, () =>
			{
				isFinishedLotteryAnimation = true;
			}, allowCloseExternal: true, global::Sekai.DialogType.MysekaiConvertRecordLotterySubWindowDialog).Setup(slotModel.ChoiceId);
			global::Sekai.ScreenManager.Instance.DisableTapScreen(this, global::Sekai.DisplayLayerType.Layer_UI);
			global::Sekai.ScreenManager.Instance.DisableTapScreen(this, global::Sekai.DisplayLayerType.Layer_Header);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinishedLotteryAnimation, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
			global::Sekai.ScreenManager.Instance.EnableTapScreen(this, global::Sekai.DisplayLayerType.Layer_UI);
			global::Sekai.ScreenManager.Instance.EnableTapScreen(this, global::Sekai.DisplayLayerType.Layer_Header);
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowGetResourceDialogAsync(global::Sekai.UserResource[] userResources, bool isReceivedAll)
		{
			if (!userResources.IsNullOrEmpty())
			{
				bool isFinished = false;
				global::Sekai.UIUtility.ShowRewardDialog(CalculateSameResourcesQuantity(userResources), isReceivedAll ? "MSG_RECEIVED_CONVERT_REWARD" : "MSG_RECEIVED_PARTIAL_REWARD_DUE_TO_POSSESSION_LIMIT", global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnreadTopics(), () =>
				{
					isFinished = true;
				});
				global::Sekai.ScreenManager.Instance.DisableTapScreen(this, global::Sekai.DisplayLayerType.Layer_UI);
				global::Sekai.ScreenManager.Instance.DisableTapScreen(this, global::Sekai.DisplayLayerType.Layer_Header);
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
				global::Sekai.ScreenManager.Instance.EnableTapScreen(this, global::Sekai.DisplayLayerType.Layer_UI);
				global::Sekai.ScreenManager.Instance.EnableTapScreen(this, global::Sekai.DisplayLayerType.Layer_Header);
			}
		}

		private global::Sekai.UserResource[] CalculateSameResourcesQuantity(global::Sekai.UserResource[] userResources)
		{
			return (from resource in userResources
				group resource by resource.resourceId into @group
				select new global::Sekai.UserResource(@group.Key, @group.First().ResourceType, @group.First().resourceLevel, @group.Sum((global::Sekai.UserResource r) => r.quantity))).ToArray();
		}

		private void OnShortenSlot(MysekaiConvertFurnitureSlotModel slotModel)
		{
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<MysekaiConvertFurnitureShortenDialog>(global::Sekai.DialogType.MysekaiConvertFurnitureShortenDialog, () =>
			{
				OnClickOkShortenSlot(slotModel);
			}, null).Setup(slotModel);
		}

		private void OnClickOkShortenSlot(MysekaiConvertFurnitureSlotModel slotModel)
		{
			if (slotModel.SlotState == MysekaiConvertSlotState.Processing)
			{
				ShortenSlotProcessAsync(slotModel).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShortenSlotProcessAsync(MysekaiConvertFurnitureSlotModel slotModel)
		{
			if (await MysekaiConvertUtility.ExecuteMysekaiConvertShortenAPIAsync(slotModel))
			{
				_slotStatusState.SetNeedsUpdateSlot(slotModel.SlotId, needs: false);
				global::Sekai.ScreenManager.Instance.DisableTapScreen(this);
				await _slotStatusState.PlayShortenAsync(slotModel.SlotId, slotModel.NormalizedProgressTime);
				global::Sekai.ScreenManager.Instance.EnableTapScreen(this);
				_slotStatusState.SetNeedsUpdateSlot(slotModel.SlotId, needs: true);
			}
		}

		private void HideAll()
		{
			_slotView.Hide();
			_itemSelectView.Hide();
		}

		public void Dispose()
		{
			ClearOnBackUIScreenOverride();
			_slotStatusState?.Dispose();
			_itemSelectState?.Dispose();
			UnloadAssetBundle();
		}
	}
}
