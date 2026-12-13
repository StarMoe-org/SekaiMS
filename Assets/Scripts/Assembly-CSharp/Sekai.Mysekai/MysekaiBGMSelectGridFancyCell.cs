using System;
using FancyScrollView;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectGridFancyCell : global::FancyScrollView.FancyCell<global::Sekai.Mysekai.MysekaiBGMSelectGridCellDataGroup, global::Sekai.Mysekai.MysekaiBGMSelectListViewContext>
	{
		[global::UnityEngine.SerializeField]
		private MysekaiBGMSelectGridCell[] _gridCells;

		public override void UpdateContent(MysekaiBGMSelectGridCellDataGroup cellDataGroup)
		{
			Setup(cellDataGroup);
		}

		private void Setup(MysekaiBGMSelectGridCellDataGroup cellDataGroup)
		{
			MysekaiBGMSelectGridCell[] gridCells = _gridCells;
			long num = 4L;
			while (true)
			{
				if (num + -4L >= gridCells.Length)
				{
					return;
				}
				MysekaiBGMSelectGridCellData[] cellDataList = cellDataGroup.CellDataList;
				int num2 = cellDataList.Length;
				if (num + -4L < num2)
				{
					if ((uint)(num + -4L) >= (uint)num2)
					{
						break;
					}
					gridCells[(nint)(num + -4L)].Setup(cellDataList[(nint)(num + -4L)]);
				}
				else
				{
					gridCells[(nint)(num + -4L)].SetupEmpty();
				}
				gridCells = _gridCells;
				num++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public override void UpdatePosition(float position)
		{
			float viewportSize = Context.ViewportSize;
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.Vector2 anchoredPosition = (transform as global::UnityEngine.RectTransform).anchoredPosition;
			((global::UnityEngine.RectTransform)transform).anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x,
				y = -viewportSize * position
			};
		}
	}
}
