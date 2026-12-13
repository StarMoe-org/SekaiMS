using System;
using System.Collections.Generic;
using EasingCore;
using FancyScrollView;
using Sekai.FancyScrollView.ScrollRect;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ToolScrollView : global::FancyScrollView.FancyScrollView<global::Sekai.Mysekai.ToolDataModel, global::Sekai.FancyScrollView.ScrollRect.Context>, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::FancyScrollView.Scroller _scroller;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _cellPrefab;

		private int _previousIndex;

		private const float ScrollAnimationTime = 0.35f;

		protected override global::UnityEngine.GameObject CellPrefab => _cellPrefab;

		private global::System.Action<int> _onSelectionChanged { get; set; }

		public global::System.Action<int> _onClickToolIcon { get; set; }

		protected override void Initialize()
		{
			base.Initialize();
			Context.OnCellClicked = SelectCell;
			_scroller.OnValueChanged(UpdatePosition);
			_scroller.OnSelectionChanged(UpdateSelection);
		}

		private void UpdateSelection(int index)
		{
			global::Sekai.FancyScrollView.ScrollRect.Context context = Context;
			if (context.SelectedIndex != index)
			{
				context.SelectedIndex = index;
				Refresh();
				_onSelectionChanged?.Invoke(index);
			}
		}

		internal void SelectCellInternal(int index, float scrollAnimationTime)
		{
			if (TryScrollTo(index, scrollAnimationTime))
			{
				_onClickToolIcon?.Invoke(index);
			}
		}

		public bool TryScrollTo(int index, float scrollAnimationTime)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				if (ItemsSource.Count <= index)
				{
					return false;
				}
				UpdateSelection(index);
				_scroller.ScrollTo(index, scrollAnimationTime, global::EasingCore.Ease.OutCubic);
				return true;
			}
			return false;
		}

		public bool TryScrollTo(int index)
		{
			return TryScrollTo(index, 0.35f);
		}

		protected override void UpdatePosition(float position)
		{
			base.UpdatePosition(position);
			int num;
			if ((float)global::System.Math.Ceiling(position) == float.PositiveInfinity)
			{
				num = 1;
			}
			else
			{
				float num2 = (float)global::System.Math.Ceiling(position);
				num = (int)((uint)((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0) >> 31);
			}
			if (num << 31 != 0)
			{
				return;
			}
			int previousIndex = _previousIndex;
			int num3;
			if ((float)global::System.Math.Ceiling(position) == float.PositiveInfinity)
			{
				num3 = int.MinValue;
			}
			else
			{
				float num4 = (float)global::System.Math.Ceiling(position);
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			if (previousIndex == num3)
			{
				return;
			}
			int count = ItemsSource.Count;
			int num5;
			if ((float)global::System.Math.Ceiling(position) == float.PositiveInfinity)
			{
				num5 = int.MinValue;
			}
			else
			{
				float num6 = (float)global::System.Math.Ceiling(position);
				num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
			}
			if (num5 < count)
			{
				int previousIndex2;
				if ((float)global::System.Math.Ceiling(position) == float.PositiveInfinity)
				{
					previousIndex2 = int.MinValue;
				}
				else
				{
					float num7 = (float)global::System.Math.Ceiling(position);
					previousIndex2 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
				}
				_previousIndex = previousIndex2;
				int index;
				if ((float)global::System.Math.Ceiling(position) == float.PositiveInfinity)
				{
					index = int.MinValue;
				}
				else
				{
					float num8 = (float)global::System.Math.Ceiling(position);
					index = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
				}
				UpdateSelection(index);
			}
		}

		public void SelectCell(int index, bool skipAnimation = false)
		{
			SelectCellInternal(index, (!skipAnimation) ? 0.35f : 0f);
		}

		private void SelectCell(int index)
		{
			SelectCellInternal(index, 0.35f);
		}

		public void SetSelectionChanged(global::System.Action<int> callback)
		{
			_onSelectionChanged = callback;
		}

		public void UpdateData(global::System.Collections.Generic.IList<global::Sekai.Mysekai.ToolDataModel> items)
		{
			UpdateContents(items);
			_scroller.SetTotalCount(items.Count);
		}

		public void Dispose()
		{
			_onSelectionChanged = null;
			_onClickToolIcon = null;
		}
	}
}
