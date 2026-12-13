using System;
using System.Collections.Generic;
using CP;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class TreeFixtureDitherCalculation
	{
		public struct OBB
		{
			public global::Unity.Mathematics.float3 Center;

			public global::Unity.Mathematics.float3 Extents;

			public global::Unity.Mathematics.quaternion Rotation;
		}

		public struct RayData
		{
			public global::Unity.Mathematics.float3 origin;

			public global::Unity.Mathematics.float3 direction;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		public struct RayOBBJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public RayData Ray;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Sekai.Mysekai.TreeFixtureDitherCalculation.OBB> OBBs;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<bool> Results;

			public unsafe void Execute(int index)
			{
				bool flag = IntersectRayOBB(obb: *(OBB*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(OBBs) + index * (uint)sizeof(OBB)), ray: Ray);
				((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(Results))[index * (uint)sizeof(bool)] = (flag ? ((byte)1) : ((byte)0));
			}

			private bool IntersectRayOBB(RayData ray, OBB obb)
			{
				float num = obb.Rotation.value.y * ray.direction.x - obb.Rotation.value.x * ray.direction.y;
				float num2 = obb.Rotation.value.z * ray.direction.y - obb.Rotation.value.y * ray.direction.z;
				float num3 = obb.Rotation.value.x * ray.direction.z - obb.Rotation.value.z * ray.direction.x;
				float num4 = num2 + num2;
				float num5 = num3 + num3;
				float num6 = num + num;
				float num7 = obb.Rotation.value.y * (ray.origin.x - obb.Center.x) - obb.Rotation.value.x * (ray.origin.y - obb.Center.y);
				float num8 = obb.Rotation.value.z * (ray.origin.y - obb.Center.y) - obb.Rotation.value.y * (ray.origin.z - obb.Center.z);
				float num9 = obb.Rotation.value.x * (ray.origin.z - obb.Center.z) - obb.Rotation.value.z * (ray.origin.x - obb.Center.x);
				float num10 = num8 + num8;
				float num11 = num9 + num9;
				float num12 = num7 + num7;
				float num13 = ray.origin.x - obb.Center.x + obb.Rotation.value.w * num10 + (obb.Rotation.value.z * num11 - obb.Rotation.value.y * num12);
				float num14 = 1f / (ray.direction.x + obb.Rotation.value.w * num4 + (obb.Rotation.value.z * num5 - obb.Rotation.value.y * num6));
				float num15 = ray.origin.y - obb.Center.y + obb.Rotation.value.w * num11 + (obb.Rotation.value.x * num12 - obb.Rotation.value.z * num10);
				float num16 = 1f / (ray.direction.y + obb.Rotation.value.w * num5 + (obb.Rotation.value.x * num6 - obb.Rotation.value.z * num4));
				float num17 = ((!(num14 > 0f)) ? 0f : 1f) - ((!(num14 < 0f)) ? 0f : 1f);
				float num18 = 1f / (ray.direction.z + obb.Rotation.value.w * num6 + (obb.Rotation.value.y * num4 - obb.Rotation.value.x * num5));
				float num19 = ray.origin.z - obb.Center.z + obb.Rotation.value.w * num12 + (obb.Rotation.value.y * num10 - obb.Rotation.value.x * num11);
				float num20 = ((!(num16 > 0f)) ? 0f : 1f) - ((!(num16 < 0f)) ? 0f : 1f);
				float num21 = ((!(num18 > 0f)) ? 0f : 1f) - ((!(num18 < 0f)) ? 0f : 1f);
				float num22 = num14 * (num17 * -obb.Extents.x - num13);
				float num23 = num14 * (obb.Extents.x * num17 - num13);
				float num24 = num16 * (obb.Extents.y * num20 - num15);
				float num25 = num16 * (num20 * -obb.Extents.y - num15);
				float num26 = num18 * (obb.Extents.z * num21 - num19);
				float num27 = num18 * (num21 * -obb.Extents.z - num19);
				float num28 = ((!((num23 < num22) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num22) & 0x7FFFFFFF) > 2139095040u))) ? num22 : num23);
				float num29 = ((!((num24 < num25) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num25) & 0x7FFFFFFF) > 2139095040u))) ? num25 : num24);
				float num30 = ((!((num26 < num27) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num27) & 0x7FFFFFFF) > 2139095040u))) ? num27 : num26);
				float num31 = ((!((num23 > num22) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num22) & 0x7FFFFFFF) > 2139095040u))) ? num22 : num23);
				float num32 = ((!((num24 > num25) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num25) & 0x7FFFFFFF) > 2139095040u))) ? num25 : num24);
				float num33 = ((!((num26 > num27) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num27) & 0x7FFFFFFF) > 2139095040u))) ? num27 : num26);
				float num34 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num29) & 0x7FFFFFFF) <= 2139095040u && !(num28 > num29)) ? num29 : num28);
				float num35 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num32) & 0x7FFFFFFF) <= 2139095040u && !(num31 < num32)) ? num32 : num31);
				float num36 = ((!(num35 < num33) && (uint)(global::System.BitConverter.SingleToInt32Bits(num33) & 0x7FFFFFFF) <= 2139095040u) ? num33 : num35);
				float num37 = ((!(num34 > num30) && (uint)(global::System.BitConverter.SingleToInt32Bits(num30) & 0x7FFFFFFF) <= 2139095040u) ? num30 : num34);
				float num38 = 0f;
				float num39 = num37;
				uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
				uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
				return num36 >= ((num39 == num38) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 & num41)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num41)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num40)) : ((!(num39 > num38)) ? num38 : num39))))));
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		public struct CalcViewPositionJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Mathematics.float4x4 worldToCameraMatrix;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> WorldPositions;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> ViewPositionZArray;

			public unsafe void Execute(int index)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(WorldPositions);
				float z = worldToCameraMatrix.c0.z;
				float z2 = worldToCameraMatrix.c1.z;
				float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z3 = worldToCameraMatrix.c2.z;
				float z4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float z5 = worldToCameraMatrix.c3.z;
				*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(ViewPositionZArray) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = global::System.Math.Abs(z5 + (x * z + y * z2 + z4 * z3));
			}
		}

		private readonly TreeFixtureDitherManagerModel _model;

		private FieldCamera FieldCamera => _model.FieldCamera;

		private global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.TreeFixtureView> TreeFixtureViewHashSet => _model.TreeFixtureViewHashSet;

		public bool IsNeedRaycast => true;

		public float AvatarDepth { get; private set; }

		public float DitherStartDistance { get; private set; }

		public TreeFixtureDitherCalculation(TreeFixtureDitherManagerModel model)
		{
			_model = model;
		}

		public void OnUpdate()
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player == null)
			{
				return;
			}
			global::UnityEngine.Camera camera = _model.FieldCamera?.ViewCamera;
			if (camera == null)
			{
				return;
			}
			global::UnityEngine.Matrix4x4 worldToCameraMatrix = camera.worldToCameraMatrix;
			global::UnityEngine.Vector3 position = player.Position;
			global::UnityEngine.Vector3 position2 = camera.transform.position;
			AvatarDepth = global::System.Math.Abs((worldToCameraMatrix * new global::UnityEngine.Vector4
			{
				x = position.x - position2.x,
				y = position.y - position2.y,
				z = position.z - position2.z
			}).z);
			float nearClipPlane = camera.nearClipPlane;
			TreeFixtureDitherManagerModel model = _model;
			DitherStartDistance = nearClipPlane + model.GraphicsConfig.TreeFixtureViewDitherMinDistance;
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.TreeFixtureView>.Enumerator enumerator = model.TreeFixtureViewHashSet.GetEnumerator();
			int num = 0;
			int numObjects;
			try
			{
				while (true)
				{
					numObjects = num;
					if (!enumerator.MoveNext())
					{
						break;
					}
					TreeFixtureView current = enumerator.Current;
					numObjects = num;
					bool isCameraDitherTarget;
					if (IsCameraDitherTarget(0, current))
					{
						numObjects = num + 1;
						isCameraDitherTarget = true;
						num++;
					}
					else
					{
						numObjects = num;
						isCameraDitherTarget = false;
					}
					current.IsCameraDitherTarget = isCameraDitherTarget;
				}
				numObjects = num;
			}
			finally
			{
				enumerator.Dispose();
			}
			ExecuteDitherCalculation(camera, player, numObjects, _model.TreeFixtureViewHashSet);
		}

		private bool IsCameraDitherTarget(int index, TreeFixtureView treeFixtureView)
		{
			return treeFixtureView.gameObject.activeInHierarchy;
		}

		private unsafe void ExecuteDitherCalculation(global::UnityEngine.Camera camera, PlayerAvatarPresenter avatar, int numObjects, global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.TreeFixtureView> treeFixtureViews)
		{
			global::Unity.Collections.NativeArray<global::Sekai.Mysekai.TreeFixtureDitherCalculation.OBB> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<global::Sekai.Mysekai.TreeFixtureDitherCalculation.OBB>(numObjects, global::Unity.Collections.Allocator.TempJob);
			global::Unity.Collections.NativeArray<bool> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<bool>(numObjects, global::Unity.Collections.Allocator.TempJob);
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray3 = default;
			nativeArray3 = new global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3>(numObjects, global::Unity.Collections.Allocator.TempJob);
			global::Unity.Collections.NativeArray<float> nativeArray4 = default;
			nativeArray4 = new global::Unity.Collections.NativeArray<float>(numObjects, global::Unity.Collections.Allocator.TempJob);
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.TreeFixtureView>.Enumerator enumerator = treeFixtureViews.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					TreeFixtureView current = enumerator.Current;
					if (current.IsCameraDitherTarget)
					{
						float x = current.MeshBounds.center.x;
						float y = current.MeshBounds.center.y;
						float z = current.MeshBounds.center.z;
						float x2 = current.MeshBounds.extents.x;
						float y2 = current.MeshBounds.extents.y;
						float z2 = current.MeshBounds.extents.z;
						global::UnityEngine.Vector3 position = current.Position;
						global::UnityEngine.Quaternion rotation = current.Rotation;
						global::Unity.Mathematics.float3 center = new global::UnityEngine.Vector3
						{
							x = x + position.x,
							y = y + position.y,
							z = z + position.z
						};
						global::Unity.Mathematics.float3 extents = new global::UnityEngine.Vector3
						{
							x = (x2 + x2) * 0.5f,
							y = (y2 + y2) * 0.5f,
							z = (z2 + z2) * 0.5f
						};
						global::Unity.Mathematics.quaternion rotation2 = rotation;
						*(OBB*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + num * (uint)sizeof(OBB)) = new OBB
						{
							Center = center,
							Extents = extents,
							Rotation = rotation2
						};
						global::Unity.Mathematics.float3 float5 = current.Position;
						*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray3) + num * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
						num++;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			global::Unity.Jobs.JobHandle job = RunRaycastJob(camera, avatar, numObjects, nativeArray, nativeArray2);
			global::Unity.Jobs.JobHandle job2 = RunCalcViewPositionJob(camera.worldToCameraMatrix, nativeArray3, nativeArray4);
			global::Unity.Jobs.JobHandle.CompleteAll(ref job, ref job2);
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.TreeFixtureView>.Enumerator enumerator2 = treeFixtureViews.GetEnumerator();
			int num2 = 0;
			try
			{
				while (enumerator2.MoveNext())
				{
					TreeFixtureView current2 = enumerator2.Current;
					if (current2.IsCameraDitherTarget)
					{
						current2.IsRaycastHit = ((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2))[num2 * (uint)sizeof(bool)] != 0;
						current2.CameraDepth = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray4) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
						num2++;
					}
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
			nativeArray.Dispose();
			nativeArray2.Dispose();
			nativeArray3.Dispose();
			nativeArray4.Dispose();
		}

		private static global::Unity.Jobs.JobHandle RunRaycastJob(global::UnityEngine.Camera camera, PlayerAvatarPresenter avatar, int numObjects, global::Unity.Collections.NativeArray<global::Sekai.Mysekai.TreeFixtureDitherCalculation.OBB> obbs, global::Unity.Collections.NativeArray<bool> outRaycastResults)
		{
			global::Unity.Mathematics.float3 origin = avatar.Position;
			global::UnityEngine.Vector3 forward = camera.transform.forward;
			global::Unity.Mathematics.float3 direction = new global::UnityEngine.Vector3
			{
				x = -forward.x,
				y = -forward.y,
				z = -forward.z
			};
			return new RayOBBJob
			{
				Ray = 
				{
					origin = origin,
					direction = direction
				},
				OBBs = obbs,
				Results = outRaycastResults
			}.Schedule(numObjects, 0);
		}

		private static global::Unity.Jobs.JobHandle RunCalcViewPositionJob(global::Unity.Mathematics.float4x4 worldToCameraMatrix, global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> worldPositions, global::Unity.Collections.NativeArray<float> outViewPositionZs)
		{
			return new CalcViewPositionJob
			{
				worldToCameraMatrix = worldToCameraMatrix,
				WorldPositions = worldPositions,
				ViewPositionZArray = outViewPositionZs
			}.Schedule(worldPositions.Length, 0);
		}
	}
}
