using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public static class MoveUtility
	{
		private const float ROTATE_TIME_RATE = 1.5f;

		private const float THRESHOLD = 0.01f;

		public const float ACTION_POINT_SNAP_SAMPLE_DISTANCE = 0.5f;

		public const float NEAR_FIXTURE_ARRIVAL_DISTANCE = 0.8f;

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.AvatarMoveStatus> NoUseNavmeshMoveLerpAsync(global::UnityEngine.Transform transform, global::UnityEngine.Vector3 targetPosition, float speed, global::System.Threading.CancellationToken ct)
		{
			global::UnityEngine.Vector3 position = transform.position;
			global::UnityEngine.Vector3 startPosition = position;
			float x = targetPosition.x;
			float y = targetPosition.y;
			float z = targetPosition.z;
			float travelTime = (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) / speed;
			float startTime = global::UnityEngine.Time.time - global::UnityEngine.Time.deltaTime;
			AvatarMoveStatus result;
			while (true)
			{
				if (!(global::UnityEngine.Time.time - startTime < travelTime))
				{
					transform.position = targetPosition;
					result = AvatarMoveStatus.Success;
					break;
				}
				if (!ct.IsCancellationRequested)
				{
					float time = global::UnityEngine.Time.time;
					float num = travelTime;
					float num2 = startTime;
					if ((time - num2) / num > 0f)
					{
						CalcMoveLerp(transform, targetPosition, (time - num2) / num, startPosition);
					}
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
					continue;
				}
				result = AvatarMoveStatus.InValid;
				break;
			}
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.AvatarMoveStatus> NoUseNavmeshMoveAsync(global::UnityEngine.Transform transform, global::UnityEngine.Vector3 targetPosition, float speed, global::System.Threading.CancellationToken ct)
		{
			global::UnityEngine.Vector3 position = transform.position;
			global::UnityEngine.Vector3 startPosition = position;
			float x = targetPosition.x;
			float y = targetPosition.y;
			float z = targetPosition.z;
			float travelTime = (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) / speed;
			float startTime = global::UnityEngine.Time.time - global::UnityEngine.Time.deltaTime;
			AvatarMoveStatus result;
			while (true)
			{
				if (!(global::UnityEngine.Time.time - startTime < travelTime))
				{
					transform.position = targetPosition;
					result = AvatarMoveStatus.Success;
					break;
				}
				if (!ct.IsCancellationRequested)
				{
					float time = global::UnityEngine.Time.time;
					float num = travelTime;
					float num2 = startTime;
					if ((time - num2) / num > 0f)
					{
						CalcMove(transform, targetPosition, (time - num2) / num, startPosition);
					}
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
					continue;
				}
				result = AvatarMoveStatus.InValid;
				break;
			}
			return result;
		}

		private static void CalcMove(global::UnityEngine.Transform transform, global::UnityEngine.Vector3 targetPosition, float t, global::UnityEngine.Vector3 startPosition)
		{
			float num2;
			float num3;
			if ((float)global::System.Math.Sqrt((targetPosition.z - startPosition.z) * (targetPosition.z - startPosition.z) + ((targetPosition.x - startPosition.x) * (targetPosition.x - startPosition.x) + (targetPosition.y - startPosition.y) * (targetPosition.y - startPosition.y))) > 1E-05f)
			{
				float num = (targetPosition.x - startPosition.x) / (float)global::System.Math.Sqrt((targetPosition.z - startPosition.z) * (targetPosition.z - startPosition.z) + ((targetPosition.x - startPosition.x) * (targetPosition.x - startPosition.x) + (targetPosition.y - startPosition.y) * (targetPosition.y - startPosition.y)));
				num2 = (targetPosition.z - startPosition.z) / (float)global::System.Math.Sqrt((targetPosition.z - startPosition.z) * (targetPosition.z - startPosition.z) + ((targetPosition.x - startPosition.x) * (targetPosition.x - startPosition.x) + (targetPosition.y - startPosition.y) * (targetPosition.y - startPosition.y)));
				num3 = num;
			}
			else
			{
				num3 = global::UnityEngine.Vector3.zero.x;
				num2 = global::UnityEngine.Vector3.zero.z;
			}
			if (num3 != 0f || num2 != 0f)
			{
				transform.rotation = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = num3,
					z = num2
				});
				global::UnityEngine.Vector3 vector = transform.rotation.eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				transform.rotation = global::UnityEngine.Quaternion.Euler(0f, vector2.y, 0f);
			}
			global::UnityEngine.Vector3 position = default;
			float x = startPosition.x;
			float num4 = targetPosition.x - startPosition.x;
			float num8;
			if (!(t < 0f))
			{
				float num5 = 1f;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				num8 = ((t == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(t < num5)) ? num5 : t))))));
			}
			else
			{
				num8 = 0f;
			}
			position.x = x + num4 * num8;
			float y = startPosition.y;
			float num9 = targetPosition.y - startPosition.y;
			float num13;
			if (!(t < 0f))
			{
				float num10 = 1f;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				num13 = ((t == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(t < num10)) ? num10 : t))))));
			}
			else
			{
				num13 = 0f;
			}
			position.y = y + num9 * num13;
			float z = startPosition.z;
			float num14 = targetPosition.z - startPosition.z;
			float num18;
			if (!(t < 0f))
			{
				float num15 = 1f;
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				num18 = ((t == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(t < num15)) ? num15 : t))))));
			}
			else
			{
				num18 = 0f;
			}
			position.z = z + num14 * num18;
			transform.position = position;
		}

		private static void CalcMoveLerp(global::UnityEngine.Transform transform, global::UnityEngine.Vector3 targetPosition, float t, global::UnityEngine.Vector3 startPosition)
		{
			global::UnityEngine.Vector3 position = transform.position;
			float z = startPosition.z;
			float num = targetPosition.z - startPosition.z;
			float num5;
			if (!(t < 0f))
			{
				float num2 = 1f;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num5 = ((t == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(t < num2)) ? num2 : t))))));
			}
			else
			{
				num5 = 0f;
			}
			float num6 = z + num * num5 - position.z;
			float z2 = startPosition.z;
			float num7 = targetPosition.z - startPosition.z;
			float num11;
			if (!(t < 0f))
			{
				float num8 = 1f;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				num11 = ((t == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(t < num8)) ? num8 : t))))));
			}
			else
			{
				num11 = 0f;
			}
			float num12 = num6 * (z2 + num7 * num11 - position.z);
			float x = startPosition.x;
			float num13 = targetPosition.x - startPosition.x;
			float num17;
			if (!(t < 0f))
			{
				float num14 = 1f;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				num17 = ((t == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(t < num14)) ? num14 : t))))));
			}
			else
			{
				num17 = 0f;
			}
			float num18 = x + num13 * num17 - position.x;
			float x2 = startPosition.x;
			float num19 = targetPosition.x - startPosition.x;
			float num23;
			if (!(t < 0f))
			{
				float num20 = 1f;
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
				num23 = ((t == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(t < num20)) ? num20 : t))))));
			}
			else
			{
				num23 = 0f;
			}
			float num24 = num18 * (x2 + num19 * num23 - position.x);
			float y = startPosition.y;
			float num25 = targetPosition.y - startPosition.y;
			float num29;
			if (!(t < 0f))
			{
				float num26 = 1f;
				uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
				num29 = ((t == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(t < num26)) ? num26 : t))))));
			}
			else
			{
				num29 = 0f;
			}
			float num30 = y + num25 * num29 - position.y;
			float y2 = startPosition.y;
			float num31 = targetPosition.y - startPosition.y;
			float num35;
			if (!(t < 0f))
			{
				float num32 = 1f;
				uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
				num35 = ((t == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : ((!(t < num32)) ? num32 : t))))));
			}
			else
			{
				num35 = 0f;
			}
			float num119;
			float num120;
			if ((float)global::System.Math.Sqrt(num12 + (num24 + num30 * (y2 + num31 * num35 - position.y))) > 1E-05f)
			{
				float x3 = startPosition.x;
				float num36 = targetPosition.x - startPosition.x;
				float num40;
				if (!(t < 0f))
				{
					float num37 = 1f;
					uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
					num40 = ((t == num37) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(t < num37)) ? num37 : t))))));
				}
				else
				{
					num40 = 0f;
				}
				float num41 = x3 + num36 * num40 - position.x;
				float z3 = startPosition.z;
				float num42 = targetPosition.z - startPosition.z;
				float num46;
				if (!(t < 0f))
				{
					float num43 = 1f;
					uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
					num46 = ((t == num43) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | num45)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : ((!(t < num43)) ? num43 : t))))));
				}
				else
				{
					num46 = 0f;
				}
				float num47 = z3 + num42 * num46 - position.z;
				float z4 = startPosition.z;
				float num48 = targetPosition.z - startPosition.z;
				float num52;
				if (!(t < 0f))
				{
					float num49 = 1f;
					uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
					num52 = ((t == num49) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | num51)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : ((!(t < num49)) ? num49 : t))))));
				}
				else
				{
					num52 = 0f;
				}
				float num53 = num47 * (z4 + num48 * num52 - position.z);
				float x4 = startPosition.x;
				float num54 = targetPosition.x - startPosition.x;
				float num58;
				if (!(t < 0f))
				{
					float num55 = 1f;
					uint num56 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(num55);
					num58 = ((t == num55) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | num57)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : ((!(t < num55)) ? num55 : t))))));
				}
				else
				{
					num58 = 0f;
				}
				float num59 = x4 + num54 * num58 - position.x;
				float x5 = startPosition.x;
				float num60 = targetPosition.x - startPosition.x;
				float num64;
				if (!(t < 0f))
				{
					float num61 = 1f;
					uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
					num64 = ((t == num61) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | num63)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : ((!(t < num61)) ? num61 : t))))));
				}
				else
				{
					num64 = 0f;
				}
				float num65 = num59 * (x5 + num60 * num64 - position.x);
				float y3 = startPosition.y;
				float num66 = targetPosition.y - startPosition.y;
				float num70;
				if (!(t < 0f))
				{
					float num67 = 1f;
					uint num68 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num69 = (uint)global::System.BitConverter.SingleToInt32Bits(num67);
					num70 = ((t == num67) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | num69)) : (((num68 & 0x7FFFFFFF) > 2139095040 && (num68 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040 && (num69 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : ((!(t < num67)) ? num67 : t))))));
				}
				else
				{
					num70 = 0f;
				}
				float num71 = y3 + num66 * num70 - position.y;
				float y4 = startPosition.y;
				float num72 = targetPosition.y - startPosition.y;
				float num76;
				if (!(t < 0f))
				{
					float num73 = 1f;
					uint num74 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num75 = (uint)global::System.BitConverter.SingleToInt32Bits(num73);
					num76 = ((t == num73) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | num75)) : (((num74 & 0x7FFFFFFF) > 2139095040 && (num74 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040 && (num75 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num74 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : ((!(t < num73)) ? num73 : t))))));
				}
				else
				{
					num76 = 0f;
				}
				float num77 = num41 / (float)global::System.Math.Sqrt(num53 + (num65 + num71 * (y4 + num72 * num76 - position.y)));
				float z5 = startPosition.z;
				float num78 = targetPosition.z - startPosition.z;
				float num82;
				if (!(t < 0f))
				{
					float num79 = 1f;
					uint num80 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num81 = (uint)global::System.BitConverter.SingleToInt32Bits(num79);
					num82 = ((t == num79) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | num81)) : (((num80 & 0x7FFFFFFF) > 2139095040 && (num80 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040 && (num81 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num80 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : ((!(t < num79)) ? num79 : t))))));
				}
				else
				{
					num82 = 0f;
				}
				float num83 = z5 + num78 * num82 - position.z;
				float z6 = startPosition.z;
				float num84 = targetPosition.z - startPosition.z;
				float num88;
				if (!(t < 0f))
				{
					float num85 = 1f;
					uint num86 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num87 = (uint)global::System.BitConverter.SingleToInt32Bits(num85);
					num88 = ((t == num85) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | num87)) : (((num86 & 0x7FFFFFFF) > 2139095040 && (num86 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040 && (num87 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : (((num86 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : ((!(t < num85)) ? num85 : t))))));
				}
				else
				{
					num88 = 0f;
				}
				float num89 = z6 + num84 * num88 - position.z;
				float z7 = startPosition.z;
				float num90 = targetPosition.z - startPosition.z;
				float num94;
				if (!(t < 0f))
				{
					float num91 = 1f;
					uint num92 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num93 = (uint)global::System.BitConverter.SingleToInt32Bits(num91);
					num94 = ((t == num91) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | num93)) : (((num92 & 0x7FFFFFFF) > 2139095040 && (num92 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : (((num93 & 0x7FFFFFFF) > 2139095040 && (num93 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num93 | 0x400000)) : (((num92 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : (((num93 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num93 | 0x400000)) : ((!(t < num91)) ? num91 : t))))));
				}
				else
				{
					num94 = 0f;
				}
				float num95 = num89 * (z7 + num90 * num94 - position.z);
				float x6 = startPosition.x;
				float num96 = targetPosition.x - startPosition.x;
				float num100;
				if (!(t < 0f))
				{
					float num97 = 1f;
					uint num98 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num99 = (uint)global::System.BitConverter.SingleToInt32Bits(num97);
					num100 = ((t == num97) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | num99)) : (((num98 & 0x7FFFFFFF) > 2139095040 && (num98 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : (((num99 & 0x7FFFFFFF) > 2139095040 && (num99 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num99 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : (((num99 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num99 | 0x400000)) : ((!(t < num97)) ? num97 : t))))));
				}
				else
				{
					num100 = 0f;
				}
				float num101 = x6 + num96 * num100 - position.x;
				float x7 = startPosition.x;
				float num102 = targetPosition.x - startPosition.x;
				float num106;
				if (!(t < 0f))
				{
					float num103 = 1f;
					uint num104 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num105 = (uint)global::System.BitConverter.SingleToInt32Bits(num103);
					num106 = ((t == num103) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | num105)) : (((num104 & 0x7FFFFFFF) > 2139095040 && (num104 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : (((num105 & 0x7FFFFFFF) > 2139095040 && (num105 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : (((num104 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : (((num105 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : ((!(t < num103)) ? num103 : t))))));
				}
				else
				{
					num106 = 0f;
				}
				float num107 = num101 * (x7 + num102 * num106 - position.x);
				float y5 = startPosition.y;
				float num108 = targetPosition.y - startPosition.y;
				float num112;
				if (!(t < 0f))
				{
					float num109 = 1f;
					uint num110 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num111 = (uint)global::System.BitConverter.SingleToInt32Bits(num109);
					num112 = ((t == num109) ? global::System.BitConverter.Int32BitsToSingle((int)(num110 | num111)) : (((num110 & 0x7FFFFFFF) > 2139095040 && (num110 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num110 | 0x400000)) : (((num111 & 0x7FFFFFFF) > 2139095040 && (num111 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : (((num110 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num110 | 0x400000)) : (((num111 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : ((!(t < num109)) ? num109 : t))))));
				}
				else
				{
					num112 = 0f;
				}
				float num113 = y5 + num108 * num112 - position.y;
				float y6 = startPosition.y;
				float num114 = targetPosition.y - startPosition.y;
				float num118;
				if (!(t < 0f))
				{
					float num115 = 1f;
					uint num116 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
					uint num117 = (uint)global::System.BitConverter.SingleToInt32Bits(num115);
					num118 = ((t == num115) ? global::System.BitConverter.Int32BitsToSingle((int)(num116 | num117)) : (((num116 & 0x7FFFFFFF) > 2139095040 && (num116 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num116 | 0x400000)) : (((num117 & 0x7FFFFFFF) > 2139095040 && (num117 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num117 | 0x400000)) : (((num116 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num116 | 0x400000)) : (((num117 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num117 | 0x400000)) : ((!(t < num115)) ? num115 : t))))));
				}
				else
				{
					num118 = 0f;
				}
				num119 = num83 / (float)global::System.Math.Sqrt(num95 + (num107 + num113 * (y6 + num114 * num118 - position.y)));
				num120 = num77;
			}
			else
			{
				num120 = global::UnityEngine.Vector3.zero.x;
				num119 = global::UnityEngine.Vector3.zero.z;
			}
			if (num120 != 0f || num119 != 0f)
			{
				transform.rotation = global::UnityEngine.Quaternion.Lerp(transform.rotation, global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = num120,
					z = num119
				}), t * 1.5f);
				global::UnityEngine.Vector3 vector = transform.rotation.eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				transform.rotation = global::UnityEngine.Quaternion.Euler(0f, vector2.y, 0f);
			}
			global::UnityEngine.Vector3 position2 = default;
			float x8 = startPosition.x;
			float num121 = targetPosition.x - startPosition.x;
			float num125;
			if (!(t < 0f))
			{
				float num122 = 1f;
				uint num123 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num124 = (uint)global::System.BitConverter.SingleToInt32Bits(num122);
				num125 = ((t == num122) ? global::System.BitConverter.Int32BitsToSingle((int)(num123 | num124)) : (((num123 & 0x7FFFFFFF) > 2139095040 && (num123 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num123 | 0x400000)) : (((num124 & 0x7FFFFFFF) > 2139095040 && (num124 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | 0x400000)) : (((num123 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num123 | 0x400000)) : (((num124 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | 0x400000)) : ((!(t < num122)) ? num122 : t))))));
			}
			else
			{
				num125 = 0f;
			}
			position2.x = x8 + num121 * num125;
			float y7 = startPosition.y;
			float num126 = targetPosition.y - startPosition.y;
			float num130;
			if (!(t < 0f))
			{
				float num127 = 1f;
				uint num128 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num129 = (uint)global::System.BitConverter.SingleToInt32Bits(num127);
				num130 = ((t == num127) ? global::System.BitConverter.Int32BitsToSingle((int)(num128 | num129)) : (((num128 & 0x7FFFFFFF) > 2139095040 && (num128 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num128 | 0x400000)) : (((num129 & 0x7FFFFFFF) > 2139095040 && (num129 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num129 | 0x400000)) : (((num128 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num128 | 0x400000)) : (((num129 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num129 | 0x400000)) : ((!(t < num127)) ? num127 : t))))));
			}
			else
			{
				num130 = 0f;
			}
			position2.y = y7 + num126 * num130;
			float z8 = startPosition.z;
			float num131 = targetPosition.z - startPosition.z;
			float num135;
			if (!(t < 0f))
			{
				float num132 = 1f;
				uint num133 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num134 = (uint)global::System.BitConverter.SingleToInt32Bits(num132);
				num135 = ((t == num132) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | num134)) : (((num133 & 0x7FFFFFFF) > 2139095040 && (num133 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : (((num134 & 0x7FFFFFFF) > 2139095040 && (num134 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num134 | 0x400000)) : (((num133 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : (((num134 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num134 | 0x400000)) : ((!(t < num132)) ? num132 : t))))));
			}
			else
			{
				num135 = 0f;
			}
			position2.z = z8 + num131 * num135;
			transform.position = position2;
		}

		public static bool CanNavmeshMoveTargetPosition(global::UnityEngine.Vector3 fromPosition, global::UnityEngine.Vector3 targetPosition, float threshold = 0.01f)
		{
			global::UnityEngine.AI.NavMeshPath navMeshPath = new global::UnityEngine.AI.NavMeshPath();
			if (global::UnityEngine.AI.NavMesh.CalculatePath(fromPosition, targetPosition, -1, navMeshPath))
			{
				global::UnityEngine.Vector3 vector = navMeshPath.corners.Last();
				if (!((float)global::System.Math.Sqrt((vector.z - targetPosition.z) * (vector.z - targetPosition.z) + ((vector.x - targetPosition.x) * (vector.x - targetPosition.x) + 0f)) < threshold))
				{
					navMeshPath.ClearCorners();
					return false;
				}
				return true;
			}
			return false;
		}

		public static global::UnityEngine.Vector3 TryGetCanNavmeshTargetPosition(global::UnityEngine.Vector3 fromPosition, global::UnityEngine.Vector3 targetPosition)
		{
			global::UnityEngine.AI.NavMeshPath navMeshPath = new global::UnityEngine.AI.NavMeshPath();
			float x = targetPosition.x;
			float y = targetPosition.y;
			float num = targetPosition.z;
			float num2 = y;
			float num3 = x;
			int num4 = 9;
			while (true)
			{
				if (num4 == -1)
				{
					return fromPosition;
				}
				bool flag = global::UnityEngine.AI.NavMesh.SamplePosition(new global::UnityEngine.Vector3
				{
					x = num3,
					y = num2,
					z = num
				}, out var hit, 5f, -1);
				global::UnityEngine.AI.NavMeshHit navMeshHit = hit;
				if (navMeshHit.hit && global::UnityEngine.AI.NavMesh.CalculatePath(targetPosition: navMeshHit.position, sourcePosition: fromPosition, areaMask: -1, path: navMeshPath))
				{
					return navMeshPath.corners.Last();
				}
				float x2 = fromPosition.x;
				float num5 = num3 - fromPosition.x;
				float num11;
				if (!((float)num4 / 10f < 0f))
				{
					float num6 = (float)num4 / 10f;
					float num7 = 1f;
					float num8 = num6;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
				}
				else
				{
					num11 = 0f;
				}
				if ((global::System.BitConverter.SingleToInt32Bits(x2 + num5 * num11) & 0x7FFFFFFF) == 2139095040)
				{
					return fromPosition;
				}
				float y2 = fromPosition.y;
				float num12 = num2 - fromPosition.y;
				float num18;
				if (!((float)num4 / 10f < 0f))
				{
					float num13 = (float)num4 / 10f;
					float num14 = 1f;
					float num15 = num13;
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
					uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					num18 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
				}
				else
				{
					num18 = 0f;
				}
				if ((global::System.BitConverter.SingleToInt32Bits(y2 + num12 * num18) & 0x7FFFFFFF) == 2139095040)
				{
					return fromPosition;
				}
				float z = fromPosition.z;
				float num19 = num - fromPosition.z;
				float num25;
				if (!((float)num4 / 10f < 0f))
				{
					float num20 = (float)num4 / 10f;
					float num21 = 1f;
					float num22 = num20;
					uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
					uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
					num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 < num21)) ? num21 : num22))))));
				}
				else
				{
					num25 = 0f;
				}
				if ((global::System.BitConverter.SingleToInt32Bits(z + num19 * num25) & 0x7FFFFFFF) == 2139095040)
				{
					break;
				}
				int num26 = num4 + -1;
				float x3 = fromPosition.x;
				float num27 = num3 - fromPosition.x;
				float num33;
				if (!((float)num4 / 10f < 0f))
				{
					float num28 = (float)num4 / 10f;
					float num29 = 1f;
					float num30 = num28;
					uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
					uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
					num33 = ((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : ((!(num30 < num29)) ? num29 : num30))))));
				}
				else
				{
					num33 = 0f;
				}
				float num34 = x3 + num27 * num33;
				float y3 = fromPosition.y;
				float num35 = num2 - fromPosition.y;
				float num41;
				if (!((float)num4 / 10f < 0f))
				{
					float num36 = (float)num4 / 10f;
					float num37 = 1f;
					float num38 = num36;
					uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
					uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
					num41 = ((num38 == num37) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | num40)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : ((!(num38 < num37)) ? num37 : num38))))));
				}
				else
				{
					num41 = 0f;
				}
				float num42 = y3 + num35 * num41;
				float z2 = fromPosition.z;
				float num43 = num - fromPosition.z;
				float num49;
				if (!((float)num4 / 10f < 0f))
				{
					float num44 = (float)num4 / 10f;
					float num45 = 1f;
					float num46 = num44;
					uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
					uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
					num49 = ((num46 == num45) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | num48)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : ((!(num46 < num45)) ? num45 : num46))))));
				}
				else
				{
					num49 = 0f;
				}
				num = z2 + num43 * num49;
				num2 = num42;
				num3 = num34;
				num4 = num26;
			}
			return fromPosition;
		}
	}
}
