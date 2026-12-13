using System;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFurnitureItemSelectListCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsItemThumbnail _itemThumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectedButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _notEnoughConsumedResourceObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _soldOutObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _lockedObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonBalloon _lockedBalloon;

		private MysekaiConvertFurnitureItemSelectListCellData _cellData;

		public void Setup(MysekaiConvertFurnitureItemSelectListCellData cellData)
		{
			_cellData = cellData;
			SetupObtainedItemThumbnail();
			SetupInfo();
			SetupSelectedButton();
			RefreshFrame();
		}

		private void SetupObtainedItemThumbnail()
		{
			try
			{
				IMysekaiConvertItemModel mysekaiConvertItemModel = _cellData.MysekaiConvertItemModel;
				if (mysekaiConvertItemModel == null)
				{
					return;
				}
				if (!(mysekaiConvertItemModel is MysekaiConvertNormalItemModel))
				{
					if (!(mysekaiConvertItemModel is MysekaiConvertBlueprintItemModel))
					{
						MysekaiConvertRecordItemModel mysekaiConvertRecordItemModel = mysekaiConvertItemModel as MysekaiConvertRecordItemModel;
						if (mysekaiConvertItemModel is MysekaiConvertRecordItemModel)
						{
							_itemThumbnail.Setup(mysekaiConvertRecordItemModel.ThumbnailAssetBundleName.Item1, mysekaiConvertRecordItemModel.ThumbnailAssetBundleName.Item2, isTapToDetail: true);
						}
						return;
					}
					MysekaiConvertBlueprintItemModel mysekaiConvertBlueprintItemModel = mysekaiConvertItemModel as MysekaiConvertBlueprintItemModel;
					global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType obtainMysekaiBlueprintType = mysekaiConvertBlueprintItemModel.ObtainMysekaiBlueprintType;
					global::Sekai.UIPartsItemThumbnail itemThumbnail = _itemThumbnail;
					if (obtainMysekaiBlueprintType == global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.white_blueprint)
					{
						itemThumbnail.Setup(mysekaiConvertBlueprintItemModel.SingleObtainResource, isTapToDetail: true);
					}
					else
					{
						itemThumbnail.Setup(mysekaiConvertBlueprintItemModel.ThumbnailAssetBundleName.Item1, mysekaiConvertBlueprintItemModel.ThumbnailAssetBundleName.Item2, isTapToDetail: true);
					}
				}
				else
				{
					MysekaiConvertNormalItemModel mysekaiConvertNormalItemModel = mysekaiConvertItemModel as MysekaiConvertNormalItemModel;
					int num = mysekaiConvertNormalItemModel._obtainUserResources.Length;
					global::Sekai.UIPartsItemThumbnail itemThumbnail2 = _itemThumbnail;
					if (num > 1)
					{
						itemThumbnail2.Setup(mysekaiConvertNormalItemModel.ObtainResourceBox, isTapToDetail: true);
					}
					else
					{
						itemThumbnail2.Setup(mysekaiConvertNormalItemModel.SingleObtainResource, isTapToDetail: true);
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				_itemThumbnail.Enabled = false;
			}
		}

		private void SetupInfo()
		{
			_notEnoughConsumedResourceObj.SetActive(value: false);
			_soldOutObj.SetActive(value: false);
			_lockedObj.SetActive(value: false);
			if (_cellData.IsReleased)
			{
				global::UnityEngine.GameObject gameObject;
				if (_cellData.HasConvertibleCount)
				{
					if (_cellData.EnoughConsumedResources)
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
				_lockedObj.SetActive(value: true);
				_lockedBalloon.Initialize();
			}
		}

		private void RefreshFrame()
		{
			MysekaiConvertFurnitureItemSelectListCellData cellData = _cellData;
			_itemThumbnail.VisibleFrame = cellData.IsSelected;
		}

		private void SetupSelectedButton()
		{
			_selectedButton.OnLongPressEvent = ShowDetailDialog;
			MysekaiConvertFurnitureItemSelectListCellData cellData;
			global::Sekai.UI.CustomButton selectedButton;
			global::System.Action onClick;
			if (_cellData.IsReleased)
			{
				cellData = _cellData;
			}
			else
			{
				cellData = _cellData;
				if (cellData.IsSelected)
				{
					selectedButton = _selectedButton;
					onClick = ShowLockedBalloon;
					goto IL_00de;
				}
			}
			selectedButton = _selectedButton;
			onClick = cellData.InvokeOnSelected;
			IL_00de:
			selectedButton.RemoveAllAndAddListener(onClick);
		}

		private void ShowLockedBalloon()
		{
			_lockedBalloon.Show();
		}

		private void ShowDetailDialog()
		{
			global::Sekai.ScreenManager.Instance.Show1ButtonDialog<MysekaiConvertItemDetailDialog>(global::Sekai.DialogType.MysekaiConvertItemDetailDialog, null).Setup(_cellData.MysekaiConvertItemModel);
		}
	}
}
