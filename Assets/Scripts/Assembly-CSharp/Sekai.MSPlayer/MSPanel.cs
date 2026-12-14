using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ReSekai;
using G = ReSekai.ReSekaiGui;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// SekaiMS's own panel inside MySEKAI (F1, or the small button in the bottom left corner): display settings beyond the
	/// game's three (<see cref="MSQuality"/>) and the screenshot scale (<see cref="MSShot"/>). While the pointer presses on
	/// it, the game sees no touch (NativeInput), no wheel (MSKeys) and no uGUI hit (a see-through blocker over it).
	/// </summary>
	public sealed class MSPanel : MonoBehaviour
	{
		private const float Width = 380f;
		private const float Margin = 16f;

		private static MSPanel instance;
		private static string toast;
		private static float toastUntil;

		private bool open;
		private Vector2 scroll;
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
		}

		/// <summary>Shown on screen for a few seconds (a saved screenshot).</summary>
		public static void Toast(string text)
		{
			toast = text;
			toastUntil = Time.unscaledTime + 4f;
		}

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
			if (shown && !MSKeys.Typing)
			{
				if (Input.GetKeyDown(KeyCode.F1)) open = !open;
				else if (Input.GetKeyDown(KeyCode.F2)) MSFreeCam.Toggle();
				else if (open && Input.GetKeyDown(KeyCode.Escape)) open = false;
				else if (MSVR.On && Input.GetKeyDown(KeyCode.Escape)) MSVR.Instance.SetMode(ReSekai.ReSekaiVRMode.Off);
				else if (MSFreeCam.Active && Input.GetKeyDown(KeyCode.Escape)) MSFreeCam.Exit();
			}
			if (!shown) blocked.Clear();
			UpdateBlockers();
		}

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
			buttonGui = new Rect(area.x + 12f, area.yMax - 12f - 34f, 78f, 34f);
			if (ButtonShown)
			{
				if (G.Button(buttonGui, "设置", ReSekaiIcon.Image, G.Look.Overlay, open, "画面和截图设置（F1）", fontSize: 13)) open = !open;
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
			float height = Mathf.Min(area.height - 2f * Margin - 46f, 640f);
			panelGui = new Rect(area.x + Margin, buttonGui.y - 10f - height, Mathf.Min(Width, area.width - 2f * Margin), height);
			Remember(panelGui);
			G.FloatingPanel(panelGui, 20f);
			G.Text(new Rect(panelGui.x + 20f, panelGui.y + 12f, panelGui.width - 80f, 40f), "SekaiMS 设置", 16, G.TextColor, true);
			if (G.Button(new Rect(panelGui.xMax - 52f, panelGui.y + 12f, 40f, 40f), null, ReSekaiIcon.Close, G.Look.Ghost, tip: "关闭（F1 / Esc）", radius: 20f))
			{
				open = false;
				return;
			}
			Rect inner = new Rect(panelGui.x + 16f, panelGui.y + 60f, panelGui.width - 20f, panelGui.height - 72f);
			scroll = G.DragScroll(41, inner, scroll);
			GUILayout.BeginArea(inner);
			scroll = GUILayout.BeginScrollView(scroll, false, false, GUI.skin.horizontalScrollbar, G.ThinScrollbar, GUIStyle.none);
			GUILayout.BeginVertical(GUILayout.Width(panelGui.width - 32f));
			DrawSettings();
			GUILayout.Space(6f);
			GUILayout.EndVertical();
			GUILayout.EndScrollView();
			GUILayout.EndArea();
		}

		/// <summary>VR (Windows): as SekaiVL's VR drawer — how to watch, the eye sharpness, the place; plus MySEKAI's size.</summary>
		private static void DrawVR()
		{
			MSVR vr = MSVR.Instance;
			if (vr == null) return;
			G.LSeparator();
			G.LHeading("VR", "SteamVR 头显，或窗口里的左右眼预览 · Esc 关");
			G.LCaption("观看方式");
			int pick = G.LSegmented(ReSekai.ReSekaiVRBase.ModeLabels, (int)vr.Mode, 40f);
			if (pick >= 0 && pick != (int)vr.Mode) vr.SetMode((ReSekai.ReSekaiVRMode)pick);
			if (vr.StatusText != null) G.LCaption(vr.StatusText);
			if (vr.Mode != ReSekai.ReSekaiVRMode.Off)
			{
				G.LCaption(vr.Mode == ReSekai.ReSekaiVRMode.Preview ? MSVR.PreviewHelp : MSVR.HeadsetHelp);
				G.LCaption("清晰度");
				pick = G.LSegmented(ReSekai.ReSekaiVRBase.ScaleLabels, vr.ScaleIndex, 40f);
				if (pick >= 0) vr.ScaleIndex = pick;
			}
			G.LCaption("位置");
			pick = G.LSegmented(MSVR.PlaceLabels, (int)vr.Place, 40f);
			if (pick >= 0 && pick != (int)vr.Place) vr.SetPlace((MSVRPlace)pick);
			G.LCaption("大小（角色身高：角色的眼睛在你自己的眼睛高度）");
			pick = G.LSegmented(MSVR.SizeLabels, vr.SizeIndex, 40f);
			if (pick >= 0) vr.SizeIndex = pick;
			if (vr.IsRendering && G.LButton("回到起点", ReSekaiIcon.Refresh)) vr.Recenter();
		}

		private static void DrawSettings()
		{
			bool changed = false;
			G.LHeading("画面", "叠加在游戏的画质选项之上");
			G.LCaption("渲染分辨率");
			changed |= Pick(ref MSQuality.ScaleIndex, G.LSegmented(MSQuality.ScaleLabels, MSQuality.ScaleIndex, 40f));
			G.LCaption("抗锯齿（FXAA）");
			changed |= Pick(ref MSQuality.FxaaIndex, G.LSegmented(MSQuality.FxaaLabels, MSQuality.FxaaIndex, 40f));
			G.LCaption("帧率上限");
			changed |= Pick(ref MSQuality.FpsIndex, G.LSegmented(MSQuality.FpsLabels, MSQuality.FpsIndex, 40f));
			if (!MSQuality.Phone) changed |= Switch(ref MSQuality.VSync, G.LSwitchRow("垂直同步", MSQuality.VSync, "跟显示器刷新同步，画面不撕裂", false, true));
			changed |= Switch(ref MSQuality.Shadows, G.LSwitchRow("阴影", MSQuality.Shadows, null, true, true));
			changed |= Switch(ref MSQuality.CloudShadows, G.LSwitchRow("云影", MSQuality.CloudShadows, "地面上飘过的云的影子", true, true));
			changed |= Switch(ref MSQuality.Post, G.LSwitchRow("后期效果", MSQuality.Post, "雾、光晕、体积光等", true));
			if (!MSQuality.Phone) DrawFreeCam();
			DrawVR();
			G.LSeparator();
			G.LHeading("截图", "相机按钮存不带界面的 PNG");
			if (G.LButton("现在截图（不带界面）", ReSekaiIcon.Image)) MSShot.CaptureView();
			G.LCaption("截图倍率（相机按钮和拍照模式）");
			changed |= Pick(ref MSQuality.ShotIndex, G.LSegmented(MSQuality.ShotLabels, MSQuality.ShotIndex, 40f));
			if (MSQuality.ShotIndex == 2) G.LCaption("4× 很占显存，显卡较弱时可能卡顿", G.WarnColor);
			string copyTo = MSAndroidFiles.Active ? "手机相册的 " + MSAndroidFiles.PictureFolder : "图片\\SekaiMS";
			changed |= Switch(ref MSQuality.PhotoPng, G.LSwitchRow("拍照时另存 PNG", MSQuality.PhotoPng, "相册之外，再存一份到 " + copyTo));
			if (!MSAndroidFiles.Active && G.LButton("打开截图文件夹", ReSekaiIcon.Folder))
			{
				System.IO.Directory.CreateDirectory(MSShot.Folder);
				Application.OpenURL(new System.Uri(MSShot.Folder).AbsoluteUri);
			}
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

		/// <summary>The free camera moves with the keyboard, so phones go without it.</summary>
		private static void DrawFreeCam()
		{
			G.LSeparator();
			G.LHeading("自由镜头", "F2 开关 · Esc 退出");
			bool free = MSFreeCam.Active;
			GUI.enabled = !MSVR.On && (free || MSFreeCam.CanEnter);
			if (G.LButton(free ? "退出自由镜头" : "进入自由镜头", ReSekaiIcon.Camera, G.Look.Panel, free)) MSFreeCam.Toggle();
			GUI.enabled = true;
			G.LCaption(free ? "WASD 移动 · E/Q 升降 · 拖动转向 · 滚轮前后 · Shift 快 / Ctrl 慢" : "只在场地上自由走动时可用");
			if (free)
			{
				MSFreeCam.Speed = G.LSliderRow("移动速度", MSFreeCam.Speed.ToString("0.0") + " m/s", MSFreeCam.Speed, 0.5f, 20f, "恢复默认", 4f);
				MSFreeCam.Fov = G.LSliderRow("视野", Mathf.RoundToInt(MSFreeCam.Fov) + "°", MSFreeCam.Fov, 15f, 100f, "恢复默认", 45f);
			}
		}

		private static void DrawToast(Rect area)
		{
			if (toast == null || Time.unscaledTime > toastUntil) return;
			float w = Mathf.Min(G.Measure(toast, 13) + 32f, area.width - 40f);
			Rect r = new Rect(area.center.x - w / 2f, area.y + 20f, w, 36f);
			G.Round(r, 18f, G.Alpha(G.Ground, 0.88f));
			G.RoundOutline(r, 18f, 1f, G.HairlineStrong);
			G.Text(r, toast, 13, G.TextColor, false, TextAnchor.MiddleCenter, true);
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
