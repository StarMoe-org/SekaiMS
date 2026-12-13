using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class UIPartsMysekaiConvertItem : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _baseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _blahImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsItemThumbnail _convertItemThumbnail;

		public void Setup(IMysekaiConvertItemModel convertItemModel)
		{
			if (convertItemModel != null)
			{
				SetupImage();
				SetupThumbnail(convertItemModel);
				Show();
			}
			else
			{
				Hide();
			}
		}

		public void SetupEmpty()
		{
			_baseImage.enabled = false;
			_blahImage.enabled = false;
			_convertItemThumbnail.Hide();
		}

		private void SetupImage()
		{
			_baseImage.enabled = true;
			_blahImage.enabled = true;
			_blahImage.sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_convert_furniture", "blah_circle_wh");
		}

		private void SetupThumbnail(IMysekaiConvertItemModel convertItemModel)
		{
			global::Sekai.UIPartsItemThumbnail convertItemThumbnail;
			if (convertItemModel != null)
			{
				if (!(convertItemModel is MysekaiConvertNormalItemModel))
				{
					if (!(convertItemModel is MysekaiConvertBlueprintItemModel))
					{
						if (convertItemModel is MysekaiConvertRecordItemModel)
						{
							MysekaiConvertRecordItemModel mysekaiConvertRecordItemModel = convertItemModel as MysekaiConvertRecordItemModel;
							_convertItemThumbnail.Setup(mysekaiConvertRecordItemModel.ThumbnailAssetBundleName.Item1, mysekaiConvertRecordItemModel.ThumbnailAssetBundleName.Item2, isTapToDetail: true);
						}
					}
					else
					{
						MysekaiConvertBlueprintItemModel mysekaiConvertBlueprintItemModel = convertItemModel as MysekaiConvertBlueprintItemModel;
						bool isRandomBox = mysekaiConvertBlueprintItemModel.IsRandomBox;
						convertItemThumbnail = _convertItemThumbnail;
						if (!isRandomBox)
						{
							goto IL_01b5;
						}
						convertItemThumbnail.Setup(mysekaiConvertBlueprintItemModel.ThumbnailAssetBundleName.Item1, mysekaiConvertBlueprintItemModel.ThumbnailAssetBundleName.Item2, isTapToDetail: true);
					}
				}
				else
				{
					MysekaiConvertNormalItemModel mysekaiConvertNormalItemModel = convertItemModel as MysekaiConvertNormalItemModel;
					bool hasMultipleObtainResources = mysekaiConvertNormalItemModel.HasMultipleObtainResources;
					convertItemThumbnail = _convertItemThumbnail;
					if (!hasMultipleObtainResources)
					{
						goto IL_01b5;
					}
					convertItemThumbnail.Setup(mysekaiConvertNormalItemModel.ObtainResourceBox, isTapToDetail: true);
				}
			}
			IL_01da:
			_convertItemThumbnail.Show();
			return;
			IL_01b5:
			convertItemThumbnail.Setup(((MysekaiConvertItemModelBase)convertItemModel).SingleObtainResource, isTapToDetail: true);
			goto IL_01da;
		}

		public void Show()
		{
			_canvasGroup.alpha = 1f;
		}

		public void Hide()
		{
			_canvasGroup.alpha = 0f;
		}

		public void Dispose()
		{
			_blahImage.sprite = null;
			_convertItemThumbnail.Unload();
		}
	}
}
