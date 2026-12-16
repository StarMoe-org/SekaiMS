using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Sekai.Mysekai;
using Sekai.MSPlayer;
using Sekai.Rendering.Mysekai;

namespace ReSekai
{
	/// <summary>
	/// SekaiMS's diagnostics for the remote control: frame times where the game stands now (perf), with switches to compare
	/// (frame cap, vsync, render scale, shadows, post effects, script types off), and the object tree under a name (tree).
	/// </summary>
	public sealed partial class ReSekaiRemote
	{
		/// <summary>A frame this long (ms) or longer is counted as a hitch, a stall one sees.</summary>
		private const double HitchMs = 50.0;

		private IEnumerator Perf(Call c)
		{
			float seconds = Mathf.Clamp((float?)c.Args["seconds"] ?? 5f, 1f, 30f);
			int savedRate = Application.targetFrameRate, savedVsync = QualitySettings.vSyncCount;
			float savedScale = MysekaiRenderSettings.RenderScale;
			bool savedShadow = MysekaiRenderSettings.IsDisableCastShadow, savedPost = MysekaiRenderSettings.PostProcess.IsDisable;
			if (c.Args["fps"] != null) Application.targetFrameRate = (int)c.Args["fps"];
			if (c.Args["vsync"] != null) QualitySettings.vSyncCount = Mathf.Clamp((int)c.Args["vsync"], 0, 4);
			if (c.Args["render_scale"] != null) MysekaiRenderSettings.RenderScale = Mathf.Clamp((float)c.Args["render_scale"], 0.25f, 2f);
			if (c.Args["shadows"] != null) MysekaiRenderSettings.IsDisableCastShadow = !(bool)c.Args["shadows"];
			if (c.Args["post"] != null) MysekaiRenderSettings.PostProcess.IsDisable = !(bool)c.Args["post"];
			var disabled = new List<MonoBehaviour>();
			if (c.Args["disable"] is JArray disableTypes && disableTypes.Count > 0)
			{
				var typeNames = new HashSet<string>(disableTypes.Select(t => (string)t));
				foreach (MonoBehaviour behaviour in FindObjectsOfType<MonoBehaviour>())
				{
					if (behaviour.enabled && typeNames.Contains(behaviour.GetType().Name))
					{
						behaviour.enabled = false;
						disabled.Add(behaviour);
					}
				}
			}
			// Let the switches and the frame rate settle.
			for (int i = 0; i < 30; i++) yield return null;
			var frame = new List<double>();
			var main = new List<double>();
			var render = new List<double>();
			var wait = new List<double>();
			var draws = new List<double>();
			var setPass = new List<double>();
			var triangles = new List<double>();
			var gc = new List<double>();
			var timings = new FrameTiming[1];
			int gcBefore = GC.CollectionCount(0);
			using (var drawRec = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render, "Draw Calls Count"))
			using (var passRec = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render, "SetPass Calls Count"))
			using (var triRec = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render, "Triangles Count"))
			using (var gcRec = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Memory, "GC Allocated In Frame"))
			{
				ReSekaiLoopTimer.Begin();
				yield return null;
				float end = Time.realtimeSinceStartup + seconds;
				while (Time.realtimeSinceStartup < end)
				{
					yield return null;
					frame.Add(Time.unscaledDeltaTime * 1000.0);
					FrameTimingManager.CaptureFrameTimings();
					if (FrameTimingManager.GetLatestTimings(1, timings) > 0)
					{
						main.Add(timings[0].cpuMainThreadFrameTime);
						render.Add(timings[0].cpuRenderThreadFrameTime);
						wait.Add(timings[0].cpuMainThreadPresentWaitTime);
					}
					if (drawRec.Valid) draws.Add(drawRec.LastValue);
					if (passRec.Valid) setPass.Add(passRec.LastValue);
					if (triRec.Valid) triangles.Add(triRec.LastValue);
					if (gcRec.Valid) gc.Add(gcRec.LastValue / 1024.0);
				}
			}
			List<KeyValuePair<string, double>> loop = ReSekaiLoopTimer.End();
			int collections = GC.CollectionCount(0) - gcBefore;
			foreach (MonoBehaviour behaviour in disabled)
			{
				if (behaviour != null) behaviour.enabled = true;
			}
			var behaviours = new JArray();
			foreach (var group in FindObjectsOfType<MonoBehaviour>().Where(b => b.isActiveAndEnabled).GroupBy(b => b.GetType())
				.Select(g => new { Type = g.Key, Count = g.Count(), Magic = PerFrameMethods(g.Key) }).Where(g => g.Magic.Length > 0)
				.OrderByDescending(g => g.Count).Take(30))
			{
				behaviours.Add($"{group.Type.Name} ×{group.Count} {group.Magic}");
			}
			var cameras = new JArray();
			foreach (Camera cam in Camera.allCameras)
			{
				cameras.Add($"{cam.name} depth {cam.depth} {(cam.targetTexture != null ? $"→ texture {cam.targetTexture.width}×{cam.targetTexture.height}" : "→ screen")}");
			}
			var o = new JObject
			{
				["frames"] = frame.Count, ["fps"] = frame.Count > 0 ? Math.Round(1000.0 / frame.Average(), 1) : 0,
				["hitches"] = frame.Count(f => f >= HitchMs), ["gc_collections"] = collections,
				["frame_ms"] = Stats(frame), ["main_ms"] = Stats(main), ["render_thread_ms"] = Stats(render), ["present_wait_ms"] = Stats(wait),
				["loop_ms"] = Math.Round(loop.Sum(x => x.Value), 2),
				["loop_steps"] = new JArray(loop.Take(14).Select(s => (object)new JArray(s.Key, Math.Round(s.Value, 2))).ToArray()),
				["draw_calls"] = Stats(draws), ["setpass_calls"] = Stats(setPass), ["triangles"] = Stats(triangles), ["gc_kb_per_frame"] = Stats(gc),
				["settings"] = new JObject
				{
					["target_fps"] = Application.targetFrameRate, ["vsync"] = QualitySettings.vSyncCount, ["render_scale"] = MysekaiRenderSettings.RenderScale,
					["screen_render_scale"] = MysekaiRenderSettings.ScreenRenderScale, ["shadows"] = !MysekaiRenderSettings.IsDisableCastShadow,
					["post"] = !MysekaiRenderSettings.PostProcess.IsDisable, ["fxaa"] = MysekaiRenderSettings.IsFXAAEnable,
					["image_quality"] = MysekaiQualitySettings.ImageQuality.ToString(), ["fps_quality"] = MysekaiQualitySettings.FpsQuality.ToString(),
					["screen"] = new JArray(Screen.width, Screen.height), ["refresh_hz"] = Math.Round(ReSekai.ReSekaiMac.RefreshRate(), 1), ["dpi"] = Screen.dpi
				},
				["npcs"] = CP.SingletonMonoBehaviour<AvatarDataStore>.ExistsInstance ? CP.SingletonMonoBehaviour<AvatarDataStore>.Instance.NPCList.Count : 0,
				["disabled"] = disabled.Count, ["behaviours"] = behaviours, ["cameras"] = cameras, ["screen_name"] = ScreenName(),
				["device"] = $"{SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType}), {SystemInfo.processorType}"
			};
			Application.targetFrameRate = savedRate;
			QualitySettings.vSyncCount = savedVsync;
			MysekaiRenderSettings.RenderScale = savedScale;
			MysekaiRenderSettings.IsDisableCastShadow = savedShadow;
			MysekaiRenderSettings.PostProcess.IsDisable = savedPost;
			c.Json(o);

			JObject Stats(List<double> v)
			{
				if (v.Count == 0) return null;
				var sorted = v.OrderBy(x => x).ToList();
				double avg = v.Average();
				return new JObject
				{
					["avg"] = Math.Round(avg, 2), ["p50"] = Math.Round(sorted[sorted.Count / 2], 2),
					["p95"] = Math.Round(sorted[Math.Min(sorted.Count - 1, (int)(sorted.Count * 0.95))], 2), ["max"] = Math.Round(sorted[sorted.Count - 1], 2),
					["sd"] = Math.Round(Math.Sqrt(v.Sum(x => (x - avg) * (x - avg)) / v.Count), 2)
				};
			}
		}

		/// <summary>The panel's settings as the panel would set them, and what is in effect afterwards.</summary>
		private IEnumerator Panel(Call c)
		{
			// Checked before anything changes, so a refused call changes nothing.
			if (c.Args["fps"] != null || c.Args["vsync"] != null)
			{
				throw new ArgumentException("fps 与 vsync 已由 frame_rate 取代：0 跟随游戏，-1 不限，或 frame_rate_choices 里的帧率（不给参数调用 panel 可看到）");
			}
			MSQuality.Load();
			List<int> rates = MSQuality.FrameRateChoices();
			int? frameRate = c.Args["frame_rate"] != null ? (int)c.Args["frame_rate"] : (int?)null;
			if (frameRate.HasValue && !rates.Contains(frameRate.Value))
			{
				throw new ArgumentException($"这台显示器上 frame_rate 只能是 {string.Join("、", rates)}（0 跟随游戏，-1 不限）");
			}
			float? fov = c.Args["freecam_fov"] != null ? (float)c.Args["freecam_fov"] : (float?)null;
			if (fov.HasValue && fov.Value > 0f && (fov.Value < MSFreeCam.MinFov || fov.Value > MSFreeCam.MaxFov))
			{
				throw new ArgumentException($"freecam_fov 只能是 {MSFreeCam.MinFov:0}–{MSFreeCam.MaxFov:0}，或 0（恢复为游戏的视野）");
			}
			if (c.Args["open"] != null) MSPanel.Open = (bool)c.Args["open"];
			if (c.Args["scroll"] != null) MSPanel.Scroll = (float)c.Args["scroll"];
			bool changed = false;
			void Int(string key, ref int field)
			{
				if (c.Args[key] == null) return;
				field = (int)c.Args[key];
				changed = true;
			}
			void Bool(string key, ref bool field)
			{
				if (c.Args[key] == null) return;
				field = (bool)c.Args[key];
				changed = true;
			}
			Int("scale", ref MSQuality.ScaleIndex);
			Int("fxaa", ref MSQuality.FxaaIndex);
			Int("shot", ref MSQuality.ShotIndex);
			Bool("shadows", ref MSQuality.Shadows);
			Bool("cloud_shadows", ref MSQuality.CloudShadows);
			Bool("post", ref MSQuality.Post);
			Bool("photo_png", ref MSQuality.PhotoPng);
			if (frameRate.HasValue)
			{
				MSQuality.FrameRate = frameRate.Value;
				changed = true;
			}
			MSQuality.ScaleIndex = Mathf.Clamp(MSQuality.ScaleIndex, 0, MSQuality.ScaleLabels.Length - 1);
			MSQuality.FxaaIndex = Mathf.Clamp(MSQuality.FxaaIndex, 0, MSQuality.FxaaLabels.Length - 1);
			MSQuality.ShotIndex = Mathf.Clamp(MSQuality.ShotIndex, 0, MSQuality.ShotLabels.Length - 1);
			if (changed) MSQuality.Reapply();
			if (c.Args["freecam"] != null && (bool)c.Args["freecam"] != MSFreeCam.Active) MSFreeCam.Toggle();
			if (fov.HasValue)
			{
				// As the panel's 视野 slider (a value) or its reset (0): remembered across runs.
				MSFreeCam.ChooseFov(Mathf.Max(0f, fov.Value));
				PlayerPrefs.Save();
			}
			if (c.Args["shot_now"] != null && (bool)c.Args["shot_now"]) MSShot.CaptureView();
			yield return null;
			// The field camera is created a little after its manager while MySEKAI loads: no view yet then, not an exception.
			FieldCameraManager cameras = CP.SingletonMonoBehaviour<FieldCameraManager>.ExistsInstance ? CP.SingletonMonoBehaviour<FieldCameraManager>.Instance : null;
			Camera view = cameras != null && cameras.FieldCamera != null ? cameras.FieldCamera.ViewCamera : null;
			c.Json(new JObject
			{
				["open"] = MSPanel.Open, ["scale"] = MSQuality.ScaleLabels[MSQuality.ScaleIndex], ["fxaa"] = MSQuality.FxaaLabels[MSQuality.FxaaIndex],
				["frame_rate"] = MSQuality.FrameRate, ["frame_rate_effective"] = MSQuality.EffectiveRate,
				["frame_rate_choices"] = new JArray(rates.Cast<object>().ToArray()), ["live_rate"] = Math.Round(MSQuality.LiveRate, 1),
				["measured_fps"] = Math.Round(MSPanel.MeasuredRate, 1),
				["shot"] = MSQuality.ShotLabels[MSQuality.ShotIndex], ["shot_scale_now"] = MSQuality.ShotScale(Screen.width, Screen.height),
				["shadows"] = MSQuality.Shadows, ["cloud_shadows"] = MSQuality.CloudShadows, ["post"] = MSQuality.Post, ["photo_png"] = MSQuality.PhotoPng,
				["in_effect"] = new JObject
				{
					["render_scale"] = MysekaiRenderSettings.RenderScale, ["fxaa"] = MysekaiRenderSettings.IsFXAAEnable ? MysekaiRenderSettings.FXAAQualityLevel.ToString() : "off",
					["target_fps"] = Application.targetFrameRate, ["vsync"] = QualitySettings.vSyncCount, ["shadows"] = !MysekaiRenderSettings.IsDisableCastShadow,
					["cloud_shadows"] = !MysekaiRenderSettings.IsDisableCloudShadow, ["post"] = !MysekaiRenderSettings.PostProcess.IsDisable,
					["image_quality"] = MysekaiQualitySettings.ImageQuality.ToString(), ["fps_quality"] = MysekaiQualitySettings.FpsQuality.ToString()
				},
				["freecam"] = MSFreeCam.Active, ["freecam_can_enter"] = MSFreeCam.CanEnter,
				["freecam_fov"] = MSFreeCam.RememberedFov, ["view_fov"] = view != null ? Math.Round(view.fieldOfView, 2) : (JToken)null,
				["shot_folder"] = MSShot.Folder
			});
		}

		private static readonly Dictionary<Type, string> perFrameMethods = new Dictionary<Type, string>();

		/// <summary>Which of Update / LateUpdate / FixedUpdate a script type has (Unity calls them every frame), as "U L F".</summary>
		private static string PerFrameMethods(Type type)
		{
			if (perFrameMethods.TryGetValue(type, out string found)) return found;
			const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public
				| System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly;
			var marks = new List<string>();
			foreach (var (method, mark) in new[] { ("Update", "U"), ("LateUpdate", "L"), ("FixedUpdate", "F") })
			{
				for (Type t = type; t != null && t != typeof(MonoBehaviour); t = t.BaseType)
				{
					if (t.GetMethod(method, flags, null, Type.EmptyTypes, null) != null)
					{
						marks.Add(mark);
						break;
					}
				}
			}
			return perFrameMethods[type] = string.Join(" ", marks);
		}

		/// <summary>The objects under every active object whose name or a component's type is <c>name</c>: one line each.</summary>
		private IEnumerator Tree(Call c)
		{
			string name = (string)c.Args["name"] ?? throw new ArgumentException("缺 name");
			int depth = Mathf.Clamp((int?)c.Args["depth"] ?? 4, 1, 12);
			int max = Mathf.Clamp((int?)c.Args["max"] ?? 200, 10, 1000);
			var roots = new List<Transform>();
			foreach (Transform t in FindObjectsOfType<Transform>())
			{
				if (t.name == name || t.GetComponents<Component>().Any(x => x != null && x.GetType().Name == name)) roots.Add(t);
			}
			var lines = new List<string>();
			foreach (Transform root in roots.Take(5))
			{
				Walk(root, 0);
			}
			c.Json(new JObject { ["found"] = roots.Count, ["lines"] = new JArray(lines.Cast<object>().ToArray()), ["cut"] = lines.Count >= max });
			yield break;

			void Walk(Transform t, int level)
			{
				if (lines.Count >= max) return;
				var line = new StringBuilder(new string(' ', level * 2)).Append(t.name);
				if (!t.gameObject.activeSelf) line.Append(" [off]");
				string types = string.Join(",", t.GetComponents<Component>().Where(x => x != null && !(x is Transform))
					.Select(x => x.GetType().Name).Where(n => n != "CanvasRenderer"));
				if (types.Length > 0) line.Append(" (").Append(types).Append(')');
				string text = t.GetComponent<TMPro.TMP_Text>()?.text ?? t.GetComponent<UnityEngine.UI.Text>()?.text;
				if (!string.IsNullOrEmpty(text)) line.Append(" \"").Append(text.Length > 30 ? text.Substring(0, 30) : text).Append('"');
				lines.Add(line.ToString());
				if (level + 1 >= depth) return;
				foreach (Transform child in t) Walk(child, level + 1);
			}
		}
	}
}
