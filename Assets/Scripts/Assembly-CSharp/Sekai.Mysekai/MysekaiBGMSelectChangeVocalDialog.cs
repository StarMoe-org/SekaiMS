using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectChangeVocalDialog : global::Sekai.SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private MysekaiBGMSelectChangeVocalListView _listView;

		public void Setup(global::System.Collections.Generic.IList<global::Sekai.Mysekai.MysekaiBGMSelectChangeVocalListCellData> cellDataList)
		{
			_listView.Setup(cellDataList);
		}
	}
}
