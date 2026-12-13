using System;
using System.Collections.Generic;
using FUnit.BoneCollisionReactions;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

namespace FUnit.SpringBoneJobs
{
	public class SpringBoneJobManager : global::UnityEngine.MonoBehaviour, global::FUnit.SpringBoneSceneColliders.IListener
	{
		[global::UnityEngine.TooltipAttribute("ダイナミクスの間隔の計算方法を決めます")]
		public global::FUnit.SpringManager.TimeStepMethod timeStepMethod;

		[global::UnityEngine.TooltipAttribute("Time Step MethodがAverageの場合、\n新しいdeltaTimeを優先するウェイト")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float averageTimeStepWeight = 0.2f;

		[global::UnityEngine.TooltipAttribute("Time Step MethodがFixedFrameRate\nの場合使われるフレームレート")]
		public int fixedFrameRate = 60;

		[global::UnityEngine.TooltipAttribute("一回分のシミュレーションのフレームレート下限。タイムステップが大きすぎると挙動が不安定になるため設定します")]
		public float minSimulationFrameRate = 45f;

		[global::UnityEngine.TooltipAttribute("スピード\ndeltaTimeに掛け算される値")]
		public float speed = 1f;

		private static SpringBoneJobManager instance;

		private static bool hasInstance;

		private global::System.Collections.Generic.List<global::FUnit.SpringManager> springManagers;

		private SpringManagerJobData[] jobDataCache;

		private global::Unity.Collections.NativeArray<global::Unity.Jobs.JobHandle> applyJobHandles;

		private float lastAverageTimeStep;

		private float lastTimeStep;

		private bool needRebuild;

		private global::System.Collections.Generic.List<global::FUnit.BoneCollisionReactions.BoneCollisionReactorBehaviour> collisionReactors;

		public static bool TryGetInstance(out SpringBoneJobManager managerInstance)
		{
			managerInstance = instance;
			return hasInstance;
		}

		public void RegisterSpringManager(global::FUnit.SpringManager newManager)
		{
			global::System.Collections.Generic.List<global::FUnit.SpringManager> list = springManagers;
			if (list == null)
			{
				springManagers = new global::System.Collections.Generic.List<global::FUnit.SpringManager>();
				list = springManagers;
			}
			if (!list.Contains(newManager))
			{
				springManagers.Add(newManager);
			}
			if (newManager.TryGetComponent<global::FUnit.BoneCollisionReactions.BoneCollisionReactorBehaviour>(out var component))
			{
				global::System.Collections.Generic.List<global::FUnit.BoneCollisionReactions.BoneCollisionReactorBehaviour> list2 = collisionReactors;
				if (list2 == null)
				{
					collisionReactors = new global::System.Collections.Generic.List<global::FUnit.BoneCollisionReactions.BoneCollisionReactorBehaviour>();
					list2 = collisionReactors;
				}
				if (!list2.Contains(component))
				{
					component.updateAutomatically = false;
					collisionReactors.Add(component);
				}
			}
		}

		public void UnregisterSpringManager(global::FUnit.SpringManager manager)
		{
			global::System.Collections.Generic.List<global::FUnit.SpringManager> list = springManagers;
			if (list != null)
			{
				bool flag = list.Remove(manager);
			}
			global::System.Collections.Generic.List<global::FUnit.BoneCollisionReactions.BoneCollisionReactorBehaviour> list2 = collisionReactors;
			if (list2 != null && list2.Count >= 1 && manager.TryGetComponent<global::FUnit.BoneCollisionReactions.BoneCollisionReactorBehaviour>(out var component))
			{
				bool flag2 = collisionReactors.Remove(component);
			}
		}

		public void OnRegisterCollider()
		{
			needRebuild = true;
		}

		public void OnUnregisterCollider()
		{
			needRebuild = true;
		}

		private void Awake()
		{
			if (instance == null)
			{
				instance = this;
				hasInstance = true;
			}
			if (instance != this)
			{
				global::UnityEngine.Debug.LogError("Multiple SpringJobManagers found", gameObject);
			}
			if (springManagers == null)
			{
				springManagers = new global::System.Collections.Generic.List<global::FUnit.SpringManager>();
			}
			if (global::FUnit.SpringBoneSceneColliders.TryGetInstance(out var outInstance))
			{
				outInstance.RegisterListener(this);
			}
			if (collisionReactors == null)
			{
				collisionReactors = new global::System.Collections.Generic.List<global::FUnit.BoneCollisionReactions.BoneCollisionReactorBehaviour>();
			}
			lastAverageTimeStep = 1f / 60f;
			lastTimeStep = 1f / 60f;
		}

		private void Start()
		{
			if (global::FUnit.SpringBoneSceneColliders.TryGetInstance(out var outInstance))
			{
				outInstance.RegisterListener(this);
			}
		}

		private unsafe void OnDestroy()
		{
			if (global::FUnit.SpringBoneSceneColliders.TryGetInstance(out var outInstance))
			{
				outInstance.UnregisterListener(this);
			}
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(applyJobHandles) != null)
			{
				applyJobHandles.Dispose();
			}
			if (instance == this)
			{
				instance = null;
				hasInstance = false;
			}
		}

		private unsafe void LateUpdate()
		{
			int count = springManagers.Count;
			if (count == 0)
			{
				return;
			}
			float num = averageTimeStepWeight;
			int num2 = fixedFrameRate;
			float num3 = global::FUnit.SpringManager.ComputeTimeStep(timeStepMethod, speed: speed, averageTimeStepWeight: num, lastAverageTimeStep: ref lastAverageTimeStep, fixedFrameRate: num2);
			float num4 = minSimulationFrameRate;
			float num5 = lastTimeStep;
			if (count >= 1)
			{
				int num6 = 0;
				while (true)
				{
					global::FUnit.SpringManager springManager = springManagers[num6];
					springManager.RecordRootMovement();
					if (springManager.ShouldResetToAnimationThisFrame)
					{
						springManager.PrepareResetToAnimation();
					}
					if (count == num6 + 1)
					{
						break;
					}
					num6++;
				}
			}
			SpringManagerJobData[] array = jobDataCache;
			if (array != null)
			{
				if (count != array.Length)
				{
					jobDataCache = new SpringManagerJobData[count];
				}
			}
			else
			{
				jobDataCache = new SpringManagerJobData[count];
			}
			if (count >= 1)
			{
				int num7 = 0;
				long num8 = 0L;
				while (true)
				{
					global::System.Collections.Generic.List<global::FUnit.SpringManager> list = springManagers;
					SpringManagerJobData[] array2 = jobDataCache;
					global::FUnit.SpringManager springManager2 = list[num7];
					if (array2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					SpringManagerJobData jobData = springManager2.JobData;
					if (jobData != null)
					{
						object obj = jobData;
						if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array2[(nint)num8] = jobData;
					if ((uint)count == num8 + 1L)
					{
						break;
					}
					num7++;
					num8++;
				}
				if (count < 1)
				{
					global::Unity.Jobs.JobHandle.ScheduleBatchedJobs();
				}
				else
				{
					long num9 = 0L;
					int num10 = 0;
					while (true)
					{
						jobDataCache[(nint)num9].RebuildJobs(needRebuild);
						if (count == num10 + 1)
						{
							break;
						}
						num9 = (uint)(num10 + 1);
						num10++;
					}
					if (count < 1)
					{
						global::Unity.Jobs.JobHandle.ScheduleBatchedJobs();
					}
					else
					{
						long num11 = 0L;
						int num12 = 0;
						while (true)
						{
							jobDataCache[(nint)num11].ScheduleColliderJobs();
							if (count == num12 + 1)
							{
								break;
							}
							num11 = (uint)(num12 + 1);
							num12++;
						}
						global::Unity.Jobs.JobHandle.ScheduleBatchedJobs();
						if (count >= 1)
						{
							long num13 = 0L;
							int num14 = 0;
							while (true)
							{
								jobDataCache[(nint)num13].ScheduleCacheTransformJob();
								if (count == num14 + 1)
								{
									break;
								}
								num13 = (uint)(num14 + 1);
								num14++;
							}
						}
					}
				}
			}
			else
			{
				global::Unity.Jobs.JobHandle.ScheduleBatchedJobs();
			}
			global::Unity.Jobs.JobHandle.ScheduleBatchedJobs();
			bool hasExternalForces = HasExternalForces();
			if (count >= 1)
			{
				int num15 = 0;
				long num16 = 0L;
				while (true)
				{
					global::FUnit.SpringManager springManager3 = springManagers[num15];
					if (springManager3.springBones.Length != 0)
					{
						float overrideTimestepThisFrame = springManager3.OverrideTimestepThisFrame;
						jobDataCache[(nint)num16].CacheBoneEnabledStates();
						jobDataCache[(nint)num16].CacheBoneResetTargetStates();
						springManager3.JobData.UpdatePerFrameData((1E-05f < overrideTimestepThisFrame) ? overrideTimestepThisFrame : ((!(num3 < 1f / num4)) ? (1f / num4) : num3), ((!(num3 < 1f / num4)) ? (1f / num4) : num3) / num5, hasExternalForces);
						springManager3.JobData.ScheduleUpdateJob();
					}
					if ((uint)count == num16 + 1L)
					{
						break;
					}
					num15++;
					num16++;
				}
			}
			global::Unity.Jobs.JobHandle.ScheduleBatchedJobs();
			int length = ((global::Unity.Collections.NativeArray<global::Unity.Jobs.JobHandle>)applyJobHandles).Length;
			needRebuild = false;
			lastTimeStep = ((!(num3 < 1f / num4)) ? (1f / num4) : num3);
			if (length != count)
			{
				if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(applyJobHandles) != null)
				{
					applyJobHandles.Dispose();
				}
				global::Unity.Collections.NativeArray<global::Unity.Jobs.JobHandle> nativeArray = default;
				applyJobHandles = new global::Unity.Collections.NativeArray<global::Unity.Jobs.JobHandle>(count, global::Unity.Collections.Allocator.Persistent);
			}
			if (count >= 1)
			{
				long num17 = 0L;
				int num18 = 0;
				while (true)
				{
					global::Unity.Jobs.JobHandle jobHandle = jobDataCache[(nint)num17].CompleteUpdateJob();
					*(global::Unity.Jobs.JobHandle*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(applyJobHandles) + (num18 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Jobs.JobHandle)) = jobHandle;
					global::Unity.Jobs.JobHandle.ScheduleBatchedJobs();
					if (count == num18 + 1)
					{
						break;
					}
					num17 = (uint)(num18 + 1);
					num18++;
				}
				if (count >= 1)
				{
					int num19 = 0;
					while (true)
					{
						global::FUnit.SpringManager springManager4 = springManagers[num19];
						springManager4.ClearOverrideTimestepThisFrame();
						springManager4.ClearResetToAnimationThisFrame();
						if (count == num19 + 1)
						{
							break;
						}
						num19++;
					}
				}
			}
			global::Unity.Jobs.JobHandle.CompleteAll(applyJobHandles);
			global::System.Collections.Generic.List<global::FUnit.BoneCollisionReactions.BoneCollisionReactorBehaviour> list2 = collisionReactors;
			int count2 = list2.Count;
			if (count2 < 1)
			{
				return;
			}
			int num20 = 0;
			while (true)
			{
				global::FUnit.BoneCollisionReactions.BoneCollisionReactorBehaviour boneCollisionReactorBehaviour = list2[num20];
				boneCollisionReactorBehaviour.updateAutomatically = false;
				boneCollisionReactorBehaviour.Apply(global::UnityEngine.Time.deltaTime);
				if (count2 == num20 + 1)
				{
					break;
				}
				list2 = collisionReactors;
				num20++;
			}
			static bool HasExternalForces()
			{
				global::System.Collections.Generic.List<global::FUnit.ForceProvider> forceProviders = global::FUnit.ForceProviderManager.GetInstance().ForceProviders;
				int count3 = forceProviders.Count;
				bool result;
				if (count3 >= 1)
				{
					int num21 = 0;
					result = true;
					while (!forceProviders[num21].IsActiveThisFrame())
					{
						if (count3 == num21 + 1)
						{
							result = num21 + 1 < count3;
							break;
						}
						int num22 = num21 + 1;
						result = num21 + 1 < count3;
						num21 = num22;
					}
				}
				else
				{
					result = false;
				}
				return result;
			}
		}
	}
}
