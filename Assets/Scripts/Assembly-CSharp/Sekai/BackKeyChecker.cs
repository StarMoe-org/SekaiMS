#define UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Diagnostics;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai
{
	public class BackKeyChecker
	{
		private readonly global::UnityEngine.Vector3 noneBackButtonScreenPos;

		private global::System.Action<global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult>> onBackKey;

		private global::UnityEngine.EventSystems.PointerEventData pointer;

		public global::Sekai.UI.CustomButton BackButton { get; set; }

		public bool EnableQuit { get; set; }

		[global::System.Diagnostics.ConditionalAttribute("UNITY_ANDROID")]
		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		public void Initialize(global::System.Action<global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult>> onBackKey)
		{
			this.onBackKey = onBackKey;
			EnableQuit = false;
			pointer = new global::UnityEngine.EventSystems.PointerEventData(global::UnityEngine.EventSystems.EventSystem.current);
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		[global::System.Diagnostics.ConditionalAttribute("UNITY_ANDROID")]
		public void Check()
		{
			if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.Escape) && !global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.CheckAndResetIntervalTime(InputManager.IntervalUseType.Use))
			{
				ExecuteBackKey();
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		[global::System.Diagnostics.ConditionalAttribute("UNITY_ANDROID")]
		private void ExecuteBackKey()
		{
			// SekaiMS: one step back per press. Esc / Android's back (Check) and the pad's 返回 / the mouse's back button
			// (ExecuteBack) all come here; SekaiMS's own layers (a key capture, its panel, VR, the free camera) take the press
			// first, and the game's back below runs only when none of them used it.
			if (global::Sekai.MSPlayer.MSPanel.TakeBack())
			{
				return;
			}
			global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult> list = new global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult>();
			if (BackButton != null)
			{
				global::UnityEngine.Vector3 position = (BackButton.transform as global::UnityEngine.RectTransform).position;
				global::UnityEngine.Vector3 vector = global::UnityEngine.Camera.main.WorldToScreenPoint(position);
				pointer.position = new global::UnityEngine.Vector2
				{
					x = vector.x,
					y = vector.y
				};
				global::UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointer, list);
			}
			if (list.IsNullOrEmpty())
			{
				global::UnityEngine.EventSystems.PointerEventData pointerEventData = pointer;
				if (pointerEventData == null)
				{
					throw new global::System.NullReferenceException();
				}
				float x = noneBackButtonScreenPos.x;
				float y = noneBackButtonScreenPos.y;
				pointerEventData.position = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
				global::UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointer, list);
			}
			global::CP.SystemUtility.SafeCallback(onBackKey, list);
		}

		// SekaiMS: the pad's 返回 and the mouse's back button take Esc's path, through the same 0.2 s guard, so one press
		// never goes back twice. Not conditional like Check: callers outside this file (no UNITY_ANDROID define) get it.
		public void ExecuteBack()
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.InputManager>.Instance.CheckAndResetIntervalTime(InputManager.IntervalUseType.Use))
			{
				ExecuteBackKey();
			}
		}

		public BackKeyChecker()
		{
			int width = global::UnityEngine.Screen.width;
			float x = ScreenManager.BASE_SCREEN_SIZE.x;
			int height = global::UnityEngine.Screen.height;
			int height2 = global::UnityEngine.Screen.height;
			float y = ScreenManager.BASE_SCREEN_SIZE.y;
			noneBackButtonScreenPos = new global::UnityEngine.Vector3
			{
				x = (float)width * 84f / x,
				y = (float)height + (float)height2 * -86f / y
			};
		}
	}
}
