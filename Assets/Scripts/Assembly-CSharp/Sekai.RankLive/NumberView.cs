using System;
using System.Collections.Generic;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.RankLive
{
	public class NumberView : global::UnityEngine.MonoBehaviour
	{
		private enum OutOfDigitRangeView
		{
			Normal,
			Gray,
			Invisible
		}

		[global::UnityEngine.SerializeField]
		private int num;

		[global::UnityEngine.SerializeField]
		private string prefix;

		[global::UnityEngine.SerializeField]
		private string postfix;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> digits;

		[global::UnityEngine.SerializeField]
		private OutOfDigitRangeView outOfDigitViewMode;

		private int digitCount;

		private global::UnityEngine.Color defaultColor;

		private void Start()
		{
			Setup();
		}

		public void Setup()
		{
			global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> list = digits;
			digitCount = list.Count;
			defaultColor = list[0].color;
		}

		public void SetColor(global::UnityEngine.Color color, bool needOverrideDefaultColor = false)
		{
			if (needOverrideDefaultColor)
			{
				defaultColor = color;
			}
			foreach (global::Sekai.UI.CustomImage digit in digits)
			{
				digit.color = color;
			}
		}

		public void UpdateNumber(int number, global::UnityEngine.Vector2[] manualTextureSizes = null)
		{
			if (digitCount < 1)
			{
				return;
			}
			int num = 0;
			int num2 = number;
			while (true)
			{
				digits[num].gameObject.SetActive(value: true);
				digits[num].color = defaultColor;
				if (num != 0 && num2 == 0)
				{
					switch (outOfDigitViewMode)
					{
					case OutOfDigitRangeView.Normal:
						digits[num].color = defaultColor;
						break;
					case OutOfDigitRangeView.Gray:
						digits[num].color = global::Sekai.ColorUtility.FONT_COLOR_GRAY;
						break;
					case OutOfDigitRangeView.Invisible:
						digits[num].gameObject.SetActive(value: false);
						break;
					}
				}
				int num3 = num2 - ((int)(((long)((ulong)(num2 * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(num2 * 1717986919L) >> 63)) * 10;
				digits[num].SpriteName = prefix + (int)num3 + postfix;
				if (!manualTextureSizes.IsNullOrEmpty())
				{
					global::UnityEngine.RectTransform rectTransform = digits[num].rectTransform;
					if ((uint)num3 >= (uint)manualTextureSizes.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (rectTransform is null)
					{
						throw new global::System.NullReferenceException();
					}
					rectTransform.sizeDelta = manualTextureSizes[num3];
				}
				int num4 = (int)(((long)((ulong)(num2 * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(num2 * 1717986919L) >> 63);
				if (num + 1 >= digitCount)
				{
					break;
				}
				num++;
				num2 = num4;
			}
		}
	}
}
