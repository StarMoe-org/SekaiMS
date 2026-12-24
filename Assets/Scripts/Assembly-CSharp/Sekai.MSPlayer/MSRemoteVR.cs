using System;
using System.Collections;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Sekai.MSPlayer;

namespace ReSekai
{
	/// <summary>The remote control's vr tool: the same arguments and reply as SekaiVL's, plus MySEKAI's place, size and walking.</summary>
	public sealed partial class ReSekaiRemote
	{
		private IEnumerator VR(Call c)
		{
			MSVR vr = MSVR.Instance;
			if (vr == null) throw new InvalidOperationException("这个版本没有 VR（只有 Windows 版有）");
			JObject a = c.Args;
			if (a["scale"] != null) vr.ScaleIndex = (int)a["scale"];
			if (a["size"] != null) vr.SizeIndex = (int)a["size"];
			if (a["place"] != null)
			{
				string place = (string)a["place"];
				vr.SetPlace(place == "free" ? MSVRPlace.Free : place == "first_person" ? MSVRPlace.FirstPerson : throw new ArgumentException("place 不对"));
			}
			if (a["mode"] != null)
			{
				string wanted = (string)a["mode"];
				vr.SetMode(wanted == "off" ? ReSekaiVRMode.Off : wanted == "preview" ? ReSekaiVRMode.Preview
					: wanted == "steamvr" ? ReSekaiVRMode.SteamVR : throw new ArgumentException("mode 不对"));
				if (vr.Mode == ReSekaiVRMode.Off && wanted != "off") throw new InvalidOperationException(vr.StatusText ?? "无法开启 VR");
			}
			float until = Time.realtimeSinceStartup + Mathf.Clamp((float?)a["wait"] ?? 0f, 0f, 30f);
			while (vr.Mode == ReSekaiVRMode.SteamVR && !vr.IsRendering && Time.realtimeSinceStartup < until) yield return null;
			// The first frames put the head at its place.
			for (int i = 0; i < 3; i++) yield return null;
			if (vr.IsRendering)
			{
				switch ((string)a["action"])
				{
					case null: break;
					case "next_spot": vr.NextSpot(1); break;
					case "prev_spot": vr.NextSpot(-1); break;
					case "recenter": vr.Recenter(); break;
					case "turn_left": vr.Turn(-30f); break;
					case "turn_right": vr.Turn(30f); break;
					default: throw new ArgumentException("action 不对");
				}
				if (a["move"] is JArray move && move.Count == 3) vr.Move(new Vector3((float)move[0], (float)move[1], (float)move[2]));
				if (a["look"] is JArray look && look.Count == 2) vr.Look((float)look[0], vr.PreviewPitch + (float)look[1]);
				if (a["walk"] is JArray walk && walk.Count == 2)
				{
					// The keys' way in (the game walks the character along the view).
					try
					{
						MSKeys.InjectedMove = new Vector2(Mathf.Clamp((float)walk[0], -1f, 1f), Mathf.Clamp((float)walk[1], -1f, 1f));
						float stop = Time.unscaledTime + Mathf.Clamp((float?)a["seconds"] ?? 1f, 0.05f, 10f);
						while (Time.unscaledTime < stop) yield return null;
					}
					finally
					{
						MSKeys.InjectedMove = Vector2.zero;
					}
				}
				for (int i = 0; i < 3; i++) yield return null;
			}
			if (((bool?)a["snapshot"] ?? false) && vr.Mirror != null)
			{
				yield return new WaitForEndOfFrame();
				byte[] jpg = vr.MirrorJpg((int?)a["width"] ?? 1280);
				if (jpg != null) c.Image(jpg);
			}
			c.Json(vr.RemoteStatus());
		}
	}
}
