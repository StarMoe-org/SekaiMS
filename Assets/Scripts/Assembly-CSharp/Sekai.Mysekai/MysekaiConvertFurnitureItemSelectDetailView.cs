using System;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFurnitureItemSelectDetailView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::System.SerializableAttribute]
		private class RemainingCountInfo
		{
			[global::UnityEngine.SerializeField]
			private global::Sekai.UI.CustomImage _remainingCountBaseImage;

			[global::UnityEngine.SerializeField]
			private global::Sekai.UI.CustomTextMesh _remainingCountText;

			public void SetCountText(int cont)
			{
				global::Sekai.UI.CustomTextMesh remainingCountText = _remainingCountText;
				remainingCountText.UseWordingKey = true;
				object[] array = new object[1];
				object obj = cont;
				if (obj != null)
				{
					array[0] = obj;
					remainingCountText.SetWordingText("WORD_CONVERT_ITEM_REMAINING_COUNT", array);
				}
				else
				{
					array[0] = obj;
					remainingCountText.SetWordingText("WORD_CONVERT_ITEM_REMAINING_COUNT", array);
				}
			}

			public void Show()
			{
				_remainingCountBaseImage.Show();
			}

			public void Hide()
			{
				_remainingCountBaseImage.Hide();
			}
		}

		[global::UnityEngine.SerializeField]
		private MysekaiConvertFixtureSlotView _slotView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _itemNameRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _itemNameText;

		[global::UnityEngine.SerializeField]
		private UIPartsMysekaiConvertItem _obtainedConvertItem;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _obtainedResourcePossessionRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _obtainedResourcePossessionCount;

		[global::UnityEngine.SerializeField]
		private MysekaiBlueprintRandomBoxCategoryGroup _blueprintRandomBoxCategoryGroup;

		[global::UnityEngine.SerializeField]
		private MysekaiRecordRandomBoxCategoryGroup _recordRandomBoxCategoryGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _consumedResourceRoot;

		[global::UnityEngine.SerializeField]
		private MysekaiConvertFurnitureConsumedResourceCell _consumedResourceCellPrefab;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _convertTimeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost _selectConvertCount;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _notEnoughConsumedResourceObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _lockedObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _soldOutObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _convertStartButton;

		[global::UnityEngine.SerializeField]
		private RemainingCountInfo _remainingCountInfo;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _resetAtText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _endAtText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _shortenByJoinedPassBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _notEnoughConsumedResourceBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _lockedButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonBalloon _lockedBalloon;

		private MysekaiConvertFurnitureItemSelectDetailViewModel _viewModel;

		public void Setup(MysekaiConvertFurnitureItemSelectDetailViewModel viewModel)
		{
			_convertStartButton.RemoveAllAndAddListener(viewModel.InvokeConvertStart);
			_viewModel = viewModel;
			SetupView();
		}

		public void SetupEmpty()
		{
			MysekaiConvertFurnitureItemSelectDetailViewModel viewModel = _viewModel;
			_slotView.SetupEmpty(viewModel.ConvertSlotId);
			_convertStartButton.enabled = false;
			_itemNameRoot.SetActive(value: false);
			_obtainedResourcePossessionRoot.SetActive(value: false);
			_blueprintRandomBoxCategoryGroup.Hide();
			_recordRandomBoxCategoryGroup.Hide();
			_consumedResourceRoot.DestroyAllChildren();
			_convertTimeText.SetText(string.Empty);
			_selectConvertCount.Setup(new global::Sekai.UI.UIPartsSelectCost.ViewData(0, 0, 0, null));
			_remainingCountInfo.Hide();
			_resetAtText.Hide();
			_endAtText.Hide();
			_lockedObj.SetActive(value: false);
			_soldOutObj.SetActive(value: false);
			_shortenByJoinedPassBalloon.Enable = false;
			_notEnoughConsumedResourceBalloon.Enable = false;
		}

		private void SetupViewModel(MysekaiConvertFurnitureItemSelectDetailViewModel viewModel)
		{
			_viewModel = viewModel;
		}

		public void Refresh()
		{
			SetupView();
		}

		private void SetupView()
		{
			MysekaiConvertFurnitureItemSelectDetailViewModel viewModel = _viewModel;
			IMysekaiConvertItemModel convertItemModel = viewModel.ConvertItemModel;
			if (convertItemModel != null)
			{
				_slotView.Setup(viewModel.ConvertSlotId, convertItemModel);
				SetupObtainedResource();
				SetupConsumedResource();
				SetupSelectConvertCount();
				SetupConvertTimeString();
				SetupConvertStartButton();
				SetupRemainingCount();
				SetupResetAt();
				SetupEndAt();
				SetupInfo();
				SetupBalloon();
			}
			else
			{
				SetupEmpty();
			}
		}

		private void SetupObtainedResource()
		{
			_itemNameRoot.SetActive(value: true);
			IMysekaiConvertItemModel convertItemModel = _viewModel.ConvertItemModel;
			_itemNameText.SetText(convertItemModel.ObtainedItemName);
			MysekaiConvertFurnitureItemSelectDetailViewModel viewModel = _viewModel;
			_obtainedConvertItem.Setup(viewModel.ConvertItemModel);
			_obtainedResourcePossessionRoot.SetActive(value: false);
			_blueprintRandomBoxCategoryGroup.Hide();
			_recordRandomBoxCategoryGroup.Hide();
			IMysekaiConvertItemModel convertItemModel2 = _viewModel.ConvertItemModel;
			if (convertItemModel2 == null)
			{
				return;
			}
			if (!(convertItemModel2 is MysekaiConvertNormalItemModel))
			{
				if (!(convertItemModel2 is MysekaiConvertBlueprintItemModel))
				{
					MysekaiConvertRecordItemModel mysekaiConvertRecordItemModel = convertItemModel2 as MysekaiConvertRecordItemModel;
					if (convertItemModel2 is MysekaiConvertRecordItemModel)
					{
						_recordRandomBoxCategoryGroup.Show();
						_recordRandomBoxCategoryGroup.Setup(mysekaiConvertRecordItemModel.ChoiceId);
					}
				}
				else
				{
					MysekaiConvertBlueprintItemModel mysekaiConvertBlueprintItemModel = convertItemModel2 as MysekaiConvertBlueprintItemModel;
					if ((uint)mysekaiConvertBlueprintItemModel.ObtainMysekaiBlueprintType <= 1u)
					{
						_blueprintRandomBoxCategoryGroup.Show();
						_blueprintRandomBoxCategoryGroup.Setup(mysekaiConvertBlueprintItemModel.ChoiceId);
					}
				}
			}
			else
			{
				MysekaiConvertNormalItemModel mysekaiConvertNormalItemModel = convertItemModel2 as MysekaiConvertNormalItemModel;
				if (mysekaiConvertNormalItemModel._obtainUserResources.Length <= 1)
				{
					int haveQuantity = global::Sekai.Utility.UserDataUtility.GetHaveQuantity(mysekaiConvertNormalItemModel.SingleObtainResource);
					_obtainedResourcePossessionRoot.SetActive(value: true);
					_obtainedResourcePossessionCount.SetText(haveQuantity.ToString());
				}
			}
		}

		private void SetupConsumedResource()
		{
			_consumedResourceRoot.DestroyAllChildren();
			MysekaiConvertFurnitureConsumedResourceCell.ViewData[] consumedResourceCellDataList = _viewModel.ConsumedResourceCellDataList;
			if (consumedResourceCellDataList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				MysekaiConvertFurnitureConsumedResourceCell.ViewData viewData = consumedResourceCellDataList[(nint)num];
				UnityEngine.Object.Instantiate(_consumedResourceCellPrefab, _consumedResourceRoot).Setup(viewData);
				if (num + 1L >= consumedResourceCellDataList.Length)
				{
					break;
				}
				num++;
			}
		}

		private void SetupSelectConvertCount()
		{
			MysekaiConvertFurnitureItemSelectDetailViewModel viewModel = _viewModel;
			int onceConvertibleCount = MysekaiConvertUtility.GetOnceConvertibleCount(viewModel.ConvertSlotId, viewModel.ConvertItemModel);
			int convertCount = _viewModel.ConvertCount;
			if (_viewModel == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Sekai.UI.UIPartsSelectCost.ViewData data = new global::Sekai.UI.UIPartsSelectCost.ViewData(convertCount, 1, onceConvertibleCount, OnChangedConvertCount);
			_selectConvertCount.Setup(data);
			if (onceConvertibleCount <= 1)
			{
				_selectConvertCount.SetSliderPositionOneValueMax();
			}
		}

		private void SetupConvertStartButton()
		{
			MysekaiConvertFurnitureItemSelectDetailViewModel viewModel = _viewModel;
			_convertStartButton.enabled = viewModel.IsAllowedToConvertStart;
		}

		private void OnChangedConvertCount(int count)
		{
			_viewModel.Setup(count);
			SetupView();
		}

		private void SetupConvertTimeString()
		{
			MysekaiConvertFurnitureItemSelectDetailViewModel viewModel = _viewModel;
			_convertTimeText.SetText(viewModel.ConvertTimeString);
		}

		private void SetupRemainingCount()
		{
			if (_viewModel.HasConvertLimit)
			{
				bool hasConvertibleCount = _viewModel.HasConvertibleCount;
				RemainingCountInfo remainingCountInfo = _remainingCountInfo;
				if (hasConvertibleCount)
				{
					remainingCountInfo.SetCountText(_viewModel.ConvertibleCount);
					_remainingCountInfo.Show();
				}
				else
				{
					remainingCountInfo.Hide();
				}
			}
			else
			{
				_remainingCountInfo.Hide();
			}
		}

		private void SetupResetAt()
		{
			bool isResetItem = _viewModel.IsResetItem;
			global::Sekai.UI.CustomTextMesh resetAtText = _resetAtText;
			if (isResetItem)
			{
				resetAtText.UseWordingKey = true;
				resetAtText.SetWordingText("WORD_CONVERT_ITEM_REFRESH", _viewModel.GetResetAtMessage());
				_resetAtText.Show();
			}
			else
			{
				resetAtText.Hide();
			}
		}

		private void SetupEndAt()
		{
			bool isLimited = _viewModel.IsLimited;
			global::Sekai.UI.CustomTextMesh endAtText = _endAtText;
			if (isLimited)
			{
				endAtText.UseWordingKey = true;
				endAtText.SetWordingText("WORD_CONVERT_ITEM_END_AT", _viewModel.GetEndAtMessage());
				_endAtText.Show();
			}
			else
			{
				endAtText.Hide();
			}
		}

		private void SetupInfo()
		{
			_notEnoughConsumedResourceObj.SetActive(value: false);
			_soldOutObj.SetActive(value: false);
			_lockedObj.SetActive(value: false);
			if (_viewModel.IsReleased)
			{
				global::UnityEngine.GameObject gameObject;
				if (_viewModel.HasConvertibleCount)
				{
					if (_viewModel.EnoughConsumedResources)
					{
						return;
					}
					gameObject = _notEnoughConsumedResourceObj;
				}
				else
				{
					gameObject = _soldOutObj;
				}
				gameObject.SetActive(value: true);
			}
			else
			{
				SetupLocked();
			}
		}

		private void SetupBalloon()
		{
			_notEnoughConsumedResourceBalloon.Enable = false;
			_shortenByJoinedPassBalloon.Enable = false;
			if (_viewModel.ShowsNotEnoughResourceBalloon())
			{
				_notEnoughConsumedResourceBalloon.Enable = true;
			}
			else if (_viewModel.ShowsShortenByJoinedPassBalloon())
			{
				_shortenByJoinedPassBalloon.Enable = true;
				MysekaiConvertFurnitureItemSelectDetailViewModel viewModel = _viewModel;
				_shortenByJoinedPassBalloon.MessageText = viewModel.GetShortenByJoinedPassMessage();
			}
		}

		private void SetupLocked()
		{
			_lockedObj.SetActive(value: true);
			_lockedButton.RemoveAllAndAddListener(ShowLockedBalloon);
			_lockedBalloon.Initialize();
		}

		private void ShowLockedBalloon()
		{
			_lockedBalloon.Show();
		}

		public void Dispose()
		{
		}
	}
}
