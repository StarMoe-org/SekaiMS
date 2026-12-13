using System;
using System.Collections.Generic;
using System.Linq;
using FancyScrollView;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public abstract class MysekaiBGMSelectListViewBase<T> : global::FancyScrollView.FancyScrollView<T, global::Sekai.Mysekai.MysekaiBGMSelectListViewContext> where T : IMysekaiBGMSelectListFancyCellData
	{
		[global::UnityEngine.SerializeField]
		private global::FancyScrollView.Scroller _scroller;

		[global::UnityEngine.SerializeField]
		private float _paddingTop;

		protected abstract float CellSize { get; }

		protected bool Scrollable => MaxScrollPosition > 0f;

		private float MaxScrollPosition
		{
			get
			{
				int count = ItemsSource.Count;
				float num = cellInterval;
				float num2 = NormalizedPaddingTop / cellInterval;
				float num3 = count;
				float num4 = 0.01f;
				float num5 = num;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				return num2 + (num3 - (1f / ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 > num4)) ? num4 : num5)))))) + -1f));
			}
		}

		private float ScrollLength
		{
			get
			{
				float num = cellInterval;
				float num2 = 0.01f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				return 1f / ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))))) + -1f;
			}
		}

		private float NormalizedPaddingTop
		{
			get
			{
				global::FancyScrollView.Scroller scroller = _scroller;
				return _paddingTop / scroller.ViewportSize;
			}
		}

		protected override void Initialize()
		{
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			base.Initialize();
			cellInterval = CellSize / _scroller.ViewportSize;
			_scroller.OnValueChanged(UpdatePosition);
			_scroller.OnSelectionChanged(OnSelectionChanged);
			global::FancyScrollView.Scroller scroller = _scroller;
			Context.Setup(scroller.ViewportSize);
		}

		public void UpdateData(global::System.Collections.Generic.IList<T> cellDataList)
		{
			ItemsSource = cellDataList;
			SetupScroll(cellDataList.Count);
			Refresh();
		}

		public void ClearData()
		{
			UpdateData(new global::System.Collections.Generic.List<T>());
		}

		protected abstract void OnSelectionChanged(int index);

		protected virtual void SetupScroll(int itemCount)
		{
			_scroller.SetTotalCount(itemCount);
		}

		protected void SetupScrollUnrestricted()
		{
			global::FancyScrollView.Scroller scroller = _scroller;
			scroller.MovementType = global::FancyScrollView.MovementType.Unrestricted;
			scroller.Draggable = true;
			loop = true;
			scrollOffset = 0.5f;
		}

		protected void SetupScrollClamped()
		{
			global::FancyScrollView.Scroller scroller = _scroller;
			scroller.MovementType = global::FancyScrollView.MovementType.Clamped;
			scroller.Draggable = false;
			scroller.Position = 0f;
			loop = false;
			scrollOffset = NormalizedPaddingTop;
		}

		public void FocusToSelected()
		{
			if (MaxScrollPosition > 0f && !ItemsSource.IsNullOrEmpty())
			{
				int num = ItemsSource.ToList().FindIndex((T x) => x.IsSelected);
				if (num != -1)
				{
					_scroller.Position = num;
					scrollOffset = 0.5f;
				}
			}
		}

		public void JumpTo(int index)
		{
			_scroller.JumpTo(index);
		}

		public void FocusToCenter()
		{
			scrollOffset = 0.5f;
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
