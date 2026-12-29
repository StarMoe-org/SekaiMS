using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Sekai;
using Sekai.Mysekai;
using Sekai.MSPlayer;

namespace ReSekai
{
	/// <summary>
	/// SekaiMS's part of the remote control: enter MySEKAI from the start page, and the screen as a person sees and touches
	/// it (screenshot, ui). Taps go through the real input path (MSRemoteInput, from SekaiCP via SekaiSL).
	/// Picture coordinates: pixels of a picture <c>width</c> wide (default 960), origin top left, as in screenshot.
	/// </summary>
	public sealed partial class ReSekaiRemote
	{
		private const string AgentName = "SekaiMS（世界计划 MYSEKAI）";

		private const string McpInstructions = "SekaiMS：《世界计划》的 MYSEKAI（自己的 SEKAI，全部家具已解锁）。完整说明请调用 help 工具（同 GET /help）。先调用 status。"
			+ "开始页面用 enter 进入（可选天气），进入后用 screenshot 看画面，ui 像人一样点按游戏界面。布置家具用 fixtures 查、layout 按坐标摆，看效果用 camera 放镜头。";

		/// <summary>The touches of the ui tool go through the real input path.</summary>
		static partial void OnCreated(GameObject go)
		{
			go.AddComponent<MSRemoteInput>();
		}

		/// <summary>No badge in the pictures the UI scan takes.</summary>
		static partial void HideBadge(ref bool hide)
		{
			hide |= MSRemoteInput.Capturing;
		}

		private const int DefaultWidth = 960;

		private readonly List<MSRemoteInput.Item> lastScan = new List<MSRemoteInput.Item>();

		private static List<Tool> Tools()
		{
			if (tools != null) return tools;
			const string widthArg = "\"width\":{\"type\":\"integer\",\"default\":960,\"description\":\"画面坐标按多宽的图片算（同 screenshot 的 width）\"}";
			tools = new List<Tool>
			{
				new Tool { Name = "help", Run = (r, c) => r.Help(c), Schema = Schema("{}"),
					Description = "完整使用说明（同 GET /help）。第一次使用先读。" },
				new Tool { Name = "status", Run = (r, c) => r.Status(c), Schema = Schema("{}"),
					Description = "当前状态：在开始页面（start）、加载（loading）还是 MYSEKAI 里（mysekai）；MYSEKAI 里给出所在地点、游戏状态和镜头（camera）；另有手柄（gamepad、interface_mode、panel_pad、焦点框 nav、按键映射 gamepad_map）与空间音频（spatial_audio）。" },
				new Tool { Name = "enter", Run = (r, c) => r.EnterMysekai(c),
					Schema = Schema("{\"weather\":{\"type\":\"integer\",\"description\":\"天气编号（status 的 weathers），不给用开始页面选中的\"}}"),
					Description = "从开始页面进入 MYSEKAI（缺资源会先下载）。立刻返回，用 status 看进度，screen 变成 mysekai 即进入。" },
				new Tool { Name = "screenshot", Run = (r, c) => r.Screenshot(c),
					Schema = Schema("{" + widthArg + ",\"ui\":{\"type\":\"boolean\",\"default\":false,\"description\":\"同时返回能点的界面元素（同 ui action=list）\"}}"),
					Description = "截取程序画面（JPG，含界面）。HTTP 返回图片地址，MCP 直接返回图片。" },
				new Tool { Name = "shaders", Run = (r, c) => r.Shaders(c), Schema = Schema("{}"),
					Description = "诊断：列出已加载但本机显卡跑不了的着色器（画面里的洋红色），以及每个所在的已加载资源包。" },
				new Tool { Name = "textures", Run = (r, c) => r.Textures(c), Schema = Schema("{}"),
					Description = "诊断：列出已加载、仍是手机压缩格式（ASTC/ETC）的贴图——电脑显卡采样不了，画面上会缺图或花屏——以及类型、尺寸、所在资源包。" },
				new Tool { Name = "keys", Run = (r, c) => r.Keys(c),
					Schema = Schema("{\"move\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"按住方向键 [左右, 上下]，各 -1..1（[0,1] 即 W）\"},"
						+ "\"seconds\":{\"type\":\"number\",\"default\":1,\"description\":\"move 按住几秒\"},"
						+ "\"wheel\":{\"type\":\"integer\",\"description\":\"滚轮格数，正数向上（拉近）\"},"
						+ "\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\",\"description\":\"滚轮所在的画面坐标，不给为画面中心\"},"
						+ "\"shot\":{\"type\":\"boolean\",\"default\":false}," + widthArg + "}"),
					Description = "电脑键鼠：按住走路键、滚动滚轮（窗口不在前台时 Windows 不把按键交给程序，所以从读按键处注入，之后是游戏同一段代码）。" },
				new Tool { Name = "ui", Run = (r, c) => r.Ui(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"list\",\"tap\",\"long_press\",\"drag\",\"back\"],\"default\":\"list\"},"
						+ "\"target\":{\"description\":\"list 返回的编号，或界面上的文字；和 x、y 二选一\"},"
						+ "\"x\":{\"type\":\"number\"},\"y\":{\"type\":\"number\",\"description\":\"画面坐标，左上角为原点\"},"
						+ "\"to\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"drag 的终点 [x,y]\"},"
						+ "\"duration\":{\"type\":\"number\",\"description\":\"秒：long_press 按住多久（默认 1），drag 移动用多久（默认 0.3）\"},"
						+ "\"wait\":{\"type\":\"number\",\"default\":0.5,\"description\":\"操作后等几秒再返回\"},\"shot\":{\"type\":\"boolean\",\"default\":false,\"description\":\"返回操作后的截图\"}," + widthArg + "}"),
					Description = "在游戏界面上（MYSEKAI 里、加载中）像人一样点按，走真实输入路径。开始页面是程序自己的界面，用 enter。" },
				new Tool { Name = "perf", Run = (r, c) => r.Perf(c),
					Schema = Schema("{\"seconds\":{\"type\":\"number\",\"default\":5},"
						+ "\"fps\":{\"type\":\"integer\",\"description\":\"测量期间的帧率上限（-1 不限）\"},\"vsync\":{\"type\":\"integer\",\"description\":\"垂直同步 0/1/2\"},"
						+ "\"render_scale\":{\"type\":\"number\"},\"shadows\":{\"type\":\"boolean\"},\"post\":{\"type\":\"boolean\",\"description\":\"后期效果\"},"
						+ "\"disable\":{\"type\":\"array\",\"items\":{\"type\":\"string\"},\"description\":\"测量期间关掉的脚本类型名\"}}"),
					Description = "诊断：在当前画面测几秒帧时间（平均、p95、最长、卡顿帧数、GC），主线程每段耗时、绘制调用、每帧脚本；可临时改帧率上限、垂直同步、渲染比例、阴影、后期对比，测完恢复。" },
				new Tool { Name = "tree", Run = (r, c) => r.Tree(c),
					Schema = Schema("{\"name\":{\"type\":\"string\",\"description\":\"物体名或组件类型名\"},\"depth\":{\"type\":\"integer\",\"default\":4},\"max\":{\"type\":\"integer\",\"default\":200}}"),
					Description = "诊断：列出某个物体（按名字或组件类型）下面的物体树：是否激活、组件、文字。" },
				new Tool { Name = "panel", Run = (r, c) => r.Panel(c),
					Schema = Schema("{\"open\":{\"type\":\"boolean\"},\"scroll\":{\"type\":\"number\",\"description\":\"面板列表往下滚多少（像素，看下面的几节）\"},\"scale\":{\"type\":\"integer\",\"description\":\"渲染分辨率档位 0 跟随游戏 1..5 = 50/75/100/150/200%（150/200% 受显卡内存所限可能按更低的比例渲染，见 in_effect.render_scale）\"},"
						+ "\"fxaa\":{\"type\":\"integer\",\"description\":\"0 跟随游戏 1 关 2 低 3 中 4 高\"},"
						+ "\"frame_rate\":{\"type\":\"integer\",\"description\":\"MYSEKAI 的帧率：0 跟随游戏（游戏设置中的 30 或 60），-1 不限，或 30、60 以及不超过显示器刷新率的 120、144、165 和显示器本身的刷新率（返回的 frame_rate_choices）；能整除刷新率时按垂直同步出帧\"},"
						+ "\"shot\":{\"type\":\"integer\",\"description\":\"截图倍率 0..2 = 1×/2×/4×\"},\"shadows\":{\"type\":\"boolean\"},"
						+ "\"cloud_shadows\":{\"type\":\"boolean\"},\"post\":{\"type\":\"boolean\"},\"photo_png\":{\"type\":\"boolean\"},"
						+ "\"freecam\":{\"type\":\"boolean\",\"description\":\"开关自由镜头（移动用 keys 的 move）\"},"
						+ "\"freecam_fov\":{\"type\":\"number\",\"description\":\"自由镜头的视野（10–110°，同面板的视野滑块，会记住，自由镜头开着时立即生效）；0 恢复为游戏的视野\"},"
						+ "\"shot_now\":{\"type\":\"boolean\",\"description\":\"按面板的截图倍率截一张不带界面的图\"}}"),
					Description = "SekaiMS 面板（F1）：开关面板、改扩展画质、帧率、自由镜头视野与截图设置（同面板上的操作，会保存），返回设置和实际生效的值（含实测帧率 measured_fps）。" },
				new Tool { Name = "spatial_audio", Run = (r, c) => r.SpatialAudio(c),
					Schema = Schema("{\"mode\":{\"type\":\"string\",\"enum\":[\"off\",\"front\"],\"description\":\"off 关闭；front 游戏声音的左右声道作为前方左右 30° 的两只虚拟音箱\"}}"),
					Description = "耳机空间音频（只在 macOS，且是带空间音频的版本）：这里改的只用于这次运行，不保存。不给参数只返回当前状态。" },
				new Tool { Name = "vr", Run = (r, c) => r.VR(c),
					Schema = Schema("{\"mode\":{\"type\":\"string\",\"enum\":[\"off\",\"preview\",\"steamvr\"],\"description\":\"preview 在窗口里左右眼并排，steamvr 送到头显\"},"
						+ "\"scale\":{\"type\":\"integer\",\"enum\":[0,1,2],\"description\":\"清晰度：低、中、高\"},"
						+ "\"place\":{\"type\":\"string\",\"enum\":[\"first_person\",\"free\"],\"description\":\"第一人称（跟着自己的角色走）或自由（像自由镜头一样飞）\"},"
						+ "\"size\":{\"type\":\"integer\",\"enum\":[0,1],\"description\":\"大小：0 角色身高（角色的眼睛在戴的人的眼睛高度），1 一单位等于一米\"},"
						+ "\"wait\":{\"type\":\"number\",\"default\":0,\"description\":\"开 steamvr 时最多等它启动好多少秒（0–30）\"},"
						+ "\"action\":{\"type\":\"string\",\"enum\":[\"next_spot\",\"prev_spot\",\"recenter\",\"turn_left\",\"turn_right\"],\"description\":\"换位置（第一人称、自由之间切换）、回到起点、转身 30°\"},"
						+ "\"move\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"自由位置：沿视线水平移动 [右, 上, 前]（世界单位）\"},"
						+ "\"walk\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"第一人称：左摇杆 [右, 前]（各 -1..1），按住 seconds 秒，角色朝视线方向走\"},"
						+ "\"seconds\":{\"type\":\"number\",\"default\":1},"
						+ "\"look\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"[转身度数（正为向右）, 抬头低头度数（正为低头，只用于预览）]\"},"
						+ "\"snapshot\":{\"type\":\"boolean\",\"default\":false,\"description\":\"返回窗口里的左右眼画面（JPG）\"},"
						+ "\"width\":{\"type\":\"integer\",\"default\":1280,\"description\":\"snapshot 的宽度\"}}"),
					Description = "VR（仅 Windows）：开关预览或 SteamVR、换位置（第一人称/自由）、大小、走动转身，返回状态（每眼分辨率、帧率、头显刷新率、送给 SteamVR 的帧数和错误码、手柄是否连上、头的位置和朝向、角色眼高）。" }
			};
			tools.AddRange(LayoutTools());
			tools.AddRange(DownloadTools("all（编号 mysekai，全部资源）"));
			return tools;
		}

		// ------------------------------------------------------------------ where are we

		private static MSBootDashboard Dashboard() => FindObjectOfType<MSBootDashboard>();

		private static SceneMysekai Mysekai() => FindObjectOfType<SceneMysekai>();

		private static string ScreenName()
		{
			if (Dashboard() != null) return "start";
			if (Mysekai() != null) return "mysekai";
			return "loading";
		}

		/// <summary>Open dialogs and sub windows, by type name.</summary>
		private static JArray Dialogs()
		{
			var names = new SortedSet<string>();
			foreach (MonoBehaviour b in FindObjectsOfType<MonoBehaviour>())
			{
				string n = b.GetType().Name;
				if (b.isActiveAndEnabled && (n.EndsWith("Dialog", StringComparison.Ordinal) || n.EndsWith("SubWindow", StringComparison.Ordinal)))
				{
					names.Add(n);
				}
			}
			return new JArray(names.Cast<object>().ToArray());
		}

		private IEnumerator Status(Call c)
		{
			var o = new JObject { ["screen"] = ScreenName(), ["dialogs"] = Dialogs(), ["update"] = ReSekaiUpdate.ToJson() };
			MSBootDashboard d = Dashboard();
			if (d != null)
			{
				o["ready"] = d.IsReady;
				o["busy"] = d.IsBusy;
				o["message"] = d.StatusLine;
				if (d.IsBusy) o["progress"] = Math.Round(d.Progress, 2);
				o["weather"] = d.PhenomenaId;
				o["weathers"] = new JArray(d.Phenomenas.Select(p => (object)new JObject { ["id"] = p.id, ["name"] = p.name, ["period"] = p.period }).ToArray());
			}
			if (Mysekai() != null)
			{
				Sekai.Mysekai.Site.SiteManager sites = Sekai.Mysekai.Site.SiteManager.Instance;
				o["site"] = sites != null ? sites.CurrentSiteType.ToString() : SceneMysekai.BootData?.SiteType.ToString();
				GameStateManager states = CP.SingletonMonoBehaviour<GameStateManager>.ExistsInstance ? CP.SingletonMonoBehaviour<GameStateManager>.Instance : null;
				if (states != null) o["state"] = states.CurrentType.ToString();
				FieldCamera field = CP.SingletonMonoBehaviour<FieldCameraManager>.ExistsInstance ? CP.SingletonMonoBehaviour<FieldCameraManager>.Instance.FieldCamera : null;
				if (field != null && field.ViewCamera != null) o["camera"] = CameraJson(field);
			}
			PadStatus(o);
			if (MSSpatialAudio.Supported) o["spatial_audio"] = MSSpatialAudio.Describe();
			c.Json(o);
			yield break;
		}

		/// <summary>For tests: the view in MySEKAI (state, place, direction, field of view) and the free camera's settings.</summary>
		private static JObject CameraJson(FieldCamera field)
		{
			Transform view = field.ViewCamera.transform;
			Vector3 p = view.position, f = view.forward;
			return new JObject
			{
				["state"] = field.CurrentState.ToString(),
				["position"] = new JArray(Math.Round(p.x, 3), Math.Round(p.y, 3), Math.Round(p.z, 3)),
				["forward"] = new JArray(Math.Round(f.x, 3), Math.Round(f.y, 3), Math.Round(f.z, 3)),
				["fov"] = Math.Round(field.ViewCamera.fieldOfView, 2),
				["roll"] = Math.Round(MSFreeCam.Roll, 1),
				["freecam_fov"] = MSFreeCam.RememberedFov,
				["freecam_speed"] = Math.Round(MSFreeCam.Speed, 2),
				["freecam_fast"] = MSFreeCam.PadFast
			};
		}

		/// <summary>
		/// The gamepad's part of status (as SekaiMV's): connected and used, whether it drives the interface (the panel),
		/// the focus ring (null when it is not showing) and the mapping ("default" or the control of each role).
		/// </summary>
		private static void PadStatus(JObject o)
		{
			o["gamepad"] = ReSekaiGamepad.Connected;
			o["interface_mode"] = ReSekaiGamepad.InterfaceMode;
			o["panel_open"] = MSPanel.Open;
			o["panel_pad"] = MSPanel.PadInterface;
			o["nav"] = ReSekaiGui.NavFocusInfo;
			o["nav_controls"] = ReSekaiGui.NavDump;
			o["gamepad_map"] = ReSekaiGamepad.MapText;
		}

		/// <summary>Headphone spatial audio: the mode for this run only (never saved), and the stage's state.</summary>
		private IEnumerator SpatialAudio(Call c)
		{
			if (c.Args["mode"] != null)
			{
				if (!MSSpatialAudio.Supported) throw new InvalidOperationException("这个版本没有空间音频（只在 macOS，且需要带空间音频的版本）");
				int index = Array.IndexOf(MSSpatialAudio.Keys, (string)c.Args["mode"]);
				if (index < 0) throw new ArgumentException("mode 只能是 off、front");
				MSSpatialAudio.Set((MSSpatialAudio.Mode)index, false);
			}
			c.Json(MSSpatialAudio.Describe());
			yield break;
		}

		private IEnumerator EnterMysekai(Call c)
		{
			MSBootDashboard d = Dashboard();
			if (d == null || !d.IsReady) throw new InvalidOperationException("数据尚未同步完成，请在 status 的 ready 为 true 后再试");
			if (c.Args["weather"] != null && c.Args["weather"].Type != JTokenType.Null)
			{
				int id = (int)c.Args["weather"];
				if (d.Phenomenas.All(p => p.id != id)) throw new ArgumentException($"没有天气 {id}（status 的 weathers 里选）");
				d.SetPhenomena(id);
			}
			string error = d.Enter();
			if (error != null) throw new InvalidOperationException(error);
			c.Json(new JObject { ["started"] = true, ["weather"] = d.PhenomenaId });
			yield break;
		}

		// ------------------------------------------------------------------ screen (from SekaiCP)

		private static float PictureHeight(int width) => Mathf.Round(width * (float)Screen.height / Screen.width);

		/// <summary>Screen rect (origin bottom left) to [x, y, w, h] in picture pixels (origin top left).</summary>
		private static JArray PictureRect(Rect r, int width)
		{
			float k = (float)width / Screen.width;
			return new JArray(Mathf.Round(r.xMin * k), Mathf.Round((Screen.height - r.yMax) * k), Mathf.Round(r.width * k), Mathf.Round(r.height * k));
		}

		private static Vector2 ScreenPoint(float x, float y, int width)
		{
			float k = Screen.width / (float)width;
			return new Vector2(x * k, Screen.height - y * k);
		}

		private static int Width(Call c) => Mathf.Clamp((int?)c.Args["width"] ?? DefaultWidth, 160, 3840);

		private IEnumerator Shaders(Call c)
		{
			// Shader files in the loaded bundles (asset names only, nothing gets loaded).
			var files = new List<KeyValuePair<string, string>>();
			foreach (AssetBundle bundle in AssetBundle.GetAllLoadedAssetBundles())
			{
				if (bundle == null || bundle.isStreamedSceneAssetBundle) continue;
				foreach (string asset in bundle.GetAllAssetNames())
				{
					if (asset.EndsWith(".shader", StringComparison.Ordinal)) files.Add(new KeyValuePair<string, string>(asset, bundle.name));
				}
			}
			var unsupported = new JArray();
			int total = 0;
			foreach (Shader sh in Resources.FindObjectsOfTypeAll<Shader>())
			{
				total++;
				if (sh.isSupported) continue;
				// Shader "A/B/Name" usually lives in .../name.shader.
				string last = sh.name.Substring(sh.name.LastIndexOf('/') + 1).ToLowerInvariant().Replace(" ", string.Empty);
				var where = new JArray(files.Where(f => f.Key.Replace(" ", string.Empty).Contains("/" + last + ".shader"))
					.Select(f => (object)(f.Value + ": " + f.Key)).ToArray());
				unsupported.Add(new JObject { ["name"] = sh.name, ["passes"] = sh.passCount, ["files"] = where });
			}
			c.Json(new JObject { ["loaded"] = total, ["unsupported"] = unsupported, ["renderer"] = SystemInfo.graphicsDeviceVersion });
			yield break;
		}

		private IEnumerator Keys(Call c)
		{
			int width = Width(c);
			try
			{
				if (c.Args["move"] is JArray move && move.Count == 2)
				{
					MSKeys.InjectedMove = new Vector2(Mathf.Clamp((float)move[0], -1f, 1f), Mathf.Clamp((float)move[1], -1f, 1f));
					float until = Time.unscaledTime + Mathf.Clamp((float?)c.Args["seconds"] ?? 1f, 0.05f, 10f);
					while (Time.unscaledTime < until) yield return null;
					MSKeys.InjectedMove = Vector2.zero;
				}
				int wheel = (int?)c.Args["wheel"] ?? 0;
				if (wheel != 0)
				{
					MSKeys.InjectedPointer = c.Args["x"] != null && c.Args["y"] != null
						? ScreenPoint((float)c.Args["x"], (float)c.Args["y"], width)
						: new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
					for (int i = 0; i < Math.Abs(wheel); i++)
					{
						MSKeys.InjectedWheel = Math.Sign(wheel);
						yield return null;
						yield return null;
					}
				}
			}
			finally
			{
				MSKeys.InjectedMove = Vector2.zero;
				MSKeys.InjectedWheel = 0f;
				MSKeys.InjectedPointer = null;
			}
			float settle = Time.unscaledTime + 0.4f;
			while (Time.unscaledTime < settle) yield return null;
			if ((bool?)c.Args["shot"] ?? false)
			{
				byte[] jpg = null;
				yield return MSRemoteInput.Capture(width, null, (data, pw, ph) => jpg = data);
				if (jpg != null) c.Image(jpg);
			}
			c.Json(new JObject { ["done"] = "keys", ["screen"] = ScreenName() });
		}

		private IEnumerator Textures(Call c)
		{
			// Texture names in the loaded bundles (asset names only, nothing gets loaded).
			var files = new List<KeyValuePair<string, string>>();
			foreach (AssetBundle bundle in AssetBundle.GetAllLoadedAssetBundles())
			{
				if (bundle == null || bundle.isStreamedSceneAssetBundle) continue;
				foreach (string asset in bundle.GetAllAssetNames()) files.Add(new KeyValuePair<string, string>(asset, bundle.name));
			}
			var mobile = new JArray();
			int total = 0;
			foreach (Texture t in Resources.FindObjectsOfTypeAll<Texture>())
			{
				total++;
				string format = t.graphicsFormat.ToString();
				if (format.IndexOf("ASTC", StringComparison.Ordinal) < 0 && format.IndexOf("ETC", StringComparison.Ordinal) < 0 && format.IndexOf("EAC", StringComparison.Ordinal) < 0) continue;
				string name = t.name.ToLowerInvariant();
				var where = new JArray(files.Where(f => name.Length > 0 && Path.GetFileNameWithoutExtension(f.Key) == name)
					.Select(f => (object)(f.Value + ": " + f.Key)).Take(5).ToArray());
				mobile.Add(new JObject { ["name"] = t.name, ["type"] = t.GetType().Name, ["size"] = t.width + "x" + t.height, ["format"] = format, ["files"] = where });
			}
			c.Json(new JObject { ["loaded"] = total, ["mobile"] = mobile });
			yield break;
		}

		private IEnumerator Screenshot(Call c)
		{
			int width = Width(c);
			byte[] jpg = null;
			int w = 0, h = 0;
			yield return MSRemoteInput.Capture(width, null, (data, pw, ph) =>
			{
				jpg = data;
				w = pw;
				h = ph;
			});
			if (jpg == null)
			{
				throw new InvalidOperationException("截图失败（窗口最小化或用户会话断开时画不出来）");
			}
			c.Image(jpg);
			var o = new JObject { ["width"] = w, ["height"] = h, ["screen"] = ScreenName(), ["dialogs"] = Dialogs() };
			if ((bool?)c.Args["ui"] ?? false)
			{
				o["ui"] = ScanJson(width, null);
			}
			c.Json(o);
		}

		private JArray ScanJson(int width, string filter)
		{
			lastScan.Clear();
			lastScan.AddRange(MSRemoteInput.Scan());
			var items = new JArray();
			for (int i = 0; i < lastScan.Count; i++)
			{
				MSRemoteInput.Item item = lastScan[i];
				string name = item.Target.gameObject.name;
				if (!string.IsNullOrEmpty(filter) && item.Text.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 && name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				items.Add(new JObject { ["id"] = i + 1, ["kind"] = item.Kind, ["text"] = item.Text, ["name"] = name, ["rect"] = PictureRect(item.ScreenRect, width) });
			}
			return items;
		}

		/// <summary>The point to touch: x/y, or the centre of <c>target</c> (an id from the last list, or text on screen).</summary>
		private Vector2 TouchPoint(Call c, int width)
		{
			JToken t = c.Args["target"];
			if (t != null && t.Type != JTokenType.Null)
			{
				Component target;
				if (t.Type == JTokenType.Integer)
				{
					int id = (int)t;
					if (id < 1 || id > lastScan.Count || lastScan[id - 1].Target == null || !lastScan[id - 1].Target.gameObject.activeInHierarchy)
					{
						throw new ArgumentException($"没有编号 {id} 的元素（编号来自最近一次 ui list，画面变了就重新 list）");
					}
					target = lastScan[id - 1].Target;
				}
				else
				{
					string text = t.ToString();
					List<MSRemoteInput.Item> found = MSRemoteInput.Scan();
					MSRemoteInput.Item hit = found.FirstOrDefault(i => i.Text == text)
						?? found.FirstOrDefault(i => i.Text.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
						?? found.FirstOrDefault(i => i.Target.gameObject.name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
					target = hit?.Target ?? throw new ArgumentException($"画面上没有能点的“{text}”（ui list 看现有元素）");
				}
				return MSRemoteInput.ScreenRectOf((RectTransform)target.transform).center;
			}
			if (c.Args["x"] == null || c.Args["y"] == null)
			{
				throw new ArgumentException("要给 target，或者 x 和 y（画面坐标）");
			}
			return ScreenPoint((float)c.Args["x"], (float)c.Args["y"], width);
		}

		private IEnumerator Ui(Call c)
		{
			string action = (string)c.Args["action"] ?? "list";
			int width = Width(c);
			if (action == "list")
			{
				c.Json(new JObject { ["width"] = width, ["height"] = PictureHeight(width), ["screen"] = ScreenName(), ["dialogs"] = Dialogs(), ["items"] = ScanJson(width, (string)c.Args["filter"]) });
				yield break;
			}
			MSRemoteInput input = MSRemoteInput.Instance ?? throw new InvalidOperationException("输入模块没有启动");
			if (Dashboard() != null)
			{
				throw new InvalidOperationException("开始页面是程序自己的界面，不能点：用 enter");
			}
			Vector2 p;
			switch (action)
			{
			case "tap":
				p = TouchPoint(c, width);
				yield return input.Tap(p);
				break;
			case "long_press":
				p = TouchPoint(c, width);
				yield return input.Hold(p, Mathf.Clamp((float?)c.Args["duration"] ?? 1f, 0.1f, 10f));
				break;
			case "drag":
			{
				p = TouchPoint(c, width);
				if (!(c.Args["to"] is JArray end) || end.Count != 2) throw new ArgumentException("drag 要给 to:[x,y]");
				Vector2 to = ScreenPoint((float)end[0], (float)end[1], width);
				yield return input.Drag(p, to, Mathf.Clamp((float?)c.Args["duration"] ?? 0.3f, 0f, 10f), 0f);
				break;
			}
			case "back":
			{
				Component back = ScreenManager.ExistsInstance ? ScreenManager.Instance.BackKeyChecker?.BackButton : null;
				if (back == null || !((MonoBehaviour)back).isActiveAndEnabled)
				{
					back = MSRemoteInput.Scan().FirstOrDefault(i => i.Target.gameObject.name.IndexOf("back", StringComparison.OrdinalIgnoreCase) >= 0)?.Target;
				}
				if (back == null) throw new InvalidOperationException("这个画面没有返回按钮（对话框请点它自己的按钮）");
				yield return input.Tap(MSRemoteInput.ScreenRectOf((RectTransform)back.transform).center);
				break;
			}
			default:
				throw new ArgumentException("不认识的 action：" + action);
			}
			float until = Time.unscaledTime + Mathf.Clamp((float?)c.Args["wait"] ?? 0.5f, 0f, 10f);
			while (Time.unscaledTime < until)
			{
				yield return null;
			}
			var o = new JObject { ["done"] = action, ["screen"] = ScreenName(), ["dialogs"] = Dialogs() };
			if ((bool?)c.Args["shot"] ?? false)
			{
				byte[] jpg = null;
				yield return MSRemoteInput.Capture(width, null, (data, pw, ph) => jpg = data);
				if (jpg != null) c.Image(jpg);
			}
			c.Json(o);
		}
	}
}
