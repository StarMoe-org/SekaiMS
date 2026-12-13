using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class DebugModelRoomFixtureListDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView _listView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.FreeWordFilterContent _freeWordFilterContent;

		private global::Sekai.ApiData.MasterMysekaiFixture _selectedFixture;

		private global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixture> _allFixtures = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixture>();

		private global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixture> _filterdFixtureList = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixture>();

		private global::System.Action<global::Sekai.ApiData.MasterMysekaiFixture> _onClickOK;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.DebugFixtureCell> _allCells = new global::System.Collections.Generic.List<global::Sekai.Mysekai.DebugFixtureCell>();

		private DebugFixtureCell _selectedCell;

		public void Initialize(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixture> fixtures, global::System.Action<global::Sekai.ApiData.MasterMysekaiFixture> onClickOK)
		{
			_allFixtures = fixtures;
			_filterdFixtureList = _allFixtures;
			_allCells = new global::System.Collections.Generic.List<global::Sekai.Mysekai.DebugFixtureCell>();
			_listView.OnCreateCell = OnSetupListViewCell;
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixture> allFixtures = _allFixtures;
			_listView.CreateViewItem(allFixtures.Count);
			_listView.SetContentPosition(global::UnityEngine.Vector2.zero);
			_onClickOK = onClickOK;
			_freeWordFilterContent.Clear();
			SetupFilterContent();
		}

		private void OnSetupListViewCell(global::Sekai.UI.ListViewItem item, int index)
		{
			DebugFixtureCell debugFixtureCell = ((item is not null) ? (item as DebugFixtureCell) : null);
			if (debugFixtureCell == null)
			{
				global::CP.LogUtility.LogError("Failed to cast TicketExchangeCell.");
				return;
			}
			debugFixtureCell.Setup(_filterdFixtureList[index], OnClickCell);
			_allCells.Add(debugFixtureCell);
		}

		private void OnClickCell(string fixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture selectedFixture = _selectedFixture;
			if (selectedFixture != null && !(selectedFixture.id.ToString() != fixtureId))
			{
				_selectedFixture = null;
				_selectedCell = null;
				return;
			}
			if (_selectedCell != null)
			{
				_selectedCell.SetSelected(isSelected: false);
			}
			_selectedFixture = _allFixtures.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiFixture fixture) =>
			{
				if (fixture == null)
				{
					throw new global::System.NullReferenceException();
				}
				return fixture.id.ToString() == fixtureId;
			});
			_selectedCell = _allCells.FirstOrDefault((DebugFixtureCell cell) => cell.FixtureName == fixtureId);
		}

		private void SetupFilterContent()
		{
			_freeWordFilterContent.OnFiltered = (string freeWord) =>
			{
				_filterdFixtureList = _allFixtures.Where((global::Sekai.ApiData.MasterMysekaiFixture fixture) => fixture.name.Contains(freeWord) || fixture.assetbundleName.Contains(freeWord)).ToList();
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixture> filterdFixtureList = _filterdFixtureList;
				_listView.CreateViewItem(filterdFixtureList.Count);
				_listView.SetContentPosition(global::UnityEngine.Vector2.zero);
			};
		}

		protected override void OnClickOK()
		{
			base.OnClickOK();
			_onClickOK?.Invoke(_selectedFixture);
		}

		protected override void OnCloseExternal()
		{
			_onClickOK = null;
			Close();
		}
	}
}
