using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

namespace FUnit.SpringBoneJobs
{
	public struct ColliderInfo
	{
		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CacheColliderTransformJob : global::UnityEngine.Jobs.IJobParallelForTransform
		{
			public global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> colliderToWorld;

			public global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> worldToCollider;

			public CacheColliderTransformJob(int transformCount)
			{
				global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> nativeArray = default;
				colliderToWorld = new global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4>(transformCount, global::Unity.Collections.Allocator.Persistent);
				global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> nativeArray2 = default;
				worldToCollider = new global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4>(transformCount, global::Unity.Collections.Allocator.Persistent);
			}

			public void DisposeData()
			{
				this.colliderToWorld.Dispose();
				worldToCollider.Dispose();
			}

			public unsafe void Execute(int index, global::UnityEngine.Jobs.TransformAccess transform)
			{
				global::UnityEngine.Jobs.TransformAccess transformAccess = transform;
				global::UnityEngine.Matrix4x4 localToWorldMatrix = transformAccess.localToWorldMatrix;
				*(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(colliderToWorld) + (index & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)) = localToWorldMatrix;
				global::UnityEngine.Matrix4x4 worldToLocalMatrix = transformAccess.worldToLocalMatrix;
				*(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldToCollider) + (index & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)) = worldToLocalMatrix;
			}
		}

		public readonly global::FUnit.SpringPanelCollider[] panels;

		public readonly global::FUnit.SpringCapsuleCollider[] capsules;

		public readonly global::FUnit.SpringSphereCollider[] spheres;

		[global::Unity.Collections.ReadOnlyAttribute]
		public global::Unity.Collections.NativeArray<float> panelWidths;

		[global::Unity.Collections.ReadOnlyAttribute]
		public global::Unity.Collections.NativeArray<float> panelHeights;

		[global::Unity.Collections.ReadOnlyAttribute]
		public global::Unity.Collections.NativeArray<int> panelEnabled;

		[global::Unity.Collections.ReadOnlyAttribute]
		public global::Unity.Collections.NativeArray<float> capsuleRadii;

		[global::Unity.Collections.ReadOnlyAttribute]
		public global::Unity.Collections.NativeArray<float> capsuleHeights;

		[global::Unity.Collections.ReadOnlyAttribute]
		public global::Unity.Collections.NativeArray<int> capsuleEnabled;

		[global::Unity.Collections.ReadOnlyAttribute]
		public global::Unity.Collections.NativeArray<float> sphereRadii;

		[global::Unity.Collections.ReadOnlyAttribute]
		public global::Unity.Collections.NativeArray<int> sphereEnabled;

		private global::UnityEngine.Jobs.TransformAccessArray panelTransforms;

		internal CacheColliderTransformJob panelJob;

		private global::Unity.Jobs.JobHandle panelJobHandle;

		private global::UnityEngine.Jobs.TransformAccessArray capsuleTransforms;

		internal CacheColliderTransformJob capsuleJob;

		private global::Unity.Jobs.JobHandle capsuleJobHandle;

		private global::UnityEngine.Jobs.TransformAccessArray sphereTransforms;

		internal CacheColliderTransformJob sphereJob;

		private global::Unity.Jobs.JobHandle sphereJobHandle;

		public readonly global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> PanelToWorld => panelJob.colliderToWorld;

		public readonly global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> WorldToPanel => panelJob.worldToCollider;

		public readonly global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> CapsuleToWorld => capsuleJob.colliderToWorld;

		public readonly global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> WorldToCapsule => capsuleJob.worldToCollider;

		public readonly global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> SphereToWorld => sphereJob.colliderToWorld;

		public readonly global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> WorldToSphere => sphereJob.worldToCollider;

		public static ColliderInfo CreateEmpty()
		{
			global::FUnit.SpringPanelCollider[] array = global::System.Array.Empty<global::FUnit.SpringPanelCollider>();
			global::FUnit.SpringCapsuleCollider[] array2 = global::System.Array.Empty<global::FUnit.SpringCapsuleCollider>();
			global::FUnit.SpringSphereCollider[] array3 = global::System.Array.Empty<global::FUnit.SpringSphereCollider>();
			ColliderInfo colliderInfo = default;
			return new ColliderInfo(array, array2, array3);
		}

		public unsafe static ColliderInfo Create(global::FUnit.SpringPanelCollider[] panels, global::FUnit.SpringCapsuleCollider[] capsules, global::FUnit.SpringSphereCollider[] spheres)
		{
			int num = panels.Length;
			int num2 = capsules.Length;
			int num3 = spheres.Length;
			ColliderInfo colliderInfo = default;
			colliderInfo = new ColliderInfo(panels, capsules, spheres);
			if (num >= 1)
			{
				long num4 = 0L;
				int num5 = 0;
				while (true)
				{
					global::FUnit.SpringPanelCollider springPanelCollider = panels[(nint)num4];
					float width = springPanelCollider.width;
					*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(colliderInfo.panelWidths) + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = width;
					float height = springPanelCollider.height;
					*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(colliderInfo.panelHeights) + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = height;
					bool enabled = springPanelCollider.enabled;
					*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(colliderInfo.panelEnabled) + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = (enabled ? 1 : 0);
					if (num == num5 + 1)
					{
						break;
					}
					num4 = (uint)(num5 + 1);
					num5++;
				}
			}
			if (num2 >= 1)
			{
				long num6 = 0L;
				int num7 = 0;
				while (true)
				{
					global::FUnit.SpringCapsuleCollider springCapsuleCollider = capsules[(nint)num6];
					float radius = springCapsuleCollider.radius;
					*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(colliderInfo.capsuleRadii) + (num7 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = radius;
					float height2 = springCapsuleCollider.height;
					*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(colliderInfo.capsuleHeights) + (num7 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = height2;
					bool enabled2 = springCapsuleCollider.enabled;
					*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(colliderInfo.capsuleEnabled) + (num7 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = (enabled2 ? 1 : 0);
					if (num2 == num7 + 1)
					{
						break;
					}
					num6 = (uint)(num7 + 1);
					num7++;
				}
			}
			if (num3 >= 1)
			{
				long num8 = 0L;
				int num9 = 0;
				while (true)
				{
					global::FUnit.SpringSphereCollider springSphereCollider = spheres[(nint)num8];
					float radius2 = springSphereCollider.radius;
					*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(colliderInfo.sphereRadii) + (num9 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = radius2;
					bool enabled3 = springSphereCollider.enabled;
					*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(colliderInfo.sphereEnabled) + (num9 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = (enabled3 ? 1 : 0);
					if (num3 == num9 + 1)
					{
						break;
					}
					num8 = (uint)(num9 + 1);
					num9++;
				}
				return colliderInfo;
			}
			return colliderInfo;
		}

		public void Schedule()
		{
			if (panels.Length != 0)
			{
				panelJobHandle = panelJob.ScheduleReadOnly(panelTransforms, 32);
			}
			if (capsules.Length != 0)
			{
				capsuleJobHandle = global::UnityEngine.Jobs.IJobParallelForTransformExtensions.ScheduleReadOnly(jobData: capsuleJob, transforms: capsuleTransforms, batchSize: 32);
			}
			if (spheres.Length != 0)
			{
				sphereJobHandle = sphereJob.ScheduleReadOnly(sphereTransforms, 32);
			}
		}

		public unsafe void Complete()
		{
			global::FUnit.SpringPanelCollider[] array = panels;
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					global::FUnit.SpringPanelCollider springPanelCollider = array[(nint)num2];
					float width = springPanelCollider.width;
					*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(panelWidths) + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = width;
					float height = springPanelCollider.height;
					*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(panelHeights) + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = height;
					if (num == num3 + 1)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			global::FUnit.SpringCapsuleCollider[] array2 = capsules;
			int num4 = array2.Length;
			if (num4 >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					global::FUnit.SpringCapsuleCollider springCapsuleCollider = array2[(nint)num5];
					float radius = springCapsuleCollider.radius;
					*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(capsuleRadii) + (num6 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = radius;
					float height2 = springCapsuleCollider.height;
					*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(capsuleHeights) + (num6 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = height2;
					if (num4 == num6 + 1)
					{
						break;
					}
					num5 = (uint)(num6 + 1);
					num6++;
				}
			}
			global::FUnit.SpringSphereCollider[] array3 = spheres;
			int num7 = array3.Length;
			if (num7 >= 1)
			{
				long num8 = 0L;
				int num9 = 0;
				while (true)
				{
					float radius2 = array3[(nint)num8].radius;
					*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sphereRadii) + (num9 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = radius2;
					if (num7 == num9 + 1)
					{
						break;
					}
					num8 = (uint)(num9 + 1);
					num9++;
				}
			}
			if (num != 0)
			{
				panelJobHandle.Complete();
				array2 = capsules;
			}
			if (array2.Length != 0)
			{
				capsuleJobHandle.Complete();
			}
			if (spheres.Length != 0)
			{
				sphereJobHandle.Complete();
			}
		}

		public unsafe void DisposeData()
		{
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(panelWidths) != null)
			{
				panelTransforms.Dispose();
				panelJob.DisposeData();
				capsuleTransforms.Dispose();
				capsuleJob.DisposeData();
				sphereTransforms.Dispose();
				sphereJob.DisposeData();
				panelWidths.Dispose();
				panelHeights.Dispose();
				panelEnabled.Dispose();
				capsuleRadii.Dispose();
				capsuleHeights.Dispose();
				capsuleEnabled.Dispose();
				sphereRadii.Dispose();
				sphereEnabled.Dispose();
			}
		}

		private ColliderInfo(global::FUnit.SpringPanelCollider[] panels, global::FUnit.SpringCapsuleCollider[] capsules, global::FUnit.SpringSphereCollider[] spheres)
		{
			this.panels = panels;
			this.capsules = capsules;
			this.spheres = spheres;
			int num = panels.Length;
			global::UnityEngine.Transform[] transforms = GetTransforms<global::FUnit.SpringPanelCollider>(panels);
			global::UnityEngine.Jobs.TransformAccessArray transformAccessArray = default;
			panelTransforms = new global::UnityEngine.Jobs.TransformAccessArray(transforms);
			CacheColliderTransformJob cacheColliderTransformJob = default;
			panelJob = new CacheColliderTransformJob(num);
			global::Unity.Collections.NativeArray<float> nativeArray = default;
			panelWidths = new global::Unity.Collections.NativeArray<float>(num, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<float> nativeArray2 = default;
			panelHeights = new global::Unity.Collections.NativeArray<float>(num, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<int> nativeArray3 = default;
			nativeArray3 = new global::Unity.Collections.NativeArray<int>(num, global::Unity.Collections.Allocator.Persistent);
			panelJobHandle = default;
			panelEnabled = nativeArray3;
			int num2 = capsules.Length;
			global::UnityEngine.Transform[] transforms2 = GetTransforms<global::FUnit.SpringCapsuleCollider>(capsules);
			global::UnityEngine.Jobs.TransformAccessArray transformAccessArray2 = default;
			capsuleTransforms = new global::UnityEngine.Jobs.TransformAccessArray(transforms2);
			CacheColliderTransformJob cacheColliderTransformJob2 = default;
			capsuleJob = new CacheColliderTransformJob(num2);
			global::Unity.Collections.NativeArray<float> nativeArray4 = default;
			capsuleRadii = new global::Unity.Collections.NativeArray<float>(num2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<float> nativeArray5 = default;
			capsuleHeights = new global::Unity.Collections.NativeArray<float>(num2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<int> nativeArray6 = default;
			nativeArray6 = new global::Unity.Collections.NativeArray<int>(num2, global::Unity.Collections.Allocator.Persistent);
			capsuleJobHandle = default;
			capsuleEnabled = nativeArray6;
			int num3 = spheres.Length;
			global::UnityEngine.Transform[] transforms3 = GetTransforms<global::FUnit.SpringSphereCollider>(spheres);
			global::UnityEngine.Jobs.TransformAccessArray transformAccessArray3 = default;
			sphereTransforms = new global::UnityEngine.Jobs.TransformAccessArray(transforms3);
			CacheColliderTransformJob cacheColliderTransformJob3 = default;
			sphereJob = new CacheColliderTransformJob(num3);
			global::Unity.Collections.NativeArray<float> nativeArray7 = default;
			sphereRadii = new global::Unity.Collections.NativeArray<float>(num3, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<int> nativeArray8 = default;
			nativeArray8 = new global::Unity.Collections.NativeArray<int>(num3, global::Unity.Collections.Allocator.Persistent);
			sphereJobHandle = default;
			sphereEnabled = nativeArray8;
			static global::UnityEngine.Transform[] GetTransforms<T>(T[] colliders) where T : global::UnityEngine.Component
			{
				int num4 = colliders.Length;
				global::UnityEngine.Transform[] array = new global::UnityEngine.Transform[num4];
				if (num4 >= 1)
				{
					long num5 = 0L;
					int num6 = 0;
					while (true)
					{
						T val = colliders[(nint)num5];
						global::UnityEngine.Transform transform = val.transform;
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (transform is not null && !(transform is global::UnityEngine.Transform))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num5] = transform;
						if (num4 == num6 + 1)
						{
							break;
						}
						num5 = (uint)(num6 + 1);
						num6++;
					}
					return array;
				}
				return array;
			}
		}
	}
}
