using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertItemDetailDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsItemThumbnail _itemThumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _descriptionText;

		public void Setup(IMysekaiConvertItemModel convertItemModel)
		{
			SetupItemThumbnail(convertItemModel);
			SetupName(convertItemModel);
			SetupDescription(convertItemModel);
		}

		private void SetupItemThumbnail(IMysekaiConvertItemModel convertItemModel)
		{
			if (convertItemModel == null)
			{
				return;
			}
			try
			{
				if (!(convertItemModel is MysekaiConvertNormalItemModel))
				{
					if (!(convertItemModel is MysekaiConvertBlueprintItemModel))
					{
						MysekaiConvertRecordItemModel mysekaiConvertRecordItemModel = convertItemModel as MysekaiConvertRecordItemModel;
						if (convertItemModel is MysekaiConvertRecordItemModel)
						{
							_itemThumbnail.Setup(mysekaiConvertRecordItemModel.ThumbnailAssetBundleName.Item1, mysekaiConvertRecordItemModel.ThumbnailAssetBundleName.Item2, isTapToDetail: true);
						}
					}
					else
					{
						MysekaiConvertBlueprintItemModel mysekaiConvertBlueprintItemModel = convertItemModel as MysekaiConvertBlueprintItemModel;
						_itemThumbnail.Setup(mysekaiConvertBlueprintItemModel.ThumbnailAssetBundleName.Item1, mysekaiConvertBlueprintItemModel.ThumbnailAssetBundleName.Item2, isTapToDetail: true);
					}
				}
				else
				{
					MysekaiConvertNormalItemModel mysekaiConvertNormalItemModel = convertItemModel as MysekaiConvertNormalItemModel;
					bool hasMultipleObtainResources = mysekaiConvertNormalItemModel.HasMultipleObtainResources;
					global::Sekai.UIPartsItemThumbnail itemThumbnail = _itemThumbnail;
					if (hasMultipleObtainResources)
					{
						itemThumbnail.Setup(mysekaiConvertNormalItemModel.ObtainResourceBox, isTapToDetail: true);
					}
					else
					{
						itemThumbnail.Setup(mysekaiConvertNormalItemModel.SingleObtainResource, isTapToDetail: true);
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				_itemThumbnail.Enabled = false;
			}
		}

		private void SetupName(IMysekaiConvertItemModel convertItemModel)
		{
			_nameText.SetText(convertItemModel.ObtainedItemName);
		}

		private void SetupDescription(IMysekaiConvertItemModel convertItemModel)
		{
			_descriptionText.SetText(convertItemModel.ObtainedItemDescription);
		}
	}
}
