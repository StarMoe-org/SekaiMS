using System;
using Sekai.UI;

namespace Sekai.Mysekai.ContentList
{
	public interface ISiteEditContentListView : global::System.IDisposable
	{
		void UpdateView();

		float GetCellWidth();

		float GetHorizontalSpacing();

		void ReCreateViewItem(int columCount);

		bool GetScrollable();

		void ResetListViewContentPosition();

		void Show();

		void Hide();

		void OnExecuteAllCell(global::System.Action<global::Sekai.UI.ListViewItem, int> onExecuteAllCell, bool isSetFirstIndex);

		void OnExecutePickCell(int index, global::System.Action<global::Sekai.UI.ListViewItem, int> onExecutePickCell);

		void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex);

		void SetOnCreateCell(global::System.Action<int> onCreateCell);
	}
}
