using System.Collections.Generic;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFurnitureItemSelectListView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller _scroller;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _emptyText;

		private global::System.Collections.Generic.IList<global::Sekai.Mysekai.MysekaiConvertFurnitureItemSelectListCellData> _cellDataList;

		public void Setup(global::System.Collections.Generic.IList<global::Sekai.Mysekai.MysekaiConvertFurnitureItemSelectListCellData> cellDataList, bool resetContentPosition)
		{
			_cellDataList = cellDataList;
			SetupScroller(resetContentPosition);
			global::System.Collections.Generic.IList<global::Sekai.Mysekai.MysekaiConvertFurnitureItemSelectListCellData> cellDataList2 = _cellDataList;
			_emptyText.enabled = cellDataList2.IsNullOrEmpty();
		}

		private void SetupScroller(bool resetContentPosition)
		{
			_scroller.onUpdateItem.RemoveAllListeners();
			_scroller.onUpdateItem.AddListener(OnUpdateItem);
			_scroller.Vertical = true;
			global::System.Collections.Generic.IList<global::Sekai.Mysekai.MysekaiConvertFurnitureItemSelectListCellData> cellDataList = _cellDataList;
			_scroller.Refresh(cellDataList.Count, resetContentPosition);
		}

		private void OnUpdateItem(int dataIndex, int itemIndex, global::UnityEngine.GameObject instance)
		{
			MysekaiConvertFurnitureItemSelectListCell component = instance.GetComponent<MysekaiConvertFurnitureItemSelectListCell>();
			if (component != null)
			{
				component.Setup(_cellDataList[dataIndex]);
			}
		}
	}
}
