using System;
using UnityEngine;

namespace FUnit
{
	public class CameraFrustum
	{
		public struct Plane
		{
			internal global::UnityEngine.Vector3 origin;

			internal global::UnityEngine.Vector3 normal;

			public Plane(global::UnityEngine.Vector3 origin, global::UnityEngine.Vector3 normal)
			{
				this.origin = origin;
				this.normal = normal;
			}

			public float GetPointDistance(global::UnityEngine.Vector3 point)
			{
				float y = origin.y;
				float z = origin.z;
				float x = origin.x;
				float x2 = normal.x;
				float y2 = normal.y;
				float z2 = normal.z;
				return (point.x - x) * x2 + (point.y - y) * y2 + (point.z - z) * z2;
			}
		}

		public readonly Plane[] planes = new Plane[6];

		private readonly global::UnityEngine.Vector3[] worldSpaceExtents = new global::UnityEngine.Vector3[8];

		public Plane[] UpdateFrustum(global::UnityEngine.Camera camera)
		{
			float nearClipPlane = camera.nearClipPlane;
			float farClipPlane = camera.farClipPlane;
			worldSpaceExtents[0] = camera.ViewportToWorldPoint(new global::UnityEngine.Vector3
			{
				z = nearClipPlane
			});
			worldSpaceExtents[1] = camera.ViewportToWorldPoint(new global::UnityEngine.Vector3
			{
				y = 1f,
				z = nearClipPlane
			});
			worldSpaceExtents[2] = camera.ViewportToWorldPoint(new global::UnityEngine.Vector3
			{
				x = 1f,
				y = 1f,
				z = nearClipPlane
			});
			worldSpaceExtents[3] = camera.ViewportToWorldPoint(new global::UnityEngine.Vector3
			{
				x = 1f,
				z = nearClipPlane
			});
			worldSpaceExtents[4] = camera.ViewportToWorldPoint(new global::UnityEngine.Vector3
			{
				z = farClipPlane
			});
			worldSpaceExtents[5] = camera.ViewportToWorldPoint(new global::UnityEngine.Vector3
			{
				y = 1f,
				z = farClipPlane
			});
			worldSpaceExtents[6] = camera.ViewportToWorldPoint(new global::UnityEngine.Vector3
			{
				x = 1f,
				y = 1f,
				z = farClipPlane
			});
			worldSpaceExtents[7] = camera.ViewportToWorldPoint(new global::UnityEngine.Vector3
			{
				x = 1f,
				z = farClipPlane
			});
			long num = 0L;
			long num2 = 0L;
			long num3 = 0L;
			while (true)
			{
				int num4 = ((int)(num & 3L) + 1) & 3;
				global::UnityEngine.Vector3[] array = worldSpaceExtents;
				int num5 = array.Length;
				if ((uint)num >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num4 >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num + 4L) >= (uint)num5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = array[(nint)num2].x;
				global::UnityEngine.Vector3 origin = array[(nint)num2];
				float y = array[(nint)num2].y;
				float z = array[(nint)num2].z;
				float y2 = array[(uint)num4].y;
				float z2 = array[(uint)num4].z;
				float x2 = array[(uint)num4].x;
				float x3 = array[(nint)(num2 + 4L)].x;
				float y3 = array[(nint)(num2 + 4L)].y;
				float z3 = array[(nint)(num2 + 4L)].z;
				float num8;
				float num9;
				float num10;
				if ((float)global::System.Math.Sqrt((z2 - z) * (z2 - z) + ((y2 - y) * (y2 - y) + (x2 - x) * (x2 - x))) > 1E-05f)
				{
					float num6 = (y2 - y) / (float)global::System.Math.Sqrt((z2 - z) * (z2 - z) + ((y2 - y) * (y2 - y) + (x2 - x) * (x2 - x)));
					float num7 = (x2 - x) / (float)global::System.Math.Sqrt((z2 - z) * (z2 - z) + ((y2 - y) * (y2 - y) + (x2 - x) * (x2 - x)));
					num8 = (z2 - z) / (float)global::System.Math.Sqrt((z2 - z) * (z2 - z) + ((y2 - y) * (y2 - y) + (x2 - x) * (x2 - x)));
					num9 = num7;
					num10 = num6;
				}
				else
				{
					num9 = global::UnityEngine.Vector3.zero.x;
					num10 = global::UnityEngine.Vector3.zero.y;
					num8 = global::UnityEngine.Vector3.zero.z;
				}
				float num13;
				float num14;
				float num15;
				if ((float)global::System.Math.Sqrt((z3 - z) * (z3 - z) + ((x3 - x) * (x3 - x) + (y3 - y) * (y3 - y))) > 1E-05f)
				{
					float num11 = (x3 - x) / (float)global::System.Math.Sqrt((z3 - z) * (z3 - z) + ((x3 - x) * (x3 - x) + (y3 - y) * (y3 - y)));
					float num12 = (y3 - y) / (float)global::System.Math.Sqrt((z3 - z) * (z3 - z) + ((x3 - x) * (x3 - x) + (y3 - y) * (y3 - y)));
					num13 = (z3 - z) / (float)global::System.Math.Sqrt((z3 - z) * (z3 - z) + ((x3 - x) * (x3 - x) + (y3 - y) * (y3 - y)));
					num14 = num12;
					num15 = num11;
				}
				else
				{
					num15 = global::UnityEngine.Vector3.zero.x;
					num14 = global::UnityEngine.Vector3.zero.y;
					num13 = global::UnityEngine.Vector3.zero.z;
				}
				float z4;
				float y4;
				float x4;
				if ((float)global::System.Math.Sqrt((num10 * num15 - num9 * num14) * (num10 * num15 - num9 * num14) + ((num8 * num14 - num10 * num13) * (num8 * num14 - num10 * num13) + (num9 * num13 - num8 * num15) * (num9 * num13 - num8 * num15))) > 1E-05f)
				{
					float num16 = (num8 * num14 - num10 * num13) / (float)global::System.Math.Sqrt((num10 * num15 - num9 * num14) * (num10 * num15 - num9 * num14) + ((num8 * num14 - num10 * num13) * (num8 * num14 - num10 * num13) + (num9 * num13 - num8 * num15) * (num9 * num13 - num8 * num15)));
					float num17 = (num9 * num13 - num8 * num15) / (float)global::System.Math.Sqrt((num10 * num15 - num9 * num14) * (num10 * num15 - num9 * num14) + ((num8 * num14 - num10 * num13) * (num8 * num14 - num10 * num13) + (num9 * num13 - num8 * num15) * (num9 * num13 - num8 * num15)));
					z4 = (num10 * num15 - num9 * num14) / (float)global::System.Math.Sqrt((num10 * num15 - num9 * num14) * (num10 * num15 - num9 * num14) + ((num8 * num14 - num10 * num13) * (num8 * num14 - num10 * num13) + (num9 * num13 - num8 * num15) * (num9 * num13 - num8 * num15)));
					y4 = num17;
					x4 = num16;
				}
				else
				{
					x4 = global::UnityEngine.Vector3.zero.x;
					y4 = global::UnityEngine.Vector3.zero.y;
					z4 = global::UnityEngine.Vector3.zero.z;
				}
				Plane[] array2 = planes;
				if ((uint)num >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)num3] = new Plane
				{
					origin = origin,
					normal = 
					{
						x = x4,
						y = y4,
						z = z4
					}
				};
				if (num + 1L == 4L)
				{
					break;
				}
				num++;
				num2++;
				num3++;
			}
			global::UnityEngine.Vector3 forward = camera.transform.forward;
			global::UnityEngine.Vector3[] array3 = worldSpaceExtents;
			if (array3.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			Plane[] array4 = planes;
			if (4u >= (uint)array4.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::UnityEngine.Vector3 origin2 = array3[0];
			array4[4] = new Plane
			{
				origin = origin2,
				normal = 
				{
					x = -forward.x,
					y = -forward.y,
					z = -forward.z
				}
			};
			global::UnityEngine.Vector3[] array5 = worldSpaceExtents;
			if (4u >= (uint)array5.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			Plane[] array6 = planes;
			if (5u >= (uint)array6.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array6[5] = new Plane(array5[4], forward);
			return planes;
		}
	}
}
