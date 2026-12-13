using System;
using Sekai.Extensions;
using Sekai.FancyScrollView.ScrollRect;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai.FancyScrollView.ColorSelector
{
	public class ColorSelector : global::Sekai.FancyScrollView.CustomFancyScrollView<global::Sekai.Mysekai.FixtureColorData, global::Sekai.FancyScrollView.ScrollRect.Context>
	{
		public static int VIEW_CELL_COUNT = 6;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject cellPrefab;

		protected override global::UnityEngine.GameObject CellPrefab => cellPrefab;

		protected override void Initialize()
		{
			base.Initialize();
			onUpdateSelection = OnUpdateSelection;
			Context.OnCellClicked = SelectCell;
		}

		private void OnUpdateSelection(int index)
		{
			global::Sekai.FancyScrollView.ScrollRect.Context context = Context;
			if (context.SelectedIndex != index)
			{
				global::System.Action<int> onCellClicked = context.OnCellClicked;
				context.SelectedIndex = index;
				onCellClicked?.Invoke(index);
			}
		}

		protected override void UpdatePosition(float position)
		{
			base.UpdatePosition(position);
			if (ItemsSource.IsNullOrEmpty())
			{
				return;
			}
			float num = scrollOffset;
			int count = ItemsSource.Count;
			int num2;
			if ((float)global::System.Math.Ceiling(position - num) == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = (float)global::System.Math.Ceiling(position - num);
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int num4 = num2;
			int num5;
			if ((float)global::System.Math.Ceiling(position - num) == float.PositiveInfinity)
			{
				num5 = int.MinValue;
			}
			else
			{
				float num6 = (float)global::System.Math.Ceiling(position - num);
				num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
			}
			int num7 = num5;
			int num8 = count;
			int num9 = num7;
			int obj;
			if ((uint)(num4 - num8 switch
			{
				0 => 0, 
				-1 => -num9, 
				_ => num9 / num8, 
			} * count) >> 31 << 31 == 0)
			{
				int num10;
				if ((float)global::System.Math.Ceiling(position - num) == float.PositiveInfinity)
				{
					num10 = int.MinValue;
				}
				else
				{
					float num11 = (float)global::System.Math.Ceiling(position - num);
					num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
				}
				int num12 = num10;
				int num13;
				if ((float)global::System.Math.Ceiling(position - num) == float.PositiveInfinity)
				{
					num13 = int.MinValue;
				}
				else
				{
					float num14 = (float)global::System.Math.Ceiling(position - num);
					num13 = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
				}
				int num15 = num13;
				int num16 = count;
				int num17 = num15;
				obj = num12 - num16 switch
				{
					0 => 0, 
					-1 => -num17, 
					_ => num17 / num16, 
				} * count;
			}
			else
			{
				int num18 = ItemsSource.Count;
				int num19;
				if ((float)global::System.Math.Ceiling(position - num) == float.PositiveInfinity)
				{
					num19 = int.MinValue;
				}
				else
				{
					float num20 = (float)global::System.Math.Ceiling(position - num);
					num19 = ((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0);
				}
				int num21 = num19;
				int num22;
				if ((float)global::System.Math.Ceiling(position - num) == float.PositiveInfinity)
				{
					num22 = int.MinValue;
				}
				else
				{
					float num23 = (float)global::System.Math.Ceiling(position - num);
					num22 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
				}
				int num24 = num22;
				int num25 = count;
				int num26 = num24;
				obj = num18 + (num21 - num25 switch
				{
					0 => 0, 
					-1 => -num26, 
					_ => num26 / num25, 
				} * count);
			}
			onSelectionChanged?.Invoke(obj);
		}
	}
}
