using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public abstract class SiteEditContentListViewBase : global::UnityEngine.MonoBehaviour, ISiteEditContentListView, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.ListView _listView;

		[global::UnityEngine.SerializeField]
		protected ContentListSortDropDown _sortDropdown;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh _nothingText;

		protected global::UnityEngine.Vector2 _backupScrollPosition = global::UnityEngine.Vector2.zero;

		private global::System.Action<int> _onCreateCell;

		public global::Sekai.UI.ListView ListView => _listView;

		protected virtual void InitializeListView()
		{
			ResetListViewContentPosition();
			float x = _backupScrollPosition.x;
			if (x != 0f || _backupScrollPosition.y != 0f)
			{
				global::Sekai.UI.ListView listView = _listView;
				float y = _backupScrollPosition.y;
				listView.SetContentPosition(new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				});
				_backupScrollPosition = global::UnityEngine.Vector2.zero;
			}
		}

		public abstract void UpdateView();

		public void SetColumnCount(int columCount)
		{
			global::Sekai.UI.ListView listView = _listView;
			if (listView.ColumnCount != columCount)
			{
				listView.ColumnCount = columCount;
			}
		}

		public float GetCellWidth()
		{
			return _listView.ListViewItemPrefab.SizeX;
		}

		public float GetHorizontalSpacing()
		{
			return _listView.HorizontalSpacing;
		}

		public void ReCreateViewItem(int columCount)
		{
			global::Sekai.UI.ListView listView = _listView;
			if (listView.ColumnCount != columCount)
			{
				int dataNum = listView.DataNum;
				listView.ColumnCount = columCount;
				listView.CreateViewItem(dataNum);
			}
		}

		public bool GetScrollable()
		{
			return _listView.ScrollRect.Scrollable;
		}

		public void ResetListViewContentPosition()
		{
			_listView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}

		protected abstract bool HasCellDataList();

		protected void SetNothingMessage()
		{
			bool flag = HasCellDataList();
			_nothingText.gameObject.SetActive(!flag);
			_nothingText.enabled = !flag;
		}

		protected void ResetBackupScrollPosition()
		{
			_backupScrollPosition = global::UnityEngine.Vector2.zero;
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public void OnExecuteAllCell(global::System.Action<global::Sekai.UI.ListViewItem, int> onExecuteAllCell, bool isSetFirstIndex)
		{
			_listView.OnExcuteAllCell(onExecuteAllCell, isSetFirstIndex);
		}

		public void OnExecutePickCell(int index, global::System.Action<global::Sekai.UI.ListViewItem, int> onExecutePickCell)
		{
			_listView.OnExcutePickCell(index, onExecutePickCell);
		}

		public virtual void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			_onCreateCell?.Invoke(listIndex);
		}

		public void SetOnCreateCell(global::System.Action<int> onCreateCell)
		{
			_onCreateCell = onCreateCell;
		}

		public abstract void Dispose();
	}
}
