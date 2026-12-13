using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace FUnit
{
	public class LookAtControllerJobManager
	{
		private struct LookAtManagedJob
		{
			private enum LookState
			{
				Idle,
				Targeting
			}

			public int iterationCount;

			private const float UpdateStepTime = 1f / 120f;

			private readonly float[] startTargettingDelay;

			private readonly float[] stopTargettingDelay;

			private readonly float[] startThreshold;

			private readonly float[] startThresholdSquared;

			private readonly float[] stopThreshold;

			private readonly float[] stopThresholdSquared;

			private readonly float[] maxSpeed;

			private readonly float[] maxSpeedSquared;

			private readonly float[] stepAcceleration;

			private readonly float[] stepDamping;

			private readonly float[] targetLostBehindThreshold;

			private readonly global::UnityEngine.Vector3[] lookTargetPosition;

			private readonly global::UnityEngine.Vector3[] lookPivotPosition;

			private readonly global::UnityEngine.Vector3[] lookPivotForward;

			private readonly global::UnityEngine.Vector3[] neckPivotPosition;

			private readonly global::UnityEngine.Vector3[] neckPivotForward;

			private readonly float[] targetingWeight;

			private readonly LookState[] lookState;

			private readonly global::UnityEngine.Vector3[] lastKnownTargetPosition;

			private readonly global::UnityEngine.Vector3[] currentLookPosition;

			private readonly global::UnityEngine.Vector3[] currentVelocity;

			private readonly float[] timeRemaining;

			private readonly bool[] isAccelerating;

			private readonly bool[] isTargetLost;

			private readonly bool[] shouldReportNewPosition;

			public LookAtManagedJob(global::System.Collections.Generic.List<global::FUnit.LookAtController> controllers)
			{
				int count = controllers.Count;
				startTargettingDelay = new float[count];
				stopTargettingDelay = new float[count];
				startThreshold = new float[count];
				startThresholdSquared = new float[count];
				stopThreshold = new float[count];
				stopThresholdSquared = new float[count];
				maxSpeed = new float[count];
				maxSpeedSquared = new float[count];
				stepAcceleration = new float[count];
				stepDamping = new float[count];
				targetLostBehindThreshold = new float[count];
				lookTargetPosition = new global::UnityEngine.Vector3[count];
				lookPivotPosition = new global::UnityEngine.Vector3[count];
				lookPivotForward = new global::UnityEngine.Vector3[count];
				neckPivotPosition = new global::UnityEngine.Vector3[count];
				neckPivotForward = new global::UnityEngine.Vector3[count];
				targetingWeight = new float[count];
				lookState = new LookState[count];
				lastKnownTargetPosition = new global::UnityEngine.Vector3[count];
				currentLookPosition = new global::UnityEngine.Vector3[count];
				currentVelocity = new global::UnityEngine.Vector3[count];
				timeRemaining = new float[count];
				isAccelerating = new bool[count];
				isTargetLost = new bool[count];
				shouldReportNewPosition = new bool[count];
				iterationCount = 0;
				if (count < 1)
				{
					return;
				}
				int num = 0;
				long num2 = 0L;
				int num3 = -32;
				while (true)
				{
					LookAtController lookAtController = controllers[num];
					startTargettingDelay[(nint)num2] = lookAtController.startTargettingDelay;
					stopTargettingDelay[(nint)num2] = lookAtController.stopTargettingDelay;
					float num4 = (startThreshold[(nint)num2] = lookAtController.startThreshold);
					startThresholdSquared[(nint)num2] = num4 * num4;
					float num5 = (stopThreshold[(nint)num2] = lookAtController.stopThreshold);
					stopThresholdSquared[(nint)num2] = num5 * num5;
					float num6 = (maxSpeed[(nint)num2] = lookAtController.maxSpeed);
					maxSpeedSquared[(nint)num2] = num6;
					stepAcceleration[(nint)num2] = lookAtController.acceleration * (1f / 120f);
					stepDamping[(nint)num2] = (1f - lookAtController.damping) * (1f / 120f);
					targetLostBehindThreshold[(nint)num2] = lookAtController.targetLostBehindThreshold;
					lookState[(nint)num2] = LookState.Idle;
					global::UnityEngine.Transform lookPivot = lookAtController.LookPivot;
					global::UnityEngine.Vector3[] array = currentLookPosition;
					global::UnityEngine.Vector3 position = lookPivot.position;
					global::UnityEngine.Vector3 forward = lookPivot.forward;
					array[(nint)num2] = new global::UnityEngine.Vector3
					{
						x = position.x + forward.x * 2.5f,
						y = position.y + forward.y * 2.5f,
						z = position.z + forward.z * 2.5f
					};
					global::UnityEngine.Vector3[] array2 = currentLookPosition;
					if ((uint)num2 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Vector3[] array3 = lastKnownTargetPosition;
					if ((uint)num2 >= (uint)array3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array3[(nint)num2] = array2[(nint)num2];
					global::UnityEngine.Vector3[] array4 = currentVelocity;
					if ((uint)num2 >= (uint)array4.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array4[(nint)num2] = global::UnityEngine.Vector3.zero;
					timeRemaining[(nint)num2] = lookAtController.startTargettingDelay;
					bool[] array5 = isAccelerating;
					if ((uint)num2 >= (uint)array5.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array5[(nint)(num3 + 32L)] = false;
					bool[] array6 = isTargetLost;
					if ((uint)num2 >= (uint)array6.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array6[(nint)(num3 + 32L)] = false;
					bool[] array7 = shouldReportNewPosition;
					if ((uint)num2 >= (uint)array7.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array7[(nint)(num3 + 32L)] = false;
					if ((uint)count == num2 + 1L)
					{
						break;
					}
					num++;
					num2++;
					num3++;
				}
			}

			public static int ComputeIterationCount(float frameDeltaTime)
			{
				int num;
				if ((float)global::System.Math.Ceiling(frameDeltaTime / (1f / 120f)) == float.PositiveInfinity)
				{
					num = int.MinValue;
				}
				else
				{
					float num2 = (float)global::System.Math.Ceiling(frameDeltaTime / (1f / 120f));
					num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				int num3;
				if (num < 5)
				{
					if ((float)global::System.Math.Ceiling(frameDeltaTime / (1f / 120f)) == float.PositiveInfinity)
					{
						num3 = int.MinValue;
					}
					else
					{
						float num4 = (float)global::System.Math.Ceiling(frameDeltaTime / (1f / 120f));
						num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
					}
				}
				else
				{
					num3 = 5;
				}
				int result;
				if (num3 > 1)
				{
					int num5;
					if ((float)global::System.Math.Ceiling(frameDeltaTime / (1f / 120f)) == float.PositiveInfinity)
					{
						num5 = int.MinValue;
					}
					else
					{
						float num6 = (float)global::System.Math.Ceiling(frameDeltaTime / (1f / 120f));
						num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
					}
					if (num5 < 5)
					{
						if ((float)global::System.Math.Ceiling(frameDeltaTime / (1f / 120f)) == float.PositiveInfinity)
						{
							result = int.MinValue;
						}
						else
						{
							float num7 = (float)global::System.Math.Ceiling(frameDeltaTime / (1f / 120f));
							result = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
						}
					}
					else
					{
						result = 5;
					}
				}
				else
				{
					result = 1;
				}
				return result;
			}

			public readonly void UpdatePerFrameData(global::System.Collections.Generic.List<global::FUnit.LookAtController> controllers)
			{
				int count = controllers.Count;
				if (count < 1)
				{
					return;
				}
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					LookAtController lookAtController = controllers[num];
					lookTargetPosition[(nint)num2] = lookAtController.ComputeLookAtTargetPosition();
					global::UnityEngine.Transform lookPivot = lookAtController.LookPivot;
					lookPivotPosition[(nint)num2] = lookPivot.position;
					lookPivotForward[(nint)num2] = lookPivot.forward;
					global::UnityEngine.Transform neckPivot = lookAtController.NeckPivot;
					neckPivotPosition[(nint)num2] = neckPivot.position;
					neckPivotForward[(nint)num2] = neckPivot.forward;
					targetingWeight[(nint)num2] = lookAtController.targettingWeight;
					if ((long)(uint)count * 12L == num2 * 12L + 12L)
					{
						break;
					}
					num++;
					num2++;
				}
			}

			public readonly void Execute()
			{
				if (iterationCount < 1)
				{
					return;
				}
				int num = startTargettingDelay.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					long num4 = 0L;
					int num5 = -32;
					while (true)
					{
						global::UnityEngine.Vector3[] array = lastKnownTargetPosition;
						if ((uint)num2 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						bool[] array2 = isTargetLost;
						if (array2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						(global::UnityEngine.Vector3, bool) tuple = ComputeLastKnownTargetPosition(num3);
						array[(nint)num4] = tuple.Item1;
						if ((uint)num2 >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array2[(nint)(num5 + 32L)] = tuple.Item2;
						if ((long)(uint)num * 12L == num4 * 12L + 12L)
						{
							break;
						}
						num2++;
						num3++;
						num4++;
						num5++;
					}
					if (num >= 1)
					{
						bool[] array3 = shouldReportNewPosition;
						int num6 = array3.Length;
						long num7 = 0L;
						int num8 = -32;
						while (true)
						{
							if ((uint)num7 >= (uint)num6)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array3[(nint)(num8 + 32L)] = false;
							if ((uint)num == num7 + 1L)
							{
								break;
							}
							num7++;
							num8++;
						}
					}
				}
				int num9 = iterationCount;
				if (num9 < 1)
				{
					return;
				}
				int num10 = 0;
				while (true)
				{
					if (num >= 1)
					{
						int num11 = 0;
						long num12 = 0L;
						int num13 = -32;
						while (true)
						{
							float projectedDistanceToTargetSquared = GetProjectedDistanceToTargetSquared(num11);
							if (lookState[(nint)num12] == LookState.Targeting)
							{
								UpdateTargeting(num11, projectedDistanceToTargetSquared);
							}
							else
							{
								UpdateIdle(num11, projectedDistanceToTargetSquared);
							}
							global::UnityEngine.Vector3[] array4 = currentVelocity;
							array4[(nint)num12] = UpdateVelocity(num11, array4[(nint)num12]);
							bool[] array5 = isAccelerating;
							if ((uint)num12 >= (uint)array5.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.Vector3[] array6 = currentVelocity;
							if ((uint)num12 >= (uint)array6.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							bool flag = array5[(nint)(num13 + 32L)];
							float x = array6[(nint)num12].x;
							float y = array6[(nint)num12].y;
							float z = array6[(nint)num12].z;
							if (!flag || x * x + y * y + z * z > 9.999999E-09f)
							{
								global::UnityEngine.Vector3[] array7 = currentLookPosition;
								if ((uint)num12 >= (uint)array7.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								global::UnityEngine.Vector3[] array8 = lookPivotPosition;
								if ((uint)num12 >= (uint)array8.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								float x2 = array7[(nint)num12].x;
								float y2 = array7[(nint)num12].y;
								float z2 = array7[(nint)num12].z;
								array7[(nint)num12] = MaintainMinimumDistanceOfOne(array8[(nint)num12], new global::UnityEngine.Vector3
								{
									x = x2 + x * (1f / 120f),
									y = y2 + y * (1f / 120f),
									z = z2 + z * (1f / 120f)
								});
								bool[] array9 = shouldReportNewPosition;
								if ((uint)num12 >= (uint)array9.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								array9[(nint)(num13 + 32L)] = true;
							}
							if ((long)(uint)num * 12L == num12 * 12L + 12L)
							{
								break;
							}
							num11++;
							num12++;
							num13++;
						}
						num9 = iterationCount;
					}
					if (num10 + 1 >= num9)
					{
						break;
					}
					num10++;
				}
				static global::UnityEngine.Vector3 MaintainMinimumDistanceOfOne(global::UnityEngine.Vector3 origin, global::UnityEngine.Vector3 target)
				{
					float z3;
					float y4;
					float x4;
					if (!((target.z - origin.z) * (target.z - origin.z) + ((target.x - origin.x) * (target.x - origin.x) + (target.y - origin.y) * (target.y - origin.y)) > 1.0000001E-06f))
					{
						float x3 = target.x;
						float y3 = target.y;
						z3 = target.z;
						y4 = y3;
						x4 = x3;
					}
					else if (!((target.z - origin.z) * (target.z - origin.z) + ((target.x - origin.x) * (target.x - origin.x) + (target.y - origin.y) * (target.y - origin.y)) < 1f))
					{
						float x5 = target.x;
						float y5 = target.y;
						z3 = target.z;
						y4 = y5;
						x4 = x5;
					}
					else
					{
						float num14 = origin.x + (target.x - origin.x) * (1f / (float)global::System.Math.Sqrt((target.z - origin.z) * (target.z - origin.z) + ((target.x - origin.x) * (target.x - origin.x) + (target.y - origin.y) * (target.y - origin.y))));
						float num15 = origin.y + (target.y - origin.y) * (1f / (float)global::System.Math.Sqrt((target.z - origin.z) * (target.z - origin.z) + ((target.x - origin.x) * (target.x - origin.x) + (target.y - origin.y) * (target.y - origin.y))));
						z3 = origin.z + (target.z - origin.z) * (1f / (float)global::System.Math.Sqrt((target.z - origin.z) * (target.z - origin.z) + ((target.x - origin.x) * (target.x - origin.x) + (target.y - origin.y) * (target.y - origin.y))));
						y4 = num15;
						x4 = num14;
					}
					return new global::UnityEngine.Vector3
					{
						x = x4,
						y = y4,
						z = z3
					};
				}
			}

			public readonly void Complete(global::System.Collections.Generic.List<global::FUnit.LookAtController> controllers)
			{
				int count = controllers.Count;
				if (count < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = -32;
				int num3 = 0;
				while (true)
				{
					bool[] array = shouldReportNewPosition;
					if ((uint)num >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array[(nint)(num2 + 32L)])
					{
						LookAtController lookAtController = controllers[num3];
						global::UnityEngine.Vector3[] array2 = currentLookPosition;
						if ((uint)num >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Vector3[] array3 = lastKnownTargetPosition;
						if ((uint)num >= (uint)array3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (lookAtController is null)
						{
							throw new global::System.NullReferenceException();
						}
						lookAtController.ReportNewPositions(array2[(nint)num], array3[(nint)num]);
					}
					if ((uint)count == num + 1L)
					{
						break;
					}
					num++;
					num2++;
					num3++;
				}
			}

			private readonly (global::UnityEngine.Vector3, bool) ComputeLastKnownTargetPosition(int index)
			{
				global::UnityEngine.Vector3[] array = lookTargetPosition;
				if ((uint)index >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector3[] array2 = neckPivotPosition;
				if ((uint)index >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = array[index].x;
				float y = array[index].y;
				float z = array[index].z;
				float x2 = array2[index].x;
				float y2 = array2[index].y;
				float z2 = array2[index].z;
				float num3;
				float num4;
				float num5;
				if ((float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))) > 1E-05f)
				{
					float num = (z - z2) / (float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)));
					float num2 = (x - x2) / (float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)));
					num3 = (y - y2) / (float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)));
					num4 = num2;
					num5 = num;
				}
				else
				{
					num4 = global::UnityEngine.Vector3.zero.x;
					num3 = global::UnityEngine.Vector3.zero.y;
					num5 = global::UnityEngine.Vector3.zero.z;
				}
				global::UnityEngine.Vector3[] array3 = neckPivotForward;
				if ((uint)index >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float[] array4 = targetLostBehindThreshold;
				if ((uint)index >= (uint)array4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x3 = array3[index].x;
				float y3 = array3[index].y;
				bool item;
				if (num5 * array3[index].z + (num4 * x3 + num3 * y3) < array4[index])
				{
					global::UnityEngine.Vector3[] array5 = lastKnownTargetPosition;
					if ((uint)index >= (uint)array5.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Vector3[] array6 = lookPivotPosition;
					if ((uint)index >= (uint)array6.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					x = array5[index].x;
					y = array6[index].y;
					z = array5[index].z;
					item = true;
				}
				else
				{
					item = false;
				}
				(global::UnityEngine.Vector3, bool) result = default;
				result = (new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				}, item);
				return result;
			}

			private readonly float GetProjectedDistanceToTargetSquared(int index)
			{
				global::UnityEngine.Vector3[] array = lastKnownTargetPosition;
				if ((uint)index >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector3[] array2 = currentLookPosition;
				if ((uint)index >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector3[] array3 = lookPivotForward;
				if ((uint)index >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = array[index].x;
				float y = array[index].y;
				float z = array[index].z;
				float x2 = array2[index].x;
				float y2 = array2[index].y;
				float z2 = array2[index].z;
				float x3 = array3[index].x;
				float y3 = array3[index].y;
				float z3 = array3[index].z;
				return (z - z2 - z3 * ((x - x2) * x3 + (y - y2) * y3 + (z - z2) * z3)) * (z - z2 - z3 * ((x - x2) * x3 + (y - y2) * y3 + (z - z2) * z3)) + ((x - x2 - x3 * ((x - x2) * x3 + (y - y2) * y3 + (z - z2) * z3)) * (x - x2 - x3 * ((x - x2) * x3 + (y - y2) * y3 + (z - z2) * z3)) + (y - y2 - y3 * ((x - x2) * x3 + (y - y2) * y3 + (z - z2) * z3)) * (y - y2 - y3 * ((x - x2) * x3 + (y - y2) * y3 + (z - z2) * z3)));
			}

			private readonly void UpdateIdle(int index, float distanceToTargetSquared)
			{
				float num = startThresholdSquared[index];
				float[] array = timeRemaining;
				float num2;
				if (num < distanceToTargetSquared)
				{
					num2 = array[index] + -1f / 120f;
				}
				else
				{
					float[] array2 = startTargettingDelay;
					int num3 = array2.Length;
					num2 = array2[index];
				}
				array[index] = num2;
				if (num < distanceToTargetSquared && num2 <= 0f)
				{
					isAccelerating[index] = true;
					array[index] = stopTargettingDelay[index];
					lookState[index] = LookState.Targeting;
				}
			}

			private readonly void UpdateTargeting(int index, float distanceToTargetSquared)
			{
				global::UnityEngine.Vector3[] array = currentVelocity;
				if ((uint)index >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				bool[] array2 = isAccelerating;
				if ((uint)index >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float x = array[index].x;
				float y = array[index].y;
				float z = array[index].z;
				bool flag = array2[index];
				float[] array3 = targetingWeight;
				if ((uint)index >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float[] array4 = maxSpeedSquared;
				if ((uint)index >= (uint)array4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float[] array5 = stopThresholdSquared;
				if ((uint)index >= (uint)array5.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float num = array3[index];
				float num2 = array4[index];
				float num3 = array5[index];
				float[] array6 = timeRemaining;
				if (!flag || num <= 0.001f || x * x + y * y + z * z >= num2 || num3 >= distanceToTargetSquared)
				{
					int num4 = array6.Length;
					float num5 = array6[index];
					array6[index] = num5 + -1f / 120f;
					if (!flag | (num <= 0.001f) | (x * x + y * y + z * z >= num2) | (num3 >= distanceToTargetSquared))
					{
						array2[index] = false;
						if (num5 + -1f / 120f <= 0f)
						{
							array6[index] = startTargettingDelay[index];
							lookState[index] = LookState.Idle;
						}
					}
				}
				else
				{
					float[] array7 = stopTargettingDelay;
					if ((uint)index >= (uint)array7.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)index >= (uint)array6.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array6[index] = array7[index];
				}
			}

			private readonly global::UnityEngine.Vector3 UpdateVelocity(int index, global::UnityEngine.Vector3 velocity)
			{
				float num;
				float num2;
				float num3;
				if (!isAccelerating[index])
				{
					float z = velocity.z;
					float x = velocity.x;
					num = velocity.y;
					num2 = x;
					num3 = z;
				}
				else
				{
					global::UnityEngine.Vector3[] array = lastKnownTargetPosition;
					if ((uint)index >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Vector3[] array2 = currentLookPosition;
					if ((uint)index >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x2 = array[index].x;
					float y = array[index].y;
					float z2 = array[index].z;
					float x3 = array2[index].x;
					float y2 = array2[index].y;
					float z3 = array2[index].z;
					float num6;
					float num7;
					float num8;
					if ((float)global::System.Math.Sqrt((z2 - z3) * (z2 - z3) + ((x2 - x3) * (x2 - x3) + (y - y2) * (y - y2))) > 1E-05f)
					{
						float num4 = (z2 - z3) / (float)global::System.Math.Sqrt((z2 - z3) * (z2 - z3) + ((x2 - x3) * (x2 - x3) + (y - y2) * (y - y2)));
						float num5 = (x2 - x3) / (float)global::System.Math.Sqrt((z2 - z3) * (z2 - z3) + ((x2 - x3) * (x2 - x3) + (y - y2) * (y - y2)));
						num6 = (y - y2) / (float)global::System.Math.Sqrt((z2 - z3) * (z2 - z3) + ((x2 - x3) * (x2 - x3) + (y - y2) * (y - y2)));
						num7 = num5;
						num8 = num4;
					}
					else
					{
						num7 = global::UnityEngine.Vector3.zero.x;
						num6 = global::UnityEngine.Vector3.zero.y;
						num8 = global::UnityEngine.Vector3.zero.z;
					}
					float[] array3 = stepAcceleration;
					if ((uint)index >= (uint)array3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float[] array4 = maxSpeedSquared;
					if ((uint)index >= (uint)array4.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float num9 = array3[index];
					float num10 = array4[index];
					if (!((velocity.z + num8 * num9) * (velocity.z + num8 * num9) + ((velocity.x + num7 * num9) * (velocity.x + num7 * num9) + (velocity.y + num6 * num9) * (velocity.y + num6 * num9)) > num10))
					{
						float num11 = velocity.z + num8 * num9;
						float num12 = velocity.x + num7 * num9;
						num = velocity.y + num6 * num9;
						num2 = num12;
						num3 = num11;
					}
					else
					{
						float num13 = maxSpeed[index];
						float num14 = (velocity.z + num8 * num9) * (num13 / (float)global::System.Math.Sqrt((velocity.z + num8 * num9) * (velocity.z + num8 * num9) + ((velocity.x + num7 * num9) * (velocity.x + num7 * num9) + (velocity.y + num6 * num9) * (velocity.y + num6 * num9))));
						float num15 = (velocity.x + num7 * num9) * (num13 / (float)global::System.Math.Sqrt((velocity.z + num8 * num9) * (velocity.z + num8 * num9) + ((velocity.x + num7 * num9) * (velocity.x + num7 * num9) + (velocity.y + num6 * num9) * (velocity.y + num6 * num9))));
						num = (velocity.y + num6 * num9) * (num13 / (float)global::System.Math.Sqrt((velocity.z + num8 * num9) * (velocity.z + num8 * num9) + ((velocity.x + num7 * num9) * (velocity.x + num7 * num9) + (velocity.y + num6 * num9) * (velocity.y + num6 * num9))));
						num2 = num15;
						num3 = num14;
					}
				}
				float[] array5 = stepDamping;
				if ((uint)index >= (uint)array5.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				bool[] array6 = isAccelerating;
				if ((uint)index >= (uint)array6.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float num16 = array5[index];
				bool flag = array6[index];
				return (!((num3 - num3 * num16) * (num3 - num3 * num16) + ((num2 - num2 * num16) * (num2 - num2 * num16) + (num - num * num16) * (num - num * num16)) <= 0.0001f) || flag) ? new global::UnityEngine.Vector3
				{
					x = num2 - num2 * num16,
					y = num - num * num16,
					z = num3 - num3 * num16
				} : default(global::UnityEngine.Vector3);
			}
		}

		private readonly global::System.Collections.Generic.List<global::FUnit.LookAtController> controllers = new global::System.Collections.Generic.List<global::FUnit.LookAtController>(16);

		private readonly global::System.Collections.Generic.List<global::FUnit.EyeLookNew> eyeLooks = new global::System.Collections.Generic.List<global::FUnit.EyeLookNew>(16);

		private bool needToRereadControllerData;

		private LookAtManagedJob lookAtJob;

		public static LookAtControllerJobManager Instance { get; } = new LookAtControllerJobManager();

		public void RereadControllerData()
		{
			needToRereadControllerData = true;
		}

		public void RegisterLookAtController(LookAtController lookAtController)
		{
			if (!(lookAtController == null))
			{
				LookAtControllerJobExecutor.InitializeSceneJobExecutor(this);
				if (!controllers.Contains(lookAtController))
				{
					controllers.Add(lookAtController);
					needToRereadControllerData = true;
				}
			}
		}

		public void UnregisterLookAtController(LookAtController lookAtController)
		{
			global::System.Collections.Generic.List<global::FUnit.LookAtController> list = controllers;
			int count = list.Count;
			bool flag = list.Remove(lookAtController);
			if (count != controllers.Count)
			{
				needToRereadControllerData = true;
			}
		}

		public void StartExecution(float deltaTime)
		{
			if (needToRereadControllerData)
			{
				needToRereadControllerData = false;
				RereadControllers();
			}
			if (controllers.Count != 0)
			{
				int iterationCount = LookAtManagedJob.ComputeIterationCount(deltaTime);
				lookAtJob.iterationCount = iterationCount;
				global::System.Collections.Generic.List<global::FUnit.LookAtController> list = controllers;
				lookAtJob.UpdatePerFrameData(list);
				lookAtJob.Execute();
			}
		}

		public void Complete()
		{
			global::System.Collections.Generic.List<global::FUnit.LookAtController> list = controllers;
			lookAtJob.Complete(list);
			EyeLookNew.ApplyMany(eyeLooks);
		}

		public void Execute(float deltaTime)
		{
			StartExecution(deltaTime);
			global::System.Collections.Generic.List<global::FUnit.LookAtController> list = controllers;
			lookAtJob.Complete(list);
			EyeLookNew.ApplyMany(eyeLooks);
		}

		private LookAtControllerJobManager()
		{
		}

		private void RereadControllers()
		{
			global::System.Collections.Generic.List<global::FUnit.LookAtController> list = controllers;
			int count = list.Count;
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					LookAtController lookAtController = list[num];
					if (lookAtController.NeckPivot == null)
					{
						lookAtController.NeckPivot = lookAtController.LookPivot;
					}
					if (count == num + 1)
					{
						break;
					}
					list = controllers;
					num++;
				}
			}
			global::System.Collections.Generic.List<global::FUnit.EyeLookNew> list2 = eyeLooks;
			int count2 = list2.Count;
			list2.Clear();
			foreach (LookAtController controller in controllers)
			{
				EyeLookNew eyeLookController = controller.EyeLookController;
				if (eyeLookController != null && !eyeLooks.Contains(eyeLookController))
				{
					eyeLookController.updateAutomatically = false;
					eyeLooks.Add(eyeLookController);
				}
			}
			global::System.Collections.Generic.List<global::FUnit.LookAtController> list3 = controllers;
			LookAtManagedJob lookAtManagedJob = default;
			lookAtJob = new LookAtManagedJob(list3);
		}

		[global::System.Diagnostics.ConditionalAttribute("ENABLE_PROFILING")]
		private static void BeginProfileSample(string name)
		{
		}

		[global::System.Diagnostics.ConditionalAttribute("ENABLE_PROFILING")]
		private static void EndProfileSample()
		{
		}
	}
}
