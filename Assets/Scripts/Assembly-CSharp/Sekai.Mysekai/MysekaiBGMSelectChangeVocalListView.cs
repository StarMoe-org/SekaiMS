using System.Collections.Generic;
using FancyScrollView;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectChangeVocalListView : global::FancyScrollView.FancyScrollRect<global::Sekai.Mysekai.MysekaiBGMSelectChangeVocalListCellData>
	{
		[global::UnityEngine.SerializeField]
		private MysekaiBGMSelectChangeVocalListCell _cellPrefab;

		protected override global::UnityEngine.GameObject CellPrefab => _cellPrefab.gameObject;

		protected override float CellSize
		{
			get
			{
				global::UnityEngine.Transform transform = _cellPrefab.transform;
				if (transform is null)
				{
					return 0f;
				}
				if (!(transform is global::UnityEngine.RectTransform))
				{
					return 0f;
				}
				return (transform as global::UnityEngine.RectTransform).rect.height;
			}
		}

		public void Setup(global::System.Collections.Generic.IList<global::Sekai.Mysekai.MysekaiBGMSelectChangeVocalListCellData> cellDataList)
		{
			UpdateContents(cellDataList);
			Scroller.SetTotalCount(cellDataList.Count);
		}
	}
}
