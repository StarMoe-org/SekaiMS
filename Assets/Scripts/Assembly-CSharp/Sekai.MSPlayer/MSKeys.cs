using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// Desktop input for the game's touch code (SekaiMS runs on Windows first): keys walk the player
	/// (PlayerAvatarPresenter) and the wheel zooms (GestureLayer). These tell those two when to leave the input alone.
	/// </summary>
	public static class MSKeys
	{
		private static readonly List<RaycastResult> Hits = new List<RaycastResult>();

		// The remote control's keys (tests: Windows gives a background window no keys). While set, read instead of the real input.
		public static Vector2 InjectedMove;
		public static float InjectedWheel;
		public static Vector2? InjectedPointer;

		/// <summary>The VR controller's left stick (x right, y ahead), set every frame by <see cref="MSVR"/>: walks like the keys.</summary>
		public static Vector2 StickMove;

		/// <summary>Input.GetAxis for the walking keys ("Horizontal": A/D and arrows, "Vertical": W/S and arrows); nothing while the free camera has them.</summary>
		public static float Axis(string name)
		{
			return MSFreeCam.Active ? 0f : MoveAxis(name);
		}

		/// <summary>The walking keys themselves (the free camera flies with them).</summary>
		public static float MoveAxis(string name)
		{
			if (InjectedMove != Vector2.zero) return name == "Horizontal" ? InjectedMove.x : InjectedMove.y;
			float keys = Input.GetAxis(name);
			float stick = name == "Horizontal" ? StickMove.x : StickMove.y;
			return stick != 0f ? Mathf.Clamp(keys + stick, -1f, 1f) : keys;
		}

		/// <summary>This frame's wheel notches (up positive).</summary>
		public static float Wheel()
		{
			if (InjectedWheel == 0f) return MSPanel.PointerOver ? 0f : Input.mouseScrollDelta.y;
			float wheel = InjectedWheel;
			InjectedWheel = 0f;
			return wheel;
		}

		/// <summary>A text field has the keyboard: letters typed there must not walk the player.</summary>
		public static bool Typing
		{
			get
			{
				EventSystem system = EventSystem.current;
				GameObject selected = system != null ? system.currentSelectedGameObject : null;
				if (selected == null) return false;
				InputField field = selected.GetComponent<InputField>();
				if (field != null && field.isFocused) return true;
				TMPro.TMP_InputField tmp = selected.GetComponent<TMPro.TMP_InputField>();
				return tmp != null && tmp.isFocused;
			}
		}

		/// <summary>The mouse is over <paramref name="target"/> itself: it is the topmost UI element under the pointer.</summary>
		public static bool PointerOn(GameObject target)
		{
			EventSystem system = EventSystem.current;
			if (system == null) return false;
			var data = new PointerEventData(system) { position = InjectedPointer ?? (Vector2)Input.mousePosition };
			Hits.Clear();
			system.RaycastAll(data, Hits);
			return Hits.Count > 0 && Hits[0].gameObject == target;
		}
	}
}
