using System;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectChangeVocalListCellData
	{
		public string Caption { get; }

		public string VocalText { get; }

		public bool IsReleased { get; }

		public bool IsSelected { get; }

		public int ReleaseConditionId { get; }

		public global::System.Action OnSelected { get; }

		public MysekaiBGMSelectChangeVocalListCellData(string caption, string vocalText, bool isReleased, bool isSelected, int releaseConditionId, global::System.Action onSelected)
		{
			Caption = caption;
			VocalText = vocalText;
			OnSelected = onSelected;
			IsReleased = isReleased;
			IsSelected = isSelected;
			ReleaseConditionId = releaseConditionId;
		}
	}
}
