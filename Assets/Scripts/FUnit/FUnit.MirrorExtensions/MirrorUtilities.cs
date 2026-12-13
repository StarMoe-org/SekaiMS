using System.ComponentModel;
using UnityEngine;
using UnityEngine.Animations;

namespace FUnit.MirrorExtensions
{
	public static class MirrorUtilities
	{
		public enum LocalLookVectorAxis
		{
			[global::UnityEngine.TooltipAttribute("ローカルXベクトル")]
			X,
			[global::UnityEngine.TooltipAttribute("ローカルZベクトル")]
			Z
		}

		public static global::UnityEngine.Vector3 MirrorPosition(this global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 mirrorOrigin, global::UnityEngine.Animations.Axis mirrorAxes)
		{
			return new global::UnityEngine.Vector3
			{
				x = (((mirrorAxes & global::UnityEngine.Animations.Axis.X) != 0) ? (mirrorOrigin.x + mirrorOrigin.x - position.x) : position.x),
				y = (((((uint)mirrorAxes >> 1) & 1) << 1 != 0) ? (mirrorOrigin.y + mirrorOrigin.y - position.y) : position.y),
				z = (((((uint)mirrorAxes >> 2) & 1) << 2 != 0) ? (mirrorOrigin.z + mirrorOrigin.z - position.z) : position.z)
			};
		}

		public static void MirrorPosition(this global::UnityEngine.Transform source, global::UnityEngine.Transform target, global::UnityEngine.Vector3 mirrorOrigin, global::UnityEngine.Animations.Axis mirrorAxes)
		{
			if (source != null && target != null)
			{
				global::UnityEngine.Vector3 position = source.position;
				target.position = new global::UnityEngine.Vector3
				{
					x = (((mirrorAxes & global::UnityEngine.Animations.Axis.X) != 0) ? (mirrorOrigin.x + mirrorOrigin.x - position.x) : position.x),
					y = (((((uint)mirrorAxes >> 1) & 1) << 1 != 0) ? (mirrorOrigin.y + mirrorOrigin.y - position.y) : position.y),
					z = (((((uint)mirrorAxes >> 2) & 1) << 2 != 0) ? (mirrorOrigin.z + mirrorOrigin.z - position.z) : position.z)
				};
			}
		}

		public static void MirrorPosition(this global::UnityEngine.Transform source, global::UnityEngine.Transform target, global::UnityEngine.Animations.Axis axes)
		{
			source.MirrorPosition(target, global::UnityEngine.Vector3.zero, axes);
		}

		public static (global::UnityEngine.Vector3, global::UnityEngine.Vector3) MirrorLookVectors(global::UnityEngine.Vector3 forward, global::UnityEngine.Vector3 up, global::UnityEngine.Animations.Axis mirrorAxes)
		{
			int num = (int)((((uint)mirrorAxes >> 2) & 1) << 2);
			int num2 = (int)((((uint)mirrorAxes >> 1) & 1) << 1);
			(global::UnityEngine.Vector3, global::UnityEngine.Vector3) result = default;
			result = (new global::UnityEngine.Vector3
			{
				x = (((mirrorAxes & global::UnityEngine.Animations.Axis.X) != 0) ? (-forward.x) : forward.x),
				y = ((num2 != 0) ? (-forward.y) : forward.y),
				z = ((num != 0) ? (-forward.z) : forward.z)
			}, new global::UnityEngine.Vector3
			{
				x = (((mirrorAxes & global::UnityEngine.Animations.Axis.X) != 0) ? (-up.x) : up.x),
				y = ((num2 != 0) ? (-up.y) : up.y),
				z = ((num != 0) ? (-up.z) : up.z)
			});
			return result;
		}

		public static void MirrorTransform(this global::UnityEngine.Transform source, global::UnityEngine.Transform target, LocalLookVectorAxis localForwardAxis, global::UnityEngine.Vector3 mirrorOrigin, global::UnityEngine.Animations.Axis mirrorAxis)
		{
			if (!(source == null) && !(target == null))
			{
				target.localScale = source.localScale;
				source.MirrorPosition(target, mirrorOrigin, mirrorAxis);
				MirrorRotation(source, target, localForwardAxis, mirrorAxis);
			}
			static void MirrorRotation(global::UnityEngine.Transform transform, global::UnityEngine.Transform transform2, LocalLookVectorAxis localForward, global::UnityEngine.Animations.Axis mirrorAxes)
			{
				float z2;
				float y3;
				float x3;
				float z3;
				float y4;
				float x4;
				switch (localForward)
				{
				case LocalLookVectorAxis.X:
				{
					(global::UnityEngine.Vector3, global::UnityEngine.Vector3) tuple2 = MirrorLookVectors(transform.right, transform.up, mirrorAxes);
					float num = tuple2.Item1.y * tuple2.Item2.z - tuple2.Item1.z * tuple2.Item2.y;
					float num2 = tuple2.Item1.z * tuple2.Item2.x - tuple2.Item1.x * tuple2.Item2.z;
					float num3 = tuple2.Item1.x * tuple2.Item2.y - tuple2.Item1.y * tuple2.Item2.x;
					float x5 = tuple2.Item2.x;
					float y5 = tuple2.Item2.y;
					z2 = tuple2.Item2.z;
					y3 = y5;
					x3 = x5;
					z3 = num3;
					y4 = num2;
					x4 = num;
					break;
				}
				default:
					throw new global::System.ComponentModel.InvalidEnumArgumentException("localForward", (int)localForward, typeof(LocalLookVectorAxis));
				case LocalLookVectorAxis.Z:
				{
					(global::UnityEngine.Vector3, global::UnityEngine.Vector3) tuple = MirrorLookVectors(transform.forward, transform.up, mirrorAxes);
					float x = tuple.Item1.x;
					float y = tuple.Item1.y;
					float z = tuple.Item1.z;
					float x2 = tuple.Item2.x;
					float y2 = tuple.Item2.y;
					z2 = tuple.Item2.z;
					y3 = y2;
					x3 = x2;
					z3 = z;
					y4 = y;
					x4 = x;
					break;
				}
				}
				transform2.rotation = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = x4,
					y = y4,
					z = z3
				}, new global::UnityEngine.Vector3
				{
					x = x3,
					y = y3,
					z = z2
				});
			}
		}
	}
}
