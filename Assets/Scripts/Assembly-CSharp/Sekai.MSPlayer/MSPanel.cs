using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ReSekai;
using G = ReSekai.ReSekaiGui;
using PadButton = ReSekai.ReSekaiGamepad.Button;
using PadControl = ReSekai.ReSekaiGamepad.Control;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// SekaiMS's own panel inside MySEKAI (F1, or the small button in the bottom left corner): display settings beyond the
	/// game's three (<see cref="MSQuality"/>), the sound, the free camera, the screenshot scale (<see cref="MSShot"/>) and
	/// the gamepad's buttons. While the pointer presses on it, the game sees no touch (NativeInput), no wheel (MSKeys) and no
	/// uGUI hit (a see-through blocker over it).
	///
	/// It also runs the gamepad in MySEKAI (<see cref="HandleGamepad"/>): the left stick walks, the roles act (the free
	/// camera steers itself in MSFreeCameraState), and Menu hands the pad to the panel (the focus ring, ReSekaiPadNav) until
	/// the physical Menu or B gives it back.
	/// </summary>
	public sealed class MSPanel : MonoBehaviour
	{
		/// <summary>The panel's least width (the players' drawer's); it grows to fit its widest choice row (<see cref="PanelWidth"/>).</summary>
		private const float MinWidth = 400f;
		private const float Margin = 16f;
		/// <summary>The content's margins together: 16 on the left, 16 on the right (the scroll bar's 12 inside the right one).</summary>
		private const float ContentInset = 32f;
		/// <summary>Space above a group (a control with its name over it and its notes under it), none right under a heading.</summary>
		private const float GroupGap = 8f;
		/// <summary>The captions' requested size (the kit's caption style: G.TypeSize(12) as drawn).</summary>
		private const int CaptionSize = 12;
		/// <summary>The caption style's side padding (2 + 2) and a little slack, so the GUI's own wrapping never breaks a measured line again.</summary>
		private const float CaptionInset = 8f;

		private static MSPanel instance;
		private static string toast;
		private static float toastUntil;

		private bool open;
		private Vector2 scroll;

		/// <summary>The pad drives the panel (entered with Menu): the focus ring moves, walking and the camera ignore the pad.</summary>
		private bool padUi;
		private bool padHintShown;

		/// <summary>The panel's scrolling content, for the focus ring (G.NavKeepVisible).</summary>
		private const int PanelNavGroup = 0x5E7A;

		/// <summary>A role waiting for the control the user presses for it (-1: none), from the 手柄按键 rows.</summary>
		private int captureRole = -1;
		private int captureFrame;
		private float captureUntil;

		/// <summary>Frames per second really drawn, smoothed over about two seconds (for the frame-rate choice's warning).</summary>
		private float measuredRate;

		/// <summary>When the 视野 slider's remembered value and the look speed go to disk (once the drag is over).</summary>
		private float prefsSaveAt = -1f;

		/// <summary>The free camera's speed changed: ms-display.json is written with the deferred save.</summary>
		private bool displaySaveDue;

		// Rows decided in the layout pass and kept for that frame's other events: an action taken in the layout pass (a
		// gamepad's confirm, or Reapply at the end of DrawSettings) can change what they depend on before the repaint.
		private string layoutRateWarning;
		private bool layoutMapChanged;
		private float layoutPanelWidth = MinWidth;

		/// <summary>Width of the content column this frame: captions are broken into lines for it.</summary>
		private float contentWidth = MinWidth - ContentInset;

		/// <summary>The next group comes right under a section's heading (no gap above it).</summary>
		private bool sectionTop;

		private static string[] rateLabels;
		private static List<int> rateLabelsFor;
		private Rect panelGui, buttonGui;
		private readonly List<Rect> blocked = new List<Rect>();
		private RectTransform blockerRoot;
		private readonly List<RectTransform> blockers = new List<RectTransform>();

		private bool buttonFree;
		private int probeFrame = -100;
		private static readonly List<RaycastResult> Hits = new List<RaycastResult>();

		private static int pointerFrame = -1;
		private static bool holding;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Create()
		{
			var go = new GameObject("MSPanel");
			DontDestroyOnLoad(go);
			instance = go.AddComponent<MSPanel>();
			// MySEKAI has no timeline to scrub: holding LB (slow moves) leaves the right stick looking.
			ReSekaiGamepad.FunctionScrubs = false;
		}

		/// <summary>Shown on screen for a few seconds (a saved screenshot, a gamepad action).</summary>
		public static void Toast(string text, float seconds = 4f)
		{
			toast = text;
			toastUntil = Time.unscaledTime + seconds;
		}

		/// <summary>For the remote control's status: the gamepad drives the panel.</summary>
		public static bool PadInterface => instance != null && instance.padUi;

		/// <summary>For the remote control: frames per second really drawn, smoothed.</summary>
		public static float MeasuredRate => instance != null ? instance.measuredRate : 0f;

		/// <summary>The panel is open (the remote control's panel tool sets it too).</summary>
		public static bool Open
		{
			get => instance != null && instance.open;
			set
			{
				if (instance != null) instance.open = value;
			}
		}

		/// <summary>How far the panel's list is scrolled down (the remote control's panel tool sets it, to see a lower section).</summary>
		public static float Scroll
		{
			get => instance != null ? instance.scroll.y : 0f;
			set
			{
				if (instance != null) instance.scroll.y = Mathf.Max(0f, value);
			}
		}

		/// <summary>Only in MySEKAI itself (not the start page or the loading).</summary>
		private static bool InMysekai => CP.SingletonMonoBehaviour<Sekai.Mysekai.FieldCameraManager>.ExistsInstance;

		/// <summary>
		/// The corner button only while walking around with the game's UI shown (not in edit, photo, talk, or with the UI
		/// hidden by the HUD's button, which fades the UI layer out) and only where it covers none of the game's controls:
		/// under it there must be nothing but the field's touch layers (a screen like the workbench has its list there).
		/// The panel itself opens anywhere in MySEKAI with F1.
		/// </summary>
		private bool ButtonShown
		{
			get
			{
				if (Time.frameCount - probeFrame >= 10)
				{
					probeFrame = Time.frameCount;
					buttonFree = WalkingWithUi() && NothingUnder(buttonGui);
				}
				return buttonFree;
			}
		}

		private bool NothingUnder(Rect gui)
		{
			EventSystem system = EventSystem.current;
			if (system == null) return true;
			float s = G.Scale;
			foreach (Vector2 p in new[] { gui.center, new Vector2(gui.xMax - 2f, gui.y + 2f) })
			{
				Hits.Clear();
				system.RaycastAll(new PointerEventData(system) { position = new Vector2(p.x * s, Screen.height - p.y * s) }, Hits);
				foreach (RaycastResult hit in Hits)
				{
					if (blockerRoot != null && hit.gameObject.transform.IsChildOf(blockerRoot)) continue;
					if (hit.gameObject.name != "GestureLayer" && hit.gameObject.name != "JoyStickLayer") return false;
					break;
				}
			}
			return true;
		}

		private static bool WalkingWithUi()
		{
			var states = CP.SingletonMonoBehaviour<Sekai.Mysekai.GameStateManager>.ExistsInstance ? CP.SingletonMonoBehaviour<Sekai.Mysekai.GameStateManager>.Instance : null;
			if (states == null || states.CurrentType != Sekai.Mysekai.GameStateType.Normal) return false;
			GameObject layer = Sekai.ScreenManager.Instance != null ? Sekai.ScreenManager.Instance.GetLayerObject(Sekai.DisplayLayerType.Layer_UI) : null;
			CanvasGroup group = layer != null ? layer.GetComponent<CanvasGroup>() : null;
			return group == null || group.alpha > 0.5f;
		}

		/// <summary>The pointer is over the panel or its button.</summary>
		public static bool PointerOver => instance != null && instance.Covers(Input.mousePosition);

		/// <summary>The left button went down on the panel and is not yet released: the game must not see that press.</summary>
		public static bool HoldsPointer
		{
			get
			{
				int frame = Time.frameCount;
				if (frame != pointerFrame)
				{
					pointerFrame = frame;
					if (Input.GetMouseButtonDown(0)) holding = PointerOver;
					else if (!Input.GetMouseButton(0) && !Input.GetMouseButtonUp(0)) holding = false;
				}
				return holding;
			}
		}

		private bool Covers(Vector2 screenPoint)
		{
			Vector2 p = G.ScreenToGui(screenPoint);
			foreach (Rect r in blocked)
			{
				if (r.Contains(p)) return true;
			}
			return false;
		}

		private void Update()
		{
			bool shown = InMysekai;
			if (!shown) open = false;
			if (!open) captureRole = -1;   // a key capture belongs to the open panel
			float frameSec = Time.unscaledDeltaTime;
			if (frameSec > 0f && frameSec < 1f)
			{
				measuredRate = measuredRate <= 0f ? 1f / frameSec : Mathf.Lerp(measuredRate, 1f / frameSec, 1f - Mathf.Exp(-frameSec * 0.5f));
			}
			if (shown && !MSKeys.Typing)
			{
				if (Input.GetKeyDown(KeyCode.F1)) open = !open;
				else if (Input.GetKeyDown(KeyCode.F2)) MSFreeCam.Toggle();
				// Esc: SekaiMS's own layers here too, so a quick second press (inside the game's 0.2 s guard) still takes the next
				// step; the game's BackKeyChecker asks TakeBack as well, which answers once a frame, so either order is one step.
				else if (Input.GetKeyDown(KeyCode.Escape)) TakeBack();
				// The mouse's back button and a test's 返回: the same path as Esc.
				else if (Input.GetMouseButtonDown(3) || ReSekaiInput.PressedByTest(ReSekaiAction.Back)) PressBack();
			}
			MSKeys.TickPad();
			if (shown)
			{
				MSQuality.CheckWindowSize();
				HandleGamepad();
			}
			else if (padUi)
			{
				LeavePadInterface();
			}
			if (prefsSaveAt > 0f && Time.unscaledTime >= prefsSaveAt && !Input.GetMouseButton(0)) FlushSaves();
			if (!shown) blocked.Clear();
			UpdateBlockers();
		}

		private void OnDisable()
		{
			if (prefsSaveAt > 0f) FlushSaves();
		}

		/// <summary>The deferred writes: PlayerPrefs (视野, the look speed) and, after a speed change, ms-display.json.</summary>
		private void FlushSaves()
		{
			prefsSaveAt = -1f;
			PlayerPrefs.Save();
			if (displaySaveDue)
			{
				displaySaveDue = false;
				MSQuality.Save();
			}
		}

		/// <summary>The free camera's speed changed: written to ms-display.json with the next deferred save (not per frame of a drag).</summary>
		private void SpeedChanged()
		{
			displaySaveDue = true;
			prefsSaveAt = Time.unscaledTime + 1f;
		}

		private static int backFrame = -1;
		private static bool backTaken;

		/// <summary>
		/// Every back press in MySEKAI, once: Esc and Android's back key (the game's BackKeyChecker.Check), the pad's 返回 and
		/// the mouse's back button (<see cref="PressBack"/>) all reach the game's back key path, which asks here first. One
		/// step a press: a key capture, the panel, VR, the free camera. True when one of them took it (the game's back then
		/// does nothing); false when SekaiMS had nothing to close, and the game's own back runs (a dialog, a screen, or
		/// leaving MySEKAI from the field). A second source in the same frame gets the first one's answer.
		/// </summary>
		public static bool TakeBack()
		{
			if (instance == null || !InMysekai || MSKeys.Typing) return false;
			int frame = Time.frameCount;
			if (frame == backFrame) return backTaken;
			backFrame = frame;
			backTaken = instance.Back();
			return backTaken;
		}

		/// <summary>The pad's 返回 and the mouse's back button: the same path as Esc (the game's back key, through its 0.2 s guard).</summary>
		private static void PressBack()
		{
			BackKeyChecker checker = Sekai.ScreenManager.Instance != null ? Sekai.ScreenManager.Instance.BackKeyChecker : null;
			if (checker != null) checker.ExecuteBack();
			else TakeBack();
		}

		/// <summary>One step back: a key capture, the panel, VR, the free camera. False when there was nothing to close.</summary>
		private bool Back()
		{
			if (captureRole >= 0)
			{
				captureRole = -1;
				Toast("已取消", 1.5f);
				return true;
			}
			if (open)
			{
				open = false;
				return true;
			}
			if (MSVR.On)
			{
				MSVR.Instance.SetMode(ReSekai.ReSekaiVRMode.Off);
				return true;
			}
			if (MSFreeCam.Active)
			{
				MSFreeCam.Exit();
				return true;
			}
			return false;
		}

		// ------------------------------------------------------------------ gamepad

		/// <summary>
		/// The gamepad in MySEKAI, once a frame (only here: on the start page the dashboard owns
		/// <see cref="ReSekaiGamepad.InterfaceMode"/>). Roles (default controls, all remappable in 手柄按键): A screenshot,
		/// B back, Y free camera on / off, Menu the panel with the pad, View the panel without it; in the free camera also X
		/// back to the field of view it started with, D-pad up / down 视野 ∓5°, left / right the speed, the stick clicks fast
		/// moves and level, LB held slow, RB held zoom and tilt with the right stick, LT / RT down and up.
		/// </summary>
		private void HandleGamepad()
		{
			if (!ReSekaiGamepad.Connected)
			{
				if (padUi)
				{
					// Unplugged while it drove the panel: the panel stays for the mouse.
					padUi = false;
					G.NavClear();
				}
				ReSekaiGamepad.InterfaceMode = false;
				return;
			}
			if (MSKeys.Typing)
			{
				ReSekaiGamepad.InterfaceMode = false;
				return;
			}
			if (!padHintShown)
			{
				padHintShown = true;
				// Both input backends read pads; the legacy one's view, next to ReSekaiGamepad's "using …" line (MSKeys).
				Debug.Log("[MSPanel] legacy Input Manager joysticks: " + string.Join(", ", Input.GetJoystickNames()));
				Toast($"已识别手柄：按{ReSekaiGamepad.Name(PadButton.Start)}打开设置面板并用手柄操作；按键可在面板的「手柄按键」中设置", 5f);
			}
			if (captureRole >= 0)
			{
				ReSekaiGamepad.InterfaceMode = true;
				HandleCapture();
				return;
			}
			// Only the pad's Menu hands the pad to the panel: a panel opened with the mouse or F1 leaves the pad on walking
			// and the camera.
			if (padUi)
			{
				HandleGamepadInterface();
				return;
			}
			ReSekaiGamepad.InterfaceMode = false;
			if (ReSekaiGamepad.Pressed(PadButton.Start))
			{
				EnterPadInterface();
				return;
			}
			HandleGamepadRoles();
		}

		/// <summary>
		/// Menu: the panel opens and takes the pad, the ring on the free camera's button (or on the 视野 slider where the
		/// free camera cannot be entered).
		/// </summary>
		private void EnterPadInterface()
		{
			open = true;
			padUi = true;
			ReSekaiGamepad.InterfaceMode = true;
			G.NavStart();
		}

		private void LeavePadInterface()
		{
			padUi = false;
			open = false;
			G.NavClear();
			ReSekaiGamepad.InterfaceMode = false;
		}

		/// <summary>
		/// The pad on the panel: D-pad or left stick move the ring, south presses (ReSekaiPadNav); the physical B or Menu
		/// close the panel and give the pad back (the panel has nothing inside it to close first; a key capture takes B as
		/// the key). Physical controls whatever the mapping, so a mapping can never lock the panel.
		/// </summary>
		private void HandleGamepadInterface()
		{
			if (!open)
			{
				// Closed by F1, the close button, Escape or the remote control.
				LeavePadInterface();
				return;
			}
			ReSekaiGamepad.InterfaceMode = true;
			if (!G.NavShown && ReSekaiGamepad.RawPressed(PadControl.South)) G.NavStart();   // the mouse had hidden the ring
			if (ReSekaiGamepad.RawPressed(PadControl.Start) || ReSekaiGamepad.RawPressed(PadControl.East))
			{
				LeavePadInterface();
				return;
			}
			ReSekaiPadNav.Feed();
		}

		/// <summary>The roles outside the panel. One action per press; every role that changes the camera's state returns.</summary>
		private void HandleGamepadRoles()
		{
			if (ReSekaiGamepad.Pressed(PadButton.East))
			{
				// The same back as Esc: SekaiMS's layers first, else the game's own (a dialog, a screen, leaving MySEKAI).
				PressBack();
				return;
			}
			if (ReSekaiGamepad.Pressed(PadButton.Select))
			{
				open = !open;
				return;
			}
			if (ReSekaiGamepad.Pressed(PadButton.North))
			{
				if (MSFreeCam.Active || MSFreeCam.CanEnter) MSFreeCam.Toggle();
				else Toast("自由镜头仅在场地上自由走动时可用", 2f);
				return;
			}
			if (ReSekaiGamepad.Pressed(PadButton.South))
			{
				MSShot.CaptureView();
				ReSekaiGamepad.Pulse();
			}
			if (!MSFreeCam.Active) return;
			if (ReSekaiGamepad.Pressed(PadButton.West))
			{
				MSFreeCam.Fov = MSFreeCam.EntryFov;
				Toast($"视野：{Mathf.RoundToInt(MSFreeCam.Fov)}°", 1.2f);
			}
			if (ReSekaiGamepad.Pressed(PadButton.Up)) StepFov(-5f);
			if (ReSekaiGamepad.Pressed(PadButton.Down)) StepFov(5f);
			if (ReSekaiGamepad.Pressed(PadButton.Left)) StepSpeed(1f / 1.25f);
			if (ReSekaiGamepad.Pressed(PadButton.Right)) StepSpeed(1.25f);
			if (ReSekaiGamepad.Pressed(PadButton.LeftStick))
			{
				MSFreeCam.PadFast = !MSFreeCam.PadFast;
				Toast(MSFreeCam.PadFast ? "快速移动" : "正常移动", 1.2f);
			}
			if (ReSekaiGamepad.Pressed(PadButton.RightStick))
			{
				MSFreeCam.Roll = 0f;
				Toast("已摆正（侧倾归零）", 1.2f);
			}
		}

		/// <summary>The current field of view only, as the pad's zoom (the remembered one is the slider's).</summary>
		private static void StepFov(float degrees)
		{
			MSFreeCam.Fov = Mathf.Clamp(Mathf.Round(MSFreeCam.Fov + degrees), MSFreeCam.MinFov, MSFreeCam.MaxFov);
			Toast($"视野：{Mathf.RoundToInt(MSFreeCam.Fov)}°", 1.2f);
		}

		private void StepSpeed(float factor)
		{
			MSFreeCam.Speed = MSFreeCam.Speed * factor;
			SpeedChanged();
			Toast($"移动速度：{MSFreeCam.Speed:0.0} m/s", 1.2f);
		}

		private void StartCapture(int role)
		{
			captureRole = role;
			captureFrame = Time.frameCount;
			captureUntil = Time.unscaledTime + 6f;
		}

		/// <summary>The next control pressed goes to the role (the one that had it takes the role's old control); 6 s or Escape cancel.</summary>
		private void HandleCapture()
		{
			if (Time.frameCount <= captureFrame) return;   // the press that started it
			if (Time.unscaledTime > captureUntil)
			{
				captureRole = -1;
				Toast("未按下按键，已取消", 1.5f);
				return;
			}
			if (!ReSekaiGamepad.TryCapture(out PadControl control)) return;
			var role = (PadButton)captureRole;
			captureRole = -1;
			int other = ReSekaiGamepad.Assign(role, control);
			string name = ReSekaiGamepad.ControlName(control);
			Toast(other >= 0
				? $"「{RoleLabels[(int)role]}」改为 {name}，「{RoleLabels[other]}」换到 {ReSekaiGamepad.Name((PadButton)other)}"
				: $"「{RoleLabels[(int)role]}」：{name}", 3f);
			ReSekaiGamepad.Pulse();
		}

		// ------------------------------------------------------------------ drawing

		private void OnGUI()
		{
			if (!InMysekai)
			{
				blocked.Clear();
				return;
			}
			G.Begin();
			GUI.depth = -100;
			Rect area = G.Area;
			if (Event.current.type == EventType.Layout) blocked.Clear();
			// The kit's button height; as wide as its word and icon need (measured bold: it is bold while the panel is open).
			float buttonHeight = G.ControlHeight;
			buttonGui = new Rect(area.x + 12f, area.yMax - 12f - buttonHeight, G.ButtonWidth("设置", ReSekaiIcon.Image, 13, buttonHeight, bold: true), buttonHeight);
			// Not while the pad drives the panel: the ring would start on it, and pressing it closes the panel (B does that).
			if (ButtonShown && !padUi)
			{
				if (G.Button(buttonGui, "设置", ReSekaiIcon.Image, G.Look.Panel, open, "画面和截图设置（F1）", fontSize: 13)) open = !open;
				Remember(buttonGui);
			}
			if (open) DrawPanel(area);
			DrawToast(area);
			G.DrawTooltip();
			G.End();
		}

		private void Remember(Rect r)
		{
			if (Event.current.type == EventType.Layout) blocked.Add(r);
		}

		private void DrawPanel(Rect area)
		{
			// Decided in the layout pass and kept for the frame's other events: the rate choices follow the display.
			if (Event.current.type == EventType.Layout) layoutPanelWidth = PanelWidth();
			float height = Mathf.Min(area.height - 2f * Margin - (12f + buttonGui.height), 640f);
			float width = layoutPanelWidth, x = area.x + Margin;
			if (width + 2f * Margin > area.width)
			{
				// A narrow window or a phone: the panel takes the whole width, so the choice rows keep as much room as there is.
				width = area.width;
				x = area.x;
			}
			panelGui = new Rect(x, buttonGui.y - 10f - height, width, height);
			contentWidth = panelGui.width - ContentInset;
			Remember(panelGui);
			// A white panel over the scene (solid, with the low hard shadow), its title on a slate band.
			G.Drop(panelGui, 20f, 4f, new Color(0f, 0f, 0f, 0.2f));
			G.Round(panelGui, 20f, G.Page.Panel);
			G.HeaderBand(new Rect(panelGui.x, panelGui.y, panelGui.width, 52f), 20f);
			using (G.Slate())
			{
				G.Text(new Rect(panelGui.x + 20f, panelGui.y, panelGui.width - 80f, 52f), "SekaiMS 设置", 16, G.TextColor, true);
				if (G.Button(new Rect(panelGui.xMax - 50f, panelGui.y + 6f, 40f, 40f), null, ReSekaiIcon.Close, G.Look.Ghost, tip: "关闭（F1 / Esc）", radius: 20f))
				{
					open = false;
					return;
				}
			}
			Rect inner = new Rect(panelGui.x + 16f, panelGui.y + 60f, panelGui.width - 20f, panelGui.height - 72f);
			scroll = G.DragScroll(41, inner, scroll);
			// The focus ring inside the GUILayout scroll view: places through its scroll offset, and the view follows the focus.
			G.NavKeepVisible(ref scroll, inner, PanelNavGroup);
			// The mouse wheel in screen distance, the same on every platform and window size (the kit's step); the wheel events
			// over the view are used up there, so the scroll view below does not scroll them a second time.
			G.WheelScroll(PanelNavGroup, inner, ref scroll);
			GUILayout.BeginArea(inner);
			scroll = GUILayout.BeginScrollView(scroll, false, false, GUI.skin.horizontalScrollbar, G.ThinScrollbar, GUIStyle.none);
			G.NavGroupBegin(PanelNavGroup, scroll);
			GUILayout.BeginVertical(GUILayout.Width(contentWidth));
			DrawSettings();
			GUILayout.Space(6f);
			GUILayout.EndVertical();
			GUILayout.EndScrollView();
			G.NavGroupEnd();
			GUILayout.EndArea();
		}

		// ------------------------------------------------------------------ layout pieces

		/// <summary>
		/// The panel's width: at least <see cref="MinWidth"/>, and wide enough for the widest choice row this app can show
		/// to give every label its whole width (the kit's G.SegmentedWidth, measured with this platform's font and the type
		/// ramp), so none is squeezed or cut whatever the interface size (sizes here are GUI units, which the interface size
		/// does not change). Where the screen is narrower than that, DrawPanel gives the panel the whole width.
		/// </summary>
		private static float PanelWidth()
		{
			float need = Mathf.Max(SegmentRowWidth(MSQuality.ScaleLabels), SegmentRowWidth(MSQuality.FxaaLabels));
			need = Mathf.Max(need, SegmentRowWidth(RateLabels()));
			need = Mathf.Max(need, SegmentRowWidth(MSQuality.ShotLabels));
			if (MSSpatialAudio.Supported) need = Mathf.Max(need, SegmentRowWidth(MSSpatialAudio.Labels));
			if (MSVR.Instance != null)
			{
				need = Mathf.Max(need, SegmentRowWidth(ReSekai.ReSekaiVRBase.ModeLabels));
				need = Mathf.Max(need, SegmentRowWidth(ReSekai.ReSekaiVRBase.ScaleLabels));
				need = Mathf.Max(need, SegmentRowWidth(MSVR.PlaceLabels));
				need = Mathf.Max(need, SegmentRowWidth(MSVR.SizeLabels));
			}
			return Mathf.Max(MinWidth, Mathf.Ceil(need) + ContentInset);
		}

		/// <summary>The width at which G.LSegmented shows every label whole: its type size is 12 from five labels on, else 13.</summary>
		private static float SegmentRowWidth(string[] labels) => G.SegmentedWidth(labels, labels.Length > 4 ? 12 : 13);

		/// <summary>The 帧率 row's labels for this display's choices (<see cref="rateLabelsFor"/>), made again when the choices change.</summary>
		private static string[] RateLabels()
		{
			List<int> rates = MSQuality.FrameRateChoices();
			if (rateLabelsFor != rates)
			{
				rateLabelsFor = rates;
				rateLabels = rates.Select(MSQuality.FrameRateLabel).ToArray();
			}
			return rateLabels;
		}

		/// <summary>A section: a hairline under the one before (none above the first), then its heading with a short note.</summary>
		private void Section(string title, string note = null, bool first = false)
		{
			if (!first) G.LSeparator();
			G.LHeading(title, note);
			sectionTop = true;
		}

		/// <summary>Starts a group: the same space above every group of a section, none right under its heading.</summary>
		private void Group()
		{
			if (!sectionTop) GUILayout.Space(GroupGap);
			sectionTop = false;
		}

		/// <summary>A control's name, a new group: just over the control, so it reads with the control under it and not the one above.</summary>
		private void Label(string text)
		{
			Group();
			G.LLabel(text);
		}

		/// <summary>
		/// A caption under a control or a heading (dim; <paramref name="color"/> for a warning), broken into lines by
		/// measuring. What follows it starts a new group, with the gap.
		/// </summary>
		private void Note(string text, Color? color = null)
		{
			// A coloured note (a warning) stands in the kit's tinted box, which takes 12 units each side.
			G.LCaption(WrapCaption(text, contentWidth - (color.HasValue ? 24f : 0f)), color);
			sectionTop = false;
		}

		private const char NoBreakSpace = '\u00A0';
		private const string NoLineStart = "，。、；：！？）」』】》…·,.;:!?)";
		private const string NoLineEnd = "（「『【《(";
		/// <summary>A line may end at these pauses: a clause, or the dot between items.</summary>
		private const string Pauses = "，。、；：！？·,;";
		private static readonly Dictionary<string, string> wrappedCaptions = new Dictionary<string, string>();

		/// <summary>
		/// A caption broken into lines for the content's width before the GUI's own wrapping sees it: that one breaks only at
		/// spaces, so a Chinese line with a number in it ended early at the space before the number. Here a line may break
		/// after any CJK character and at spaces, never before closing punctuation, after an opening bracket or at a no-break
		/// space (U+00A0: a number and its unit stay together). When the line has a pause (，；。· …) past 60% of the width,
		/// it ends there rather than in the middle of a phrase; and one short piece (a single character) is never left alone
		/// on the last line: the line above hands it its last piece. Measured with the caption's own size (G.Measure applies
		/// G.TypeSize, as the caption style does), with a little slack so every line still fits the GUI's wrapping.
		/// </summary>
		private static string WrapCaption(string text, float width)
		{
			float limit = width - CaptionInset;
			if (string.IsNullOrEmpty(text) || limit < 40f || (text.IndexOf('\n') < 0 && G.Measure(text, CaptionSize) <= limit)) return text;
			string key = text + "\u0001" + Mathf.FloorToInt(limit);
			if (wrappedCaptions.TryGetValue(key, out string done)) return done;
			var result = new System.Text.StringBuilder(text.Length + 8);
			var lines = new List<List<string>>();
			string[] paragraphs = text.Split('\n');
			for (int p = 0; p < paragraphs.Length; p++)
			{
				string s = paragraphs[p];
				lines.Clear();
				var line = new List<string>();   // the pieces of the line being filled
				int pause = -1;   // index of its last piece that ends at a pause, or -1
				for (int i = 0; i < s.Length;)
				{
					int start = i;
					i = PieceEnd(s, i);
					// A no-break space and an opening bracket hold on to what follows them.
					while (i < s.Length && (s[i - 1] == NoBreakSpace || NoLineEnd.IndexOf(s[i - 1]) >= 0)) i = PieceEnd(s, i);
					string piece = s.Substring(start, i - start);
					if (line.Count > 0 && CaptionWidth(line, line.Count, piece) > limit)
					{
						lines.Add(line);
						if (pause >= 0 && pause < line.Count - 1 && CaptionWidth(line, pause + 1, null) >= limit * 0.6f)
						{
							// The line ends at its pause; what came after the pause goes down with this piece.
							List<string> rest = line.GetRange(pause + 1, line.Count - pause - 1);
							line.RemoveRange(pause + 1, line.Count - pause - 1);
							line = rest;
							if (CaptionWidth(line, line.Count, piece) > limit)
							{
								lines.Add(line);
								line = new List<string>();
							}
						}
						else
						{
							line = new List<string>();
						}
						pause = LastPause(line);
					}
					line.Add(piece);
					if (EndsAtPause(piece)) pause = line.Count - 1;
				}
				if (lines.Count > 0 && line.Count == 1)
				{
					List<string> above = lines[lines.Count - 1];
					if (above.Count > 1 && G.Measure(line[0].TrimEnd(), CaptionSize) < limit * 0.15f && G.Measure((above[above.Count - 1] + line[0]).TrimEnd(), CaptionSize) <= limit)
					{
						line.Insert(0, above[above.Count - 1]);
						above.RemoveAt(above.Count - 1);
					}
				}
				lines.Add(line);
				for (int l = 0; l < lines.Count; l++)
				{
					if (p > 0 || l > 0) result.Append('\n');
					result.Append(string.Concat(lines[l]).TrimEnd());
				}
			}
			done = result.ToString();
			if (wrappedCaptions.Count > 200) wrappedCaptions.Clear();
			wrappedCaptions[key] = done;
			return done;
		}

		/// <summary>How wide the first <paramref name="count"/> pieces of a line are with <paramref name="extra"/> after them, as drawn.</summary>
		private static float CaptionWidth(List<string> pieces, int count, string extra)
		{
			string text = string.Concat(pieces.GetRange(0, count)) + extra;
			return G.Measure(text.TrimEnd(), CaptionSize);
		}

		private static bool EndsAtPause(string piece)
		{
			string trimmed = piece.TrimEnd();
			return trimmed.Length > 0 && Pauses.IndexOf(trimmed[trimmed.Length - 1]) >= 0;
		}

		private static int LastPause(List<string> pieces)
		{
			for (int k = pieces.Count - 1; k >= 0; k--)
			{
				if (EndsAtPause(pieces[k])) return k;
			}
			return -1;
		}

		/// <summary>
		/// The end of one piece that stays on a line (as the kit's paragraphs): a CJK character, a katakana word (up to 12
		/// characters) or a run of other characters (a no-break space belongs to the run), with the closing punctuation
		/// and spaces after it.
		/// </summary>
		private static int PieceEnd(string s, int i)
		{
			if (s[i] >= 0x30A1 && s[i] <= 0x30FF && s[i] != 0x30FB)
			{
				int limit = Mathf.Min(s.Length, i + 12);
				while (i < limit && s[i] >= 0x30A1 && s[i] <= 0x30FF && s[i] != 0x30FB) i++;
			}
			else if (s[i] >= 0x2E80) i++;
			else while (i < s.Length && s[i] < 0x2E80 && s[i] != ' ') i++;
			while (i < s.Length && (s[i] == ' ' || NoLineStart.IndexOf(s[i]) >= 0)) i++;
			return i;
		}

		/// <summary>Width of a slider row's name column: the widest of the names (rows of one section line up).</summary>
		private static float SliderLabelWidth(params string[] labels)
		{
			float w = 60f;
			foreach (string label in labels) w = Mathf.Max(w, Mathf.Ceil(G.Measure(label, 12)) + 2f);
			return w;
		}

		/// <summary>Width of a slider row's value box: the widest of the values it can show, with room around it.</summary>
		private static float SliderValueWidth(params string[] widest)
		{
			float w = 0f;
			foreach (string value in widest) w = Mathf.Max(w, Mathf.Ceil(G.Measure(value, 13)) + 14f);
			return w;
		}

		/// <summary>
		/// A slider row of the kit's height (G.SliderRowHeight): the name, the slider, the value. Built here rather than with
		/// G.LSliderRow, whose name column (64) is narrower than these names and whose value button takes its identity from
		/// the number, which changes under a drag, the pad's zoom and the walking camera (a click or the ring would be lost).
		/// With <paramref name="resetHint"/> (not 0) the value is a button with one identity: <paramref name="reset"/> is
		/// true when it was clicked. The slider is the row's last control (for G.NavPrefer after it).
		/// </summary>
		private static float SliderRow(string label, float labelWidth, string value, float valueWidth, float current, float min, float max,
			int resetHint, string resetTip, out bool reset)
		{
			Rect r = G.LRect(G.SliderRowHeight);
			G.Line(new Rect(r.x, r.y, labelWidth, r.height), label, 12, G.TextDim);
			Rect v = new Rect(r.xMax - valueWidth, r.y, valueWidth, r.height);
			reset = false;
			bool hover = false, down = false;
			if (resetHint != 0) reset = G.Click(v, resetHint, out hover, out down);
			if (Event.current.type == EventType.Repaint)
			{
				if (hover) G.Round(v, v.height * 0.5f, down ? G.Colors.Press : G.Colors.Hover);
				G.Text(v, value, 13, G.TextColor, false, TextAnchor.MiddleCenter);
				if (resetHint != 0 && resetTip != null)
				{
					// The tip under the pointer, or under the box while the pad's ring is on it (a pad has no hover).
					if (hover) G.SetTip(resetTip);
					else if (G.LastControlFocused) G.SetFocusTip(resetTip);
				}
			}
			return G.Slider(new Rect(r.x + labelWidth + 8f, r.center.y - 14f, r.width - labelWidth - valueWidth - 18f, 28f), current, min, max);
		}

		/// <summary>VR (Windows): as SekaiVL's VR drawer — how to watch, the eye sharpness, the place; plus MySEKAI's size.</summary>
		private void DrawVR()
		{
			MSVR vr = MSVR.Instance;
			if (vr == null) return;
			Section("VR", "SteamVR 头显，或窗口中的左右眼预览 · Esc 关闭");
			Label("观看方式");
			int pick = G.LSegmented(ReSekai.ReSekaiVRBase.ModeLabels, (int)vr.Mode, G.SegmentedHeight);
			if (pick >= 0 && pick != (int)vr.Mode) vr.SetMode((ReSekai.ReSekaiVRMode)pick);
			if (vr.StatusText != null) Note(vr.StatusText);
			if (vr.Mode != ReSekai.ReSekaiVRMode.Off)
			{
				Note(vr.Mode == ReSekai.ReSekaiVRMode.Preview ? MSVR.PreviewHelp : MSVR.HeadsetHelp);
				Label("清晰度");
				pick = G.LSegmented(ReSekai.ReSekaiVRBase.ScaleLabels, vr.ScaleIndex, G.SegmentedHeight);
				if (pick >= 0) vr.ScaleIndex = pick;
			}
			Label("位置");
			pick = G.LSegmented(MSVR.PlaceLabels, (int)vr.Place, G.SegmentedHeight);
			if (pick >= 0 && pick != (int)vr.Place) vr.SetPlace((MSVRPlace)pick);
			// The name stays short (a label is one line); what 角色身高 means goes under the row.
			Label("大小");
			pick = G.LSegmented(MSVR.SizeLabels, vr.SizeIndex, G.SegmentedHeight);
			if (pick >= 0) vr.SizeIndex = pick;
			Note("角色身高：角色的眼睛与你的视线同高");
			if (vr.IsRendering)
			{
				Group();
				if (G.LButton("回到起点", ReSekaiIcon.Refresh)) vr.Recenter();
			}
		}

		private void DrawSettings()
		{
			bool changed = false;
			Section("画面", "叠加在游戏的画质选项之上", true);
			Label("渲染分辨率");
			changed |= Pick(ref MSQuality.ScaleIndex, G.LSegmented(MSQuality.ScaleLabels, MSQuality.ScaleIndex, G.SegmentedHeight));
			float chosenScale = MSQuality.ChosenScale;
			if (chosenScale > 1f)
			{
				float fitted = MSQuality.FitScale(chosenScale, Screen.width, Screen.height);
				if (fitted < chosenScale) Note($"{Screen.width}×{Screen.height}\u00A0下显卡内存仅够以 {fitted * 100f:0}% 渲染", G.WarnColor);
			}
			Label("抗锯齿（FXAA）");
			changed |= Pick(ref MSQuality.FxaaIndex, G.LSegmented(MSQuality.FxaaLabels, MSQuality.FxaaIndex, G.SegmentedHeight));
			changed |= DrawFrameRate();
			Group();
			changed |= Switch(ref MSQuality.Shadows, G.LSwitchRow("阴影", MSQuality.Shadows, null, false, true));
			changed |= Switch(ref MSQuality.CloudShadows, G.LSwitchRow("云影", MSQuality.CloudShadows, "地面上飘过的云的影子", true, true));
			changed |= Switch(ref MSQuality.Post, G.LSwitchRow("后期效果", MSQuality.Post, "雾、光晕、体积光等", true));
			DrawSpatialAudio();
			if (!MSQuality.Phone)
			{
				Section("自由镜头", "F2 开关 · Esc 退出");
				Group();
				bool free = MSFreeCam.Active;
				bool canToggle = !MSVR.On && (free || MSFreeCam.CanEnter);
				GUI.enabled = canToggle;
				bool toggle = G.LButton(free ? "退出自由镜头" : "进入自由镜头", ReSekaiIcon.Camera, G.Look.Panel, free);
				// A gamepad's ring starts here, and stays here when the label (the button's identity) changes on a confirm.
				if (canToggle) G.NavPrefer();
				GUI.enabled = true;
				if (toggle) MSFreeCam.Toggle();
				// Read again: a gamepad's confirm runs in the layout pass and the camera's state machine switches at once, so
				// the rows below must follow the new state in that pass already, as they will in the repaint.
				free = MSFreeCam.Active;
				// No-break spaces: a line never ends right after a key's name (WrapCaption holds the next character to it).
				Note(free ? "WASD\u00A0移动 · E/Q\u00A0升降 · 拖动转向 · 滚轮前后 · Shift\u00A0快 / Ctrl\u00A0慢" : "仅在场地上自由走动时可用");
				if (free && ReSekaiGamepad.Connected)
				{
					Note($"手柄：左摇杆移动 · 右摇杆转向 · {ReSekaiGamepad.RightTrigger} / {ReSekaiGamepad.LeftTrigger}\u00A0升降 · 按住 {ReSekaiGamepad.RightShoulder}\u00A0时右摇杆缩放与倾斜");
				}
				// The two sliders line up: one name column and one value box for both.
				float labelWidth = SliderLabelWidth(FovLabel, SpeedLabel);
				float valueWidth = SliderValueWidth($"{MSFreeCam.MaxFov:F0}°", $"{MSFreeCam.MaxSpeed:0.0} m/s");
				Group();
				DrawFovRow(free, !canToggle, labelWidth, valueWidth);
				Group();
				DrawSpeedRow(labelWidth, valueWidth);
			}
			DrawVR();
			Section("截图", "相机按钮保存不含界面的 PNG");
			Group();
			if (G.LButton("立即截图（不含界面）", ReSekaiIcon.Image)) MSShot.CaptureView();
			Label("截图倍率（相机按钮和拍照模式）");
			changed |= Pick(ref MSQuality.ShotIndex, G.LSegmented(MSQuality.ShotLabels, MSQuality.ShotIndex, G.SegmentedHeight));
			int shot = MSQuality.ShotScale(Screen.width, Screen.height);
			if (shot < MSQuality.ChosenShotScale) Note($"{Screen.width}×{Screen.height}\u00A0下显卡内存或贴图尺寸仅够 {shot}×\u00A0截图", G.WarnColor);
			else if (MSQuality.ShotIndex == 2) Note("4×\u00A0占用显存较多，显卡性能较弱时可能卡顿", G.WarnColor);
			string copyTo = MSAndroidFiles.Active ? "手机相册的 " + MSAndroidFiles.PictureFolder : "图片" + System.IO.Path.DirectorySeparatorChar + "SekaiMS";
			Group();
			changed |= Switch(ref MSQuality.PhotoPng, G.LSwitchRow("拍照时另存 PNG", MSQuality.PhotoPng, "除相册外，另存一份到 " + copyTo));
			if (!MSAndroidFiles.Active)
			{
				Group();
				if (G.LButton("打开截图文件夹", ReSekaiIcon.Folder))
				{
					System.IO.Directory.CreateDirectory(MSShot.Folder);
					Application.OpenURL(new System.Uri(MSShot.Folder).AbsoluteUri);
				}
			}
			DrawGamepadSettings();
			if (changed) MSQuality.Reapply();

			bool Pick(ref int value, int picked)
			{
				if (picked < 0 || picked == value) return false;
				value = picked;
				return true;
			}

			bool Switch(ref bool value, bool now)
			{
				if (now == value) return false;
				value = now;
				return true;
			}
		}

		/// <summary>
		/// 帧率 (replacing 帧率上限 and the 垂直同步 switch): 跟随游戏, 30, 60, 120, 144, 165 up to the display, the display's
		/// own rate, 不限. True when the choice changed (the caller reapplies).
		/// </summary>
		private bool DrawFrameRate()
		{
			string[] labels = RateLabels();
			List<int> rates = rateLabelsFor;
			bool changed = false;
			int selected = rates.IndexOf(MSQuality.EffectiveRate);
			Label("帧率");
			int pick = G.LSegmented(labels, selected >= 0 ? selected : 0, G.SegmentedHeight);
			if (pick >= 0 && rates[pick] != MSQuality.FrameRate)
			{
				MSQuality.FrameRate = rates[pick];
				changed = true;
			}
			int rate = MSQuality.EffectiveRate;
			Note(rate == 0 ? "沿用游戏的帧率（MYSEKAI 设置中的 30 或 60）"
				: rate < 0 ? "不限制帧率：显卡全速运行，耗电与发热最多"
				: MSQuality.SyncDivisor(rate) > 0 ? "与显示器刷新同步，画面不撕裂"
				: "显示器刷新率不是该帧率的整数倍，帧间隔不完全均匀");
			// Decided in the layout pass: the reapply at the end of DrawSettings changes the game's own rate (跟随游戏) before the repaint.
			if (Event.current.type == EventType.Layout)
			{
				float live = changed ? 0f : MSQuality.LiveRate;
				// No-break spaces: a number and its 帧 stay on one line.
				layoutRateWarning = live > 0f && measuredRate > 1f && measuredRate < live * 0.93f
					? $"当前画质下约为 {measuredRate:0}\u00A0帧，达不到 {live:0.#}\u00A0帧；建议选低一档，或降低渲染分辨率"
					: null;
			}
			if (layoutRateWarning != null) Note(layoutRateWarning, G.WarnColor);
			return changed;
		}

		/// <summary>Headphone spatial audio (macOS, an app with ReSekai's own sound library): off, or the speakers in front.</summary>
		private void DrawSpatialAudio()
		{
			if (!MSSpatialAudio.Supported) return;
			Section("声音");
			Label("空间音频（耳机）");
			MSSpatialAudio.Mode mode = MSSpatialAudio.Current;
			int pick = G.LSegmented(MSSpatialAudio.Labels, (int)mode, G.SegmentedHeight);
			if (pick >= 0 && pick != (int)mode) MSSpatialAudio.Set((MSSpatialAudio.Mode)pick);
			// Read again: a gamepad's confirm runs in the layout pass, and the captions below follow the new mode there too.
			if (MSSpatialAudio.Current == MSSpatialAudio.Mode.Off) return;
			Note("游戏声音的左右声道作为前方左右两侧的两只虚拟音箱，戴耳机时如同从面前的音箱传来");
			Note("请使用耳机收听。若已在控制中心为耳机开启「空间化立体声」，请将其关闭，以免重复处理");
		}

		private const string FovLabel = "视野（FOV）";
		private static readonly int FovResetHint = "MSFovReset".GetHashCode();

		/// <summary>
		/// 视野（FOV）: the free camera's field of view, shown and adjustable at any time. With the free camera on it shows and
		/// changes the current one; otherwise the one the next entry starts with (the remembered one, else the walking
		/// camera's view now). The value picked is remembered (MSFreeCam.RememberedFov, on disk once the drag is over); the
		/// value button forgets it, so the free camera goes back to the game's view (a <see cref="SliderRow"/>).
		/// </summary>
		private void DrawFovRow(bool free, bool prefer, float labelWidth, float valueWidth)
		{
			float remembered = MSFreeCam.RememberedFov;
			float shown = Mathf.Clamp(free ? MSFreeCam.Fov : remembered > 0f ? remembered : GameViewFov(), MSFreeCam.MinFov, MSFreeCam.MaxFov);
			float picked = SliderRow(FovLabel, labelWidth, $"{shown:F0}°", valueWidth, shown, MSFreeCam.MinFov, MSFreeCam.MaxFov,
				FovResetHint, "点击恢复为游戏的视野", out bool reset);
			if (prefer) G.NavPrefer();   // the ring's start when the free camera's button is off
			if (reset) MSFreeCam.ChooseFov(0f);
			else if (Mathf.Abs(picked - shown) >= 0.001f) MSFreeCam.ChooseFov(picked);
			if (reset || Mathf.Abs(picked - shown) >= 0.001f) prefsSaveAt = Time.unscaledTime + 1f;
			Note(MSFreeCam.RememberedFov > 0f
				? "每次进入自由镜头都使用这个视野；点击数值可恢复为游戏的视野"
				: "进入自由镜头时沿用游戏当前的视野；拖动后会记住");
		}

		private const string SpeedLabel = "移动速度";
		private static readonly int SpeedResetHint = "MSSpeedReset".GetHashCode();

		/// <summary>
		/// 移动速度: the free camera's speed, shown and adjustable at any time like 视野 and kept across runs (ms-display.json,
		/// written once the drag is over). A <see cref="SliderRow"/> like <see cref="DrawFovRow"/>: the value box is measured
		/// for the widest value (G.LSliderRow's fixed box cut off the unit) and keeps one identity while the number changes;
		/// clicking it puts the default back.
		/// </summary>
		private void DrawSpeedRow(float labelWidth, float valueWidth)
		{
			float speed = MSFreeCam.Speed;
			float picked = SliderRow(SpeedLabel, labelWidth, $"{speed:0.0} m/s", valueWidth, speed, MSFreeCam.MinSpeed, MSFreeCam.MaxSpeed,
				SpeedResetHint, $"点击恢复默认速度（{MSFreeCam.DefaultSpeed:0.0} m/s）", out bool reset);
			if (reset) picked = MSFreeCam.DefaultSpeed;
			if (Mathf.Abs(picked - speed) >= 0.001f)
			{
				MSFreeCam.Speed = picked;
				SpeedChanged();
			}
		}

		/// <summary>The walking camera's field of view now (what the free camera would start from).</summary>
		private static float GameViewFov()
		{
			var cameras = CP.SingletonMonoBehaviour<Sekai.Mysekai.FieldCameraManager>.ExistsInstance ? CP.SingletonMonoBehaviour<Sekai.Mysekai.FieldCameraManager>.Instance : null;
			Camera view = cameras != null && cameras.FieldCamera != null ? cameras.FieldCamera.ViewCamera : null;
			return view != null ? view.fieldOfView : MSFreeCam.GameFov;
		}

		/// <summary>What each role does in MySEKAI, in the order of ReSekaiGamepad.Button.</summary>
		private static readonly string[] RoleLabels =
		{
			"截图（不含界面）", "返回（与 Esc 相同）", "视野复原", "自由镜头 开 / 关",
			"视野减小 5°（拉近）", "视野增大 5°（拉远）", "移动速度 慢一档", "移动速度 快一档",
			"打开面板并用手柄操作", "面板 开 / 关", "快速移动 开 / 关", "镜头摆正（侧倾归零）",
			"按住：慢速移动", "按住：右摇杆改为缩放与倾斜", "下降", "上升",
		};

		/// <summary>
		/// 手柄按键, while a gamepad is connected: one row per role with the control it sits on (pick a row, then press a
		/// control; a control already in use swaps), the right stick's settings and the way back to the default.
		/// </summary>
		private void DrawGamepadSettings()
		{
			if (!ReSekaiGamepad.Connected) return;
			Section("手柄按键", "点选一项，再按下要用的按键");
			Note($"左摇杆 走动 / 移动 · 右摇杆 转视角（自由镜头）。面板中的操作固定：十字键或左摇杆移动选中框，{ReSekaiGamepad.ControlName(PadControl.South)}\u00A0确认，{ReSekaiGamepad.ControlName(PadControl.East)} 或 {ReSekaiGamepad.ControlName(PadControl.Start)}\u00A0关闭面板，不随下面的设置改变");
			Note("视野、移动速度、快速移动、摆正以及肩键和扳机仅在自由镜头中起作用");
			// Always shown: a line appearing above the rows when one is picked would shift them between layout and repaint.
			Note("选中一项后按下要用的按键；已被占用的按键会与之互换。按 Esc 或 6\u00A0秒内不按则取消");
			Group();
			for (int i = 0; i < ReSekaiGamepad.Count; i++)
			{
				// The kit's least list row height (a finger's reach on a touch screen).
				Rect row = G.LRect(G.ListRowMinHeight);
				bool capturing = captureRole == i;
				if (G.ListRow(row, capturing, 0x6A00 + i, -1f, 10f) && captureRole < 0) StartCapture(i);
				if (Event.current.type != EventType.Repaint) continue;
				string key = capturing ? "请按下按键…" : ReSekaiGamepad.Name((PadButton)i);
				float tagWidth = G.TagWidth(key, 13) + 4f;
				G.Line(new Rect(row.x + 12f, row.y, row.width - tagWidth - 30f, row.height), RoleLabels[i], 14, G.TextColor);
				Rect tag = new Rect(row.xMax - 10f - tagWidth, row.center.y - 14f, tagWidth, 28f);
				G.Tag(tag, key, capturing ? G.OnAccent : G.TextColor, capturing ? G.AccentFill : G.Alpha(G.TextColor, 0.08f), 13);
			}
			Group();
			bool invert = G.LSwitchRow("视角上下反转", ReSekaiGamepad.InvertLookY, "右摇杆向上推时镜头朝下看");
			if (invert != ReSekaiGamepad.InvertLookY) ReSekaiGamepad.InvertLookY = invert;
			Group();
			const string lookLabel = "右摇杆转动速度";
			float speed = SliderRow(lookLabel, SliderLabelWidth(lookLabel), $"{ReSekaiGamepad.LookSpeed:0.00}×", SliderValueWidth("2.00×"),
				ReSekaiGamepad.LookSpeed, 0.5f, 2f, 0, null, out _);
			if (!Mathf.Approximately(speed, ReSekaiGamepad.LookSpeed))
			{
				ReSekaiGamepad.LookSpeed = speed;
				prefsSaveAt = Time.unscaledTime + 1f;
			}
			// Decided in the layout pass: a gamepad's confirm on the button resets the map there, before the repaint.
			if (Event.current.type == EventType.Layout) layoutMapChanged = !ReSekaiGamepad.IsDefaultMap;
			if (layoutMapChanged) Group();
			if (layoutMapChanged && G.LButton("恢复默认按键", ReSekaiIcon.None, G.Look.Line))
			{
				ReSekaiGamepad.ResetMap();
				Toast("已恢复默认按键", 1.5f);
			}
		}

		private static void DrawToast(Rect area)
		{
			if (toast == null || Time.unscaledTime > toastUntil) return;
			float w = Mathf.Min(G.Measure(toast, 13) + 32f, area.width - 40f);
			Rect r = new Rect(area.center.x - w / 2f, area.y + 20f, w, 36f);
			G.Round(r, 18f, G.OverlayFill);
			G.RoundOutline(r, 18f, 1.5f, G.OverlayEdge);
			G.Text(r, toast, 13, Color.white, false, TextAnchor.MiddleCenter, true);
		}

		/// <summary>See-through uGUI rectangles over the panel and its button, so the game's buttons under them get no clicks.</summary>
		private void UpdateBlockers()
		{
			if (blockerRoot == null)
			{
				var canvasObject = new GameObject("MSPanelBlocker", typeof(Canvas), typeof(GraphicRaycaster));
				DontDestroyOnLoad(canvasObject);
				var canvas = canvasObject.GetComponent<Canvas>();
				canvas.renderMode = RenderMode.ScreenSpaceOverlay;
				canvas.sortingOrder = 32000;
				blockerRoot = (RectTransform)canvasObject.transform;
			}
			for (int i = 0; i < Mathf.Max(blocked.Count, blockers.Count); i++)
			{
				if (i >= blockers.Count)
				{
					var go = new GameObject("Block", typeof(RectTransform), typeof(Image));
					go.transform.SetParent(blockerRoot, false);
					go.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
					var rt = (RectTransform)go.transform;
					rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.zero;
					blockers.Add(rt);
				}
				bool on = i < blocked.Count;
				if (blockers[i].gameObject.activeSelf != on) blockers[i].gameObject.SetActive(on);
				if (!on) continue;
				// GUI rectangles (top left origin, scaled) to canvas pixels (bottom left origin; the overlay canvas is 1:1 with the screen).
				Rect r = blocked[i];
				float s = G.Scale;
				blockers[i].anchoredPosition = new Vector2(r.x * s, Screen.height - r.yMax * s);
				blockers[i].sizeDelta = new Vector2(r.width * s, r.height * s);
			}
		}
	}
}
