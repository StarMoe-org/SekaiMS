using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai
{
	public class FixtureShortageDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("listView")]
		private global::Sekai.UI.ListView _listView;

		private global::System.Collections.Generic.List<global::Sekai.FixtureShortageDialogCell.FixtureShortageDialogCellData> _currentResources = new global::System.Collections.Generic.List<global::Sekai.FixtureShortageDialogCell.FixtureShortageDialogCellData>();

		public override void OpenFromChain()
		{
			base.Open();
			SetupListView();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
		}

		public void Setup(global::System.Collections.Generic.List<global::Sekai.FixtureShortageDialogCell.FixtureShortageDialogCellData> userMysekaiFixtureLayouts)
		{
			_currentResources = userMysekaiFixtureLayouts;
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
				global::System.Collections.Generic.List<global::Sekai.FixtureShortageDialogCell.FixtureShortageDialogCellData> currentResources = _currentResources;
				_listView.CreateViewItem(currentResources.Count);
				_listView.SetContentPosition(global::UnityEngine.Vector2.zero);
			}, 0.01f);
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			FixtureShortageDialogCell fixtureShortageDialogCell = ((item is not null) ? (item as FixtureShortageDialogCell) : null);
			if (!(fixtureShortageDialogCell == null))
			{
				fixtureShortageDialogCell.Setup(_currentResources[listIndex]);
			}
		}
	}
}
