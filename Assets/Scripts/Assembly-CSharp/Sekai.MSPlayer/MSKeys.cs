using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ReSekai;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// Desktop input for the game's touch code (SekaiMS runs on Windows first): keys walk the player
	/// (PlayerAvatarPresenter) and the wheel zooms (GestureLayer). These tell those two when to leave the input alone.
	///
	/// A gamepad is read only through <see cref="ReSekaiGamepad"/> (the Input System). The project's legacy Input Manager
	/// also maps a joystick onto "Horizontal" / "Vertical" (its left stick) and uGUI's "Submit" / "Cancel" (buttons 0 and 1),
	/// and with both input backends on (ProjectSettings activeInputHandler 2) it reads the same pad: the stick would walk
	/// twice as fast, keep walking while the pad drives the panel, and the buttons would reach a selected game control.
	/// So while the pad is in use the walking keys are read key by key (<see cref="KeyAxis"/>, the Input Manager's own
	/// smoothing) instead of Input.GetAxis, and uGUI gets no navigation events (<see cref="TickPad"/>). Without a pad
	/// nothing changes. Done in code rather than by deleting the joystick entries from ProjectSettings/InputManager.asset
	/// (the same in the other ReSekai apps): it applies only while the new pad code handles a pad, and nothing else that
	/// reads the legacy axes changes.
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

		/// <summary>
		/// The walking input ("Horizontal": A/D and arrows, "Vertical": W/S and arrows, plus the gamepad's left stick);
		/// nothing while the free camera has them. The stick goes in as it is (past the Input System's dead zone, no curve),
		/// as far as the game's on-screen joystick is pushed, and not while the pad drives the panel.
		/// </summary>
		public static float Axis(string name)
		{
			if (MSFreeCam.Active) return 0f;
			float keys = MoveAxis(name);
			if (!ReSekaiGamepad.Connected || ReSekaiGamepad.InterfaceMode) return keys;
			Vector2 stick = ReSekaiGamepad.RawStick;
			float pad = name == "Horizontal" ? stick.x : stick.y;
			return pad != 0f ? Mathf.Clamp(keys + pad, -1f, 1f) : keys;
		}

		/// <summary>The walking keys themselves (the free camera flies with them; it adds the gamepad itself, eased).</summary>
		public static float MoveAxis(string name)
		{
			if (InjectedMove != Vector2.zero) return name == "Horizontal" ? InjectedMove.x : InjectedMove.y;
			float keys = ReSekaiGamepad.Connected ? KeyAxis(name) : Input.GetAxis(name);
			float stick = name == "Horizontal" ? StickMove.x : StickMove.y;
			return stick != 0f ? Mathf.Clamp(keys + stick, -1f, 1f) : keys;
		}

		private static int keyAxisFrame = -1;
		private static float keyHorizontal, keyVertical;

		/// <summary>
		/// The keyboard half of Input.GetAxis("Horizontal" / "Vertical"), without the legacy joystick entries of the same
		/// names: the keys of InputManager.asset with its smoothing (sensitivity 3 a second towards the pressed side, gravity 3
		/// back to rest, snap: the opposite side starts from 0, dead 0.001). Stepped once a frame, whoever asks first.
		/// </summary>
		private static float KeyAxis(string name)
		{
			if (keyAxisFrame != Time.frameCount)
			{
				// Not asked for a while (walking off in an edit mode, no pad until now): start from rest.
				if (keyAxisFrame < Time.frameCount - 1) keyHorizontal = keyVertical = 0f;
				keyAxisFrame = Time.frameCount;
				float dt = Time.unscaledDeltaTime;
				keyHorizontal = Step(keyHorizontal, Side(KeyCode.RightArrow, KeyCode.D) - Side(KeyCode.LeftArrow, KeyCode.A), dt);
				keyVertical = Step(keyVertical, Side(KeyCode.UpArrow, KeyCode.W) - Side(KeyCode.DownArrow, KeyCode.S), dt);
			}
			float value = name == "Horizontal" ? keyHorizontal : name == "Vertical" ? keyVertical : Input.GetAxis(name);
			return Mathf.Abs(value) < 0.001f ? 0f : value;

			int Side(KeyCode a, KeyCode b) => Input.GetKey(a) || Input.GetKey(b) ? 1 : 0;

			float Step(float axis, int target, float seconds)
			{
				if (target == 0) return Mathf.MoveTowards(axis, 0f, 3f * seconds);
				if (axis * target < 0f) axis = 0f;
				return Mathf.MoveTowards(axis, target, 3f * seconds);
			}
		}

		private static EventSystem navigationOff;

		/// <summary>
		/// Once a frame (MSPanel.Update): while the gamepad is in use, the current EventSystem sends no navigation events, so
		/// the legacy joystick's "Submit" / "Cancel" / stick never press or move a selected game control (the game's own
		/// buttons are never selected, Navigation.None, but sliders, toggles and text fields of the stock kit can be). Keys
		/// lose the same events meanwhile (Return / Space on a selected control, arrows moving the selection). Put back when
		/// the pad goes, or on an EventSystem this did not change.
		/// </summary>
		public static void TickPad()
		{
			EventSystem system = EventSystem.current;
			bool wanted = ReSekaiGamepad.Connected && system != null;
			if (navigationOff != null && (!wanted || navigationOff != system))
			{
				navigationOff.sendNavigationEvents = true;
				navigationOff = null;
			}
			if (wanted && navigationOff == null && system.sendNavigationEvents)
			{
				system.sendNavigationEvents = false;
				navigationOff = system;
			}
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
