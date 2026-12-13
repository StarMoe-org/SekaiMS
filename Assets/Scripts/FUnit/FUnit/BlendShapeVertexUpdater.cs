using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public struct BlendShapeVertexUpdater
	{
		private global::UnityEngine.Vector3[] positionOffsets;

		private float initialX;

		private float initialY;

		private float initialZ;

		public global::UnityEngine.Vector3 InitialLocalPosition
		{
			get
			{
				float x = initialX;
				float y = initialY;
				float z = initialZ;
				return new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
			}
		}

		public static BlendShapeVertexUpdater CreateByClosestPosition(global::UnityEngine.Mesh mesh, global::UnityEngine.Vector3 desiredLocalPosition, bool ignoreZ = true)
		{
			global::UnityEngine.Vector3[] vertices = mesh.vertices;
			int num = FindClosestVertexIndex(vertices, desiredLocalPosition, ignoreZ);
			int blendShapeCount = mesh.blendShapeCount;
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[blendShapeCount];
			global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[vertices.Length];
			if (blendShapeCount > 0)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					mesh.GetBlendShapeFrameVertices(num2, 0, array2, null, null);
					if ((uint)num >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num3 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num3] = array2[num];
					if ((uint)blendShapeCount == num3 + 1L)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			if ((uint)num >= (uint)vertices.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float x = vertices[num].x;
			float y = vertices[num].y;
			float z = vertices[num].z;
			return new BlendShapeVertexUpdater
			{
				positionOffsets = array,
				initialX = x,
				initialY = y,
				initialZ = z
			};
			static int FindClosestVertexIndex(global::UnityEngine.Vector3[] array3, global::UnityEngine.Vector3 vector, bool flag)
			{
				int num4 = array3.Length;
				if (num4 >= 1)
				{
					long num5 = 0L;
					float num6 = 1000000f;
					int num7 = 0;
					int num8 = -1;
					float x2;
					float y2;
					float z2;
					while (true)
					{
						x2 = array3[(nint)num5].x;
						y2 = array3[(nint)num5].y;
						z2 = array3[(nint)num5].z;
						if ((uint)num4 == num5 + 1L)
						{
							break;
						}
						long num9 = num5 + 1L;
						float num10 = ((!((x2 - vector.x) * (x2 - vector.x) + (y2 - vector.y) * (y2 - vector.y) + ((!flag) ? (z2 - vector.z) : 0f) * ((!flag) ? (z2 - vector.z) : 0f) < num6)) ? num6 : ((x2 - vector.x) * (x2 - vector.x) + (y2 - vector.y) * (y2 - vector.y) + ((!flag) ? (z2 - vector.z) : 0f) * ((!flag) ? (z2 - vector.z) : 0f)));
						int num11 = num7 + 1;
						num8 = ((!((x2 - vector.x) * (x2 - vector.x) + (y2 - vector.y) * (y2 - vector.y) + ((!flag) ? (z2 - vector.z) : 0f) * ((!flag) ? (z2 - vector.z) : 0f) < num6)) ? num8 : num7);
						num7 = num11;
						num6 = num10;
						num5 = num9;
					}
					return (!((x2 - vector.x) * (x2 - vector.x) + (y2 - vector.y) * (y2 - vector.y) + ((!flag) ? (z2 - vector.z) : 0f) * ((!flag) ? (z2 - vector.z) : 0f) < num6)) ? num8 : num7;
				}
				return -1;
			}
		}

		public static void CacheBlendShapeWeights(global::UnityEngine.SkinnedMeshRenderer renderer, bool clampWeights, global::System.Collections.Generic.IList<float> weights)
		{
			int count = weights.Count;
			if (clampWeights)
			{
				if (count < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					float blendShapeWeight = renderer.GetBlendShapeWeight(num);
					int index = num;
					float num2 = blendShapeWeight * 0.01f;
					float num3 = 0f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					float num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 > num3)) ? num3 : num4))))));
					float num8 = 1f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					weights[index] = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
					if (num + 1 == count)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				if (count < 1)
				{
					return;
				}
				int num12 = 0;
				while (true)
				{
					weights[num12] = renderer.GetBlendShapeWeight(num12) * 0.01f;
					if (num12 + 1 == count)
					{
						break;
					}
					num12++;
				}
			}
		}

		public global::UnityEngine.Vector3 ComputeLocalPosition(float[] blendShapeWeights)
		{
			global::UnityEngine.Vector3[] array = positionOffsets;
			int num = array.Length;
			float num2 = initialZ;
			float num3 = initialX;
			float num4 = initialY;
			if (num >= 1)
			{
				long num5 = 0L;
				float num6;
				float x;
				float y;
				float z;
				while (true)
				{
					num6 = blendShapeWeights[(nint)num5];
					x = array[(nint)num5].x;
					y = array[(nint)num5].y;
					z = array[(nint)num5].z;
					if ((uint)num == num5 + 1L)
					{
						break;
					}
					num5++;
					num3 += x * num6;
					num4 += y * num6;
					num2 += num6 * z;
				}
				num3 += x * num6;
				num4 += y * num6;
				num2 += num6 * z;
				return new global::UnityEngine.Vector3
				{
					x = num3,
					y = num4,
					z = num2
				};
			}
			return new global::UnityEngine.Vector3
			{
				x = num3,
				y = num4,
				z = num2
			};
		}

		public global::UnityEngine.Vector2 ComputeLocalXY(float[] blendShapeWeights)
		{
			global::UnityEngine.Vector3[] array = positionOffsets;
			int num = array.Length;
			float num2 = initialX;
			float num3 = initialY;
			if (num < 1)
			{
				return new global::UnityEngine.Vector2
				{
					x = num2,
					y = num3
				};
			}
			long num4 = 0L;
			float num5;
			float x;
			float y;
			while (true)
			{
				num5 = blendShapeWeights[(nint)num4];
				x = array[(nint)num4].x;
				y = array[(nint)num4].y;
				if ((uint)num == num4 + 1L)
				{
					break;
				}
				num4++;
				num2 += x * num5;
				num3 += y * num5;
			}
			return new global::UnityEngine.Vector2
			{
				x = num2 + x * num5,
				y = num3 + y * num5
			};
		}

		public static void ComputeLocalXYPoints(float[] blendShapeWeights, BlendShapeVertexUpdater[] updaters, global::UnityEngine.Vector2[] outputs)
		{
			if (blendShapeWeights == null)
			{
				throw new global::System.NullReferenceException();
			}
			int num = updaters.Length;
			if (num < 1)
			{
				return;
			}
			if ((long)(uint)num == 0L)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num2 = blendShapeWeights.Length;
			long num3 = 0L;
			while (true)
			{
				float num4 = updaters[(nint)num3].initialX;
				float num5 = updaters[(nint)num3].initialY;
				global::UnityEngine.Vector2 vector;
				if (num2 < 1)
				{
					vector = new global::UnityEngine.Vector2
					{
						x = num4,
						y = num5
					};
				}
				else
				{
					global::UnityEngine.Vector3[] array = updaters[(nint)num3].positionOffsets;
					int num6 = blendShapeWeights.Length;
					long num7 = 0L;
					int num8 = 0;
					float num9;
					float x;
					float y;
					while (true)
					{
						if ((uint)num6 == num7)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num7 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num9 = blendShapeWeights[(nint)num7];
						x = array[num8].x;
						y = array[num8].y;
						if ((uint)num2 == num7 + 1L)
						{
							break;
						}
						num7++;
						num8++;
						num4 += x * num9;
						num5 += y * num9;
					}
					vector = new global::UnityEngine.Vector2
					{
						x = num4 + x * num9,
						y = num5 + y * num9
					};
				}
				outputs[(nint)num3] = vector;
				if (num3 + 1L == (uint)num)
				{
					return;
				}
				if ((uint)(num3 + 1L) >= (uint)updaters.Length)
				{
					break;
				}
				num3++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private BlendShapeVertexUpdater(global::UnityEngine.Vector3 initialPosition, global::UnityEngine.Vector3[] positionOffsets)
		{
			initialX = initialPosition.x;
			initialY = initialPosition.y;
			initialZ = initialPosition.z;
			this.positionOffsets = positionOffsets;
		}
	}
}
