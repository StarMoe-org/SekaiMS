using System;
using CP.Extensions;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectTabListCellData
	{
		public bool IsSelected { get; }

		public global::System.Action OnSelected { get; }

		public string TitleText { get; }

		public string IconSpriteName { get; }

		public bool ShouldShowTitleText => !TitleText.IsNullOrEmpty();

		public bool ShouldShowIconImage => !IconSpriteName.IsNullOrEmpty();

		public MysekaiBGMSelectTabListCellData(bool isSelected, global::System.Action onSelected, string titleText, string iconSpriteName)
		{
			IsSelected = isSelected;
			OnSelected = onSelected;
			TitleText = titleText;
			IconSpriteName = iconSpriteName;
		}
	}
}
