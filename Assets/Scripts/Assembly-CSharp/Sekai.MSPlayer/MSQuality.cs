using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using Sekai.Mysekai;
using Sekai.Rendering.Mysekai;
using Sekai.Rendering.Mysekai.Volumes;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// SekaiMS's display settings beyond the game's own three (image quality, frame rate, in MySEKAI's settings page): they
	/// are applied on top of what the game sets, every time it sets it (MysekaiQualitySettings calls <see cref="ApplyOverrides"/>).
	/// "跟随游戏" leaves the game's value alone. Saved in user/ms-display.json.
	/// </summary>
	public static class MSQuality
	{
		public static readonly string[] ScaleLabels = { "跟随游戏", "50%", "75%", "100%", "150%", "200%" };
		private static readonly float[] Scales = { 0f, 0.5f, 0.75f, 1f, 1.5f, 2f };
		public static readonly string[] FxaaLabels = { "跟随游戏", "关", "低", "中", "高" };
		private static readonly string[] AllShotLabels = { "1×", "2×", "4×" }, PhoneShotLabels = { "1×", "2×" };
		/// <summary>4× is left out on phones (its buffers are too big for their memory).</summary>
		public static string[] ShotLabels => Phone ? PhoneShotLabels : AllShotLabels;
		private static readonly int[] ShotScales = { 1, 2, 4 };

		public static int ScaleIndex, FxaaIndex, ShotIndex;
		public static bool Shadows = true, CloudShadows = true, Post = true, PhotoPng = true;

		/// <summary>
		/// MySEKAI's frame rate: 0 the game's own (its 30 or 60, from MySEKAI's settings page), -1 no limit, else frames a
		/// second, one of <see cref="FrameRateChoices"/>. Replaces the earlier cap index and vsync switch (saved as "fps" and
		/// "vsync", read once by <see cref="Load"/>): with vsync on, macOS ignores targetFrameRate, so every cap ran at the
		/// display's rate; now a rate is paced by vsync where a whole fraction of the display's refresh gives it.
		/// </summary>
		public static int FrameRate;

		/// <summary>The free camera's speed (m/s): read and set through <see cref="MSFreeCam.Speed"/>, saved here with the rest.</summary>
		public static float FreeCamSpeed = MSFreeCam.DefaultSpeed;

		private static bool loaded;

		/// <summary>Android: no keyboard (no free camera), no vsync switch (the system always syncs), shots go to the gallery.</summary>
		public static bool Phone => Application.platform == RuntimePlatform.Android;

		private static string FilePath => Path.Combine(ReSekai.ReSekaiPaths.User, "ms-display.json");

		public static void Load()
		{
			if (loaded) return;
			loaded = true;
			try
			{
				if (!File.Exists(FilePath)) return;
				JObject o = JObject.Parse(File.ReadAllText(FilePath));
				ScaleIndex = Index((int?)o["scale"], Scales.Length);
				FxaaIndex = Index((int?)o["fxaa"], FxaaLabels.Length);
				FrameRate = o["frame_rate"] != null ? (int)o["frame_rate"] : FromOldCap((int?)o["fps"] ?? 0, (bool?)o["vsync"] ?? false);
				ShotIndex = Index((int?)o["shot"], ShotLabels.Length);
				Shadows = (bool?)o["shadows"] ?? true;
				CloudShadows = (bool?)o["cloud_shadows"] ?? true;
				Post = (bool?)o["post"] ?? true;
				PhotoPng = (bool?)o["photo_png"] ?? true;
				FreeCamSpeed = Mathf.Clamp((float?)o["freecam_speed"] ?? MSFreeCam.DefaultSpeed, MSFreeCam.MinSpeed, MSFreeCam.MaxSpeed);
			}
			catch (Exception e)
			{
				Debug.LogWarning("[MSQuality] settings not read: " + e.Message);
			}

			int Index(int? value, int count) => Mathf.Clamp(value ?? 0, 0, count - 1);
		}

		/// <summary>
		/// The frame rate a file saved before <see cref="FrameRate"/> asked for. Old caps: 0 跟随游戏, 1 30, 2 60, 3 120,
		/// 4 刷新率, 5 不限. An explicit cap is kept as chosen (the new pacing honours it, vsync included where it can); with the
		/// old vsync switch on, the caps that set no number of their own (跟随游戏, 不限) had run at the display's rate, and
		/// keep that.
		/// </summary>
		private static int FromOldCap(int cap, bool vsync)
		{
			int display = (int)Math.Round(DisplayHz);
			switch (cap)
			{
			case 1: return 30;
			case 2: return 60;
			case 3: return 120;
			case 4: return display;
			case 5: return vsync ? display : -1;
			default: return vsync ? display : 0;
			}
		}

		public static void Save()
		{
			// The file first: a save before anything read it must not write the defaults over it.
			Load();
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
				File.WriteAllText(FilePath, new JObject
				{
					["scale"] = ScaleIndex, ["fxaa"] = FxaaIndex, ["frame_rate"] = FrameRate, ["shot"] = ShotIndex,
					["shadows"] = Shadows, ["cloud_shadows"] = CloudShadows, ["post"] = Post, ["photo_png"] = PhotoPng,
					["freecam_speed"] = Math.Round(FreeCamSpeed, 2)
				}.ToString());
			}
			catch (Exception e)
			{
				Debug.LogWarning("[MSQuality] settings not saved: " + e.Message);
			}
		}

		/// <summary>After a change in the panel: the game's values first, then ours on top (the game calls back into ApplyOverrides).</summary>
		public static void Reapply()
		{
			MysekaiQualitySettings.SetImageQuality(MysekaiQualitySettings.ImageQuality, forceUpdate: true);
			MysekaiQualitySettings.SetFpsQuality(MysekaiQualitySettings.FpsQuality, forceUpdate: true);
			Save();
		}

		/// <summary>Called by MysekaiQualitySettings each time the game applies its own image or frame rate quality.</summary>
		public static void ApplyOverrides()
		{
			Load();
			if (ScaleIndex > 0)
			{
				appliedSize = new Vector2Int(Screen.width, Screen.height);
				MysekaiRenderSettings.RenderScale = FitScale(Scales[ScaleIndex], Screen.width, Screen.height);
			}
			// The game only switches FXAA on and off, at the default level (Low).
			MysekaiRenderSettings.FXAAQualityLevel = FxaaIndex >= 2 ? (FXAAVolume.QualityLevel)(FxaaIndex - 2) : FXAAVolume.QualityLevel.Low;
			if (FxaaIndex > 0) MysekaiRenderSettings.IsFXAAEnable = FxaaIndex >= 2;
			MysekaiRenderSettings.IsDisableCastShadow = !Shadows;
			MysekaiRenderSettings.IsDisableCloudShadow = !CloudShadows;
			MysekaiRenderSettings.PostProcess.IsDisable = !Post;
			ApplyPacing();
		}

		// ------------------------------------------------------------------ frame rate (SekaiMV's ReSekaiClock scheme)

		private const string MysekaiScene = "Mysekai";

		private static readonly int[] OfferedRates = { 30, 60, 120, 144, 165 };

		private static double cachedHz = -1.0;
		private static List<int> cachedChoices;

		/// <summary>The vsync count before SekaiMS first paced MySEKAI (-1: not paced now), given back on leaving it.</summary>
		private static int savedVSync = -1;

		/// <summary>The targetFrameRate SekaiMS last wrote, if it wrote one since entering MySEKAI.</summary>
		private static int writtenTarget;
		private static bool wroteTarget;

		/// <summary>The display's real refresh rate (ReSekaiMac.RefreshRate: Unity's own number can be another mode's).</summary>
		private static double DisplayHz => ReSekai.ReSekaiMac.RefreshRate();

		/// <summary>
		/// The choices, in order: 跟随游戏 (0), then 30, 60, 120, 144, 165 up to the display's refresh rate, the display's
		/// own rate when it is none of these, then 不限 (-1). Unlike SekaiMV, 60 is a choice of its own: the game's own rate
		/// in MySEKAI is 30 or 60, from its settings page.
		/// </summary>
		public static List<int> FrameRateChoices()
		{
			double hz = DisplayHz;
			if (cachedChoices != null && Math.Abs(hz - cachedHz) < 0.01) return cachedChoices;
			var rates = new List<int>();
			foreach (int rate in OfferedRates)
			{
				if (rate <= hz + 0.5) rates.Add(rate);
			}
			int own = (int)Math.Round(hz);
			if (own > 60 && !rates.Contains(own)) rates.Add(own);
			// Half the display's rate where that is above 60 (80 on a 160 Hz display): in step with it, at half the load.
			int half = (int)Math.Round(hz / 2.0);
			if (half > 61 && !rates.Contains(half)) rates.Add(half);
			rates.Sort();
			rates.Insert(0, 0);
			rates.Add(-1);
			cachedHz = hz;
			cachedChoices = rates;
			return rates;
		}

		public static string FrameRateLabel(int rate) => rate == 0 ? "跟随游戏" : rate < 0 ? "不限" : rate.ToString();

		/// <summary>
		/// The vSyncCount (1-4) that gives this rate on the display, or 0 when no whole fraction of its refresh does. Always
		/// 0 on phones and in browsers: there vSyncCount is ignored and only targetFrameRate sets the rate.
		/// </summary>
		public static int SyncDivisor(int rate)
		{
			if (rate <= 0 || Application.isMobilePlatform || Application.platform == RuntimePlatform.WebGLPlayer) return 0;
			double hz = DisplayHz;
			for (int n = 1; n <= 4; n++)
			{
				if (Math.Abs(hz / n - rate) < 1.0) return n;
			}
			return 0;
		}

		/// <summary>The rate in effect: a saved rate above the display's becomes the display's own rate, another one it does not offer falls back to the game's.</summary>
		public static int EffectiveRate
		{
			get
			{
				Load();
				if (FrameRate <= 0 || FrameRateChoices().Contains(FrameRate)) return FrameRate;
				// A saved rate above the display's (165 saved, the display at 160 Hz) runs as the display's own.
				int own = (int)Math.Round(DisplayHz);
				return FrameRate > own && FrameRateChoices().Contains(own) ? own : 0;
			}
		}

		/// <summary>Frames a second MySEKAI is paced at (for the panel's warning); 0 with no limit or none known.</summary>
		public static float LiveRate
		{
			get
			{
				int chosen = EffectiveRate;
				if (chosen > 0)
				{
					int divisor = SyncDivisor(chosen);
					return divisor > 0 ? (float)(DisplayHz / divisor) : chosen;
				}
				if (chosen < 0) return 0f;
				return Application.targetFrameRate > 0 ? Application.targetFrameRate : 0f;
			}
		}

		/// <summary>The MySEKAI scene is loaded (from SceneMysekai.Start, which applies the quality first, until it unloads).</summary>
		private static bool InMysekaiScene => global::UnityEngine.SceneManagement.SceneManager.GetSceneByName(MysekaiScene).isLoaded;

		/// <summary>
		/// Paces MySEKAI: a chosen rate in step with the display where a whole fraction of its refresh gives it (165 on a
		/// 165 Hz display, 30 or 60 on a 120 Hz one), else by the engine's timer (frames not quite evenly spaced); 跟随游戏
		/// leaves the game's 30 / 60 (SetFpsQuality has just set it; Reapply forces it), without vsync as the game runs. Only
		/// in the MySEKAI scene (the remote control's panel tool can reapply from the start page); leaving it gives the
		/// pacing back (<see cref="RestorePacing"/>).
		/// </summary>
		private static void ApplyPacing()
		{
			if (!InMysekaiScene) return;
			if (savedVSync < 0) savedVSync = QualitySettings.vSyncCount;
			int chosen = EffectiveRate;
			if (chosen > 0)
			{
				// Not in step with a display nobody can see (screen locked, displays asleep): the engine's wait for it has
				// no time limit (ReSekaiMac.ScreenAway; applied again when that changes, see WatchSceneExit).
				int divisor = ReSekai.ReSekaiMac.ScreenAway ? 0 : SyncDivisor(chosen);
				QualitySettings.vSyncCount = divisor;
				WriteTarget(divisor > 0 ? -1 : chosen);
			}
			else
			{
				QualitySettings.vSyncCount = 0;
				if (chosen < 0) WriteTarget(-1);
			}
		}

		private static void WriteTarget(int rate)
		{
			Application.targetFrameRate = rate;
			writtenTarget = rate;
			wroteTarget = true;
		}

		/// <summary>
		/// Leaving MySEKAI: the start page and OutGame get back the vsync they had (30 on a 120 Hz display left vSyncCount at
		/// 4). The game sets its own 60 when it changes to those scenes (SceneManager.RequestScene, OutGameController); a
		/// targetFrameRate still as SekaiMS wrote it (a way out that did not) is put back the game's way.
		/// </summary>
		private static void RestorePacing()
		{
			if (savedVSync >= 0)
			{
				QualitySettings.vSyncCount = savedVSync;
				savedVSync = -1;
			}
			if (wroteTarget && Application.targetFrameRate == writtenTarget) global::CP.FramerateUtility.SetFrameRate(60);
			wroteTarget = false;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void WatchSceneExit()
		{
			global::UnityEngine.SceneManagement.SceneManager.sceneUnloaded += scene =>
			{
				if (scene.name == MysekaiScene) RestorePacing();
			};
			// The screen locked or unlocked, the displays asleep or awake: the pacing again (only in MySEKAI).
			ReSekai.ReSekaiMac.ScreenAwayChanged += ApplyPacing;
		}

		// ------------------------------------------------------------------ memory (render scale above 100%, big screenshots)

		/// <summary>
		/// Bytes of render targets per rendered pixel, not measured for SekaiMS: SekaiMV's measured value on an Apple chip
		/// without MSAA (2026-12-13), taken as an upper bound. Read from MySEKAI's pipeline (mysekairenderpipelineasset and
		/// its renderer): 8-bit colour, no MSAA, an intermediate colour and depth target always, a depth copy, the opaque copy
		/// at a sixteenth, the post chain's buffers; fewer full-size buffers than SekaiMV's (no SMAA, no stage screens).
		/// </summary>
		private const double BytesPerPixel = 100.0;

		private static bool OnMac => Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor;

		/// <summary>About 60% of the graphics memory; on a Mac, where it is the computer's own, a third of the memory at most (as SekaiMV).</summary>
		private static double RenderBudgetBytes
		{
			get
			{
				double budget = (SystemInfo.graphicsMemorySize > 0 ? SystemInfo.graphicsMemorySize : 4096) * 1048576.0 * 0.6;
				if (OnMac && SystemInfo.systemMemorySize > 0) budget = Math.Min(budget, SystemInfo.systemMemorySize * 1048576.0 / 3.0);
				return budget;
			}
		}

		private static Vector2Int appliedSize;

		/// <summary>The render scale the panel's choice asks for (0: the game's own).</summary>
		public static float ChosenScale => Scales[ScaleIndex];

		/// <summary>
		/// The render scale that runs for a chosen one above 100% at this window size: 200% steps down to 150% and 100% while
		/// its targets would pass the largest texture or the memory budget. 50-100% are never cut.
		/// </summary>
		public static float FitScale(float wanted, int width, int height)
		{
			float scale = wanted;
			double pixels = Math.Max(1.0, (double)width * height);
			while (scale > 1f && (scale * width > SystemInfo.maxTextureSize || scale * height > SystemInfo.maxTextureSize || pixels * scale * scale * BytesPerPixel > RenderBudgetBytes))
			{
				scale = scale > 1.5f ? 1.5f : 1f;
			}
			return scale;
		}

		/// <summary>From the panel every frame in MySEKAI: a window resized under a render scale above 100% is fitted again.</summary>
		public static void CheckWindowSize()
		{
			if (ScaleIndex <= 0 || Scales[ScaleIndex] <= 1f) return;
			var size = new Vector2Int(Screen.width, Screen.height);
			if (size == appliedSize) return;
			appliedSize = size;
			float fitted = FitScale(Scales[ScaleIndex], size.x, size.y);
			if (Mathf.Approximately(MysekaiRenderSettings.RenderScale, fitted)) return;
			bool smaller = fitted < MysekaiRenderSettings.RenderScale;
			MysekaiRenderSettings.RenderScale = fitted;
			if (smaller) MSShot.ResetBuffers();
		}

		/// <summary>
		/// The screenshot scale for a picture of <paramref name="width"/>×<paramref name="height"/>, within the largest
		/// texture and the memory budget: a shot renders the pipeline at n× the window and keeps its own n× target and the
		/// read-back copy besides.
		/// </summary>
		public static int ShotScale(int width, int height)
		{
			Load();
			int n = ShotScales[Mathf.Min(ShotIndex, ShotLabels.Length - 1)];
			while (n > 1 && (Mathf.Max(width, height) * n > SystemInfo.maxTextureSize || (double)width * height * n * n * (BytesPerPixel + 16.0) > RenderBudgetBytes)) n /= 2;
			return n;
		}

		/// <summary>The panel's screenshot scale as chosen (before <see cref="ShotScale"/> fits it).</summary>
		public static int ChosenShotScale => ShotScales[ShotIndex];
	}

	/// <summary>
	/// Screenshots at a multiple of the window size and the PNG files they become. The base camera's target is
	/// RenderScale × screen (MysekaiCommonSetupFeature), so a shot raises RenderScale for its one render and then puts it
	/// back, freeing the large buffers.
	/// </summary>
	public static class MSShot
	{
		/// <summary>Pictures\SekaiMS on PC (ReSekaiPaths adds the product folder); on Android the app's folder, before the gallery.</summary>
		public static string Folder => ReSekai.ReSekaiPaths.Pictures;

		public static float BeginScale(int n)
		{
			float saved = MysekaiRenderSettings.RenderScale;
			if (n > 1) MysekaiRenderSettings.RenderScale = n;
			return saved;
		}

		public static void EndScale(float saved, int n)
		{
			if (n <= 1) return;
			MysekaiRenderSettings.RenderScale = saved;
			ResetBuffers();
		}

		/// <summary>Shrinks the render buffers back to the window's size after a larger render (a big shot, the VR eyes).</summary>
		public static void ResetBuffers()
		{
			float scale = Mathf.Max(MysekaiRenderSettings.RenderScale, MysekaiRenderSettings.ScreenRenderScale);
			RTHandles.ResetReferenceSize(Mathf.Max(1, Mathf.FloorToInt(scale * Screen.width)), Mathf.Max(1, Mathf.FloorToInt(scale * Screen.height)));
		}

		/// <summary>Writes a PNG to Pictures\SekaiMS (on Android 10+ the gallery's Pictures/SekaiMS) and says so on screen.</summary>
		public static string Save(byte[] png, string prefix)
		{
			Directory.CreateDirectory(Folder);
			string path = Path.Combine(Folder, $"{prefix}_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");
			File.WriteAllBytes(path, png);
			if (MSAndroidFiles.Active)
			{
				string shown = MSAndroidFiles.Publish(path);
				MSPanel.Toast(shown == path ? "已保存到 " + path : "已保存到相册 " + shown);
				return shown;
			}
			string pictures = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
			MSPanel.Toast("已保存到 " + (!string.IsNullOrEmpty(pictures) && path.StartsWith(pictures) ? "图片" + path.Substring(pictures.Length) : path));
			return path;
		}

		/// <summary>The view as the HUD's camera button takes it (the game's MysekaiScreenshotController: 3D only, the panel's scale).</summary>
		public static void CaptureView()
		{
			if (!CP.SingletonMonoBehaviour<FieldCameraManager>.ExistsInstance) return;
			// While MySEKAI loads, the manager exists before its camera (set up from an asset bundle): the gamepad's
			// screenshot role can be pressed then, and must do nothing rather than throw.
			FieldCamera field = CP.SingletonMonoBehaviour<FieldCameraManager>.Instance.FieldCamera;
			Camera camera = field != null ? field.ViewCamera : null;
			if (camera == null) return;
			Cysharp.Threading.Tasks.UniTaskExtensions.Forget(new MysekaiScreenshotController(camera).TakeMysekaiScreenshotAsync(System.Threading.CancellationToken.None));
		}

		/// <summary>A copy of a photo-mode picture (before the album's JPG), when the panel's switch is on.</summary>
		public static void SavePhotoCopy(Texture2D photo)
		{
			if (photo == null || !MSQuality.PhotoPng) return;
			try
			{
				Save(photo.EncodeToPNG(), "photo");
			}
			catch (Exception e)
			{
				Debug.LogWarning("[MSShot] photo copy not saved: " + e.Message);
			}
		}
	}
}
