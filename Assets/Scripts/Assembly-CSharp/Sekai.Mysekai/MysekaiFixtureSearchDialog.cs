using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiFixtureSearchDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _tabGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] _pages;

		[global::UnityEngine.SerializeField]
		private FixtureTagSearch _fixtureTagSearch;

		[global::UnityEngine.SerializeField]
		private FixtureCharacterSearch _fixtureCharacterSearch;

		private global::System.Action _onApplyFilter;

		private MysekaiFixtureFilteredData.SearchTargetType _type;

		public void Setup(global::System.Action onApplyFilter, bool isShowNotCreatedFilter, MysekaiFixtureFilteredData.SearchTargetType type)
		{
			MysekaiFixtureFilteredData filteredData = MysekaiFixtureFilteredData.LoadFromStorage(type).Clone();
			_type = type;
			_tabGroup.OnSelectedIndexChanged = OnSelectedTab;
			_tabGroup.InitializeSelectIndex(0);
			_onApplyFilter = onApplyFilter;
			_fixtureTagSearch.Setup(filteredData, isShowNotCreatedFilter);
			_fixtureCharacterSearch.Setup(filteredData);
		}

		public void OnSelectedTab(int index)
		{
			global::UnityEngine.GameObject[] pages = _pages;
			int num = 0;
			long num2 = 0L;
			while (num < pages.Length)
			{
				pages[(nint)num2].SetActive(index == num);
				pages = _pages;
				num++;
				num2++;
			}
		}

		protected override void OnFinishOpenAnimation()
		{
			base.OnFinishOpenAnimation();
			FixtureTagSearch fixtureTagSearch = _fixtureTagSearch;
			fixtureTagSearch.RefreshFilterView();
			fixtureTagSearch.RefreshTagListView(resetScrollPosition: false);
		}

		protected override void OnClickOK()
		{
			base.OnClickOK();
			MysekaiFixtureFilteredData mysekaiFixtureFilteredData = MysekaiFixtureFilteredData.LoadFromStorage(_type);
			mysekaiFixtureFilteredData.TagIds = _fixtureTagSearch._filteredData.TagIds;
			mysekaiFixtureFilteredData.SetUnCheckedCharacterData(_fixtureCharacterSearch.GetUnCheckedIds());
			mysekaiFixtureFilteredData.IsNotCreatedFilter = _fixtureTagSearch._filteredData.IsNotCreatedFilter;
			MysekaiFixtureFilteredData.SaveToStorage(mysekaiFixtureFilteredData, _type);
			_onApplyFilter?.Invoke();
		}

		public override void Close()
		{
			_fixtureTagSearch.Dispose();
			base.Close();
		}

		public void Dispose()
		{
			_fixtureTagSearch.Dispose();
		}
	}
}
