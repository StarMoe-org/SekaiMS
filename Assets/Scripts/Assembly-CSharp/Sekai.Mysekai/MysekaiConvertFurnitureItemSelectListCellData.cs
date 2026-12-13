using System;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFurnitureItemSelectListCellData
	{
		public readonly bool IsSelected;

		public IMysekaiConvertItemModel MysekaiConvertItemModel { get; }

		public global::System.Action<global::Sekai.Mysekai.IMysekaiConvertItemModel> OnSelected { get; }

		public bool IsReleased => MysekaiConvertItemModel.IsReleased;

		public bool HasConvertibleCount => MysekaiConvertItemModel.HasConvertibleCount;

		public bool EnoughConsumedResources => MysekaiConvertItemModel?.EnoughConsumedResources ?? false;

		public int RequiredConvertFixtureLevel => MysekaiConvertItemModel.RequiredConvertFixtureLevel;

		public MysekaiConvertFurnitureItemSelectListCellData(IMysekaiConvertItemModel mysekaiConvertItemModel, bool isSelected, global::System.Action<global::Sekai.Mysekai.IMysekaiConvertItemModel> onSelected)
		{
			MysekaiConvertItemModel = mysekaiConvertItemModel;
			OnSelected = onSelected;
			IsSelected = isSelected;
		}

		public void InvokeOnSelected()
		{
			OnSelected?.Invoke(MysekaiConvertItemModel);
		}
	}
}
