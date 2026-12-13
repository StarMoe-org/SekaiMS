using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class UIPartsReleaseSiteBalloon : global::Sekai.UI.UIPartsCommonBalloon
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("判定用の遷移ボタン")]
		private global::Sekai.UI.CustomButton transitionButton;

		[global::UnityEngine.HeaderAttribute("遷移ボタン自体のRectTransform")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _transitionButtonRt;

		[global::UnityEngine.HeaderAttribute("遷移ボタン用Offset")]
		[global::UnityEngine.SerializeField]
		private int _transitionButtonOffset;

		[global::UnityEngine.SerializeField]
		private bool isShowTransitionButton;

		private UIPartsReleaseSiteViewData _viewData;

		public void Setup(UIPartsReleaseSiteViewData viewData)
		{
			_viewData = viewData;
			if (isShowTransitionButton)
			{
				SetupTransitionButton();
			}
			Initialize();
		}

		public void Show(string description)
		{
			Setup(description);
		}

		protected override void AdjustSize(global::UnityEngine.RectOffset padding)
		{
			global::UnityEngine.RectOffset rectOffset;
			global::UnityEngine.RectTransform mainTextRt;
			float y;
			float x;
			if (isShowTransitionButton)
			{
				global::UnityEngine.Rect rect = _transitionButtonRt.rect;
				int left = padding.left;
				int right = padding.right;
				int top = padding.top;
				int bottom = padding.bottom;
				int num = right;
				int num2;
				if (rect.width == float.PositiveInfinity)
				{
					num2 = int.MinValue;
				}
				else
				{
					float width = rect.width;
					num2 = ((width == width) ? ((!(width < 2.1474836E+09f)) ? int.MaxValue : ((width > -2.1474836E+09f) ? ((int)width) : int.MinValue)) : 0);
				}
				rectOffset = new global::UnityEngine.RectOffset(left, num + num2, top, bottom);
				MainTextRt.SetAnchor(global::Sekai.Extensions.AnchorPresets.MiddleCenter);
				mainTextRt = MainTextRt;
				int num3 = _transitionButtonOffset;
				int num4;
				if (rect.width == float.PositiveInfinity)
				{
					num4 = int.MinValue;
				}
				else
				{
					float width2 = rect.width;
					num4 = ((width2 == width2) ? ((!(width2 < 2.1474836E+09f)) ? int.MaxValue : ((width2 > -2.1474836E+09f) ? ((int)width2) : int.MinValue)) : 0);
				}
				int num5;
				if (num4 >= 0)
				{
					if (rect.width == float.PositiveInfinity)
					{
						num5 = int.MinValue;
					}
					else
					{
						float width3 = rect.width;
						num5 = ((width3 == width3) ? ((!(width3 < 2.1474836E+09f)) ? int.MaxValue : ((width3 > -2.1474836E+09f) ? ((int)width3) : int.MinValue)) : 0);
					}
				}
				else
				{
					int num6;
					if (rect.width == float.PositiveInfinity)
					{
						num6 = int.MinValue;
					}
					else
					{
						float width4 = rect.width;
						num6 = ((width4 == width4) ? ((!(width4 < 2.1474836E+09f)) ? int.MaxValue : ((width4 > -2.1474836E+09f) ? ((int)width4) : int.MinValue)) : 0);
					}
					num5 = num6 + 1;
				}
				float num7 = num3 - ((int)((uint)num5 >> 1 << 1) >> 1);
				y = 0f;
				x = num7;
			}
			else
			{
				MainTextRt.SetAnchor(global::Sekai.Extensions.AnchorPresets.MiddleCenter);
				mainTextRt = MainTextRt;
				x = global::UnityEngine.Vector2.zero.x;
				y = global::UnityEngine.Vector2.zero.y;
				rectOffset = padding;
			}
			mainTextRt.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
			base.AdjustSize(rectOffset);
		}

		private void SetupTransitionButton()
		{
			transitionButton.SetActive(isShowTransitionButton);
			if (isShowTransitionButton)
			{
				transitionButton.RemoveAllAndAddListener(OnTransition);
			}
		}

		private void OnTransition()
		{
			_viewData.OnTransition?.Invoke();
		}
	}
}
