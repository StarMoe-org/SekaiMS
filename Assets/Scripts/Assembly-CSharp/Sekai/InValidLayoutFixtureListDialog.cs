using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class InValidLayoutFixtureListDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView _listView;

		private global::System.Collections.Generic.List<global::Sekai.InValidLayoutFixtureListDialogCell.InValidFixtureListDialogCellData> _viewDataList = new global::System.Collections.Generic.List<global::Sekai.InValidLayoutFixtureListDialogCell.InValidFixtureListDialogCellData>();

		public override void OpenFromChain()
		{
			base.Open();
			SetupListView();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
		}

		public void Setup(global::System.Collections.Generic.List<global::Sekai.InValidLayoutFixtureListDialogCell.InValidFixtureListDialogCellData> dataList)
		{
			_viewDataList = dataList;
			if (!IsChain)
			{
				base.Open();
			}
		}

		protected override void OnFinishOpenAnimationCallback()
		{
			base.OnFinishOpenAnimationCallback();
			SetupListView();
		}

		private void SetupListView()
		{
			global::CP.SystemUtility.DelayCall(this, () =>
			{
				_listView.OnInstantiate = null;
				_listView.OnCreateCell = OnCreateCell;
				global::System.Collections.Generic.List<global::Sekai.InValidLayoutFixtureListDialogCell.InValidFixtureListDialogCellData> viewDataList = _viewDataList;
				_listView.CreateViewItem(viewDataList.Count);
				_listView.SetContentPosition(global::UnityEngine.Vector2.zero);
			}, 0.01f);
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			InValidLayoutFixtureListDialogCell inValidLayoutFixtureListDialogCell = ((item is not null) ? (item as InValidLayoutFixtureListDialogCell) : null);
			if (!(inValidLayoutFixtureListDialogCell == null))
			{
				inValidLayoutFixtureListDialogCell.Setup(_viewDataList[listIndex]);
			}
		}
	}
}
