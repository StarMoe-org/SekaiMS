using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectListView : MysekaiBGMSelectListViewBase<MysekaiBGMSelectListCellData>
	{
		[global::UnityEngine.SerializeField]
		private MysekaiBGMSelectListFancyCell _cellPrefab;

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

		protected override void OnSelectionChanged(int index)
		{
			if ((uint)index >> 31 << 31 == 0 && ItemsSource.Count > index)
			{
				ItemsSource[index].InvokeOnSelected();
			}
		}
	}
}
