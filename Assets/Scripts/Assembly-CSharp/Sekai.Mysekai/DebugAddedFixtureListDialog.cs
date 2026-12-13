using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class DebugAddedFixtureListDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView _listView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.FreeWordFilterContent _freeWordFilterContent;

		private global::System.Collections.Generic.List<string> _selectedFixtureList = new global::System.Collections.Generic.List<string>();

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.FixtureController> _allFixtureDic = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.FixtureController>();

		private global::System.Collections.Generic.List<string> _filterdFixtureList = new global::System.Collections.Generic.List<string>();

		private global::System.Action<global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.FixtureController>> _onClickOK;

		public void Initialize(global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.FixtureController> fixtures, global::System.Action<global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.FixtureController>> onClickOK)
		{
			_allFixtureDic = fixtures;
			_filterdFixtureList = _allFixtureDic.Select((global::System.Collections.Generic.KeyValuePair<string, global::Sekai.Mysekai.FixtureController> fixture) => fixture.Key).ToList();
			_listView.OnCreateCell = OnSetupListViewCell;
			global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.FixtureController> allFixtureDic = _allFixtureDic;
			_listView.CreateViewItem(allFixtureDic.Count);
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
			}
			else
			{
				debugFixtureCell.Setup(_filterdFixtureList[index], OnClickCell);
			}
		}

		private void OnClickCell(string fixtureName)
		{
			bool flag = _selectedFixtureList.Contains(fixtureName);
			global::System.Collections.Generic.List<string> selectedFixtureList = _selectedFixtureList;
			if (flag)
			{
				selectedFixtureList.Remove(fixtureName);
			}
			else
			{
				selectedFixtureList.Add(fixtureName);
			}
		}

		private void SetupFilterContent()
		{
			_freeWordFilterContent.OnFiltered = (string freeWord) =>
			{
				_filterdFixtureList = (from fixture in _allFixtureDic.Where((global::System.Collections.Generic.KeyValuePair<string, global::Sekai.Mysekai.FixtureController> fixture) =>
					{
						string value = freeWord;
						return fixture.Key.Contains(value);
					})
					select fixture.Key).ToList();
				global::System.Collections.Generic.List<string> filterdFixtureList = _filterdFixtureList;
				_listView.CreateViewItem(filterdFixtureList.Count);
				_listView.SetContentPosition(global::UnityEngine.Vector2.zero);
			};
		}

		protected override void OnClickOK()
		{
			base.OnClickOK();
			global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.FixtureController> obj = _allFixtureDic.Where((global::System.Collections.Generic.KeyValuePair<string, global::Sekai.Mysekai.FixtureController> fixture) => _selectedFixtureList.Contains(fixture.Key)).ToDictionary((global::System.Collections.Generic.KeyValuePair<string, global::Sekai.Mysekai.FixtureController> fixture) => fixture.Key, (global::System.Collections.Generic.KeyValuePair<string, global::Sekai.Mysekai.FixtureController> fixture) => fixture.Value);
			_onClickOK?.Invoke(obj);
		}

		protected override void OnCloseExternal()
		{
			_onClickOK = null;
			Close();
		}
	}
}
