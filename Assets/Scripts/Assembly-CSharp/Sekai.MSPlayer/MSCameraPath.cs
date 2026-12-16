using System.Collections.Generic;
using UnityEngine;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// A camera move for the remote control: the free camera (<see cref="MSFreeCameraState"/>) goes smoothly through poses
	/// in a given time (a Catmull-Rom curve, the time shared out by distance, eased at both ends unless asked not to).
	/// When every pose looks at a point, that point moves along a curve of its own and the view keeps facing it.
	/// Game time, so a recording at a fixed frame rate gets even steps.
	/// </summary>
	public static class MSCameraPath
	{
		public struct Pose
		{
			public Vector3 Position;
			public float Yaw, Pitch, Roll, Fov;
			/// <summary>What the pose looks at; yaw and pitch follow from it.</summary>
			public Vector3? LookAt;
		}

		private static Pose[] points;
		private static float[] at;
		private static float seconds, time;
		private static bool ease, looks;

		public static bool Playing => points != null;

		/// <summary>The yaw and pitch that face <paramref name="target"/>.</summary>
		public static void Face(ref Pose pose, Vector3 target)
		{
			Vector3 d = target - pose.Position;
			if (d.sqrMagnitude < 1e-6f) return;
			pose.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
			pose.Pitch = -Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg;
		}

		public static void Play(IList<Pose> poses, float duration, bool easeEnds)
		{
			var list = new Pose[poses.Count];
			at = new float[poses.Count];
			looks = true;
			float total = 0f;
			for (int i = 0; i < list.Length; i++)
			{
				list[i] = poses[i];
				looks &= list[i].LookAt.HasValue;
				if (i == 0) continue;
				// The short way round from the pose before.
				list[i].Yaw = list[i - 1].Yaw + Mathf.DeltaAngle(list[i - 1].Yaw, list[i].Yaw);
				list[i].Roll = list[i - 1].Roll + Mathf.DeltaAngle(list[i - 1].Roll, list[i].Roll);
				// A turn on the spot takes time too: 30 degrees count as a metre.
				float turn = Mathf.Max(Mathf.Abs(list[i].Yaw - list[i - 1].Yaw), Mathf.Abs(list[i].Pitch - list[i - 1].Pitch));
				total += Mathf.Max(0.01f, Vector3.Distance(list[i].Position, list[i - 1].Position) + turn / 30f);
				at[i] = total;
			}
			for (int i = 1; i < at.Length; i++) at[i] /= total;
			seconds = Mathf.Max(0.01f, duration);
			time = 0f;
			ease = easeEnds;
			points = list;
		}

		public static void Stop()
		{
			points = null;
		}

		/// <summary>The pose of this frame; false when no move is playing. The last one is exactly the last pose.</summary>
		internal static bool Step(out Pose pose)
		{
			pose = default;
			if (points == null) return false;
			time += Time.deltaTime;
			float t = Mathf.Clamp01(time / seconds);
			if (t >= 1f || points.Length < 2)
			{
				pose = points[points.Length - 1];
				points = null;
				return true;
			}
			if (ease) t = t * t * (3f - 2f * t);
			int i = 0;
			while (i < points.Length - 2 && t > at[i + 1]) i++;
			float u = Mathf.InverseLerp(at[i], at[i + 1], t);
			Pose a = points[i], b = points[i + 1], before = points[Mathf.Max(0, i - 1)], after = points[Mathf.Min(points.Length - 1, i + 2)];
			float t0 = at[Mathf.Max(0, i - 1)], t3 = at[Mathf.Min(points.Length - 1, i + 2)];
			float span = at[i + 1] - at[i], before01 = span / (at[i + 1] - t0), after01 = span / (t3 - at[i]);
			Vector3 Curve(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
			{
				Vector3 m1 = (p2 - p0) * before01, m2 = (p3 - p1) * after01;
				float u2 = u * u, u3 = u2 * u;
				return (2f * u3 - 3f * u2 + 1f) * p1 + (u3 - 2f * u2 + u) * m1 + (3f * u2 - 2f * u3) * p2 + (u3 - u2) * m2;
			}
			pose.Position = Curve(before.Position, a.Position, b.Position, after.Position);
			Vector3 lens = Curve(new Vector3(before.Roll, before.Fov), new Vector3(a.Roll, a.Fov), new Vector3(b.Roll, b.Fov), new Vector3(after.Roll, after.Fov));
			pose.Roll = lens.x;
			pose.Fov = Mathf.Clamp(lens.y, MSFreeCam.MinFov, MSFreeCam.MaxFov);
			Vector3 turned = Curve(new Vector3(before.Pitch, before.Yaw), new Vector3(a.Pitch, a.Yaw), new Vector3(b.Pitch, b.Yaw), new Vector3(after.Pitch, after.Yaw));
			pose.Pitch = turned.x;
			pose.Yaw = turned.y;
			if (looks) Face(ref pose, Curve(before.LookAt.Value, a.LookAt.Value, b.LookAt.Value, after.LookAt.Value));
			return true;
		}
	}
}
