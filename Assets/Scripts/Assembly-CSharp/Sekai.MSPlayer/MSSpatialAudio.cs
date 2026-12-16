using System;
using System.Runtime.InteropServices;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// Headphone spatial audio for SekaiMS, from SekaiMV's ReSekaiSpatialAudio cut down to what MySEKAI can use: the game's
	/// whole stereo mix (BGM, sound effects, voices) becomes two virtual speakers 30° left and right ahead of the listener,
	/// rendered binaurally by the system (macOS: AUSpatialMixer in ReSekai's own sound library, rs_spatial.c, which starts
	/// with the speakers there, so switching on is all it takes). There is no "follow the camera" mode: the stage processes
	/// the final mix, and turning the BGM with the camera would be wrong; placing single sound effects would need 3D in the
	/// sound library, whose 3D handles do nothing. Head tracking is left out (never verified; set aside by the user).
	/// Windows plays through CRI's own library, which this does not reach: the option is not offered there.
	/// </summary>
	public static class MSSpatialAudio
	{
		public enum Mode { Off = 0, Front = 1 }

		public static readonly string[] Labels = { "关闭", "固定在前方" };
		public static readonly string[] Keys = { "off", "front" };

		/// <summary>The same key as SekaiMV's, in SekaiMS's own preferences.</summary>
		private const string PrefMode = "SPATIAL_AUDIO";

		private static bool loaded;
		private static Mode mode;
		private static bool? supported;
		private static bool applied;
		private static int enableResult;

		/// <summary>Only ReSekai's own sound library (macOS) has the spatial stage; an app built before it had one has not.</summary>
		public static bool Supported
		{
			get
			{
#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
				if (supported == null)
				{
					try
					{
						resekai_spatial_info(null, 0);
						supported = true;
					}
					catch (Exception e) when (e is EntryPointNotFoundException || e is DllNotFoundException)
					{
						supported = false;
					}
				}
				return supported.Value;
#else
				return false;
#endif
			}
		}

		public static Mode Current
		{
			get
			{
				Load();
				return mode;
			}
		}

		/// <summary>Changes the mode (saved unless save is false: the remote control's changes last for this run only).</summary>
		public static void Set(Mode value, bool save = true)
		{
			Load();
			if (save)
			{
				PlayerPrefs.SetInt(PrefMode, (int)value);
				PlayerPrefs.Save();
			}
			if (applied && value == mode) return;
			mode = value;
			Apply();
		}

		private static void Load()
		{
			if (loaded) return;
			loaded = true;
			// SekaiMV's third mode (2, the camera) does not exist here.
			mode = (Mode)Mathf.Clamp(PlayerPrefs.GetInt(PrefMode, 0), 0, 1);
		}

		/// <summary>The saved choice from the start, so the start page's sound is treated the same as MySEKAI's.</summary>
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void ApplyAtStart()
		{
			if (!Supported) return;
			Load();
			if (mode != Mode.Off && !applied) Apply();
		}

		private static void Apply()
		{
			applied = true;
			if (!Supported) return;
			bool on = mode != Mode.Off;
			enableResult = resekai_spatial_enable(on ? 1 : 0, 0);
			if (on && enableResult < 0) Debug.LogWarning("[MSSpatialAudio] the system's spatial mixer is not available: the sound stays plain stereo");
			Debug.Log($"[MSSpatialAudio] {Keys[(int)mode]}");
		}

		/// <summary>For the remote control's status and spatial_audio tool.</summary>
		public static JObject Describe()
		{
			Load();
			var o = new JObject { ["supported"] = Supported, ["mode"] = Keys[(int)mode] };
			if (!Supported) return o;
			var info = new double[14];
			resekai_spatial_info(info, info.Length);
			o["active"] = info[1] > 0.5;
			o["rate"] = info[2];
			o["frames"] = info[5];
			o["rounded_off_samples"] = info[6];
			o["render_errors"] = info[7];
			o["longest_us"] = Math.Round(info[9], 1);
			o["left"] = new JArray(Math.Round(info[10], 1), Math.Round(info[11], 1));
			o["right"] = new JArray(Math.Round(info[12], 1), Math.Round(info[13], 1));
			if (mode != Mode.Off && enableResult < 0) o["error"] = "系统没有空间混音组件";
			return o;
		}

#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
		[DllImport("cri_ware_unity")] private static extern int resekai_spatial_enable(int on, int headTracking);
		[DllImport("cri_ware_unity")] private static extern int resekai_spatial_info(double[] output, int count);
#else
		private static int resekai_spatial_enable(int on, int headTracking) => -1;
		private static int resekai_spatial_info(double[] output, int count) => 0;
#endif
	}
}
