using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;
using ReSekai;
using G = ReSekai.ReSekaiGui;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// Start screen (Title.unity): sync master data and the manifest, fetch the MySEKAI resources, pick the weather, then go
	/// to one's own MySEKAI the way the home screen's button does. The frame, the sync state and the settings page are
	/// ReSekaiLauncher's, as in the other ReSekai apps.
	/// </summary>
	public class MSBootDashboard : MonoBehaviour
	{
		private const string PrefPhenomena = "LAST_PHENOMENA";

		/// <summary>
		/// Bundles fetched before entering: the OutGame screens' fonts and UI (SekaiMV's list), and all of MySEKAI, which loads
		/// about 150 bundles synchronously (fixtures, sites, characters' talks and their voices).
		/// </summary>
		private static readonly string[] PreloadPrefixes = { "font/", "ui/", "mysekai/" };

		private static bool started;

		private ReSekaiLauncher launcher;
		private bool ready;

		/// <summary>Weather choices: master mysekaiPhenomenas (id, name, time of day).</summary>
		private readonly List<(int id, string name, string period)> phenomenas = new List<(int, string, string)>();
		private int phenomenaId = 1;

		/// <summary>MySEKAI bundles still to download and their size (MB), after a sync.</summary>
		private int missingCount = -1;
		private double missingMb;

		private Vector2 scroll;
		private float contentHeight;

		/// <summary>
		/// The game's SceneEntryPoint.Awake loads the built-in wordings before it creates the singletons
		/// (ApplicationLogger reads its format strings when it starts). Title.unity has no SceneEntryPoint.
		/// </summary>
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void LoadBuiltInWordings()
		{
			WordingManager.Init();
		}

		public bool IsBusy => launcher.Busy;

		public bool IsReady => ready;

		public string StatusLine => launcher.Status;

		public float Progress => launcher.Progress;

		public int PhenomenaId => phenomenaId;

		public IReadOnlyList<(int id, string name, string period)> Phenomenas => phenomenas;

		private void Awake()
		{
			launcher = new ReSekaiLauncher(new ReSekaiLauncher.Host
			{
				Page = "MYSEKAI",
				MasterUrl = () => EnvironmentConfig.MasterDataBaseUrl,
				SetMasterUrl = url => EnvironmentConfig.MasterDataBaseUrl = url,
				SourceNames = EnvironmentConfig.MasterDataSourceNames,
				SourceUrls = EnvironmentConfig.MasterDataSourceUrls,
				// A sync the user asks for also asks the servers again for the files they refused (MSCdn.ForgetRefused).
				Sync = force =>
				{
					MSCdn.ForgetRefused();
					SyncAsync(force, true).Forget();
				},
				CacheCleaned = () => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ClearCache(),
				RemoteCan = "进入 MYSEKAI、截图、模拟真人点按界面、布置家具、移动镜头",
				Downloads = new ReSekaiDownloadsPage.App
				{
					Unit = "项", Noun = "资源", Playing = "进入 MYSEKAI 后", Verb = "进入 MYSEKAI ",
					Shares = string.Empty, Keeps = "存档和布置不变，进入前会重新下载。", LooseNote = "取消的下载留下的",
					Queue = new ReSekaiDownloads.Host
					{
						List = (item, fetch, ct) => MSDownloads.List(PreloadNames()),
						Keep = name => name.StartsWith("font/", StringComparison.Ordinal) || name.StartsWith("ui/", StringComparison.Ordinal),
						Finished = _ => CountMissing()
					},
					Make = MSDownloads.Make
				}
			});
			download = new ReSekaiDownloadButton(launcher);
		}

		private ReSekaiDownloadButton download;

		/// <summary>After a sync and on every return; what was downloaded before there was a queue gets its record once.</summary>
		private async UniTaskVoid CheckDownloadsAsync()
		{
			await ReSekaiDownloads.CheckAsync();
			await ReSekaiDownloads.AdoptAsync(() => new[] { MSDownloads.Item() });
		}

		private void Start()
		{
			Screen.sleepTimeout = SleepTimeout.NeverSleep;
			phenomenaId = PlayerPrefs.GetInt(PrefPhenomena, 1);
			if (started && MSCdn.IsReady)
			{
				// Back from MySEKAI: everything is still loaded.
				ready = true;
				// The mirror route never sets the game's bundle address: a finished sync is what counts there.
				bool online = ReSekaiSource.Mirror ? MSCdn.Last != null : !string.IsNullOrEmpty(EnvironmentConfig.AssetBundleUrlBase);
				launcher.Net = online ? ReSekaiLauncher.NetState.Online : ReSekaiLauncher.NetState.Offline;
				BuildPhenomenas();
				CountMissing();
				CheckDownloadsAsync().Forget();
				return;
			}
			started = true;
			SyncAsync(false, false).Forget();
		}

		private void OnDestroy()
		{
			launcher.Dispose();
			// The focus ring's state is static (ReSekaiGui): cleared with the page (unloaded with Title.unity on the way into
			// MySEKAI), so nothing of it carries over, as in SekaiMV's list; back here the first push shows the ring again.
			G.NavClear();
		}

		private void Update()
		{
			// A gamepad moves the focus ring through the page and the settings (south presses); east goes back like Escape.
			// On the start page the pad always drives the interface (MSPanel only takes it inside MySEKAI).
			bool pad = ReSekaiGamepad.Connected;
			if (pad)
			{
				ReSekaiGamepad.InterfaceMode = true;
				ReSekaiPadNav.Feed();
			}
			if (Input.GetKeyDown(KeyCode.Escape) || (pad && ReSekaiGamepad.RawPressed(ReSekaiGamepad.Control.East))) launcher.Back();
		}

		// ------------------------------------------------------------------ work

		private void SetStatus(string text)
		{
			launcher.Status = text;
		}

		private static string MasterDir => MSCdn.MasterDir(EnvironmentConfig.VersionData.DataVersion);

		/// <summary>
		/// The sync was asked for by the user (the chip, the menu): its success is said in a message. That of a start is
		/// not (the header says 已同步), so no message lies over the top of the page each time the app opens; going
		/// offline, a failure or a warning is always said. As SekaiMV does.
		/// </summary>
		private bool syncAsked;

		private async UniTaskVoid SyncAsync(bool forceCookie, bool asked)
		{
			syncAsked = asked;
			await launcher.Run("正在同步", true, ct => SyncCore(forceCookie, ct));
		}

		private async UniTask SyncCore(bool forceCookie, CancellationToken ct)
		{
			ready = false;
			bool online = await MSCdn.SyncAsync(forceCookie, SetStatus, ct);
			if (online)
			{
				launcher.Net = ReSekaiLauncher.NetState.Online;
			}
			else
			{
				ct.ThrowIfCancellationRequested();
				string why = launcher.Status;
				if (!await MSCdn.LoadCachedAsync(SetStatus))
				{
					launcher.Net = ReSekaiLauncher.NetState.Failed;
					launcher.Status = why + "（首次使用需要联网）";
					return;
				}
				launcher.Net = ReSekaiLauncher.NetState.Offline;
				launcher.Status = "离线：仅可使用已下载的资源。" + why;
			}
			// What TitleController did after loading master data: UI texts come from the wordings table.
			WordingManager.Init();
			WordingManager.AddMasterWording();
			MSMock.Use(MasterDir);
			BuildPhenomenas();
			// Files the servers refused for this manifest in an earlier run are neither counted nor asked for again.
			MSCdn.LoadRefused();
			CountMissing();
			// The download still to do is said once, by the note beside 进入 MySEKAI (DrawEnter), not in this message too.
			if (online) launcher.SetStatus($"就绪  数据 {EnvironmentConfig.VersionData.DataVersion}", syncAsked);
			ready = true;
			CheckDownloadsAsync().Forget();
		}

		private void BuildPhenomenas()
		{
			phenomenas.Clear();
			foreach (JObject p in MSMock.Table(MasterDir, "mysekaiPhenomenas"))
			{
				phenomenas.Add((p.Value<int?>("id") ?? 0, (string)p["name"] ?? string.Empty, (string)p["mysekaiPhenomenaTimePeriodType"] ?? string.Empty));
			}
			if (phenomenas.Count > 0 && phenomenas.All(p => p.id != phenomenaId))
			{
				phenomenaId = phenomenas[0].id;
			}
		}

		private List<string> PreloadNames()
		{
			return CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.GetServerBundleNamesStartingWith(PreloadPrefixes);
		}

		private void CountMissing()
		{
			AssetBundleManager bundles = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			List<string> missing = MSCdn.GetMissingBundles(PreloadNames()).Where(b => !ReSekaiSync.Refused.Contains(b)).ToList();
			missingCount = missing.Count;
			missingMb = missing.Sum(b => (double)bundles.GetServerBundleFileSize(b)) / (1024.0 * 1024.0);
		}

		/// <summary>Fetches what is missing, prepares the textures, then enters. Null when started, else why not.</summary>
		public string Enter()
		{
			if (!ready) return "数据尚未同步完成，请稍后再试";
			if (launcher.Busy) return "正在处理其他任务，请稍后再试";
			PlayerPrefs.SetInt(PrefPhenomena, phenomenaId);
			PlayerPrefs.Save();
			EnterAsync().Forget();
			return null;
		}

		private async UniTaskVoid EnterAsync()
		{
			bool done = false;
			await launcher.Run("准备 MYSEKAI", false, async ct =>
			{
				List<string> names = PreloadNames();
				List<string> missing = MSCdn.GetMissingBundles(names);
				if (missing.Count > 0)
				{
					await MSCdn.DownloadBundlesAsync(missing, (text, p) =>
					{
						launcher.Status = "MYSEKAI 资源 " + text;
						launcher.Progress = p * 0.8f;
					}, ct);
				}
				await ReSekaiBundlePatcher.PrepareAsync(MSCdn.GetStoragePaths(names), (n, total) =>
				{
					launcher.Status = $"转换贴图 {n}/{total}（每个文件仅需转换一次）";
					launcher.Progress = 0.8f + 0.2f * n / Mathf.Max(1, total);
				}, ct);
				done = true;
			});
			if (done)
			{
				MSLaunch.RequestEnter(phenomenaId);
			}
			else
			{
				CountMissing();
			}
		}

		public void SetPhenomena(int id)
		{
			if (phenomenas.Any(p => p.id == id)) phenomenaId = id;
		}

		// ------------------------------------------------------------------ drawing

		private static string PeriodName(string period)
		{
			switch (period)
			{
			case "daytime": return "白天";
			case "evening": return "傍晚";
			case "night": return "夜晚";
			default: return period;
			}
		}

		/// <summary>
		/// The weather's name in Chinese, by master mysekaiPhenomenas id (7.2.0.x: 1 晴れ … 17 虹); a weather added later, or a
		/// name that no longer matches its id, shows the master's own name.
		/// </summary>
		private static string WeatherName(int id, string masterName)
		{
			int i = id - 1;
			return i >= 0 && i < WeatherJapanese.Length && WeatherJapanese[i] == masterName ? WeatherChinese[i] : masterName;
		}

		private static readonly string[] WeatherJapanese = { "晴れ", "夕焼け", "夜", "夏日", "満月", "雨", "雨の夜", "雷", "流星群", "雪", "雪降る夜", "シャボン", "宇宙", "セカイ", "雲", "水中", "虹" };
		private static readonly string[] WeatherChinese = { "晴天", "晚霞", "晴夜", "夏日", "满月", "雨天", "雨夜", "雷电", "流星雨", "雪天", "雪夜", "肥皂泡", "宇宙", "SEKAI", "云", "水下", "彩虹" };

		private void OnGUI()
		{
			Rect body = launcher.Begin();
			if (launcher.Page != 0)
			{
				launcher.DrawPage(body);
			}
			else
			{
				// One card in the middle of the page, as tall as what it holds (a short page: the whole height, scrolled).
				float w = Mathf.Min(body.width, 980f);
				float h = Mathf.Min(body.height, mainHeight > 0f ? mainHeight : body.height);
				DrawMain(new Rect(body.x + Mathf.Round((body.width - w) / 2f), body.y + Mathf.Round((body.height - h) * 0.4f), w, h));
			}
			launcher.End();
		}

		/// <summary>The height the card needs for its header, the weather tiles and the bar (measured while drawing).</summary>
		private float mainHeight;

		private static Color PeriodColor(string period)
		{
			switch (period)
			{
			case "daytime": return G.Hex(0xF5B83D);
			case "evening": return G.Hex(0xF2835A);
			default: return G.Hex(0x6F7BD9);
			}
		}

		/// <summary>
		/// The start page: a card with the slate title band, the weathers as a grid of equal tiles (a dot in the colour of
		/// the time of day, the name, the time of day under it), and the bar with what entering needs and the button.
		/// </summary>
		private void DrawMain(Rect rect)
		{
			G.Panel(rect);
			bool compact = launcher.Compact || rect.height < 380f;
			float pad = compact ? 14f : 32f;

			// Header: the slate band.
			float heroHeight = compact ? 64f : 92f;
			Rect hero = new Rect(rect.x, rect.y, rect.width, heroHeight);
			G.HeaderBand(hero, 20f);
			using (G.Slate())
			{
				G.Line(new Rect(hero.x + pad, hero.y + (compact ? 9f : 15f), hero.width - pad * 2f, compact ? 26f : 36f), "MYSEKAI", compact ? 20 : 26, G.TextColor, true);
				string sub = "自己的 SEKAI：庭院、室内和野外，全部家具已解锁";
				G.Line(new Rect(hero.x + pad, hero.y + (compact ? 36f : 54f), hero.width - pad * 2f, 22f), sub, 13, G.TextDim);
			}

			// Enter at the bottom.
			float barHeight = compact ? 68f : 88f;
			Rect bar = new Rect(rect.x + pad, rect.yMax - barHeight, rect.width - pad * 2f, barHeight);
			G.RoundCorners(new Rect(rect.x, bar.y, rect.width, barHeight), new Vector4(0f, 0f, 20f, 20f), G.FootColor);
			G.Fill(new Rect(rect.x, bar.y, rect.width, 1.5f), G.Hairline);
			Rect actions = compact ? new Rect(bar.x, bar.y + 10f, bar.width, 48f) : new Rect(bar.x, bar.y + 10f, bar.width, 68f);
			if (!launcher.DrawBusy(actions)) DrawEnter(actions, compact);

			// Weather between the two.
			bool was = GUI.enabled;
			GUI.enabled = was && ready && !launcher.Busy;
			float top = hero.yMax;
			Rect view = new Rect(rect.x + pad, top, rect.xMax - rect.x - pad - 8f, bar.y - top);
			float width = Mathf.Min(G.BeginScroll(30, view, ref scroll, contentHeight), rect.width - pad * 2f);
			var col = new G.Column(0f, compact ? 12f : 22f, width);
			Rect head = col.Take(26f, 12f);
			float titleWidth = G.Title(head, "天气", 15);
			G.Line(new Rect(head.x + titleWidth + 12f, head.y + 1f, head.width - titleWidth - 12f, head.height), "进入时的天气和时段（游戏中每天由服务器决定）", 12, G.TextDim);
			// Equal tiles, as many to a row as fit at 140 wide or more.
			const float gap = 8f, tileHeight = 56f;
			int perRow = Mathf.Clamp(Mathf.FloorToInt((width + gap) / (140f + gap)), 2, 6);
			float tileWidth = (width - gap * (perRow - 1)) / perRow;
			int n = 0;
			Rect row = default;
			foreach ((int id, string name, string period) p in phenomenas)
			{
				if (n % perRow == 0)
				{
					if (n > 0) col.Space(gap);
					row = col.Take(tileHeight);
				}
				Rect tile = new Rect(row.x + n % perRow * (tileWidth + gap), row.y, tileWidth, tileHeight);
				n++;
				bool on = p.id == phenomenaId;
				if (G.ListRow(tile, on, 0x5A00 + p.id)) phenomenaId = p.id;
				if (on && GUI.enabled) G.NavPrefer();
				if (Event.current.type != EventType.Repaint) continue;
				if (!on) G.RoundOutline(tile, 14f, 2f, G.Colors.Edge);
				G.Dot(tile.x + 20f, tile.center.y, 6f, PeriodColor(p.period));
				float tx = tile.x + 36f, tw = tile.xMax - tx - 8f;
				// One face for all the names (SEKAI among them would else be the only Latin one).
				G.Line(new Rect(tx, tile.y + 6f, tw, 24f), WeatherName(p.id, p.name), 14, G.TextColor, on, TextAnchor.MiddleLeft, ReSekaiFont.Han);
				G.Line(new Rect(tx, tile.y + 29f, tw, 20f), PeriodName(p.period), 12, on ? G.AccentInk : G.TextFaint);
			}
			contentHeight = col.Y + 18f;
			G.EndScroll();
			GUI.enabled = was;
			if (Event.current.type == EventType.Repaint) mainHeight = heroHeight + contentHeight + barHeight;
		}

		private void DrawEnter(Rect r, bool compact)
		{
			const float h = 48f;
			bool was = GUI.enabled;
			GUI.enabled = was && ready;
			float width = G.ButtonWidth("进入 MYSEKAI", ReSekaiIcon.Play, 15, h, null, ReSekaiIcon.None, null, true, compact ? 18f : 28f);
			Rect enter = new Rect(r.xMax - width, r.center.y - h / 2f, width, h);
			bool go = G.Button(enter, "进入 MYSEKAI", ReSekaiIcon.Play, G.Look.Accent, false, null, null, 15);
			if (GUI.enabled) G.NavPrefer();   // a gamepad's ring first shows on 进入 MYSEKAI (disabled controls are not registered)
			if (go)
			{
				string error = Enter();
				if (error != null) launcher.Status = error;
			}
			GUI.enabled = was;
			float right = enter.x;
			if (download.On)
			{
				bool online = launcher.Net == ReSekaiLauncher.NetState.Online;
				if (Event.current.type == EventType.Layout) download.Refresh("all", () => ready ? MSDownloads.Item() : null, ready && online && !launcher.Busy);
				float dw = ReSekaiDownloadButton.Width(G.LargeControlHeight);
				bool icon = right - r.x < dw + 130f;
				if (icon) dw = G.LargeControlHeight;
				right -= dw + 10f;
				download.Draw(new Rect(right, r.center.y - G.LargeControlHeight / 2f, dw, G.LargeControlHeight), online, MSDownloads.Item, icon);
			}
			if (Event.current.type != EventType.Repaint) return;
			float tw = right - r.x - 16f;
			if (tw < 120f) return;
			string size = missingMb < 1.0 ? "不足 1 MB" : "约 " + ReSekaiDownloadsPage.Size((long)(missingMb * 1048576.0));
			string note = missingCount > 0 ? $"进入前需下载 {missingCount} 个文件（{size}），仅需下载一次" : (missingCount == 0 && !download.On ? "资源已下载" : string.Empty);
			if (download.On && download.Queued != null) note = download.Line("进入");
			G.Line(new Rect(r.x, r.y, tw, r.height), note, 13, G.TextDim);
		}
	}
}
