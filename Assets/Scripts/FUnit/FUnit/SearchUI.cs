using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class SearchUI
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass29_0
		{
			public SearchUI _003C_003E4__this;

			public float rowHeight;

			public float rowWidth;

			public float clearButtonWidth;

			public float textFieldOffset;
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass29_1
		{
			public global::UnityEngine.Rect textRect;
		}

		private string uiFilterText;

		[global::UnityEngine.SerializeField]
		private string filterText;

		[global::UnityEngine.SerializeField]
		private string textFieldId;

		private global::UnityEngine.GUIStyle labelStyle;

		private global::System.Collections.Generic.List<string> filteredItemStorage;

		public string Label { get; set; }

		public float LabelRatio { get; set; }

		public global::UnityEngine.Texture Icon { get; set; }

		public bool ShouldShowLabelInField { get; set; } = true;

		public bool IsGameView { get; set; }

		public string FilterText
		{
			get
			{
				return filterText;
			}
			set
			{
				filterText = value;
				uiFilterText = value;
			}
		}

		public SearchUI(bool isGameView = false)
		{
			uiFilterText = "";
			filterText = "";
			Label = "検索";
			LabelRatio = 0.1f;
			textFieldId = global::System.Guid.NewGuid().ToString();
			IsGameView = isGameView;
		}

		public void Focus()
		{
			global::UnityEngine.GUI.FocusControl(textFieldId);
		}

		public bool HasFocus()
		{
			return global::UnityEngine.GUI.GetNameOfFocusedControl() == textFieldId;
		}

		public void InvalidateStyles()
		{
			labelStyle = null;
		}

		public string ShowUI(float xPos, ref float yPos)
		{
			return ShowUI(xPos, ref yPos, 200f, 24f);
		}

		public string ShowUI(global::UnityEngine.Rect rect)
		{
			float yPos = rect.y;
			return ShowUI(rect.x, ref yPos, rect.width, rect.height);
		}

		public string ShowUI(float xPos, ref float yPos, float rowWidth, float rowHeight)
		{
			if (global::UnityEngine.Event.current.type == global::UnityEngine.EventType.Layout)
			{
				filterText = uiFilterText;
			}
			global::UnityEngine.GUIStyle gUIStyle = labelStyle;
			if (gUIStyle == null)
			{
				labelStyle = new global::UnityEngine.GUIStyle(global::UnityEngine.GUI.skin.label);
				gUIStyle = labelStyle;
			}
			gUIStyle.fontSize = global::UnityEngine.GUI.skin.textField.fontSize;
			float y = yPos;
			_003C_003Ec__DisplayClass29_0 obj = new _003C_003Ec__DisplayClass29_0
			{
				_003C_003E4__this = this,
				rowHeight = rowHeight,
				rowWidth = rowWidth
			};
			float num = _003CShowUI_003Eg__ShowLeftLabel_007C29_0(xPos, y, ref obj);
			float y2 = yPos;
			_003C_003Ec__DisplayClass29_0 obj2 = new _003C_003Ec__DisplayClass29_0
			{
				_003C_003E4__this = obj._003C_003E4__this,
				rowHeight = obj.rowHeight,
				rowWidth = obj.rowWidth,
				clearButtonWidth = obj.rowHeight + 2f,
				textFieldOffset = num
			};
			_003CShowUI_003Eg__ShowTextField_007C29_1(num + xPos, y2, ref obj2);
			_003CShowUI_003Eg__ShowClearButton_007C29_2(xPos, yPos, ref obj2);
			yPos += obj2.rowHeight;
			return filterText;
		}

		public bool IsMatch(string testString)
		{
			return IsMatch(testString, global::System.StringComparison.CurrentCultureIgnoreCase);
		}

		public bool IsMatch(string testString, global::System.StringComparison comparison)
		{
			string text = filterText;
			if (text.Length != 0)
			{
				return testString.Contains(text, comparison);
			}
			return true;
		}

		public global::System.Collections.Generic.List<int> GetFilteredIndices(global::System.Collections.Generic.IList<string> items, ref global::System.Collections.Generic.List<int> outputIndices)
		{
			global::System.Collections.Generic.List<int> list = outputIndices;
			if (list == null)
			{
				outputIndices = new global::System.Collections.Generic.List<int>();
				list = outputIndices;
			}
			list.Clear();
			int count = items.Count;
			outputIndices.Capacity = count;
			if (string.IsNullOrEmpty(filterText))
			{
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						outputIndices.Add(num);
						if (count == num + 1)
						{
							break;
						}
						num++;
					}
				}
				return outputIndices;
			}
			if (count < 1)
			{
				return outputIndices;
			}
			int num2 = 0;
			while (true)
			{
				if (IsMatch(items[num2], global::System.StringComparison.CurrentCultureIgnoreCase))
				{
					outputIndices.Add(num2);
				}
				if (num2 + 1 == count)
				{
					break;
				}
				num2++;
			}
			return outputIndices;
		}

		public global::System.Collections.Generic.IList<string> GetFilteredItems(global::System.Collections.Generic.IList<string> items)
		{
			return GetFilteredItems(items, ref filteredItemStorage);
		}

		public global::System.Collections.Generic.IList<string> GetFilteredItems(global::System.Collections.Generic.IList<string> items, ref global::System.Collections.Generic.List<string> filteredItems)
		{
			if (string.IsNullOrEmpty(filterText))
			{
				return items;
			}
			global::System.Collections.Generic.List<string> list = filteredItems;
			if (list == null)
			{
				filteredItems = new global::System.Collections.Generic.List<string>();
				list = filteredItems;
			}
			int count = list.Count;
			list.Clear();
			int count2 = items.Count;
			filteredItems.Capacity = count2;
			if (count2 >= 1)
			{
				int num = 0;
				while (true)
				{
					string text = items[num];
					if (IsMatch(text, global::System.StringComparison.CurrentCultureIgnoreCase))
					{
						filteredItems.Add(text);
					}
					if (num + 1 == count2)
					{
						break;
					}
					num++;
				}
				return filteredItems;
			}
			return filteredItems;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private float _003CShowUI_003Eg__ShowLeftLabel_007C29_0(float x, float y, ref _003C_003Ec__DisplayClass29_0 P_2)
		{
			if (Icon != null)
			{
				float num = P_2.rowHeight;
				global::UnityEngine.GUI.DrawTexture(image: Icon, position: new global::UnityEngine.Rect(x, y, num, num));
				return P_2.rowHeight + 4f;
			}
			if (string.IsNullOrEmpty(Label))
			{
				return 0f;
			}
			if (ShouldShowLabelInField)
			{
				return 0f;
			}
			labelStyle.alignment = global::UnityEngine.TextAnchor.MiddleRight;
			global::UnityEngine.GUIStyle label = global::UnityEngine.GUI.skin.label;
			labelStyle.normal.textColor = label.normal.textColor;
			labelStyle.active.textColor = label.active.textColor;
			float num2 = LabelRatio;
			float height = P_2.rowHeight;
			float num3 = P_2.rowWidth;
			global::UnityEngine.GUI.Label(text: Label, style: labelStyle, position: new global::UnityEngine.Rect(x, y, num2 * num3, height));
			return num2 * num3 + 4f;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003CShowUI_003Eg__ShowTextField_007C29_1(float x, float y, ref _003C_003Ec__DisplayClass29_0 P_2)
		{
			float num = P_2.clearButtonWidth;
			float num2 = P_2.textFieldOffset;
			float height = P_2.rowHeight;
			float num3 = P_2.rowWidth;
			global::UnityEngine.GUI.SetNextControlName(textFieldId);
			uiFilterText = global::UnityEngine.GUI.TextField(text: uiFilterText, position: new global::UnityEngine.Rect(x, y, num3 - num - num2 + 4f, height));
			if (ShouldShowLabelInField && !string.IsNullOrEmpty(Label) && string.IsNullOrEmpty(uiFilterText))
			{
				_003C_003Ec__DisplayClass29_1 obj = new _003C_003Ec__DisplayClass29_1
				{
					textRect = new global::UnityEngine.Rect(x, y, num3 - num - num2 + 4f, height)
				};
				_003CShowUI_003Eg__ShowInFieldLabel_007C29_3(ref P_2, ref obj);
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003CShowUI_003Eg__ShowClearButton_007C29_2(float x, float y, ref _003C_003Ec__DisplayClass29_0 P_2)
		{
			float num = P_2.rowWidth;
			float num2 = P_2.clearButtonWidth;
			float height = P_2.rowHeight;
			if (global::UnityEngine.GUI.Button(style: global::UnityEngine.GUI.skin.button, position: new global::UnityEngine.Rect(num + x - num2, y, num2, height), text: "×"))
			{
				filterText = "";
				uiFilterText = "";
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private void _003CShowUI_003Eg__ShowInFieldLabel_007C29_3(ref _003C_003Ec__DisplayClass29_0 P_0, ref _003C_003Ec__DisplayClass29_1 P_1)
		{
			labelStyle.alignment = global::UnityEngine.TextAnchor.MiddleLeft;
			labelStyle.normal.textColor = new global::UnityEngine.Color
			{
				r = 0.5f,
				g = 0.5f,
				b = 0.5f,
				a = 1f
			};
			labelStyle.active.textColor = new global::UnityEngine.Color
			{
				r = 0.5f,
				g = 0.5f,
				b = 0.5f,
				a = 1f
			};
			float x = ((global::UnityEngine.Rect)P_1.textRect).x;
			float y = ((global::UnityEngine.Rect)P_1.textRect).y;
			float width = ((global::UnityEngine.Rect)P_1.textRect).width;
			float height = ((global::UnityEngine.Rect)P_1.textRect).height;
			global::UnityEngine.GUI.Label(text: Label, style: labelStyle, position: new global::UnityEngine.Rect(x + 4f, y, width + -8f, height));
		}
	}
}
