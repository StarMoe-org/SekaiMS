using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace FUnit
{
	public class ActionButton
	{
		public enum Alignment
		{
			Left,
			Center,
			Right
		}

		private readonly global::System.Action<global::FUnit.ActionButton> onPress;

		public string Label { get; set; }

		public string Tooltip { get; set; } = "";

		private global::UnityEngine.GUIContent workingLabelContent = new global::UnityEngine.GUIContent();

		public global::System.Func<global::UnityEngine.GUIStyle> StyleProvider { get; set; }

		public float MinWidthForIcon { get; set; }

		public global::UnityEngine.Texture IconTexture { get; set; }

		public object UserData { get; set; }

		public ActionButton(string label, global::System.Action onPress, global::UnityEngine.Texture iconTexture = null, global::System.Func<global::UnityEngine.GUIStyle> styleProvider = null)
		{
			Label = label;
			this.onPress = (ActionButton button) =>
			{
				onPress();
			};
			IconTexture = iconTexture;
			StyleProvider = styleProvider;
			MinWidthForIcon = 180f;
		}

		public ActionButton(string label, global::System.Action<global::FUnit.ActionButton> onPress, global::UnityEngine.Texture iconTexture = null, global::System.Func<global::UnityEngine.GUIStyle> styleProvider = null)
		{
			Label = label;
			this.onPress = onPress;
			IconTexture = iconTexture;
			StyleProvider = styleProvider;
			MinWidthForIcon = 180f;
		}

		public bool DoButton(global::UnityEngine.Rect inRect, bool isSelected = false, int maxIconSize = 16)
		{
			global::UnityEngine.GUIContent gUIContent = workingLabelContent;
			if (gUIContent == null)
			{
				workingLabelContent = new global::UnityEngine.GUIContent();
				gUIContent = workingLabelContent;
			}
			gUIContent.text = GetToggleButtonLabel(Label, isSelected);
			workingLabelContent.tooltip = Tooltip;
			global::UnityEngine.GUIStyle gUIStyle = StyleProvider?.Invoke();
			global::UnityEngine.GUIContent content = workingLabelContent;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.GUI).TypeHandle);
			bool flag = ((gUIStyle == null) ? global::UnityEngine.GUI.Button(inRect, content) : global::UnityEngine.GUI.Button(inRect, content, gUIStyle));
			bool flag2 = IconTexture != null;
			if (flag2)
			{
				float num = MinWidthForIcon;
				if (inRect.width >= num)
				{
					DrawButtonIcon(iconTexture: IconTexture, buttonRect: inRect, maxIconSize: maxIconSize);
					if (flag && flag2 && inRect.width >= num)
					{
						goto IL_0246;
					}
					return false;
				}
				flag = flag && flag2;
			}
			if (!flag)
			{
				return false;
			}
			IL_0246:
			onPress?.Invoke(this);
			return true;
			static string GetToggleButtonLabel(string label, bool flag3)
			{
				if (flag3)
				{
					return "◄【 " + label + " 】►";
				}
				return label;
			}
		}

		public static void DrawButtonIcon(global::UnityEngine.Rect buttonRect, global::UnityEngine.Texture iconTexture, int maxIconSize = 16, Alignment alignment = Alignment.Left)
		{
			if (!(iconTexture == null))
			{
				global::UnityEngine.GUI.DrawTexture(GetButtonIconRect(buttonRect, maxIconSize, alignment), iconTexture, global::UnityEngine.ScaleMode.ScaleToFit);
			}
			static global::UnityEngine.Rect GetButtonIconRect(global::UnityEngine.Rect rect, int num2, Alignment alignment2)
			{
				float x;
				if (alignment2 != Alignment.Right)
				{
					float num = ((alignment2 != Alignment.Center) ? 6f : ((rect.width - ((!(rect.height + -8f < (float)num2)) ? ((float)num2) : (rect.height + -8f))) * 0.5f));
					x = rect.x + num;
				}
				else
				{
					x = rect.width + rect.x - (((!(rect.height + -8f < (float)num2)) ? ((float)num2) : (rect.height + -8f)) + 6f);
				}
				return new global::UnityEngine.Rect(x, rect.y + (rect.height - ((!(rect.height + -8f < (float)num2)) ? ((float)num2) : (rect.height + -8f))) * 0.5f, (!(rect.height + -8f < (float)num2)) ? ((float)num2) : (rect.height + -8f), (!(rect.height + -8f < (float)num2)) ? ((float)num2) : (rect.height + -8f));
			}
		}

		public static bool DoButton(global::UnityEngine.Rect rect, global::UnityEngine.GUIContent content, global::UnityEngine.GUIStyle buttonStyle, global::UnityEngine.Texture iconTexture)
		{
			bool result = global::UnityEngine.GUI.Button(rect, content, buttonStyle);
			if (iconTexture != null)
			{
				DrawButtonIcon(rect, iconTexture);
			}
			return result;
		}

		public static bool DoButton(global::UnityEngine.Rect rect, string label, global::UnityEngine.Texture iconTexture)
		{
			bool result = global::UnityEngine.GUI.Button(rect, label);
			if (iconTexture != null)
			{
				DrawButtonIcon(rect, iconTexture);
			}
			return result;
		}

		public static bool DoButton(global::UnityEngine.Rect rect, global::UnityEngine.GUIContent content, global::UnityEngine.GUIStyle buttonStyle, global::System.Action action)
		{
			bool flag = global::UnityEngine.GUI.Button(rect, content, buttonStyle);
			if (flag)
			{
				action();
			}
			return flag;
		}

		public static bool DoButton(global::UnityEngine.Rect rect, global::UnityEngine.GUIContent content, global::UnityEngine.GUIStyle buttonStyle, global::System.Action action, global::UnityEngine.Texture iconTexture)
		{
			bool flag = global::UnityEngine.GUI.Button(rect, content, buttonStyle);
			bool flag2 = iconTexture != null;
			if (flag2)
			{
				DrawButtonIcon(rect, iconTexture);
				if (!flag || !flag2)
				{
					return false;
				}
			}
			else if (!flag)
			{
				return false;
			}
			action();
			return true;
		}

		public static bool DoButton(global::UnityEngine.Rect rect, string label, global::UnityEngine.GUIStyle buttonStyle, global::System.Action action)
		{
			bool flag = global::UnityEngine.GUI.Button(rect, label, buttonStyle);
			if (flag)
			{
				action();
			}
			return flag;
		}

		public static bool DoButton(global::UnityEngine.Rect rect, string label, global::UnityEngine.GUIStyle buttonStyle, global::System.Action action, global::UnityEngine.Texture iconTexture)
		{
			bool flag = global::UnityEngine.GUI.Button(rect, label, buttonStyle);
			bool flag2 = iconTexture != null;
			if (flag2)
			{
				DrawButtonIcon(rect, iconTexture);
				if (!flag || !flag2)
				{
					return false;
				}
			}
			else if (!flag)
			{
				return false;
			}
			action();
			return true;
		}
	}
}
