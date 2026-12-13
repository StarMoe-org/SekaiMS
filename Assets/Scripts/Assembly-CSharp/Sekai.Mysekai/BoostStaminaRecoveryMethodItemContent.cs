using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class BoostStaminaRecoveryMethodItemContent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsNumberChanger _numberChangers;

		private global::System.Collections.Generic.List<global::Sekai.UI.LiveBoostRecoverListCell.ViewData> _cellDataList;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.FixedSizeReuseScroller _listView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nothing;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _balloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _warningMessage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _currentBoostText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _afterBoostText;

		[global::UnityEngine.SerializeField]
		private MysekaiStaminaView _beforeBoostStaminaView;

		[global::UnityEngine.SerializeField]
		private MysekaiStaminaView _afterBoostStaminaView;

		private int _currentBoost;

		private int _maxBoost;

		private int _afterBoost;

		public global::System.Action OnUpdateItem;

		public void Setup()
		{
			int num = (_currentBoost = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiStamina.boostStamina);
			_numberChangers.SetUp(num, num);
			int maxBoost = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminas().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiStamina x) => x.StaminaType == global::Sekai.MysekaiStaminaType.boost)?.maxStamina ?? 0;
			_afterBoost = _currentBoost;
			global::Sekai.UI.CustomTextMesh currentBoostText = _currentBoostText;
			_maxBoost = maxBoost;
			currentBoostText.SetText(_currentBoost.ToString());
			_afterBoostText.SetText(_afterBoost.ToString());
			CreateData();
			_listView.onUpdateItem.RemoveAllListeners();
			_listView.onUpdateItem.AddListener((int dataIndex, int itemIndex, global::UnityEngine.GameObject item) =>
			{
				global::Sekai.UI.LiveBoostRecoverListCell component = item.GetComponent<global::Sekai.UI.LiveBoostRecoverListCell>();
				component.OnGetItemSelectNumMax = OnGetItemSelectNumMax;
				component.OnChangeSelectedItem = OnChangeSelectedItem;
				int currentBoost = _currentBoost;
				int selectedItemValue = GetSelectedItemValue();
				global::System.Collections.Generic.List<global::Sekai.UI.LiveBoostRecoverListCell.ViewData> cellDataList2 = _cellDataList;
				_afterBoost = selectedItemValue + currentBoost;
				int currentBoost2 = _currentBoost;
				int maxBoost2 = _maxBoost;
				component.Setup(cellDataList2[dataIndex], currentBoost2 < maxBoost2 && maxBoost2 > selectedItemValue + currentBoost);
			});
			global::System.Collections.Generic.List<global::Sekai.UI.LiveBoostRecoverListCell.ViewData> cellDataList = _cellDataList;
			_listView.Refresh(cellDataList.Count);
			OnChangeSelectedItem();
			_warningMessage.enabled = false;
			_nothing.enabled = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.BoostItemList.IsNullOrEmpty();
		}

		private void UpdateBoostStaminaViewAfterConversion(int afterBoostStaminaValue)
		{
			(StaminaData, int) staminaData = HarvestUtility.GetStaminaData();
			MysekaiStaminaView beforeBoostStaminaView = _beforeBoostStaminaView;
			StaminaData staminaData2 = default;
			beforeBoostStaminaView.UpdateStaminaView(new StaminaData(staminaData.Item1.normal, staminaData.Item1.enhance, 0), 0);
			(StaminaData, int) tuple = ConvertLiveBonusToBoostStamina(staminaData.Item1, afterBoostStaminaValue);
			_afterBoostStaminaView.UpdateStaminaView(tuple.Item1, tuple.Item2, isForceBoostView: true);
			(float, float, float) staminaGageRate = HarvestUtility.GetStaminaGageRate(staminaData.Item1);
			MysekaiStaminaView beforeBoostStaminaView2 = _beforeBoostStaminaView;
			StaminaData staminaData3 = default;
			beforeBoostStaminaView2.UpdateStaminaGageRate(new StaminaData(staminaData.Item1.normal, staminaData.Item1.enhance, 0), staminaGageRate.Item1, staminaGageRate.Item2, 0f);
			(float, float, float) staminaGageRate2 = HarvestUtility.GetStaminaGageRate(tuple.Item1);
			_afterBoostStaminaView.UpdateStaminaGageRate(tuple.Item1, staminaGageRate2.Item1, staminaGageRate.Item2, staminaGageRate2.Item3, isBoostMode: true);
		}

		protected virtual void CreateData()
		{
			global::System.Collections.Generic.List<global::Sekai.UI.LiveBoostRecoverListCell.ViewData> cellDataList = _cellDataList;
			if (cellDataList == null)
			{
				_cellDataList = new global::System.Collections.Generic.List<global::Sekai.UI.LiveBoostRecoverListCell.ViewData>();
				cellDataList = _cellDataList;
			}
			int count = cellDataList.Count;
			cellDataList.Clear();
			global::Sekai.UserBoostItem[] boostItemList = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.BoostItemList;
			if (boostItemList.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.UserBoostItem userBoostItem = boostItemList[(nint)num];
				global::Sekai.MasterBoostItem masterBoostItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBoostItem(userBoostItem.boostItemId);
				if (masterBoostItem != null && userBoostItem.quantity != 0)
				{
					global::Sekai.ApiData.MasterMysekaiStaminaRecovery masterMysekaiStaminaRecovery = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiStaminaRecovery();
					int recoveryValue = masterBoostItem.recoveryValue;
					int boostQuantity = masterMysekaiStaminaRecovery.boostQuantity;
					int recoveryBoostStamina = masterMysekaiStaminaRecovery.recoveryBoostStamina;
					int quantity = userBoostItem.quantity;
					string itemName = masterBoostItem.name;
					int id = masterBoostItem.id;
					int seq = masterBoostItem.seq;
					int num3 = recoveryBoostStamina * recoveryValue;
					int num4 = boostQuantity;
					int num5 = num3;
					global::Sekai.UI.LiveBoostRecoverListCell.ViewData viewData = new global::Sekai.UI.LiveBoostRecoverListCell.ViewData(id, quantity, itemName, num4 switch
					{
						0 => 0, 
						-1 => -num5, 
						_ => num5 / num4, 
					}, 0, seq);
					viewData.UserResource = new global::Sekai.UserResource(masterBoostItem.id, "boost_item", 0, userBoostItem.quantity);
					_cellDataList.Add(viewData);
				}
				if (num2 + 1 >= boostItemList.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private int GetSelectedItemValue()
		{
			return _cellDataList.Sum((global::Sekai.UI.LiveBoostRecoverListCell.ViewData t) => t.ItemValue * t.ItemSelectNum);
		}

		private void OnChangeSelectedItem()
		{
			int currentBoost = _currentBoost;
			int selectedItemValue = GetSelectedItemValue();
			_afterBoost = selectedItemValue + currentBoost;
			int currentBoost2 = _currentBoost;
			int maxBoost = _maxBoost;
			_balloon.SetActive((currentBoost2 >= maxBoost) | (maxBoost <= selectedItemValue + currentBoost));
			_warningMessage.enabled = (currentBoost2 >= maxBoost) | (maxBoost <= selectedItemValue + currentBoost);
			int maxBoost2 = _maxBoost;
			int afterBoost = _afterBoost;
			global::Sekai.UIPartsNumberChanger numberChangers = _numberChangers;
			_afterBoost = ((afterBoost >= 0) ? ((afterBoost <= maxBoost2) ? afterBoost : maxBoost2) : 0);
			numberChangers.SetUp(_currentBoost, (afterBoost >= 0) ? ((afterBoost <= maxBoost2) ? afterBoost : maxBoost2) : 0);
			_afterBoostText.SetText(_afterBoost.ToString());
			foreach (global::UnityEngine.RectTransform item in (global::System.Collections.Generic.IEnumerable<global::UnityEngine.RectTransform>)(global::UnityEngine.RectTransform[])_listView.GetPoolItemAll())
			{
				item.GetComponent<global::Sekai.UI.LiveBoostRecoverListCell>().SetSlider(currentBoost2 < maxBoost && maxBoost > selectedItemValue + currentBoost);
			}
			OnUpdateItem?.Invoke();
			UpdateBoostStaminaViewAfterConversion(_afterBoost);
		}

		private int OnGetItemSelectNumMax(global::Sekai.UI.LiveBoostRecoverListCell.ViewData data)
		{
			int num = _cellDataList.Where((global::Sekai.UI.LiveBoostRecoverListCell.ViewData t) =>
			{
				global::Sekai.UI.LiveBoostRecoverListCell.ViewData viewData3 = data;
				return t.ItemId != viewData3.ItemId;
			}).Sum((global::Sekai.UI.LiveBoostRecoverListCell.ViewData t) => t.ItemValue * t.ItemSelectNum);
			global::Sekai.UI.LiveBoostRecoverListCell.ViewData viewData = data;
			int currentBoost = _currentBoost;
			int maxBoost = _maxBoost;
			int itemValue = viewData.ItemValue;
			global::Sekai.UI.LiveBoostRecoverListCell.ViewData viewData2 = data;
			int itemNum = viewData2.ItemNum;
			int itemSelectNum = viewData2.ItemSelectNum;
			int num2;
			if ((float)global::System.Math.Ceiling((float)(maxBoost - (currentBoost + num)) / (float)itemValue) == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = (float)global::System.Math.Ceiling((float)(maxBoost - (currentBoost + num)) / (float)itemValue);
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int num4;
			if (num2 < itemNum)
			{
				if ((float)global::System.Math.Ceiling((float)(maxBoost - (currentBoost + num)) / (float)itemValue) == float.PositiveInfinity)
				{
					num4 = int.MinValue;
				}
				else
				{
					float num5 = (float)global::System.Math.Ceiling((float)(maxBoost - (currentBoost + num)) / (float)itemValue);
					num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
			}
			else
			{
				num4 = itemNum;
			}
			int result;
			if (num4 < itemSelectNum)
			{
				result = itemSelectNum;
			}
			else
			{
				int num6;
				if ((float)global::System.Math.Ceiling((float)(maxBoost - (currentBoost + num)) / (float)itemValue) == float.PositiveInfinity)
				{
					num6 = int.MinValue;
				}
				else
				{
					float num7 = (float)global::System.Math.Ceiling((float)(maxBoost - (currentBoost + num)) / (float)itemValue);
					num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
				}
				if (num6 < itemNum)
				{
					if ((float)global::System.Math.Ceiling((float)(maxBoost - (currentBoost + num)) / (float)itemValue) == float.PositiveInfinity)
					{
						result = int.MinValue;
					}
					else
					{
						float num8 = (float)global::System.Math.Ceiling((float)(maxBoost - (currentBoost + num)) / (float)itemValue);
						result = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
					}
				}
				else
				{
					result = itemNum;
				}
			}
			return result;
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.SendData> GetSelectingItemSendDataList()
		{
			return _cellDataList.Select((global::Sekai.UI.LiveBoostRecoverListCell.ViewData celldata) => new SendData
			{
				Quantity = celldata.ItemSelectNum,
				ResourceId = celldata.ItemId
			}).ToList();
		}

		private (StaminaData staminaData, int boostStaminaStock) ConvertLiveBonusToBoostStamina(StaminaData staminaData, int afterBoostStaminaValue)
		{
			int boostStaminaStockCount = HarvestUtility.GetBoostStaminaStockCount(afterBoostStaminaValue);
			StaminaData staminaData2 = default;
			staminaData2 = new StaminaData(staminaData.normal, staminaData.enhance, afterBoostStaminaValue);
			(StaminaData, int) tuple = default;
			return (staminaData: staminaData2, boostStaminaStock: boostStaminaStockCount);
		}
	}
}
