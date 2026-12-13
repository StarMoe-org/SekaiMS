using System;
using CP;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.Inventory
{
	public class RecycleView : global::UnityEngine.MonoBehaviour
	{
		private const int DISASSEMBLE_POSY = -84;

		private const int RECYCLE_POSY = -320;

		private const int FIXTURE_TITLE_WIDTH = 160;

		private const int MATERIAL_TITLE_WIDTH = 252;

		private const int TOOL_TITLE_WIDTH = 284;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _rectTransform;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh titleText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform titleBaseImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsNumericInputSelector _quantitySelector;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsItemThumbnail _itemIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _itemLabel;

		public void Setup(object data, global::System.Action<int> onChangeSliderValue)
		{
			if (data == null)
			{
				return;
			}
			int quantity;
			global::Sekai.UIPartsSelectNumberItemCell.ViewData viewData;
			int id;
			global::Sekai.Constants.ResourceType resourceType;
			if (data is global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData)
			{
				global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = data as global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData;
				titleText.SetWordingKey("WORD_RECYCLE_FURNITURE");
				titleText.UpdateWordingText();
				global::UnityEngine.RectTransform rectTransform = _rectTransform;
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = anchoredPosition.x,
					y = -84f
				};
				global::UnityEngine.Vector2 sizeDelta = titleBaseImage.sizeDelta;
				titleBaseImage.sizeDelta = new global::UnityEngine.Vector2
				{
					x = 160f,
					y = sizeDelta.y
				};
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixtureThumbnailData.MasterFixture.id);
				quantity = fixtureThumbnailData.quantity;
				SetupSelectedItemNum(quantity, onChangeSliderValue);
				viewData = new global::Sekai.UIPartsSelectNumberItemCell.ViewData(masterFixture.id, quantity, masterFixture.name, 0, 0);
				id = masterFixture.id;
				resourceType = global::Sekai.Constants.ResourceType.mysekai_fixture;
			}
			else
			{
				if (!(data is global::Sekai.UserResource))
				{
					return;
				}
				global::Sekai.UserResource userResource = data as global::Sekai.UserResource;
				if (userResource.ResourceType == global::Sekai.Constants.ResourceType.mysekai_material)
				{
					titleText.SetWordingKey("WORD_RECYCLE_MATERIAL");
					titleText.UpdateWordingText();
					global::UnityEngine.RectTransform rectTransform2 = _rectTransform;
					global::UnityEngine.Vector2 anchoredPosition2 = rectTransform2.anchoredPosition;
					rectTransform2.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition2.x,
						y = -320f
					};
					global::UnityEngine.Vector2 sizeDelta2 = titleBaseImage.sizeDelta;
					titleBaseImage.sizeDelta = new global::UnityEngine.Vector2
					{
						x = 252f,
						y = sizeDelta2.y
					};
					global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(userResource.resourceId);
					quantity = userResource.quantity;
					SetupSelectedItemNum(quantity, onChangeSliderValue);
					viewData = new global::Sekai.UIPartsSelectNumberItemCell.ViewData(masterMysekaiMaterial.id, quantity, masterMysekaiMaterial.name, 0, 0);
					id = masterMysekaiMaterial.id;
					resourceType = global::Sekai.Constants.ResourceType.mysekai_material;
				}
				else
				{
					if (userResource.ResourceType != global::Sekai.Constants.ResourceType.mysekai_tool)
					{
						return;
					}
					titleText.SetWordingKey("WORD_RECYCLE_TOOL");
					titleText.UpdateWordingText();
					global::UnityEngine.RectTransform rectTransform3 = _rectTransform;
					global::UnityEngine.Vector2 anchoredPosition3 = rectTransform3.anchoredPosition;
					rectTransform3.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition3.x,
						y = -320f
					};
					global::UnityEngine.Vector2 sizeDelta3 = titleBaseImage.sizeDelta;
					titleBaseImage.sizeDelta = new global::UnityEngine.Vector2
					{
						x = 284f,
						y = sizeDelta3.y
					};
					global::Sekai.ApiData.MasterMysekaiTool mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(userResource.resourceId);
					quantity = userResource.quantity;
					SetupSelectedItemNum(quantity, onChangeSliderValue);
					viewData = new global::Sekai.UIPartsSelectNumberItemCell.ViewData(mysekaiTool.id, quantity, mysekaiTool.name, 0, 0);
					id = mysekaiTool.id;
					resourceType = global::Sekai.Constants.ResourceType.mysekai_tool;
				}
			}
			viewData.UserResource = new global::Sekai.UserResource(id, resourceType, 1, quantity);
			_itemIcon.Setup(viewData.UserResource);
			_itemIcon.ShowInnerText(isShow: false);
			_itemLabel.SetText(viewData.ItemName);
		}

		private void SetupSelectedItemNum(int max, global::System.Action<int> onChangeSliderValue)
		{
			global::Sekai.UIPartsNumericInputSelector quantitySelector = _quantitySelector;
			int[] array = new int[2];
			int num = array.Length;
			array[0] = 10;
			array[1] = 1;
			quantitySelector.Setup(1, 1, max, array, string.Empty, "F0", onChangeSliderValue);
		}

		protected virtual int OnGetItemSelectNumMax(global::Sekai.UIPartsSelectNumberItemCell.ViewData data)
		{
			return data.ItemNum;
		}
	}
}
