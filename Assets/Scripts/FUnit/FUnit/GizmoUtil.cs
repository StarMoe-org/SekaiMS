using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace FUnit
{
	public static class GizmoUtil
	{
		public static void DrawArrow(global::UnityEngine.Vector3 origin, global::UnityEngine.Vector3 destination, global::UnityEngine.Color color, float headRatio = 0.05f)
		{
			global::UnityEngine.Gizmos.color = color;
			global::UnityEngine.Gizmos.DrawLine(origin, destination);
			global::UnityEngine.Gizmos.DrawLine(destination, new global::UnityEngine.Vector3
			{
				x = destination.x - (destination.x - origin.x) * headRatio + (destination.y - origin.y) * (headRatio * 0.5f),
				y = destination.y - (destination.y - origin.y) * headRatio + headRatio * 0.5f * -(destination.z - origin.z),
				z = destination.z - (destination.z - origin.z) * headRatio + (destination.x - origin.x) * (headRatio * 0.5f)
			});
			global::UnityEngine.Gizmos.DrawLine(destination, new global::UnityEngine.Vector3
			{
				x = destination.x - (destination.x - origin.x) * headRatio - (destination.y - origin.y) * (headRatio * 0.5f),
				y = destination.y - (destination.y - origin.y) * headRatio - headRatio * 0.5f * -(destination.z - origin.z),
				z = destination.z - (destination.z - origin.z) * headRatio - (destination.x - origin.x) * (headRatio * 0.5f)
			});
		}

		public static void DrawTransform(global::UnityEngine.Transform transform, float drawScale, float headRatio = 0.05f)
		{
			if (!(transform == null))
			{
				DrawTransform(transform.position, transform.right, transform.up, transform.forward, drawScale, headRatio);
			}
		}

		public static void DrawTransform(global::UnityEngine.Vector3 origin, global::UnityEngine.Transform orientation, float drawScale, float headRatio = 0.05f)
		{
			if (!(orientation == null))
			{
				DrawTransform(origin, orientation.right, orientation.up, orientation.forward, drawScale, headRatio);
			}
		}

		public static void DrawTransform(global::UnityEngine.Vector3 origin, global::UnityEngine.Vector3 right, global::UnityEngine.Vector3 up, global::UnityEngine.Vector3 forward, float drawScale, float headRatio = 0.05f, float opacity = 1f)
		{
			DrawArrow(origin, new global::UnityEngine.Vector3
			{
				x = origin.x + right.x * drawScale,
				y = origin.y + right.y * drawScale,
				z = origin.z + right.z * drawScale
			}, new global::UnityEngine.Color
			{
				r = 1f,
				a = opacity
			}, headRatio);
			DrawArrow(origin, new global::UnityEngine.Vector3
			{
				x = origin.x + up.x * drawScale,
				y = origin.y + up.y * drawScale,
				z = origin.z + up.z * drawScale
			}, new global::UnityEngine.Color
			{
				g = 1f,
				a = opacity
			}, headRatio);
			DrawArrow(origin, new global::UnityEngine.Vector3
			{
				x = origin.x + forward.x * drawScale,
				y = origin.y + forward.y * drawScale,
				z = origin.z + forward.z * drawScale
			}, new global::UnityEngine.Color
			{
				g = 0.9f,
				b = 1f,
				a = opacity
			}, headRatio);
		}

		public static void DrawCircle(global::UnityEngine.Vector2 position, float radius)
		{
			float num = position.x + radius;
			float y = position.y + radius * 0f;
			float x = num;
			int num2 = 1;
			float sine = default;
			float cosine = default;
			while (true)
			{
				global::ReSekai.Decompiler.NativeImports.sincosf((float)num2 * ((float)3.141592653589793 / 16f), ref sine, ref cosine);
				global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = radius * 0f + 0f
				}, new global::UnityEngine.Vector3
				{
					x = position.x + cosine * radius,
					y = position.y + sine * radius,
					z = radius * 0f + 0f
				});
				if (num2 + 1 == 33)
				{
					break;
				}
				int num3 = num2 + 1;
				float num4 = position.x + cosine * radius;
				y = position.y + sine * radius;
				x = num4;
				num2 = num3;
			}
		}
	}
}
