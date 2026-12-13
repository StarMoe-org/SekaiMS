using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public static class GUIUtilities
	{
		public const int ScrollBarWidth = 16;

		public const float ElementAutoSize = -1f;

		private const int UISpacing = 8;

		private const int ButtonHeight = 24;

		public static bool SetChildGUIEnabled(bool enable)
		{
			bool enabled = global::UnityEngine.GUI.enabled;
			if (enabled)
			{
				global::UnityEngine.GUI.enabled = enable;
			}
			return enabled;
		}

		public static global::UnityEngine.Rect GetPaddedFullWidthButtonRect(float containerWidth, int height = 24, int padding = 8)
		{
			return new global::UnityEngine.Rect(8f, 8f, containerWidth - (float)((padding & 0x7FFFFFFF) << 1), height);
		}

		public static global::UnityEngine.Rect ExpandRect(global::UnityEngine.Rect rect, float expandAmount)
		{
			return new global::UnityEngine.Rect(rect.x - expandAmount, rect.y - expandAmount, rect.width + (expandAmount + expandAmount), rect.height + (expandAmount + expandAmount));
		}

		public static float GetAutoElementSize(float containerSize, float spacing, int itemCount)
		{
			if (itemCount >= 1)
			{
				return (containerSize - (float)(itemCount + -1) * spacing) / (float)itemCount;
			}
			return 0f;
		}

		public static global::System.Collections.Generic.List<global::UnityEngine.Rect> GetRowElementRects(global::UnityEngine.Rect containerRect, float spacing, global::System.Collections.Generic.IList<float> elementSizes, float minimumSize = 20f)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rect> list = new global::System.Collections.Generic.List<global::UnityEngine.Rect>(elementSizes.Count);
			GetRowElementRects(containerRect, spacing, elementSizes, list, minimumSize);
			return list;
		}

		public static void ShowButton<T>(string label, global::System.Action<T> function, T target)
		{
			if (global::UnityEngine.GUILayout.Button(label))
			{
				if (function == null)
				{
					throw new global::System.NullReferenceException();
				}
				function(target);
			}
		}

		public static void ShowButton<T>(string label, global::System.Action<T> function, T target, global::UnityEngine.GUIStyle style)
		{
			if (global::UnityEngine.GUILayout.Button(label, style))
			{
				if (function == null)
				{
					throw new global::System.NullReferenceException();
				}
				function(target);
			}
		}

		private static void GetRowElementRects(global::UnityEngine.Rect containerRect, float spacing, global::System.Collections.Generic.IList<float> elementSizes, global::System.Collections.Generic.List<global::UnityEngine.Rect> elementRects, float minimumSize = 20f)
		{
			int count = elementSizes.Count;
			if (count >= 1)
			{
				int num = 0;
				global::System.Collections.Generic.IList<float> list;
				while (true)
				{
					if (!(elementSizes[num] < 0f))
					{
						if (num + 1 != count)
						{
							num++;
							continue;
						}
						list = elementSizes;
						break;
					}
					global::System.Collections.Generic.List<float> list2 = new global::System.Collections.Generic.List<float>(elementSizes);
					list2.RemoveAt(num);
					global::System.Collections.Generic.List<float> list3 = new global::System.Collections.Generic.List<float>(elementSizes);
					list3[num] = InternalGetAutoElementSize(containerRect.width, spacing, list2, minimumSize);
					list = list3;
					break;
				}
				SetSize<global::UnityEngine.Rect>(elementRects, count);
				if (count < 1)
				{
					return;
				}
				float num2 = containerRect.x;
				int num3 = 0;
				while (true)
				{
					float num4 = list[num3];
					global::UnityEngine.Rect value = containerRect;
					value.x = num2;
					value.width = num4;
					elementRects[num3] = value;
					if (num3 + 1 == count)
					{
						break;
					}
					num3++;
					num2 += num4 + spacing;
				}
			}
			else
			{
				SetSize<global::UnityEngine.Rect>(elementRects, count);
			}
			static float InternalGetAutoElementSize(float containerSize, float num6, global::System.Collections.Generic.IList<float> otherElementSizes, float num7 = 20f)
			{
				int count2 = otherElementSizes.Count;
				float num5;
				using (global::System.Collections.Generic.IEnumerator<float> enumerator = otherElementSizes.GetEnumerator())
				{
					num5 = 0f;
					if (enumerator == null)
					{
						throw new global::System.NullReferenceException();
					}
					num5 = 0f;
					while (enumerator.MoveNext())
					{
						num5 += enumerator.Current;
					}
				}
				return (!(containerSize - (float)count2 * num6 - num5 > num7)) ? num7 : (containerSize - (float)count2 * num6 - num5);
			}
			static void SetSize<T>(global::System.Collections.Generic.List<T> list4, int newSize)
			{
				T val = default;
				if (list4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (list4.Count != newSize)
				{
					list4.Clear();
					list4.Capacity = newSize;
					if (newSize >= 1)
					{
						int num5Local2 = newSize;
						while (true)
						{
							list4.Add(default);
							if (num5Local2 == 1)
							{
								break;
							}
							num5Local2 += -1;
						}
					}
				}
			}
		}
	}
}
