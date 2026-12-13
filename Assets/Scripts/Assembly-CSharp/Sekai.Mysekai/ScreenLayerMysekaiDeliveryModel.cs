using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiDeliveryModel
	{
		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiBirthdayDeliveryViewData> _viewDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiBirthdayDeliveryViewData>();

		private int _selectedCellIndex;

		private bool _isDelivering;

		public DeliveryActionStateType CurrentActionState { get; private set; }

		public int SelectedCellIndex => _selectedCellIndex;

		public void Setup(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.BirthdayPartySiteData> siteDataList)
		{
			if (_viewDataList.Any())
			{
				int num = _viewDataList.RemoveAll((MysekaiBirthdayDeliveryViewData data) => siteDataList.All((BirthdayPartySiteData x) => x.BirthdayDeliveryId != data.BirthdayDeliveryId));
			}
			foreach (BirthdayPartySiteData siteData in siteDataList)
			{
				int num2 = _viewDataList.FindIndex((MysekaiBirthdayDeliveryViewData x) => x.BirthdayDeliveryId == siteData.BirthdayDeliveryId);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiBirthdayDeliveryViewData> viewDataList = _viewDataList;
				if (num2 != -1)
				{
					MysekaiBirthdayDeliveryViewData mysekaiBirthdayDeliveryViewData = viewDataList[num2];
					int currentCostItemQuantity = siteData.CurrentCostItemQuantity;
					MysekaiDeliveryCharacterCell.ViewData cellViewData = mysekaiBirthdayDeliveryViewData.CellViewData;
					mysekaiBirthdayDeliveryViewData.UpdateMaterialQuantity(currentCostItemQuantity);
				}
				else
				{
					viewDataList.Add(new MysekaiBirthdayDeliveryViewData(siteData, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayPartyDeliveryRewardsByPartyId(siteData.BirthdayDeliveryId)));
				}
			}
			MysekaiBirthdayDeliveryViewData mysekaiBirthdayDeliveryViewData2 = _viewDataList.FirstOrDefault((MysekaiBirthdayDeliveryViewData x) => x.CellViewData.Selected);
			if (mysekaiBirthdayDeliveryViewData2 == null)
			{
				ChangeSelectedCellIndex(0);
				return;
			}
			int num3 = _viewDataList.IndexOf(mysekaiBirthdayDeliveryViewData2);
			if (num3 != -1 && _selectedCellIndex != num3)
			{
				ChangeSelectedCellIndex(num3);
			}
		}

		public void ChangeActionState(DeliveryActionStateType newState)
		{
			CurrentActionState = newState;
		}

		public int[] GetBirthdayDeliveryIdArray()
		{
			return _viewDataList.Select((MysekaiBirthdayDeliveryViewData viewData) => viewData.BirthdayDeliveryId).ToArray();
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDeliveryCharacterCell.ViewData> GetCharacterCellViewDataList()
		{
			if (_viewDataList.IsNullOrEmpty())
			{
				return null;
			}
			return _viewDataList.Select((MysekaiBirthdayDeliveryViewData x) => x.CellViewData).ToList();
		}

		public MysekaiBirthdayDeliveryViewData GetSelectedBirthdayDeliveryData()
		{
			return _viewDataList[_selectedCellIndex];
		}

		public void ChangeSelectedCellIndex(int newCellIndex)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiBirthdayDeliveryViewData> viewDataList = _viewDataList;
			_selectedCellIndex = newCellIndex;
			for (int num = 0; num < viewDataList.Count; num++)
			{
				viewDataList[num].CellViewData.Selected = num == _selectedCellIndex;
				viewDataList = _viewDataList;
			}
		}

		public void UpdateViewData(UpdateBirthdayPartyProgressViewEventData eventData)
		{
			_viewDataList[_selectedCellIndex].UpdateViewData(eventData);
		}

		public void ResetAnimationTime()
		{
			_viewDataList[_selectedCellIndex].ResetAnimationTime();
		}
	}
}
