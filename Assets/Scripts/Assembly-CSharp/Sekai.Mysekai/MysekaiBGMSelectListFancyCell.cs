using FancyScrollView;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectListFancyCell : global::FancyScrollView.FancyCell<global::Sekai.Mysekai.MysekaiBGMSelectListCellData, global::Sekai.Mysekai.MysekaiBGMSelectListViewContext>
	{
		[global::UnityEngine.SerializeField]
		private MysekaiBGMSelectListCell _cell;

		private MysekaiBGMSelectListCellData _cellData;

		public override void UpdateContent(MysekaiBGMSelectListCellData cellData)
		{
			Setup(cellData);
		}

		private void Setup(MysekaiBGMSelectListCellData cellData)
		{
			_cellData = cellData;
			_cell.Setup(cellData);
		}

		public override void UpdatePosition(float position)
		{
			float viewportSize = Context.ViewportSize;
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.Vector2 anchoredPosition = (transform as global::UnityEngine.RectTransform).anchoredPosition;
			((global::UnityEngine.RectTransform)transform).anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x,
				y = viewportSize * 0.5f - viewportSize * position
			};
		}
	}
}
