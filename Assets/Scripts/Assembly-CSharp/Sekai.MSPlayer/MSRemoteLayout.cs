using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Sekai.Mysekai;
using Sekai.MSPlayer;

namespace ReSekai
{
	/// <summary>The remote control's fixtures, layout (<see cref="MSLayout"/>) and camera (<see cref="MSCameraPath"/>) tools.</summary>
	public sealed partial class ReSekaiRemote
	{
		private const int MaxOps = 500, MaxFound = 100, MaxCameraPoints = 50;

		/// <summary>A change with a pause after each step has to be over before the call times out.</summary>
		private const float MaxShownSeconds = 90f;

		private static IEnumerable<Tool> LayoutTools()
		{
			yield return new Tool { Name = "fixtures", Run = (r, c) => r.SearchFixtures(c),
				Schema = Schema("{\"text\":{\"type\":\"string\",\"description\":\"名称或读音的一部分（日文）\"},"
					+ "\"kind\":{\"type\":\"string\",\"enum\":[\"floor\",\"rug\",\"road\",\"fence\",\"wall\",\"floor_appearance\",\"wall_appearance\"],\"description\":\"地上、地毯、地砖和路、栅栏、挂墙、室内地板、室内墙纸\"},"
					+ "\"genre\":{\"type\":\"string\",\"description\":\"分类名（返回的 genres 之一）\"},"
					+ "\"site\":{\"type\":\"string\",\"enum\":[\"home\",\"room\"],\"description\":\"只要能放在庭院 / 室内的\"},"
					+ "\"offset\":{\"type\":\"integer\",\"default\":0},\"limit\":{\"type\":\"integer\",\"default\":30,\"description\":\"最多 100\"}}"),
				Description = "查家具：编号、名称、分类、放在哪里、占地 [x, z, 高]（格）、布置成本、颜色编号。" };
			yield return new Tool { Name = "layout", Run = (r, c) => r.Layout(c),
				Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"get\",\"edit\",\"undo\"],\"default\":\"get\"},"
					+ "\"ops\":{\"type\":\"array\",\"description\":\"edit：按顺序做的改动，最多 500 项\",\"items\":{\"type\":\"object\",\"properties\":{"
					+ "\"op\":{\"type\":\"string\",\"enum\":[\"place\",\"move\",\"remove\",\"clear\"],\"default\":\"place\"},"
					+ "\"id\":{\"type\":\"integer\",\"description\":\"place：家具编号\"},\"color\":{\"type\":\"integer\",\"default\":1},"
					+ "\"uid\":{\"type\":\"string\",\"description\":\"move、remove：get 里的 uid\"},"
					+ "\"pos\":{\"type\":\"array\",\"items\":{\"type\":\"integer\"},\"description\":\"[x, z] 或 [x, 高度, z]；墙上 [沿墙, 高度]\"},"
					+ "\"rotation\":{\"type\":\"integer\",\"enum\":[0,90,180,270]},"
					+ "\"wall\":{\"type\":\"string\",\"enum\":[\"front\",\"back\",\"left\",\"right\"]},"
					+ "\"layer\":{\"type\":\"string\",\"description\":\"clear：只清这一层\"}}}},"
					+ "\"interval\":{\"type\":\"number\",\"default\":0,\"description\":\"每项之间停几秒，并带摆放的特效和声音；0 为一次摆好\"},"
					+ "\"partial\":{\"type\":\"boolean\",\"default\":false,\"description\":\"true：放不下的跳过，其余照样保存；false：有一项不行就全部不改\"}}"),
				Description = "读取或改动当前场地（庭院、室内）的布置：按坐标摆放、移动旋转、拿走、清空，保存后下次还在。规则（重叠、范围、布置成本）和游戏里一样。" };
			yield return new Tool { Name = "camera", Run = (r, c) => r.MoveCamera(c),
				Schema = Schema("{\"position\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"世界坐标 [x, y, z]，不给为现在的位置\"},"
					+ "\"look_at\":{\"description\":\"看向哪里：世界坐标 [x, y, z]、家具的 uid，或 \\\"player\\\"\"},"
					+ "\"yaw\":{\"type\":\"number\"},\"pitch\":{\"type\":\"number\",\"description\":\"不用 look_at 时的朝向（度），pitch 正为向下看\"},"
					+ "\"fov\":{\"type\":\"number\",\"description\":\"视野 10–110°\"},\"roll\":{\"type\":\"number\",\"description\":\"倾斜（度）\"},"
					+ "\"path\":{\"type\":\"array\",\"items\":{\"type\":\"object\"},\"description\":\"依次经过的点，每项可给 position、look_at、yaw、pitch、fov、roll；没给的沿用前一点\"},"
					+ "\"seconds\":{\"type\":\"number\",\"default\":0,\"description\":\"用几秒移过去（走完 path），0 为直接到；最多 300\"},"
					+ "\"from_here\":{\"type\":\"boolean\",\"default\":true,\"description\":\"从现在的镜头开始移动；false：直接从 path 的第一点开始\"},"
					+ "\"ease\":{\"type\":\"boolean\",\"default\":true,\"description\":\"开头和结尾放缓\"},"
					+ "\"wait\":{\"type\":\"boolean\",\"default\":true,\"description\":\"到了再返回（超过 100 秒的不等）\"},"
					+ "\"off\":{\"type\":\"boolean\",\"description\":\"true：关掉自由镜头，回到跟随角色的镜头\"}}"),
				Description = "把自由镜头放到指定位置和朝向，或让它平滑地移过去、沿一串点飞。没开自由镜头会自动打开（界面随之隐藏）。不给参数只返回当前镜头。" };
		}

		/// <summary>Waits for game code without leaving the tool's coroutine, so its exceptions reach the reply.</summary>
		private static IEnumerator Await(UniTask<JObject>.Awaiter task)
		{
			while (!task.IsCompleted) yield return null;
		}

		private IEnumerator SearchFixtures(Call c)
		{
			RequireMysekai();
			JObject a = c.Args;
			c.Json(MSLayout.Search((string)a["text"], (string)a["kind"], (string)a["genre"], (string)a["site"],
				Mathf.Max(0, (int?)a["offset"] ?? 0), Mathf.Clamp((int?)a["limit"] ?? 30, 1, MaxFound)));
			yield break;
		}

		private static void RequireMysekai()
		{
			if (Mysekai() == null) throw new InvalidOperationException("尚未进入 MYSEKAI：请先调用 enter，待 status 的 screen 变为 mysekai");
		}

		private IEnumerator Layout(Call c)
		{
			RequireMysekai();
			string action = (string)c.Args["action"] ?? (c.Args["ops"] != null ? "edit" : "get");
			UniTask<JObject>.Awaiter task;
			switch (action)
			{
			case "get":
				if (MSLayout.Busy) throw new InvalidOperationException("上一次布置尚未完成，请稍后再试");
				c.Json(MSLayout.Get());
				yield break;
			case "undo":
				task = MSLayout.Undo().GetAwaiter();
				break;
			case "edit":
				if (!(c.Args["ops"] is JArray ops) || ops.Count == 0) throw new ArgumentException("edit 要给 ops：[{\"op\":\"place\",\"id\":…,\"pos\":[x,z]}, …]");
				if (ops.Count > MaxOps) throw new ArgumentException($"ops 一次最多 {MaxOps} 项");
				float interval = Mathf.Max(0f, (float?)c.Args["interval"] ?? 0f);
				if (interval * ops.Count > MaxShownSeconds) throw new ArgumentException($"interval 乘以项数不能超过 {MaxShownSeconds} 秒，请分几次做");
				task = MSLayout.Edit(ops, interval, (bool?)c.Args["partial"] ?? false).GetAwaiter();
				break;
			default:
				throw new ArgumentException("action 只能是 get、edit、undo");
			}
			IEnumerator wait = Await(task);
			while (wait.MoveNext()) yield return wait.Current;
			c.Json(task.GetResult());
		}

		private IEnumerator MoveCamera(Call c)
		{
			RequireMysekai();
			JObject a = c.Args;
			if ((bool?)a["off"] ?? false)
			{
				MSFreeCam.Exit();
				yield return null;
				yield return null;
				c.Json(CameraReply());
				yield break;
			}
			bool asked = new[] { "position", "look_at", "yaw", "pitch", "fov", "roll", "path" }.Any(k => a[k] != null);
			if (!asked)
			{
				c.Json(CameraReply());
				yield break;
			}
			if (MSVR.On) throw new InvalidOperationException("VR 开着时镜头跟着头走，先关掉 VR");
			float seconds = Mathf.Clamp((float?)a["seconds"] ?? 0f, 0f, 300f);
			// Everything is read before the camera changes: a bad argument leaves the view alone.
			if (a["path"] != null && !(a["path"] is JArray)) throw new ArgumentException("path 要是数组");
			var steps = a["path"] is JArray path ? path.Select(p => p as JObject ?? throw new ArgumentException("path 的每一项都要是对象")).ToList() : new List<JObject> { a };
			if (steps.Count == 0 || steps.Count > MaxCameraPoints) throw new ArgumentException($"path 要有 1 到 {MaxCameraPoints} 个点");
			FieldCamera field = CP.SingletonMonoBehaviour<FieldCameraManager>.Instance.FieldCamera;
			Transform view = field.ViewCamera.transform;
			Vector3 euler = view.rotation.eulerAngles;
			var here = new MSCameraPath.Pose
			{
				Position = view.position, Yaw = euler.y, Pitch = Mathf.DeltaAngle(0f, euler.x),
				Roll = MSFreeCam.Active ? MSFreeCam.Roll : 0f, Fov = field.ViewCamera.fieldOfView
			};
			var poses = new List<MSCameraPath.Pose>();
			MSCameraPath.Pose last = here;
			foreach (JObject step in steps) poses.Add(last = ReadPose(step, last));
			if (!MSFreeCam.Active)
			{
				if (!MSFreeCam.CanEnter) throw new InvalidOperationException("只在场地上自由走动时能用自由镜头（先退出编辑、拍照、对话这些界面）");
				MSFreeCam.Toggle();
				for (int i = 0; i < 10 && MSFreeCam.Current == null; i++) yield return null;
				if (MSFreeCam.Current == null) throw new InvalidOperationException("自由镜头没有打开");
			}
			MSCameraPath.Stop();
			if (seconds <= 0f)
			{
				// Through Play, so roll and the field of view are set with the pose, in the camera's own update.
				MSCameraPath.Play(poses.Skip(poses.Count - 1).ToList(), 0f, false);
			}
			else
			{
				if ((bool?)a["from_here"] ?? true)
				{
					if (poses[0].LookAt.HasValue) here.LookAt = here.Position + Quaternion.Euler(here.Pitch, here.Yaw, 0f) * Vector3.forward * Mathf.Max(1f, Vector3.Distance(here.Position, poses[0].LookAt.Value));
					poses.Insert(0, here);
				}
				if (poses.Count < 2) throw new ArgumentException("from_here 为 false 时 path 至少要有两个点");
				MSCameraPath.Play(poses, seconds, (bool?)a["ease"] ?? true);
			}
			if (seconds <= 100f && ((bool?)a["wait"] ?? true))
			{
				while (MSCameraPath.Playing) yield return null;
			}
			yield return null;
			c.Json(CameraReply());
		}

		private static JObject CameraReply()
		{
			JObject o = CameraJson(CP.SingletonMonoBehaviour<FieldCameraManager>.Instance.FieldCamera);
			o["moving"] = MSCameraPath.Playing;
			return o;
		}

		private static Vector3 ReadVector(JToken t, string name)
		{
			if (!(t is JArray v) || v.Count != 3 || v.Any(n => n.Type != JTokenType.Integer && n.Type != JTokenType.Float)) throw new ArgumentException(name + " 要是 [x, y, z]");
			var at = new Vector3((float)v[0], (float)v[1], (float)v[2]);
			if (!(at.magnitude < 5000f)) throw new ArgumentException(name + " 太远了");
			return at;
		}

		/// <summary>One pose; what it does not give is the one before's (which point it looked at too, unless an angle is given).</summary>
		private static MSCameraPath.Pose ReadPose(JObject o, MSCameraPath.Pose before)
		{
			MSCameraPath.Pose pose = before;
			if (o["position"] != null) pose.Position = ReadVector(o["position"], "position");
			if (o["fov"] != null) pose.Fov = Mathf.Clamp((float)o["fov"], MSFreeCam.MinFov, MSFreeCam.MaxFov);
			if (o["roll"] != null) pose.Roll = (float)o["roll"];
			if (o["yaw"] != null || o["pitch"] != null)
			{
				if (o["look_at"] != null) throw new ArgumentException("look_at 和 yaw、pitch 只能给一种");
				pose.LookAt = null;
				if (o["yaw"] != null) pose.Yaw = (float)o["yaw"];
				if (o["pitch"] != null) pose.Pitch = Mathf.Clamp((float)o["pitch"], -89f, 89f);
			}
			else if (o["look_at"] != null)
			{
				if (o["look_at"].Type == JTokenType.String)
				{
					string target = (string)o["look_at"];
					PlayerAvatarPresenter player = target == "player" ? MSVR.Player() ?? throw new InvalidOperationException("现在没有自己的角色") : null;
					pose.LookAt = player != null ? player.Position + Vector3.up * 0.8f : MSLayout.WorldPosition(target);
				}
				else pose.LookAt = ReadVector(o["look_at"], "look_at");
			}
			if (pose.LookAt.HasValue) MSCameraPath.Face(ref pose, pose.LookAt.Value);
			return pose;
		}
	}
}
