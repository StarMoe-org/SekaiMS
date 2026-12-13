using System;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertRandomRecordSelectCellData : global::System.IDisposable
	{
		private global::System.Action<int> _onSelected;

		public int CategoryId { get; }

		public string CategoryName { get; }

		public global::Sekai.UnitType UnitType { get; }

		public int RecordCountInCategory { get; }

		public bool IsSelected { get; private set; }

		public MysekaiConvertRandomRecordSelectCellData(global::Sekai.ApiData.MasterMysekaiMusicRecordCategory masterMysekaiMusicRecordCategory, global::System.Action<int> onSelected)
		{
			CategoryId = masterMysekaiMusicRecordCategory.id;
			CategoryName = masterMysekaiMusicRecordCategory.name;
			global::Sekai.UnitType unitType = masterMysekaiMusicRecordCategory.UnitType;
			_onSelected = onSelected;
			UnitType = unitType;
			RecordCountInCategory = 0;
		}

		public void SetSelected(bool isSelected)
		{
			IsSelected = isSelected;
		}

		public void InvokeOnSelected()
		{
			_onSelected?.Invoke(CategoryId);
		}

		public void Dispose()
		{
			_onSelected = null;
		}
	}
}
