using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using FUnit.ListUtilExtensions;
using Unity.Jobs;
using UnityEngine;

namespace FUnit.SpringBoneJobs
{
	public class SpringManagerJobData
	{
		public global::UnityEngine.Transform[] usedTransforms = global::System.Array.Empty<global::UnityEngine.Transform>();

		public global::FUnit.SpringBone[] springBones = global::System.Array.Empty<global::FUnit.SpringBone>();

		public bool needToRereadTailPositions;

		private readonly global::FUnit.SpringManager springManager;

		private ColliderInfo managerColliderInfo;

		private ColliderInfo sceneColliderInfo;

		private SpringBoneCacheTransformJobWrapper cacheTransformJob;

		private SpringBoneUpdateJob updateBoneJob;

		private global::Unity.Jobs.JobHandle updateBoneJobHandle;

		private SpringBoneApplyToTransformJobWrapper applyToTransformJob;

		private bool areJobsCreated;

		public ColliderInfo ManagerColliderInfo => managerColliderInfo;

		public bool IsApplyToTransformJobCompleted
		{
			get
			{
				SpringBoneApplyToTransformJobWrapper springBoneApplyToTransformJobWrapper = applyToTransformJob;
				if (springBoneApplyToTransformJobWrapper == null)
				{
					throw new global::System.NullReferenceException();
				}
				return springBoneApplyToTransformJobWrapper.IsCompleted;
			}
		}

		public SpringManagerJobData(global::FUnit.SpringManager springManager)
		{
			this.springManager = springManager;
		}

		public void RebuildJobs(bool forceRebuild)
		{
			if (forceRebuild || !areJobsCreated)
			{
				DisposeJobs();
				usedTransforms = SpringBoneTransformCollector.CollectSpringBoneTransforms(springManager);
				(global::System.Collections.Generic.List<global::FUnit.SpringBone>, int[]) tuple = GetSpringBones(usedTransforms);
				springBones = tuple.Item1.CopyToArray();
				managerColliderInfo = BuildManagerColliderInfo(springBones);
				sceneColliderInfo = BuildSceneColliderInfo(springManager);
				cacheTransformJob = SpringBoneCacheTransformJobWrapper.Create(usedTransforms, 2);
				updateBoneJob = SpringBoneUpdateJob.Create(this, tuple.Item2, managerColliderInfo, sceneColliderInfo);
				applyToTransformJob = SpringBoneApplyToTransformJobWrapper.Create(usedTransforms);
				areJobsCreated = true;
			}
			static ColliderInfo BuildManagerColliderInfo(global::FUnit.SpringBone[] springBones)
			{
				return ColliderInfo.Create(GetCollidersOfType<global::FUnit.SpringPanelCollider>(springBones, (global::FUnit.SpringBone bone) => bone.panelColliders), GetCollidersOfType<global::FUnit.SpringCapsuleCollider>(springBones, (global::FUnit.SpringBone bone) => bone.capsuleColliders), GetCollidersOfType<global::FUnit.SpringSphereCollider>(springBones, (global::FUnit.SpringBone bone) => bone.sphereColliders));
			}
			static ColliderInfo BuildSceneColliderInfo(UnityEngine.Object springManager)
			{
				if (global::FUnit.SpringBoneSceneColliders.TryGetInstance(out var outInstance))
				{
					global::System.Collections.Generic.List<global::FUnit.SpringCollider> sourceColliders = FilterSceneColliders(outInstance.Colliders, springManager);
					return ColliderInfo.Create(FilterCollidersByType<global::FUnit.SpringPanelCollider>(sourceColliders).CopyToArray(), FilterCollidersByType<global::FUnit.SpringCapsuleCollider>(sourceColliders).CopyToArray(), FilterCollidersByType<global::FUnit.SpringSphereCollider>(sourceColliders).CopyToArray());
				}
				return ColliderInfo.CreateEmpty();
			}
			static global::System.Collections.Generic.List<T> FilterCollidersByType<T>(global::System.Collections.Generic.List<global::FUnit.SpringCollider> sourceColliders) where T : global::FUnit.SpringCollider
			{
				global::System.Collections.Generic.List<T> list = new global::System.Collections.Generic.List<T>();
				foreach (global::FUnit.SpringCollider sourceCollider in sourceColliders)
				{
					T val = sourceCollider as T;
					if (val is not null)
					{
						if (val is null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						val = null;
					}
					if (val != null)
					{
						list.Add(val);
					}
				}
				return list;
			}
			static global::System.Collections.Generic.List<global::FUnit.SpringCollider> FilterSceneColliders(global::System.Collections.Generic.List<global::FUnit.SpringCollider> sourceColliders, UnityEngine.Object springManager)
			{
				global::System.Collections.Generic.List<global::FUnit.SpringCollider> listLocal2 = new global::System.Collections.Generic.List<global::FUnit.SpringCollider>();
				foreach (global::FUnit.SpringCollider sourceCollider2 in sourceColliders)
				{
					if (sourceCollider2.collideWithOtherCharacters && !(sourceCollider2.Manager == springManager))
					{
						listLocal2.Add(sourceCollider2);
					}
				}
				return listLocal2;
			}
			static T[] GetCollidersOfType<T>(global::FUnit.SpringBone[] springBones, global::System.Func<global::FUnit.SpringBone, T[]> getColliders)
			{
				//IL_010e: Expected VT, but got Obj
				//IL_0134: Expected VT, but got Obj
				global::System.Collections.Generic.List<T> listLocal3 = new global::System.Collections.Generic.List<T>();
				int num = springBones.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (getColliders == null)
						{
							throw new global::System.NullReferenceException();
						}
						object[] array = (object[])(object)getColliders(springBones[(nint)num2]);
						if (array.Length >= 1)
						{
							long num4 = 0L;
							while (true)
							{
								object obj = array[(nint)num4];
								if (obj != null && !listLocal3.Contains((T)obj))
								{
									listLocal3.Add((T)obj);
								}
								if (num4 + 1L >= array.Length)
								{
									break;
								}
								num4++;
							}
						}
						int num5 = springBones.Length;
						if (num2 + 1L >= num5)
						{
							break;
						}
						num2++;
						num3 = (uint)num5;
					}
					return listLocal3.CopyToArray();
				}
				return listLocal3.CopyToArray();
			}
			static (global::System.Collections.Generic.List<global::FUnit.SpringBone>, int[]) GetSpringBones(global::UnityEngine.Transform[] transforms)
			{
				int num = transforms.Length;
				global::System.Collections.Generic.List<global::FUnit.SpringBone> listLocal4 = new global::System.Collections.Generic.List<global::FUnit.SpringBone>(num);
				int[] arrayLocal2 = new int[num];
				(global::System.Collections.Generic.List<global::FUnit.SpringBone>, int[]) tuple2;
				if (num >= 1)
				{
					long num2 = 0L;
					int num3Local2 = 0;
					int num4Local2 = 0;
					while (true)
					{
						if (transforms[(nint)num2].TryGetComponent<global::FUnit.SpringBone>(out var component))
						{
							arrayLocal2[(nint)num2] = num3Local2;
							listLocal4.Add(component);
							num3Local2++;
						}
						else
						{
							arrayLocal2[(nint)num2] = -1;
						}
						if (num == num4Local2 + 1)
						{
							break;
						}
						num2 = (uint)(num4Local2 + 1);
						num4Local2++;
					}
					tuple2 = default;
					return (listLocal4, arrayLocal2);
				}
				tuple2 = default;
				return (listLocal4, arrayLocal2);
			}
		}

		public void ScheduleCacheTransformJob()
		{
			cacheTransformJob.Schedule();
		}

		public void ScheduleColliderJobs()
		{
			managerColliderInfo.Schedule();
			sceneColliderInfo.Schedule();
		}

		public void CacheBoneEnabledStates()
		{
			updateBoneJob.CacheBoneEnabledStates(this);
		}

		public void CacheBoneResetTargetStates()
		{
			updateBoneJob.CacheBoneResetTargetStates(this);
		}

		public void UpdatePerFrameData(float timeStep, float velocityScale, bool hasExternalForces)
		{
			global::FUnit.SpringManager springManager = this.springManager;
			updateBoneJob.UpdatePerFrameData(springManager, this, timeStep, velocityScale, hasExternalForces);
		}

		public void ScheduleUpdateJob()
		{
			managerColliderInfo.Complete();
			sceneColliderInfo.Complete();
			cacheTransformJob.ApplyToSpringBoneJob(ref updateBoneJob);
			updateBoneJobHandle = updateBoneJob.Schedule();
		}

		public global::Unity.Jobs.JobHandle CompleteUpdateJob()
		{
			updateBoneJobHandle.Complete();
			applyToTransformJob.UpdateFromSourceJob(ref updateBoneJob);
			global::Unity.Jobs.JobHandle result = applyToTransformJob.Schedule();
			int num = springBones.Length;
			global::System.ReadOnlySpan<global::UnityEngine.Vector3> span = updateBoneJob.tailPositions.AsReadOnlySpan();
			global::System.ReadOnlySpan<global::UnityEngine.Vector3> span2 = updateBoneJob.previousTailPositions.AsReadOnlySpan();
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					global::FUnit.SpringBone[] array = springBones;
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (span.Length == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::FUnit.SpringBone springBone = array[(nint)num3];
					springBone.tailPos = System.Runtime.CompilerServices.Unsafe.Add(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(span), (global::System.IntPtr)num2);
					if (span2.Length == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					springBone.prevTailPos = System.Runtime.CompilerServices.Unsafe.Add(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(span2), (global::System.IntPtr)num2);
					if (num == num2 + 1)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
				return result;
			}
			return result;
		}

		public void CompleteApplyToTransformJob()
		{
			applyToTransformJob.Complete();
		}

		public void DisposeJobs()
		{
			applyToTransformJob?.DisposeData();
			applyToTransformJob = null;
			updateBoneJob.DisposeData();
			cacheTransformJob?.DisposeData();
			cacheTransformJob = null;
			sceneColliderInfo.DisposeData();
			managerColliderInfo.DisposeData();
			usedTransforms = global::System.Array.Empty<global::UnityEngine.Transform>();
			springBones = global::System.Array.Empty<global::FUnit.SpringBone>();
			areJobsCreated = false;
		}

		public override string ToString()
		{
			if (springManager != null)
			{
				return springManager.name;
			}
			return "SpringManagerJobData";
		}
	}
}
