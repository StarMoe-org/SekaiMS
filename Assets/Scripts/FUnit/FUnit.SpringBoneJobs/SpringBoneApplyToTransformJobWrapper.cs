using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

namespace FUnit.SpringBoneJobs
{
	public class SpringBoneApplyToTransformJobWrapper
	{
		[global::Unity.Burst.BurstCompileAttribute]
		internal struct ApplyToTransformJob : global::UnityEngine.Jobs.IJobParallelForTransform
		{
			public global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion> localRotations;

			public global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> localPositions;

			public global::Unity.Collections.NativeArray<int> isSpringBoneChild;

			public unsafe ApplyToTransformJob(global::UnityEngine.Transform[] transforms)
			{
				int num = transforms.Length;
				global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion> nativeArray = default;
				localRotations = new global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion>(num, global::Unity.Collections.Allocator.Persistent);
				global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> nativeArray2 = default;
				localPositions = new global::Unity.Collections.NativeArray<global::UnityEngine.Vector3>(num, global::Unity.Collections.Allocator.Persistent);
				global::Unity.Collections.NativeArray<int> nativeArray3 = default;
				isSpringBoneChild = new global::Unity.Collections.NativeArray<int>(num, global::Unity.Collections.Allocator.Persistent);
				if (num < 1)
				{
					return;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					bool flag = transforms[(nint)num2].GetComponentInParent<global::FUnit.SpringBone>() == null;
					*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(isSpringBoneChild) + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = ((!flag) ? 1 : 0) & 1;
					if (num == num3 + 1)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}

			public void DisposeData()
			{
				this.localRotations.Dispose();
				localPositions.Dispose();
				isSpringBoneChild.Dispose();
			}

			public unsafe void Execute(int index, global::UnityEngine.Jobs.TransformAccess transform)
			{
				if (*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(isSpringBoneChild) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) != 0)
				{
					global::UnityEngine.Quaternion localRotation = *(global::UnityEngine.Quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(localRotations) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion));
					global::UnityEngine.Jobs.TransformAccess transformAccess = transform;
					transformAccess.localRotation = localRotation;
					transformAccess.localPosition = *(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(localPositions) + index * (uint)sizeof(global::UnityEngine.Vector3));
				}
			}
		}

		private global::UnityEngine.Jobs.TransformAccessArray boneTransforms;

		private ApplyToTransformJob job;

		private global::Unity.Jobs.JobHandle jobHandle;

		public bool IsCompleted => jobHandle.IsCompleted;

		public static SpringBoneApplyToTransformJobWrapper Create(global::UnityEngine.Transform[] bones, int desiredJobCount = -1)
		{
			ApplyToTransformJob applyToTransformJob = default;
			return new SpringBoneApplyToTransformJobWrapper(new ApplyToTransformJob(bones), bones, desiredJobCount);
		}

		public void DisposeData()
		{
			boneTransforms.Dispose();
			job.DisposeData();
		}

		public void UpdateFromSourceJob(ref SpringBoneUpdateJob sourceJob)
		{
			global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> localPositions = sourceJob.localPositions;
			job.localPositions.CopyFrom(localPositions);
			global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion> localRotations = sourceJob.localRotations;
			job.localRotations.CopyFrom(localRotations);
		}

		public global::Unity.Jobs.JobHandle Schedule()
		{
			return jobHandle = global::UnityEngine.Jobs.IJobParallelForTransformExtensions.Schedule(jobData: job, transforms: boneTransforms);
		}

		public void Complete()
		{
			jobHandle.Complete();
		}

		private SpringBoneApplyToTransformJobWrapper(ApplyToTransformJob job, global::UnityEngine.Transform[] boneTransforms, int desiredJobCount = -1)
		{
			this.job = job;
			global::UnityEngine.Jobs.TransformAccessArray transformAccessArray = default;
			this.boneTransforms = new global::UnityEngine.Jobs.TransformAccessArray(boneTransforms, desiredJobCount);
		}
	}
}
