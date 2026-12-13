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
				Page = "MySEKAI",
				MasterUrl = () => EnvironmentConfig.MasterDataBaseUrl,
				SetMasterUrl = url => EnvironmentConfig.MasterDataBaseUrl = url,
				SourceNames = EnvironmentConfig.MasterDataSourceNames,
				SourceUrls = EnvironmentConfig.MasterDataSourceUrls,
				Sync = force => SyncAsync(force).Forget(),
				CacheCleaned = () => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ClearCache(),
				RemoteCan = "进入 MySEKAI、截图、像人一样点按界面"
			});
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
				return;
			}
			started = true;
			SyncAsync(false).Forget();
		}

		private void OnDestroy()
		{
			launcher.Dispose();
		}

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Escape)) launcher.Back();
		}

		// ------------------------------------------------------------------ work

		private void SetStatus(string text)
		{
			launcher.Status = text;
		}

		private static string MasterDir => MSCdn.MasterDir(EnvironmentConfig.VersionData.DataVersion);

		private async UniTaskVoid SyncAsync(bool forceCookie)
		{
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
					launcher.Status = why + "（第一次使用需要联网）";
					return;
				}
				launcher.Net = ReSekaiLauncher.NetState.Offline;
				launcher.Status = "离线：只能用已下载的资源。" + why;
			}
			// What TitleController did after loading master data: UI texts come from the wordings table.
			WordingManager.Init();
			WordingManager.AddMasterWording();
			MSMock.Use(MasterDir);
			BuildPhenomenas();
			CountMissing();
			if (online)
			{
				launcher.Status = missingCount > 0
					? $"就绪  数据 {EnvironmentConfig.VersionData.DataVersion}  第一次进入要下载 {missingCount} 个文件（约 {missingMb:F0} MB）"
					: $"就绪  数据 {EnvironmentConfig.VersionData.DataVersion}";
			}
			ready = true;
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
			if (!ready) return "还没同步完";
			if (launcher.Busy) return "正在忙";
			PlayerPrefs.SetInt(PrefPhenomena, phenomenaId);
			PlayerPrefs.Save();
			EnterAsync().Forget();
			return null;
		}

		private async UniTaskVoid EnterAsync()
		{
			bool done = false;
			await launcher.Run("准备 MySEKAI", false, async ct =>
			{
				List<string> names = PreloadNames();
				List<string> missing = MSCdn.GetMissingBundles(names);
				if (missing.Count > 0)
				{
					await MSCdn.DownloadBundlesAsync(missing, (text, p) =>
					{
						launcher.Status = "下载 MySEKAI 资源 " + text;
						launcher.Progress = p * 0.8f;
					}, ct);
				}
				await ReSekaiBundlePatcher.PrepareAsync(MSCdn.GetStoragePaths(names), (n, total) =>
				{
					launcher.Status = $"转换贴图 {n}/{total}（每个文件只做一次）";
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

		private void OnGUI()
		{
			Rect body = launcher.Begin();
			if (launcher.Page != 0)
			{
				launcher.DrawPage(body);
			}
			else
			{
				float w = Mathf.Min(body.width, 980f);
				DrawMain(new Rect(body.x + Mathf.Round((body.width - w) / 2f), body.y, w, body.height));
			}
			launcher.End();
		}

		private void DrawMain(Rect rect)
		{
			G.Panel(rect);
			bool compact = launcher.Compact || rect.height < 500f;
			float pad = compact ? 14f : 32f;

			// Header.
			float heroHeight = compact ? 64f : 128f;
			Rect hero = new Rect(rect.x, rect.y, rect.width, heroHeight);
			G.FadeRight(new Rect(hero.x + 1f, hero.y + 1f, hero.width - 2f, hero.height - 1f), G.Accent(0.1f), 17f);
			G.Line(new Rect(hero.x + pad, hero.y + (compact ? 10f : 30f), hero.width - pad * 2f, compact ? 26f : 40f), "MySEKAI", compact ? 20 : 30, G.TextColor, true);
			string sub = "自己的セカイ：庭院、室内和野外，全部家具已解锁";
			G.Line(new Rect(hero.x + pad, hero.y + (compact ? 38f : 76f), hero.width - pad * 2f, 22f), sub, 13, G.TextDim);
			G.Fill(new Rect(hero.x + 1f, hero.yMax - 1f, hero.width - 2f, 1f), G.Hairline);

			// Enter at the bottom.
			float barHeight = compact ? 68f : 112f;
			Rect bar = new Rect(rect.x + pad, rect.yMax - barHeight, rect.width - pad * 2f, barHeight);
			G.Fill(new Rect(bar.x, bar.y, bar.width, 1f), G.Hairline);
			Rect actions = compact ? new Rect(bar.x, bar.y + 10f, bar.width, 48f) : new Rect(bar.x, bar.y + 14f, bar.width, 84f);
			if (!launcher.DrawBusy(actions)) DrawEnter(actions, compact);

			// Weather between the two.
			bool was = GUI.enabled;
			GUI.enabled = was && ready && !launcher.Busy;
			float top = hero.yMax + 1f;
			Rect view = new Rect(rect.x + pad, top, rect.xMax - rect.x - pad - 8f, bar.y - top);
			float width = Mathf.Min(G.BeginScroll(30, view, ref scroll, contentHeight), rect.width - pad * 2f);
			var col = new G.Column(0f, compact ? 12f : 24f, width);
			Rect head = col.Take(26f, 10f);
			G.Text(head, "天气", 15, G.TextColor, true);
			G.Line(new Rect(head.x + 48f, head.y + 1f, head.width - 48f, head.height), "进入时的天气和时段（游戏里每天由服务器决定）", 12, G.TextDim);
			float x = 0f;
			Rect row = col.Take(36f);
			foreach ((int id, string name, string period) p in phenomenas)
			{
				string label = p.name;
				float cw = G.ChipWidth(label, PeriodName(p.period));
				if (x > 0f && x + cw > width)
				{
					col.Space(8f);
					row = col.Take(36f);
					x = 0f;
				}
				if (G.Chip(new Rect(row.x + x, row.y, cw, 36f), label, PeriodName(p.period), p.id == phenomenaId))
				{
					phenomenaId = p.id;
				}
				x += cw + 8f;
			}
			contentHeight = col.Y + 16f;
			G.EndScroll();
			GUI.enabled = was;
		}

		private void DrawEnter(Rect r, bool compact)
		{
			const float h = 48f;
			bool was = GUI.enabled;
			GUI.enabled = was && ready;
			float width = G.ButtonWidth("进入 MySEKAI", ReSekaiIcon.Play, 15, h, null, ReSekaiIcon.None, null, true, compact ? 18f : 28f);
			Rect enter = new Rect(r.xMax - width, r.center.y - h / 2f, width, h);
			if (G.Button(enter, "进入 MySEKAI", ReSekaiIcon.Play, G.Look.Accent, false, null, null, 15))
			{
				string error = Enter();
				if (error != null) launcher.Status = error;
			}
			GUI.enabled = was;
			if (Event.current.type != EventType.Repaint) return;
			float tw = enter.x - r.x - 16f;
			if (tw < 120f) return;
			string note = missingCount > 0 ? $"第一次进入先下载 {missingCount} 个文件（约 {missingMb:F0} MB），之后不用再下" : (missingCount == 0 ? "资源已下载" : string.Empty);
			G.Line(new Rect(r.x, r.y, tw, r.height), note, 13, G.TextDim);
		}
	}
}
