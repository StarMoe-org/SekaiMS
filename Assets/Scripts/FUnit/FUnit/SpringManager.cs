using System;
using System.Collections.Generic;
using FUnit.GameObjectExtensions;
using FUnit.SpringBoneJobs;
using UnityEngine;

namespace FUnit
{
	public class SpringManager : global::UnityEngine.MonoBehaviour
	{
		public enum TimeStepMethod
		{
			[global::UnityEngine.TooltipAttribute("平均化された間隔を使う。averageTimeStepWeightが有効になります")]
			Average,
			[global::UnityEngine.TooltipAttribute("Time.deltaTimeを使う")]
			DeltaTime,
			[global::UnityEngine.TooltipAttribute("Time.fixedDeltaTimeを使う")]
			FixedDeltaTime,
			[global::UnityEngine.TooltipAttribute("Application.targetFrameRateを使う")]
			TargetFrameRate,
			[global::UnityEngine.TooltipAttribute("固定の間隔を使う")]
			FixedFrameRate
		}

		internal readonly struct BoneWithDepth
		{
			public readonly SpringBone bone;

			public readonly int depth;

			public BoneWithDepth(SpringBone bone)
			{
				this.bone = bone;
				depth = bone.transform.GetTransformDepth();
			}

			public override string ToString()
			{
				return $"Depth: {depth}  Bone: {bone}";
			}
		}

		private const float RatioThreshold = 0.0001f;

		private const float BaseFrameRate = 60f;

		private const int MaxDynamicIterationCount = 8;

		[global::UnityEngine.TooltipAttribute("重力方向。(0, -1, 0)は真下。")]
		public global::UnityEngine.Vector3 gravityDirection;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.TooltipAttribute("モーションとダイナミクスの割合")]
		public float dynamicsRatio;

		[global::UnityEngine.TooltipAttribute("アニメーションでキャラ全体の移動値が主に入るボーンを指定してください。例：Hips等")]
		public global::UnityEngine.Transform rootBone;

		[global::UnityEngine.TooltipAttribute("キャラクターが1フレームでこの距離を超えたらその移動値の影響を与えない")]
		public float rootMoveThreshold = 2f;

		[global::UnityEngine.TooltipAttribute("ダイナミクスの間隔の計算方法を決めます")]
		[global::UnityEngine.HeaderAttribute("Updates")]
		public TimeStepMethod timeStepMethod;

		[global::UnityEngine.RangeAttribute(1f, 10f)]
		public int updateIterationCount = 1;

		public bool dynamicIterationCount = true;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.TooltipAttribute("Time Step MethodがAverageの場合、\n新しいdeltaTimeを優先するウェイト")]
		public float averageTimeStepWeight = 0.2f;

		[global::UnityEngine.TooltipAttribute("Time Step MethodがFixedFrameRate\nの場合使われるフレームレート")]
		public int fixedFrameRate = 60;

		[global::UnityEngine.TooltipAttribute("スピード\ndeltaTimeに掛け算される値")]
		public float speed = 1f;

		[global::UnityEngine.TooltipAttribute("自動更新を行う")]
		public bool automaticUpdates = true;

		[global::UnityEngine.TooltipAttribute("ダイナミクスを一時停止")]
		public bool isPaused;

		[global::UnityEngine.TooltipAttribute("移動値に掛け算される値")]
		public global::UnityEngine.Vector3 rootPositionMovementMultiplier;

		[global::UnityEngine.HeaderAttribute("Modifiers")]
		public bool enableDampingMultiplier;

		[global::UnityEngine.TooltipAttribute("全ボーンに対するダンピングの係数")]
		public float dampingMultiplier;

		public bool enableStrengthMultiplier;

		[global::UnityEngine.TooltipAttribute("全ボーンに対する戻る力の係数")]
		public float strengthMultiplier;

		public bool enableGravityMultiplier;

		[global::UnityEngine.TooltipAttribute("全ボーンに対する戻る重力の係数")]
		public float gravityMultiplier;

		[global::UnityEngine.HeaderAttribute("Bones")]
		public SpringBone[] springBones;

		private float lastAverageTimeStep;

		private float lastTimeStep;

		private int actualIterationCount;

		private bool hasRootBone;

		private global::UnityEngine.Vector3 previousRootPosition;

		private global::UnityEngine.Quaternion previousRootRotation;

		private global::FUnit.SpringBoneJobs.SpringManagerJobData jobData;

		private int resetBoneIterationCount;

		private float resetBoneIterationDeltaTime;

		private SpringCollider[] springColliders;

		private global::UnityEngine.Vector3 rootPositionMovement;

		private global::UnityEngine.Quaternion rootRotationMovement;

		public global::FUnit.SpringBoneJobs.SpringManagerJobData JobData => jobData;

		public global::UnityEngine.Vector3 RootPositionMovement => rootPositionMovement;

		public global::UnityEngine.Quaternion RootRotationMovement => rootRotationMovement;

		public bool RemoveRootPositionMovementOneFrame { get; set; }

		public bool RemoveRootPositionYMovementOneFrame { get; set; }

		public float ActiveDampingMultiplier
		{
			get
			{
				if (enableDampingMultiplier)
				{
					return dampingMultiplier;
				}
				return 1f;
			}
		}

		public float ActiveStrengthMultiplier
		{
			get
			{
				if (enableStrengthMultiplier)
				{
					return strengthMultiplier;
				}
				return 1f;
			}
		}

		public float ActiveGravityMultiplier
		{
			get
			{
				if (enableGravityMultiplier)
				{
					return gravityMultiplier;
				}
				return 1f;
			}
		}

		public bool ShouldResetToAnimationThisFrame { get; private set; }

		public int ResetBoneIterationCount => resetBoneIterationCount;

		public float ResetBoneIterationDeltaTime => resetBoneIterationDeltaTime;

		public float OverrideTimestepThisFrame { get; set; }

		public void ResetToAnimationThisFrame(int iterationCount, float deltaTime = 1f / 60f)
		{
			resetBoneIterationCount = iterationCount;
			ShouldResetToAnimationThisFrame = true;
			RemoveRootPositionMovementOneFrame = true;
			resetBoneIterationDeltaTime = deltaTime;
		}

		public void ClearResetToAnimationThisFrame()
		{
			ShouldResetToAnimationThisFrame = false;
		}

		public void ClearOverrideTimestepThisFrame()
		{
			OverrideTimestepThisFrame = -1f;
		}

		public void Initialize()
		{
			lastAverageTimeStep = 1f / 60f;
			lastTimeStep = 1f / 60f;
			if (hasRootBone = rootBone != null)
			{
				global::UnityEngine.Vector3 position = rootBone.position;
				global::UnityEngine.Transform transform = rootBone;
				previousRootPosition = position;
				previousRootRotation = transform.rotation;
			}
			resetBoneIterationCount = 5;
			resetBoneIterationDeltaTime = 0.04f;
			InitializeBones();
			InitializeColliders();
			InitializeJobData();
		}

		private void InitializeBones()
		{
			FindSpringBones(includeInactive: true);
			SpringBone[] array = springBones;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].InitializeBone(this);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void InitializeColliders()
		{
			springColliders = GetComponentsInChildren<SpringCollider>(includeInactive: true);
			SpringCollider[] array = springColliders;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].Manager = this;
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void InitializeJobData()
		{
			jobData?.DisposeJobs();
			jobData = new global::FUnit.SpringBoneJobs.SpringManagerJobData(this);
			if (global::FUnit.SpringBoneJobs.SpringBoneJobManager.TryGetInstance(out var managerInstance))
			{
				managerInstance.RegisterSpringManager(this);
			}
		}

		public void RecordRootMovement()
		{
			global::UnityEngine.Transform transform = ((!hasRootBone) ? base.transform : rootBone);
			global::UnityEngine.Vector3 position = transform.position;
			float x = previousRootPosition.x;
			float y = previousRootPosition.y;
			float z = previousRootPosition.z;
			bool flag = RemoveRootPositionMovementOneFrame;
			previousRootPosition = position;
			rootPositionMovement = new global::UnityEngine.Vector3
			{
				x = position.x - x,
				y = position.y - y,
				z = position.z - z
			};
			float num2;
			if (!flag && !ShouldResetToAnimationThisFrame)
			{
				float num = rootMoveThreshold;
				if (!((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y) + (position.z - z) * (position.z - z) >= num * num))
				{
					if (!RemoveRootPositionYMovementOneFrame)
					{
						num2 = position.y - y;
					}
					else
					{
						SpringBone[] array = springBones;
						if (array.Length >= 1)
						{
							long num3 = 0L;
							int num4 = 0;
							while (true)
							{
								SpringBone springBone = array[(nint)num3];
								float y2 = springBone.tailPos.y;
								float y3 = springBone.prevTailPos.y;
								springBone.tailPos.y = position.y - y + y2;
								springBone.prevTailPos.y = position.y - y + y3;
								if (num4 + 1 >= array.Length)
								{
									break;
								}
								num3 = (uint)(num4 + 1);
								num4++;
							}
						}
						global::FUnit.SpringBoneJobs.SpringManagerJobData springManagerJobData = jobData;
						rootPositionMovement.y = 0f;
						if (springManagerJobData != null)
						{
							springManagerJobData.needToRereadTailPositions = true;
						}
						RemoveRootPositionYMovementOneFrame = false;
						num2 = 0f;
					}
					goto IL_05d7;
				}
			}
			SpringBone[] array2 = springBones;
			if (array2.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					SpringBone springBone2 = array2[(nint)num5];
					float x2 = springBone2.tailPos.x;
					float y4 = springBone2.tailPos.y;
					float z2 = springBone2.tailPos.z;
					float x3 = springBone2.prevTailPos.x;
					float y5 = springBone2.prevTailPos.y;
					float z3 = springBone2.prevTailPos.z;
					springBone2.tailPos.x = position.x - x + x2;
					springBone2.tailPos.y = position.y - y + y4;
					springBone2.tailPos.z = position.z - z + z2;
					springBone2.prevTailPos.x = position.x - x + x3;
					springBone2.prevTailPos.y = position.y - y + y5;
					springBone2.prevTailPos.z = position.z - z + z3;
					if (num6 + 1 >= array2.Length)
					{
						break;
					}
					num5 = (uint)(num6 + 1);
					num6++;
				}
			}
			global::FUnit.SpringBoneJobs.SpringManagerJobData springManagerJobData2 = jobData;
			rootPositionMovement = default;
			if (springManagerJobData2 != null)
			{
				springManagerJobData2.needToRereadTailPositions = true;
			}
			RemoveRootPositionMovementOneFrame = false;
			num2 = 0f;
			IL_05d7:
			float x4 = rootPositionMovementMultiplier.x;
			float y6 = rootPositionMovementMultiplier.y;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			if (global::System.Math.Abs(x4 + -1f) > epsilon || global::System.Math.Abs(y6 + -1f) > epsilon || global::System.Math.Abs(rootPositionMovementMultiplier.z + -1f) > epsilon)
			{
				SpringBone[] array3 = springBones;
				if (array3.Length >= 1)
				{
					float z4 = rootPositionMovementMultiplier.z;
					float x5 = rootPositionMovement.x;
					float z5 = rootPositionMovement.z;
					long num7 = 0L;
					int num8 = 0;
					while (true)
					{
						SpringBone springBone3 = array3[(nint)num7];
						float x6 = springBone3.tailPos.x;
						float y7 = springBone3.tailPos.y;
						float z6 = springBone3.tailPos.z;
						float x7 = springBone3.prevTailPos.x;
						springBone3.tailPos.x = (1f - x4) * x5 + x6;
						springBone3.tailPos.y = num2 * (1f - y6) + y7;
						float y8 = springBone3.prevTailPos.y;
						float z7 = springBone3.prevTailPos.z;
						springBone3.tailPos.z = z5 * (1f - z4) + z6;
						springBone3.prevTailPos = new global::UnityEngine.Vector3
						{
							x = (1f - x4) * x5 + x7,
							y = num2 * (1f - y6) + y8,
							z = z5 * (1f - z4) + z7
						};
						if (num8 + 1 >= array3.Length)
						{
							break;
						}
						num7 = (uint)(num8 + 1);
						num8++;
					}
				}
				float x8 = rootPositionMovement.x;
				float y9 = rootPositionMovement.y;
				float x9 = rootPositionMovementMultiplier.x;
				float y10 = rootPositionMovementMultiplier.y;
				float z8 = rootPositionMovement.z;
				float z9 = rootPositionMovementMultiplier.z;
				global::FUnit.SpringBoneJobs.SpringManagerJobData springManagerJobData3 = jobData;
				rootPositionMovement = new global::UnityEngine.Vector3
				{
					x = x8 * x9,
					y = y9 * y10,
					z = z8 * z9
				};
				if (springManagerJobData3 != null)
				{
					springManagerJobData3.needToRereadTailPositions = true;
				}
			}
			global::UnityEngine.Quaternion rotation = transform.rotation;
			float x10 = previousRootRotation.x;
			float y11 = previousRootRotation.y;
			float z10 = previousRootRotation.z;
			float w = previousRootRotation.w;
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Inverse(rotation);
			previousRootRotation.x = rotation.x;
			previousRootRotation.y = rotation.y;
			rootRotationMovement = new global::UnityEngine.Quaternion
			{
				x = y11 * quaternion.z + (w * quaternion.x + x10 * quaternion.w) - z10 * quaternion.y,
				y = z10 * quaternion.x + (w * quaternion.y + y11 * quaternion.w) - x10 * quaternion.z,
				z = x10 * quaternion.y + (w * quaternion.z + z10 * quaternion.w) - y11 * quaternion.x,
				w = w * quaternion.w - x10 * quaternion.x - y11 * quaternion.y - z10 * quaternion.z
			};
			previousRootRotation.z = rotation.z;
			previousRootRotation.w = rotation.w;
		}

		public void PrepareResetToAnimation()
		{
			rootPositionMovement = default;
			SpringBone[] array = springBones;
			rootRotationMovement = global::UnityEngine.Quaternion.identity;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					SpringBone springBone = array[(nint)num];
					if (springBone.enabled || springBone.resetTarget)
					{
						springBone.ResetTailPosition();
						springBone.ApplyRotation(springBone.GetHeadPosition());
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::FUnit.SpringBoneJobs.SpringManagerJobData springManagerJobData = jobData;
			if (springManagerJobData != null)
			{
				springManagerJobData.needToRereadTailPositions = true;
			}
		}

		public void PerformResetToAnimation()
		{
			PrepareResetToAnimation();
			RunSimulationInPlace();
			void RunSimulationInPlace()
			{
				CacheColliderData();
				int num = resetBoneIterationCount;
				SpringBone[] array = springBones;
				if (num >= 1)
				{
					int num2 = 0;
					while (true)
					{
						if (array.Length >= 1)
						{
							long num3 = 0L;
							int num4 = 0;
							while (true)
							{
								SpringBone springBone = array[(nint)num3];
								if (springBone.enabled || springBone.resetTarget)
								{
									global::UnityEngine.Vector3 headPosition = springBone.GetHeadPosition();
									springBone.UpdateSpring(headPosition, resetBoneIterationDeltaTime, 1f, gravityDirection, default);
									springBone.SatisfyConstraints(headPosition);
									springBone.ApplyRotation(headPosition);
								}
								if (num4 + 1 >= array.Length)
								{
									break;
								}
								num3 = (uint)(num4 + 1);
								num4++;
							}
						}
						int num5 = resetBoneIterationCount;
						array = springBones;
						if (num2 + 1 >= num5)
						{
							break;
						}
						num2++;
					}
				}
				if (array.Length >= 1)
				{
					long num6 = 0L;
					int num7 = 0;
					while (true)
					{
						SpringBone springBone2 = array[(nint)num6];
						springBone2.prevTailPos = springBone2.tailPos;
						if (num7 + 1 >= array.Length)
						{
							break;
						}
						num6 = (uint)(num7 + 1);
						num7++;
					}
				}
			}
		}

		public void UpdateDynamics()
		{
			SpringBone[] array = springBones;
			if (array == null)
			{
				return;
			}
			if (isPaused)
			{
				if (array.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					SpringBone springBone = array[(nint)num];
					if (springBone.enabled)
					{
						springBone.ApplyRotation(springBone.GetHeadPosition());
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				return;
			}
			RecordRootMovement();
			if (ShouldResetToAnimationThisFrame)
			{
				PrepareResetToAnimation();
				RunSimulationInPlace();
				ShouldResetToAnimationThisFrame = false;
			}
			if (dynamicsRatio <= 0.0001f)
			{
				return;
			}
			SpringBone[] array2 = springBones;
			if (array2.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					array2[(nint)num3].RecordPreUpdateOrientation();
					if (num4 + 1 >= array2.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			float num5 = averageTimeStepWeight;
			int num6 = fixedFrameRate;
			float num7 = ComputeTimeStep(timeStepMethod, speed: speed, averageTimeStepWeight: num5, lastAverageTimeStep: ref lastAverageTimeStep, fixedFrameRate: num6);
			int num8 = ComputeActualIterationCount(dynamicIterationCount, updateIterationCount, num7);
			float num9 = OverrideTimestepThisFrame;
			float num10 = lastTimeStep;
			actualIterationCount = num8;
			OverrideTimestepThisFrame = -1f;
			CacheColliderData();
			if (actualIterationCount >= 1)
			{
				int num11 = 0;
				while (true)
				{
					PerformIteration((!(num9 > 1E-05f)) ? (num7 / (float)num8) : num9, num7 / (float)num8 / num10, num7 / (float)num8);
					if (num11 + 1 >= actualIterationCount)
					{
						break;
					}
					num11++;
				}
				BlendSimulationWithAnimation();
			}
			else
			{
				BlendSimulationWithAnimation();
			}
			void RunSimulationInPlace()
			{
				CacheColliderData();
				int num12 = resetBoneIterationCount;
				SpringBone[] array3 = springBones;
				if (num12 >= 1)
				{
					int num13 = 0;
					while (true)
					{
						if (array3.Length >= 1)
						{
							long num14 = 0L;
							int num15 = 0;
							while (true)
							{
								SpringBone springBone2 = array3[(nint)num14];
								if (springBone2.enabled || springBone2.resetTarget)
								{
									global::UnityEngine.Vector3 headPosition = springBone2.GetHeadPosition();
									springBone2.UpdateSpring(headPosition, resetBoneIterationDeltaTime, 1f, gravityDirection, default);
									springBone2.SatisfyConstraints(headPosition);
									springBone2.ApplyRotation(headPosition);
								}
								if (num15 + 1 >= array3.Length)
								{
									break;
								}
								num14 = (uint)(num15 + 1);
								num15++;
							}
						}
						int num16 = resetBoneIterationCount;
						array3 = springBones;
						if (num13 + 1 >= num16)
						{
							break;
						}
						num13++;
					}
				}
				if (array3.Length >= 1)
				{
					long num17 = 0L;
					int num18 = 0;
					while (true)
					{
						SpringBone springBone3 = array3[(nint)num17];
						springBone3.prevTailPos = springBone3.tailPos;
						if (num18 + 1 >= array3.Length)
						{
							break;
						}
						num17 = (uint)(num18 + 1);
						num18++;
					}
				}
			}
		}

		private static int ComputeActualIterationCount(bool isDynamic, int updateIterationCount, float timeStepValue)
		{
			if (!isDynamic)
			{
				return updateIterationCount;
			}
			double num3;
			if (!((float)updateIterationCount * timeStepValue * 60f >= 0f))
			{
				if ((((double)((float)updateIterationCount * timeStepValue * 60f) != global::System.Math.Truncate((float)updateIterationCount * timeStepValue * 60f)) ? ((double)((float)updateIterationCount * timeStepValue * 60f) - global::System.Math.Truncate((float)updateIterationCount * timeStepValue * 60f)) : (((double)((float)updateIterationCount * timeStepValue * 60f) == 0.0) ? ((double)((float)updateIterationCount * timeStepValue * 60f)) : ((!((double)((float)updateIterationCount * timeStepValue * 60f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num = -1.0;
					double num2 = global::System.Math.Truncate((float)updateIterationCount * timeStepValue * 60f);
					num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((float)updateIterationCount * timeStepValue * 60f) + num) : global::System.Math.Truncate((float)updateIterationCount * timeStepValue * 60f));
				}
				else
				{
					num3 = global::System.Math.Ceiling((double)((float)updateIterationCount * timeStepValue * 60f) + -0.5);
				}
			}
			else if ((((double)((float)updateIterationCount * timeStepValue * 60f) != global::System.Math.Truncate((float)updateIterationCount * timeStepValue * 60f)) ? ((double)((float)updateIterationCount * timeStepValue * 60f) - global::System.Math.Truncate((float)updateIterationCount * timeStepValue * 60f)) : (((double)((float)updateIterationCount * timeStepValue * 60f) == 0.0) ? ((double)((float)updateIterationCount * timeStepValue * 60f)) : ((!((double)((float)updateIterationCount * timeStepValue * 60f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num = 1.0;
				double num4 = global::System.Math.Truncate((float)updateIterationCount * timeStepValue * 60f);
				num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((float)updateIterationCount * timeStepValue * 60f) + num) : global::System.Math.Truncate((float)updateIterationCount * timeStepValue * 60f));
			}
			else
			{
				num3 = global::System.Math.Floor((double)((float)updateIterationCount * timeStepValue * 60f) + 0.5);
			}
			int num5;
			if (num3 == double.PositiveInfinity)
			{
				num5 = int.MinValue;
			}
			else
			{
				double num6 = num3;
				num5 = ((num6 == num6) ? ((!(num6 < 2147483648.0)) ? int.MaxValue : ((num6 > -2147483648.0) ? ((int)num6) : int.MinValue)) : 0);
			}
			if (num5 < updateIterationCount)
			{
				return updateIterationCount;
			}
			int num7;
			if (num3 == double.PositiveInfinity)
			{
				num7 = int.MinValue;
			}
			else
			{
				double num8 = num3;
				num7 = ((num8 == num8) ? ((!(num8 < 2147483648.0)) ? int.MaxValue : ((num8 > -2147483648.0) ? ((int)num8) : int.MinValue)) : 0);
			}
			int result;
			if (num7 < 8)
			{
				if (num3 == double.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					double num9 = num3;
					result = ((num9 == num9) ? ((!(num9 < 2147483648.0)) ? int.MaxValue : ((num9 > -2147483648.0) ? ((int)num9) : int.MinValue)) : 0);
				}
			}
			else
			{
				result = 8;
			}
			return result;
		}

		private void PerformIteration(float finalTimeStep, float velocityScale, float subTimeStep)
		{
			SpringBone[] array = springBones;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					SpringBone springBone = array[(nint)num];
					if (springBone.enabled)
					{
						global::UnityEngine.Vector3 headPosition = springBone.GetHeadPosition();
						springBone.UpdateSpring(headPosition, finalTimeStep, velocityScale, gravityDirection, GetForceOnBone(springBone));
						springBone.SatisfyConstraints(headPosition);
						springBone.ApplyRotation(headPosition);
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				lastTimeStep = subTimeStep;
			}
			else
			{
				lastTimeStep = subTimeStep;
			}
		}

		private global::UnityEngine.Vector3 GetForceOnBone(SpringBone bone)
		{
			global::System.Collections.Generic.List<global::FUnit.ForceProvider> forceProviders = ForceProviderManager.GetInstance().ForceProviders;
			float num2;
			float num3;
			float num4;
			if (forceProviders.Count >= 1)
			{
				int num = 0;
				num2 = 0f;
				num3 = 0f;
				num4 = 0f;
				while (true)
				{
					ForceProvider forceProvider = forceProviders[num];
					if (forceProvider.isActiveAndEnabled)
					{
						global::UnityEngine.Vector3 forceOnBone = forceProvider.GetForceOnBone(bone);
						float num5 = num2 + forceOnBone.x;
						float num6 = num3 + forceOnBone.y;
						num4 += forceOnBone.z;
						num3 = num6;
						num2 = num5;
					}
					if (num + 1 >= forceProviders.Count)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				num2 = 0f;
				num3 = 0f;
				num4 = 0f;
			}
			return new global::UnityEngine.Vector3
			{
				x = num2,
				y = num3,
				z = num4
			};
		}

		private void BlendSimulationWithAnimation()
		{
			if (!(dynamicsRatio < 0.9999f))
			{
				return;
			}
			SpringBone[] array = springBones;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].BlendPreUpdateOrientation(dynamicsRatio);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public static float ComputeTimeStep(TimeStepMethod timeStepMethod, float averageTimeStepWeight, ref float lastAverageTimeStep, float fixedFrameRate, float speed)
		{
			if ((uint)timeStepMethod > 4u)
			{
				return 1f / 60f;
			}
			switch (timeStepMethod)
			{
			case TimeStepMethod.FixedFrameRate:
				if (!(fixedFrameRate > 0f))
				{
					return 1f / 60f;
				}
				return speed / fixedFrameRate;
			case TimeStepMethod.TargetFrameRate:
				if (global::UnityEngine.Application.targetFrameRate < 1)
				{
					return 1f / 60f;
				}
				return speed / (float)global::UnityEngine.Application.targetFrameRate;
			case TimeStepMethod.FixedDeltaTime:
				return global::UnityEngine.Time.fixedDeltaTime * speed;
			case TimeStepMethod.DeltaTime:
				return global::UnityEngine.Time.deltaTime * speed;
			default:
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num = lastAverageTimeStep;
				lastAverageTimeStep = deltaTime * averageTimeStepWeight * speed + (1f - averageTimeStepWeight) * num;
				return deltaTime * averageTimeStepWeight * speed + (1f - averageTimeStepWeight) * num;
			}
			}
		}

		public static global::UnityEngine.Vector3 GetExternalBoneForces(SpringBone springBone)
		{
			float num = global::UnityEngine.Vector3.zero.x;
			float num2 = global::UnityEngine.Vector3.zero.y;
			float num3 = global::UnityEngine.Vector3.zero.z;
			global::System.Collections.Generic.List<global::FUnit.ForceProvider> forceProviders = ForceProviderManager.GetInstance().ForceProviders;
			int count = forceProviders.Count;
			if (count >= 1)
			{
				int num4 = 0;
				while (true)
				{
					ForceProvider forceProvider = forceProviders[num4];
					if (forceProvider.isActiveAndEnabled)
					{
						global::UnityEngine.Vector3 forceOnBone = forceProvider.GetForceOnBone(springBone);
						float num5 = num + forceOnBone.x;
						float num6 = num2 + forceOnBone.y;
						num3 += forceOnBone.z;
						num2 = num6;
						num = num5;
					}
					if (count == num4 + 1)
					{
						break;
					}
					num4++;
				}
				return new global::UnityEngine.Vector3
				{
					x = num,
					y = num2,
					z = num3
				};
			}
			return new global::UnityEngine.Vector3
			{
				x = num,
				y = num2,
				z = num3
			};
		}

		public void FindSpringBones(bool includeInactive = false)
		{
			springBones = SortBonesByDepth(GetComponentsInChildren<SpringBone>(includeInactive));
		}

		private static SpringBone[] SortBonesByDepth(SpringBone[] unsortedBones)
		{
			int num = unsortedBones.Length;
			BoneWithDepth[] array = new BoneWithDepth[num];
			if (num >= 1)
			{
				long num2 = 4L;
				long num3 = 0L;
				while (true)
				{
					SpringBone bone = unsortedBones[(nint)(num2 + -4L)];
					BoneWithDepth boneWithDepth = default;
					boneWithDepth = new BoneWithDepth(bone);
					if ((uint)(num2 + -4L) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)num3] = boneWithDepth;
					if (0L - (long)(uint)num + (num2 + 1L) == 4L)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			global::System.Array.Sort(array, (BoneWithDepth a, BoneWithDepth b) => a.depth.CompareTo(b.depth));
			SpringBone[] array2 = new SpringBone[num];
			if (num >= 1)
			{
				long num4 = 0L;
				while (true)
				{
					if ((uint)num4 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					SpringBone bone2 = array[(nint)num4].bone;
					if (bone2 is not null && !(bone2 is SpringBone))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[(nint)num4] = bone2;
					if ((uint)num == num4 + 1L)
					{
						break;
					}
					num4++;
				}
				return array2;
			}
			return array2;
		}

		public void OnValidate()
		{
			jobData?.DisposeJobs();
		}

		private void CacheColliderData()
		{
			SpringCollider[] array = springColliders;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].CachePerFrameData();
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			if (!SpringBoneSceneColliders.TryGetInstance(out var outInstance))
			{
				return;
			}
			foreach (SpringCollider collider in outInstance.Colliders)
			{
				collider.CachePerFrameData();
			}
		}

		private void Start()
		{
			Initialize();
		}

		private void LateUpdate()
		{
			if (global::FUnit.SpringBoneJobs.SpringBoneJobManager.TryGetInstance(out var managerInstance))
			{
				if (managerInstance.isActiveAndEnabled)
				{
					return;
				}
			}
			else if (false)
			{
				return;
			}
			if (automaticUpdates)
			{
				UpdateDynamics();
			}
		}

		private void OnDestroy()
		{
			jobData?.DisposeJobs();
			if (global::FUnit.SpringBoneJobs.SpringBoneJobManager.TryGetInstance(out var managerInstance))
			{
				managerInstance.UnregisterSpringManager(this);
			}
		}

		public SpringManager()
		{
			gravityDirection.x = 0f;
			gravityDirection.y = -1f;
			gravityDirection.z = 0f;
			dynamicsRatio = 1f;
			global::UnityEngine.Vector3 one = global::UnityEngine.Vector3.one;
			dampingMultiplier = 1f;
			strengthMultiplier = 1f;
			rootPositionMovementMultiplier = one;
			gravityMultiplier = 1f;
		}
	}
}
