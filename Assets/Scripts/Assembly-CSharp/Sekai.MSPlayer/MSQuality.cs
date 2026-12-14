using System;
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
		public static readonly string[] FpsLabels = { "跟随游戏", "30", "60", "120", "刷新率", "不限" };
		private static readonly string[] AllShotLabels = { "1×", "2×", "4×" }, PhoneShotLabels = { "1×", "2×" };
		/// <summary>4× is left out on phones (its buffers are too big for their memory).</summary>
		public static string[] ShotLabels => Phone ? PhoneShotLabels : AllShotLabels;
		private static readonly int[] ShotScales = { 1, 2, 4 };

		public static int ScaleIndex, FxaaIndex, FpsIndex, ShotIndex;
		public static bool VSync, Shadows = true, CloudShadows = true, Post = true, PhotoPng = true;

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
				FpsIndex = Index((int?)o["fps"], FpsLabels.Length);
				ShotIndex = Index((int?)o["shot"], ShotLabels.Length);
				VSync = (bool?)o["vsync"] ?? false;
				Shadows = (bool?)o["shadows"] ?? true;
				CloudShadows = (bool?)o["cloud_shadows"] ?? true;
				Post = (bool?)o["post"] ?? true;
				PhotoPng = (bool?)o["photo_png"] ?? true;
			}
			catch (Exception e)
			{
				Debug.LogWarning("[MSQuality] settings not read: " + e.Message);
			}

			int Index(int? value, int count) => Mathf.Clamp(value ?? 0, 0, count - 1);
		}

		public static void Save()
		{
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
				File.WriteAllText(FilePath, new JObject
				{
					["scale"] = ScaleIndex, ["fxaa"] = FxaaIndex, ["fps"] = FpsIndex, ["shot"] = ShotIndex, ["vsync"] = VSync,
					["shadows"] = Shadows, ["cloud_shadows"] = CloudShadows, ["post"] = Post, ["photo_png"] = PhotoPng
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
			if (ScaleIndex > 0) MysekaiRenderSettings.RenderScale = Scales[ScaleIndex];
			// The game only switches FXAA on and off, at the default level (Low).
			MysekaiRenderSettings.FXAAQualityLevel = FxaaIndex >= 2 ? (FXAAVolume.QualityLevel)(FxaaIndex - 2) : FXAAVolume.QualityLevel.Low;
			if (FxaaIndex > 0) MysekaiRenderSettings.IsFXAAEnable = FxaaIndex >= 2;
			MysekaiRenderSettings.IsDisableCastShadow = !Shadows;
			MysekaiRenderSettings.IsDisableCloudShadow = !CloudShadows;
			MysekaiRenderSettings.PostProcess.IsDisable = !Post;
			QualitySettings.vSyncCount = VSync ? 1 : 0;
			switch (FpsIndex)
			{
			case 1: Application.targetFrameRate = 30; break;
			case 2: Application.targetFrameRate = 60; break;
			case 3: Application.targetFrameRate = 120; break;
			case 4: Application.targetFrameRate = Mathf.Max(30, (int)Math.Round(Screen.currentResolution.refreshRateRatio.value)); break;
			case 5: Application.targetFrameRate = -1; break;
			}
		}

		/// <summary>The screenshot scale for a picture of <paramref name="width"/>×<paramref name="height"/>, within the largest texture.</summary>
		public static int ShotScale(int width, int height)
		{
			Load();
			int n = ShotScales[Mathf.Min(ShotIndex, ShotLabels.Length - 1)];
			while (n > 1 && Mathf.Max(width, height) * n > SystemInfo.maxTextureSize) n /= 2;
			return n;
		}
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
			Camera camera = CP.SingletonMonoBehaviour<FieldCameraManager>.Instance.FieldCamera.ViewCamera;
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
