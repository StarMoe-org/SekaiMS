using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai;
using Sekai.Mysekai.Inventory;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MysekaiInventoryScrapFixtureDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private UIPartsItemThumbnail _item;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _itemLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _wordLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost _selectCountSlider;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.Inventory.DisassembleRewardPreview disassembleRewardPreview;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _resourceRoot;

		[global::UnityEngine.SerializeField]
		private UIPartsItemThumbnail _recycleReward;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _txtLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _titleLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _beforeFixturesNum;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _afterFixturesNum;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _coinGetNum;

		private UIPartsSelectNumberItemCell.ViewData _viewData;

		private global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData _fixtureThumbnailData;

		private global::System.Collections.Generic.List<global::Sekai.UserResource> presentList;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(UIPartsSelectNumberItemCell.ViewData viewData, string description, global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData data, int selectedNum)
		{
			if (viewData != null)
			{
				_fixtureThumbnailData = data;
				await SetupBase(viewData, description);
				SetupFixture(data, selectedNum);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask Setup(UIPartsSelectNumberItemCell.ViewData viewData, string description, string word, string title, ResourceBoxDetail resourceBoxDetail, int selectedNum)
		{
			if (viewData != null)
			{
				await SetupBase(viewData, description);
				SetupOther(resourceBoxDetail, selectedNum, word, title);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupBase(UIPartsSelectNumberItemCell.ViewData viewData, string description)
		{
			_viewData = viewData;
			_itemLabel.text = viewData.ItemName;
			global::Sekai.Mysekai.MysekaiInventoryUtility.SetSelectedNum(1);
			if (description != "")
			{
				_txtLabel.text = description;
			}
			await SetCellData();
			int itemNum = viewData.ItemNum;
			_beforeFixturesNum.text = itemNum.ToString();
			int itemNum2 = viewData.ItemNum;
			int itemSelectNum = viewData.ItemSelectNum;
			_afterFixturesNum.text = (itemNum2 - itemSelectNum).ToString();
		}

		private void SetupOther(ResourceBoxDetail resourceBoxDetail, int selectedNum, string word, string title)
		{
			disassembleRewardPreview.gameObject.SetActive(value: false);
			ResourceBoxDetail resourceBoxDetail2 = resourceBoxDetail;
			UserResource userResource = new UserResource(resourceBoxDetail2.resourceId, resourceBoxDetail2.ResourceType, 0, resourceBoxDetail2.resourceQuantity * selectedNum);
			_recycleReward.Setup(userResource, isTapToDetail: true);
			_recycleReward.gameObject.SetActive(value: true);
			_recycleReward.ShowInnerText(isShow: false);
			ResourceBoxDetail resourceBoxDetail3 = resourceBoxDetail;
			_coinGetNum.text = resourceBoxDetail3.resourceQuantity.ToString();
			_wordLabel.text = word;
			_titleLabel.text = title;
			SetCount(_viewData.ItemNum, (int num) =>
			{
				ResourceBoxDetail resourceBoxDetail4 = resourceBoxDetail;
				userResource = new UserResource(resourceBoxDetail4.resourceId, resourceBoxDetail4.ResourceType, 0, resourceBoxDetail4.resourceQuantity * num);
				_recycleReward.Setup(userResource, isTapToDetail: true);
				MysekaiInventoryScrapFixtureDialog mysekaiInventoryScrapFixtureDialog = this;
				int itemNum = mysekaiInventoryScrapFixtureDialog._viewData.ItemNum;
				mysekaiInventoryScrapFixtureDialog._afterFixturesNum.text = (itemNum - num).ToString();
				MysekaiInventoryScrapFixtureDialog mysekaiInventoryScrapFixtureDialog2 = this;
				int resourceQuantity = resourceBoxDetail.resourceQuantity;
				mysekaiInventoryScrapFixtureDialog2._coinGetNum.text = (resourceQuantity * num).ToString();
				global::Sekai.Mysekai.MysekaiInventoryUtility.SetSelectedNum(num);
			});
		}

		private void SetupFixture(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData data, int selectedNum)
		{
			global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource disassembleData = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureDisassembleResource(data.MasterFixture.id);
			int quantity;
			global::System.Action<int> onChangeSliderValue;
			if (disassembleData != null)
			{
				_resourceRoot.SetActive(value: true);
				disassembleRewardPreview.gameObject.SetActive(value: false);
				UserResource userResource = global::Sekai.Mysekai.Inventory.DisassembleUtility.CalcDisassembleRewardFromDisassembleMaster(disassembleData, selectedNum);
				_recycleReward.Setup(userResource, isTapToDetail: true);
				_recycleReward.gameObject.SetActive(value: true);
				_recycleReward.ShowInnerText(isShow: false);
				UserResource userResource2 = userResource;
				_coinGetNum.text = userResource2.quantity.ToString();
				quantity = _viewData.ItemNum;
				onChangeSliderValue = (int num2) =>
				{
					userResource = global::Sekai.Mysekai.Inventory.DisassembleUtility.CalcDisassembleRewardFromDisassembleMaster(disassembleData, num2);
					_recycleReward.Setup(userResource, isTapToDetail: true);
					MysekaiInventoryScrapFixtureDialog mysekaiInventoryScrapFixtureDialog = this;
					int itemNum = mysekaiInventoryScrapFixtureDialog._viewData.ItemNum;
					mysekaiInventoryScrapFixtureDialog._afterFixturesNum.text = (itemNum - num2).ToString();
					MysekaiInventoryScrapFixtureDialog mysekaiInventoryScrapFixtureDialog2 = this;
					UserResource userResource3 = userResource;
					if (userResource3 == null)
					{
						throw new global::System.NullReferenceException();
					}
					mysekaiInventoryScrapFixtureDialog2._coinGetNum.text = userResource3.quantity.ToString();
					global::Sekai.Mysekai.MysekaiInventoryUtility.SetSelectedNum(num2);
				};
			}
			else
			{
				int num = disassembleRewardPreview.Setup(data, selectedNum);
				disassembleRewardPreview.gameObject.SetActive(value: true);
				_resourceRoot.SetActive(value: false);
				_recycleReward.gameObject.SetActive(value: false);
				quantity = data.quantity;
				onChangeSliderValue = (int num3) =>
				{
					int num2 = disassembleRewardPreview.Setup(data, num3);
					MysekaiInventoryScrapFixtureDialog mysekaiInventoryScrapFixtureDialog = this;
					int itemNum = mysekaiInventoryScrapFixtureDialog._viewData.ItemNum;
					mysekaiInventoryScrapFixtureDialog._afterFixturesNum.text = (itemNum - num3).ToString();
					global::Sekai.Mysekai.MysekaiInventoryUtility.SetSelectedNum(num3);
				};
			}
			SetCount(quantity, onChangeSliderValue);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetCellData()
		{
			await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1);
			UIPartsItemThumbnail item = _item;
			if (item is not null)
			{
				if (item is global::Sekai.Mysekai.UIPartsFixtureThumbnail)
				{
					global::Sekai.Mysekai.UIPartsFixtureThumbnail uIPartsFixtureThumbnail = item as global::Sekai.Mysekai.UIPartsFixtureThumbnail;
					global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = _fixtureThumbnailData;
					if (fixtureThumbnailData != null)
					{
						uIPartsFixtureThumbnail.Setup(fixtureThumbnailData, global::Sekai.UI.SeType.None);
						goto IL_01b3;
					}
				}
				item.Setup(_viewData.UserResource, isTapToDetail: true);
			}
			else
			{
				if (_viewData == null)
				{
					throw new global::System.NullReferenceException();
				}
				throw new global::System.NullReferenceException();
			}
			IL_01b3:
			_item.ShowInnerText(isShow: false);
		}

		private void SetCount(int quantity, global::System.Action<int> onChangeSliderValue)
		{
			global::Sekai.UI.UIPartsSelectCost.ViewData data = new global::Sekai.UI.UIPartsSelectCost.ViewData(1, 1, quantity, onChangeSliderValue);
			_selectCountSlider.Setup(data);
		}
	}
}
