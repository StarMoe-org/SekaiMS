using System.Collections.Generic;
using System.Linq;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectListViewController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private MysekaiBGMSelectListView _listView;

		[global::UnityEngine.SerializeField]
		private MysekaiBGMSelectGridView _gridView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _emptyText;

		public void Setup(global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiBGMSelectListCellData> listCellDataList)
		{
			_listView.Show();
			_listView.UpdateData(listCellDataList);
			SetupEmptyText(listCellDataList);
		}

		public void Setup(global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiBGMSelectGridCellDataGroup> gridCellDataList)
		{
			_gridView.Show();
			_gridView.UpdateData(gridCellDataList);
			SetupEmptyText(gridCellDataList);
		}

		public void ClearDataAll()
		{
			_listView.ClearData();
			_gridView.ClearData();
		}

		public void FocusToSelectedInListView()
		{
			_listView.FocusToSelected();
		}

		public void FocusToSelectedInGridView()
		{
			_gridView.FocusToSelected();
		}

		private void SetupEmptyText(global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.IMysekaiBGMSelectListFancyCellData> cellDataList)
		{
			bool flag = cellDataList.Any();
			_emptyText.SetActive(!flag);
		}

		public void HideAll()
		{
			_listView.Hide();
			_gridView.Hide();
		}
	}
}
