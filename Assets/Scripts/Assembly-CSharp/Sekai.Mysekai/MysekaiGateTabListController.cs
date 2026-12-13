using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateTabListController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller _tabListScroller;

		private MysekaiGateTabListCell.ViewData[] _tabListCellViewDataArray;

		public global::System.Action<global::Sekai.Mysekai.MysekaiGateViewType> OnChangedViewType { get; private set; }

		public void Setup(MysekaiGateViewType viewType, global::System.Action<global::Sekai.Mysekai.MysekaiGateViewType> onChangedViewType)
		{
			OnChangedViewType = onChangedViewType;
			SetupTab(viewType);
		}

		public void Setup(MysekaiGateViewType viewType)
		{
			SetupTab(viewType);
		}

		private void SetupTab(MysekaiGateViewType viewType)
		{
			_tabListCellViewDataArray = MysekaiGateUtility.CreateTabListCellViewDataArray();
			_tabListScroller.onUpdateItem.AddListener((int dataIndex, int _, global::UnityEngine.GameObject obj) =>
			{
				SetupTabCell(viewType, dataIndex, obj);
			});
			MysekaiGateTabListCell.ViewData[] tabListCellViewDataArray = _tabListCellViewDataArray;
			_tabListScroller.Refresh(tabListCellViewDataArray.Length);
		}

		private void SetupTabCell(MysekaiGateViewType viewType, int dataIndex, global::UnityEngine.GameObject obj)
		{
			MysekaiGateTabListCell component = obj.GetComponent<MysekaiGateTabListCell>();
			MysekaiGateTabListCell.ViewData viewData = _tabListCellViewDataArray[dataIndex];
			viewData.IsSelected = viewData.ViewType == viewType;
			viewData.OnSelect = OnSelectedTab;
			component.Setup(viewData);
		}

		private void OnSelectedTab(MysekaiGateViewType viewType)
		{
			OnChangedViewType?.Invoke(viewType);
		}
	}
}
