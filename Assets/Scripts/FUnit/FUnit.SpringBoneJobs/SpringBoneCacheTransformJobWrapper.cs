using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

namespace FUnit.SpringBoneJobs
{
	public class SpringBoneCacheTransformJobWrapper
	{
		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CacheTransformJob : global::UnityEngine.Jobs.IJobParallelForTransform
		{
			public global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> matrices;

			public global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion> rotations;

			public global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion> localRotations;

			public global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> localPositions;

			public CacheTransformJob(int transformCount)
			{
				global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> nativeArray = default;
				matrices = new global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4>(transformCount, global::Unity.Collections.Allocator.Persistent);
				global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion> nativeArray2 = default;
				rotations = new global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion>(transformCount, global::Unity.Collections.Allocator.Persistent);
				global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion> nativeArray3 = default;
				localRotations = new global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion>(transformCount, global::Unity.Collections.Allocator.Persistent);
				global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> nativeArray4 = default;
				localPositions = new global::Unity.Collections.NativeArray<global::UnityEngine.Vector3>(transformCount, global::Unity.Collections.Allocator.Persistent);
			}

			public void DisposeData()
			{
				this.matrices.Dispose();
				rotations.Dispose();
				localRotations.Dispose();
				localPositions.Dispose();
			}

			public unsafe void Execute(int index, global::UnityEngine.Jobs.TransformAccess transform)
			{
				global::UnityEngine.Jobs.TransformAccess transformAccess = transform;
				global::UnityEngine.Matrix4x4 localToWorldMatrix = transformAccess.localToWorldMatrix;
				*(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(matrices) + (index & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)) = localToWorldMatrix;
				global::UnityEngine.Quaternion rotation = transformAccess.rotation;
				*(global::UnityEngine.Quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotations) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)) = rotation;
				global::UnityEngine.Quaternion localRotation = transformAccess.localRotation;
				*(global::UnityEngine.Quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(localRotations) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)) = localRotation;
				global::UnityEngine.Vector3 localPosition = transformAccess.localPosition;
				*(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(localPositions) + index * (uint)sizeof(global::UnityEngine.Vector3)) = localPosition;
			}
		}

		private const int TransformBatchSize = 32;

		private global::UnityEngine.Jobs.TransformAccessArray transforms;

		private CacheTransformJob job;

		private global::Unity.Jobs.JobHandle jobHandle;

		public static SpringBoneCacheTransformJobWrapper Create(global::UnityEngine.Transform[] bones, int desiredJobCount = -1)
		{
			int transformCount = bones.Length;
			CacheTransformJob cacheTransformJob = default;
			return new SpringBoneCacheTransformJobWrapper(new CacheTransformJob(transformCount), bones, desiredJobCount);
		}

		public void DisposeData()
		{
			transforms.Dispose();
			job.DisposeData();
		}

		public void ApplyToSpringBoneJob(ref SpringBoneUpdateJob targetJob)
		{
			jobHandle.Complete();
			global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> worldMatrices = targetJob.worldMatrices;
			job.matrices.CopyTo(worldMatrices);
			global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion> worldRotations = targetJob.worldRotations;
			job.rotations.CopyTo(worldRotations);
			global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> localPositions = targetJob.localPositions;
			job.localPositions.CopyTo(localPositions);
			global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion> localRotations = targetJob.localRotations;
			job.localRotations.CopyTo(localRotations);
		}

		public void Schedule()
		{
			jobHandle = global::UnityEngine.Jobs.IJobParallelForTransformExtensions.ScheduleReadOnly(jobData: job, transforms: transforms, batchSize: 32);
		}

		private SpringBoneCacheTransformJobWrapper(CacheTransformJob job, global::UnityEngine.Transform[] sourceTransforms, int desiredJobCount = -1)
		{
			this.job = job;
			global::UnityEngine.Jobs.TransformAccessArray transformAccessArray = default;
			transforms = new global::UnityEngine.Jobs.TransformAccessArray(sourceTransforms, desiredJobCount);
		}
	}
}
