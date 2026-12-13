using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

namespace FUnit.SpringBoneJobs
{
	[global::Unity.Burst.BurstCompileAttribute]
	public struct SpringBoneUpdateJob : global::Unity.Jobs.IJob
	{
		public global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> worldMatrices;

		public global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion> worldRotations;

		public global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion> localRotations;

		[global::Unity.Collections.ReadOnlyAttribute]
		public global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> localPositions;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<int> parentTransformIndices;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<int> springBoneIndices;

		private global::Unity.Collections.NativeArray<int> boneEnabledStates;

		private global::Unity.Collections.NativeArray<int> boneResetTargetStates;

		private global::Unity.Collections.NativeArray<int> shouldBlendStates;

		private global::Unity.Collections.NativeArray<float> blendRatios;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> boneAxes;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion> initialLocalRotations;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> strengths;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> dampingCoefficients;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> gravities;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> boneLengths;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> radii;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> bounces;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> rootPositionBoosts;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> rootRotationBoosts;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<int> pivotRotationIndices;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> externalForces;

		public global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> tailPositions;

		public global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> previousTailPositions;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<int> yActive;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> yMin;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> yMax;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<int> zActive;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> zMin;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> zMax;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<uint> panelColliderMasks;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<uint> capsuleColliderMasks;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<uint> sphereColliderMasks;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> panelToWorld;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> worldToPanel;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> panelWidths;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> panelHeights;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<int> panelEnabled;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> capsuleToWorld;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> worldToCapsule;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> capsuleRadii;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> capsuleHeights;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<int> capsuleEnabled;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> sphereToWorld;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> worldToSphere;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> sphereRadii;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<int> sphereEnabled;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> scenePanelToWorld;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> sceneWorldToPanel;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> scenePanelWidths;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> scenePanelHeights;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<int> scenePanelEnabled;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> sceneCapsuleToWorld;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> sceneWorldToCapsule;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> sceneCapsuleRadii;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> sceneCapsuleHeights;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<int> sceneCapsuleEnabled;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> sceneSphereToWorld;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> sceneWorldToSphere;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<float> sceneSphereRadii;

		[global::Unity.Collections.ReadOnlyAttribute]
		private global::Unity.Collections.NativeArray<int> sceneSphereEnabled;

		private global::UnityEngine.Vector3 gravityDirection;

		private global::UnityEngine.Vector3 rootPositionMovement;

		private global::UnityEngine.Quaternion rootRotationMovement;

		private float dampingMultiplier;

		private float strengthMultiplier;

		private float gravityMultiplier;

		private float velocityScale;

		private float deltaTime;

		private float resetDeltaTime;

		private int resetIterationCount;

		private bool isPaused;

		public static SpringBoneUpdateJob Create(SpringManagerJobData jobData, int[] springBoneIndices, ColliderInfo managerColliderInfo, ColliderInfo sceneColliderInfo)
		{
			global::UnityEngine.Transform[] usedTransforms = jobData.usedTransforms;
			global::FUnit.SpringBone[] springBones = jobData.springBones;
			int length = usedTransforms.Length;
			int length2 = springBones.Length;
			global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4>(length, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion> nativeArray2 = default;
			nativeArray2 = new global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion>(length, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion> nativeArray3 = default;
			nativeArray3 = new global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion>(length, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> nativeArray4 = default;
			nativeArray4 = new global::Unity.Collections.NativeArray<global::UnityEngine.Vector3>(length, global::Unity.Collections.Allocator.Persistent);
			int[] array = FindParentTransformIndices(usedTransforms);
			global::Unity.Collections.NativeArray<int> nativeArray5 = default;
			nativeArray5 = new global::Unity.Collections.NativeArray<int>(array, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<int> nativeArray6 = default;
			nativeArray6 = new global::Unity.Collections.NativeArray<int>(springBoneIndices, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<int> nativeArray7 = default;
			nativeArray7 = new global::Unity.Collections.NativeArray<int>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<int> nativeArray8 = default;
			nativeArray8 = new global::Unity.Collections.NativeArray<int>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<int> nativeArray9 = default;
			nativeArray9 = new global::Unity.Collections.NativeArray<int>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<float> nativeArray10 = default;
			nativeArray10 = new global::Unity.Collections.NativeArray<float>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> nativeArray11 = default;
			nativeArray11 = new global::Unity.Collections.NativeArray<global::UnityEngine.Vector3>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion> nativeArray12 = default;
			nativeArray12 = new global::Unity.Collections.NativeArray<global::UnityEngine.Quaternion>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<float> nativeArray13 = default;
			nativeArray13 = new global::Unity.Collections.NativeArray<float>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<float> nativeArray14 = default;
			nativeArray14 = new global::Unity.Collections.NativeArray<float>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<float> nativeArray15 = default;
			nativeArray15 = new global::Unity.Collections.NativeArray<float>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<float> nativeArray16 = default;
			nativeArray16 = new global::Unity.Collections.NativeArray<float>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<float> nativeArray17 = default;
			nativeArray17 = new global::Unity.Collections.NativeArray<float>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<float> nativeArray18 = default;
			nativeArray18 = new global::Unity.Collections.NativeArray<float>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<float> nativeArray19 = default;
			nativeArray19 = new global::Unity.Collections.NativeArray<float>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<float> nativeArray20 = default;
			nativeArray20 = new global::Unity.Collections.NativeArray<float>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<int> nativeArray21 = default;
			nativeArray21 = new global::Unity.Collections.NativeArray<int>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> nativeArray22 = default;
			nativeArray22 = new global::Unity.Collections.NativeArray<global::UnityEngine.Vector3>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> nativeArray23 = default;
			nativeArray23 = new global::Unity.Collections.NativeArray<global::UnityEngine.Vector3>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> nativeArray24 = default;
			nativeArray24 = new global::Unity.Collections.NativeArray<global::UnityEngine.Vector3>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<int> nativeArray25 = default;
			nativeArray25 = new global::Unity.Collections.NativeArray<int>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<float> nativeArray26 = default;
			nativeArray26 = new global::Unity.Collections.NativeArray<float>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<float> nativeArray27 = default;
			nativeArray27 = new global::Unity.Collections.NativeArray<float>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<int> nativeArray28 = default;
			nativeArray28 = new global::Unity.Collections.NativeArray<int>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<float> nativeArray29 = default;
			nativeArray29 = new global::Unity.Collections.NativeArray<float>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<float> nativeArray30 = default;
			nativeArray30 = new global::Unity.Collections.NativeArray<float>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<uint> nativeArray31 = default;
			nativeArray31 = new global::Unity.Collections.NativeArray<uint>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<uint> nativeArray32 = default;
			nativeArray32 = new global::Unity.Collections.NativeArray<uint>(length2, global::Unity.Collections.Allocator.Persistent);
			global::Unity.Collections.NativeArray<uint> nativeArray33 = default;
			nativeArray33 = new global::Unity.Collections.NativeArray<uint>(length2, global::Unity.Collections.Allocator.Persistent);
			SpringBoneUpdateJob result = new SpringBoneUpdateJob
			{
				worldMatrices = nativeArray,
				worldRotations = nativeArray2,
				localRotations = nativeArray3,
				localPositions = nativeArray4,
				parentTransformIndices = nativeArray5,
				springBoneIndices = nativeArray6,
				boneEnabledStates = nativeArray7,
				boneResetTargetStates = nativeArray8,
				shouldBlendStates = nativeArray9,
				blendRatios = nativeArray10,
				boneAxes = nativeArray11,
				initialLocalRotations = nativeArray12,
				strengths = nativeArray13,
				dampingCoefficients = nativeArray14,
				gravities = nativeArray15,
				boneLengths = nativeArray16,
				radii = nativeArray17,
				bounces = nativeArray18,
				rootPositionBoosts = nativeArray19,
				rootRotationBoosts = nativeArray20,
				pivotRotationIndices = nativeArray21,
				externalForces = nativeArray22,
				tailPositions = nativeArray23,
				previousTailPositions = nativeArray24,
				yActive = nativeArray25,
				yMin = nativeArray26,
				yMax = nativeArray27,
				zActive = nativeArray28,
				zMin = nativeArray29,
				zMax = nativeArray30,
				panelColliderMasks = nativeArray31,
				capsuleColliderMasks = nativeArray32,
				sphereColliderMasks = nativeArray33,
				panelToWorld = managerColliderInfo.panelJob.colliderToWorld,
				worldToPanel = managerColliderInfo.panelJob.worldToCollider,
				panelWidths = managerColliderInfo.panelWidths,
				panelHeights = managerColliderInfo.panelHeights,
				panelEnabled = managerColliderInfo.panelEnabled,
				capsuleToWorld = managerColliderInfo.capsuleJob.colliderToWorld,
				worldToCapsule = managerColliderInfo.capsuleJob.worldToCollider,
				capsuleRadii = managerColliderInfo.capsuleRadii,
				capsuleHeights = managerColliderInfo.capsuleHeights,
				capsuleEnabled = managerColliderInfo.capsuleEnabled,
				sphereToWorld = managerColliderInfo.sphereJob.colliderToWorld,
				worldToSphere = managerColliderInfo.sphereJob.worldToCollider,
				sphereRadii = managerColliderInfo.sphereRadii,
				sphereEnabled = managerColliderInfo.sphereEnabled,
				scenePanelToWorld = sceneColliderInfo.panelJob.colliderToWorld,
				sceneWorldToPanel = sceneColliderInfo.panelJob.worldToCollider,
				scenePanelWidths = sceneColliderInfo.panelWidths,
				scenePanelHeights = sceneColliderInfo.panelHeights,
				scenePanelEnabled = sceneColliderInfo.panelEnabled,
				sceneCapsuleToWorld = sceneColliderInfo.capsuleJob.colliderToWorld,
				sceneWorldToCapsule = sceneColliderInfo.capsuleJob.worldToCollider,
				sceneCapsuleRadii = sceneColliderInfo.capsuleRadii,
				sceneCapsuleHeights = sceneColliderInfo.capsuleHeights,
				sceneCapsuleEnabled = sceneColliderInfo.capsuleEnabled,
				sceneSphereToWorld = sceneColliderInfo.sphereJob.colliderToWorld,
				sceneWorldToSphere = sceneColliderInfo.sphereJob.worldToCollider,
				sceneSphereRadii = sceneColliderInfo.sphereRadii,
				sceneSphereEnabled = sceneColliderInfo.sphereEnabled,
				gravityDirection = 
				{
					y = -1f
				},
				velocityScale = 1f,
				deltaTime = 1f / 60f,
				resetDeltaTime = 1f / 60f
			};
			result.InitializeStartupProperties(jobData, springBones);
			return result;
			static int[] FindParentTransformIndices(global::UnityEngine.Transform[] transforms)
			{
				int num = transforms.Length;
				int[] array2 = new int[num];
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						array2[(nint)num2] = global::System.Array.IndexOf(transforms, transforms[(nint)num2].parent);
						if (num == num3 + 1)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
					return array2;
				}
				return array2;
			}
		}

		public unsafe void DisposeData()
		{
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldMatrices) != null)
			{
				this.worldMatrices.Dispose();
				worldRotations.Dispose();
				localRotations.Dispose();
				localPositions.Dispose();
				parentTransformIndices.Dispose();
				springBoneIndices.Dispose();
				boneEnabledStates.Dispose();
				boneResetTargetStates.Dispose();
				shouldBlendStates.Dispose();
				blendRatios.Dispose();
				boneAxes.Dispose();
				initialLocalRotations.Dispose();
				strengths.Dispose();
				dampingCoefficients.Dispose();
				gravities.Dispose();
				boneLengths.Dispose();
				radii.Dispose();
				bounces.Dispose();
				rootPositionBoosts.Dispose();
				rootRotationBoosts.Dispose();
				pivotRotationIndices.Dispose();
				externalForces.Dispose();
				tailPositions.Dispose();
				previousTailPositions.Dispose();
				yActive.Dispose();
				yMin.Dispose();
				yMax.Dispose();
				zActive.Dispose();
				zMin.Dispose();
				zMax.Dispose();
				panelColliderMasks.Dispose();
				capsuleColliderMasks.Dispose();
				sphereColliderMasks.Dispose();
			}
		}

		private unsafe void InitializeStartupProperties(SpringManagerJobData jobData, global::System.Collections.Generic.IList<global::FUnit.SpringBone> springBones)
		{
			global::FUnit.SpringPanelCollider[] panels = jobData.ManagerColliderInfo.panels;
			global::FUnit.SpringCapsuleCollider[] capsules = jobData.ManagerColliderInfo.capsules;
			global::FUnit.SpringSphereCollider[] spheres = jobData.ManagerColliderInfo.spheres;
			global::UnityEngine.Transform[] usedTransforms = jobData.usedTransforms;
			int count = springBones.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				global::FUnit.SpringBone springBone = springBones[num];
				bool enabled = springBone.enabled;
				*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneEnabledStates) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = (enabled ? 1 : 0);
				bool resetTarget = springBone.resetTarget;
				*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneResetTargetStates) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = (resetTarget ? 1 : 0);
				*(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneAxes) + num2 * (uint)sizeof(global::UnityEngine.Vector3)) = springBone.BoneAxis;
				global::UnityEngine.Quaternion initialLocalRotation = springBone.InitialLocalRotation;
				*(global::UnityEngine.Quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(initialLocalRotations) + (num2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)) = initialLocalRotation;
				float strength = springBone.strength;
				*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(strengths) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = strength;
				float dampingCoefficient = springBone.DampingCoefficient;
				*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dampingCoefficients) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = dampingCoefficient;
				float gravity = springBone.gravity;
				*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(gravities) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = gravity;
				float boneLength = springBone.BoneLength;
				*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneLengths) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = boneLength;
				float radius = springBone.radius;
				*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(radii) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = radius;
				float bounce = springBone.bounce;
				*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bounces) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = bounce;
				float rootPositionBoost = springBone.rootPositionBoost;
				*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rootPositionBoosts) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = rootPositionBoost;
				float rootRotationBoost = springBone.rootRotationBoost;
				*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rootRotationBoosts) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = rootRotationBoost;
				global::UnityEngine.Vector3 tailPos = springBone.tailPos;
				*(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tailPositions) + num2 * (uint)sizeof(global::UnityEngine.Vector3)) = tailPos;
				global::UnityEngine.Vector3 prevTailPos = springBone.prevTailPos;
				*(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(previousTailPositions) + num2 * (uint)sizeof(global::UnityEngine.Vector3)) = prevTailPos;
				*(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(externalForces) + num2 * (uint)sizeof(global::UnityEngine.Vector3)) = default;
				int num3 = global::System.Array.IndexOf(usedTransforms, springBone.pivotNode);
				*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pivotRotationIndices) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num3;
				global::FUnit.AngleLimits yAngleLimits = springBone.yAngleLimits;
				bool active = yAngleLimits.active;
				*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(yActive) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = (active ? 1 : 0);
				float cosMin = yAngleLimits.cosMin;
				*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(yMin) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = cosMin;
				float cosMax = yAngleLimits.cosMax;
				*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(yMax) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = cosMax;
				global::FUnit.AngleLimits zAngleLimits = springBone.zAngleLimits;
				bool active2 = zAngleLimits.active;
				*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(zActive) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = (active2 ? 1 : 0);
				float cosMin2 = zAngleLimits.cosMin;
				*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(zMin) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = cosMin2;
				float cosMax2 = zAngleLimits.cosMax;
				*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(zMax) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = cosMax2;
				uint num4 = BuildColliderMask<global::FUnit.SpringPanelCollider>(panels, springBone.panelColliders);
				*(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(panelColliderMasks) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint)) = num4;
				uint num5 = BuildColliderMask<global::FUnit.SpringCapsuleCollider>(capsules, springBone.capsuleColliders);
				*(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(capsuleColliderMasks) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint)) = num5;
				uint num6 = BuildColliderMask<global::FUnit.SpringSphereCollider>(spheres, springBone.sphereColliders);
				*(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sphereColliderMasks) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint)) = num6;
				if (num2 + 1L == (uint)count)
				{
					break;
				}
				num++;
				num2++;
			}
			static uint BuildColliderMask<T>(T[] allColliders, T[] boneColliders)
			{
				if (boneColliders.Length >= 1)
				{
					long num7 = 0L;
					int num8 = 0;
					int num9;
					while (true)
					{
						num9 = global::System.Array.IndexOf(allColliders, boneColliders[(nint)num7]);
						if (num7 + 1L >= boneColliders.Length)
						{
							break;
						}
						long num10 = num7 + 1L;
						num8 = ((num9 >= 0) ? (1 << num9 + 1) : 0) | num8;
						num7 = num10;
					}
					return (uint)(((num9 >= 0) ? (1 << num9 + 1) : 0) | num8);
				}
				return 0u;
			}
		}

		public void CacheBoneEnabledStates(SpringManagerJobData jobData)
		{
			global::System.Span<global::FUnit.SpringBone> span = jobData.springBones.AsSpan();
			global::System.Span<int> span2 = boneEnabledStates.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				if (span2.Length == num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				bool enabled = System.Runtime.CompilerServices.Unsafe.Add(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(span), (nint)(num & 0x1FFFFFFFFFFFFFFFL)).enabled;
				System.Runtime.CompilerServices.Unsafe.Add(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(span2), (nint)(num & 0x3FFFFFFFFFFFFFFFL)) = (enabled ? 1 : 0);
				if (span.Length == num + 1)
				{
					break;
				}
				num++;
			}
		}

		public void CacheBoneResetTargetStates(SpringManagerJobData jobData)
		{
			global::System.Span<global::FUnit.SpringBone> span = jobData.springBones.AsSpan();
			global::System.Span<int> span2 = boneResetTargetStates.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				if (span2.Length == num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				bool resetTarget = System.Runtime.CompilerServices.Unsafe.Add(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(span), (nint)(num & 0x1FFFFFFFFFFFFFFFL)).resetTarget;
				System.Runtime.CompilerServices.Unsafe.Add(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(span2), (nint)(num & 0x3FFFFFFFFFFFFFFFL)) = (resetTarget ? 1 : 0);
				if (span.Length == num + 1)
				{
					break;
				}
				num++;
			}
		}

		public void UpdatePerFrameData(global::FUnit.SpringManager springManager, SpringManagerJobData jobData, float newDeltaTime, float newVelocityScale, bool hasExternalForces)
		{
			deltaTime = newDeltaTime;
			isPaused = springManager.isPaused;
			gravityDirection = springManager.gravityDirection;
			rootPositionMovement = springManager.RootPositionMovement;
			rootRotationMovement = springManager.RootRotationMovement;
			dampingMultiplier = springManager.ActiveDampingMultiplier;
			strengthMultiplier = springManager.ActiveStrengthMultiplier;
			gravityMultiplier = springManager.ActiveGravityMultiplier;
			int num;
			float num2;
			float num3;
			if (springManager.ShouldResetToAnimationThisFrame)
			{
				num = springManager.ResetBoneIterationCount;
				num2 = springManager.ResetBoneIterationDeltaTime;
				num3 = 1f;
			}
			else
			{
				num2 = 1f / 60f;
				num = 0;
				num3 = newVelocityScale;
			}
			resetDeltaTime = num2;
			resetIterationCount = num;
			velocityScale = num3;
			global::System.Span<global::FUnit.SpringBone> span = jobData.springBones.AsSpan();
			if (jobData.needToRereadTailPositions)
			{
				jobData.needToRereadTailPositions = false;
				global::System.Span<global::UnityEngine.Vector3> span2 = tailPositions.AsSpan();
				global::System.Span<global::UnityEngine.Vector3> span3 = previousTailPositions.AsSpan();
				if (span.Length >= 1)
				{
					int num4 = 0;
					while (true)
					{
						if (span2.Length == num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::FUnit.SpringBone springBone = System.Runtime.CompilerServices.Unsafe.Add(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(span), (nint)(num4 & 0x1FFFFFFFFFFFFFFFL));
						global::UnityEngine.Vector3 tailPos = springBone.tailPos;
						System.Runtime.CompilerServices.Unsafe.Add(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(span2), (global::System.IntPtr)num4) = tailPos;
						if (span3.Length == num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Vector3 prevTailPos = springBone.prevTailPos;
						System.Runtime.CompilerServices.Unsafe.Add(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(span3), (global::System.IntPtr)num4) = prevTailPos;
						if (span.Length == num4 + 1)
						{
							break;
						}
						num4++;
					}
				}
			}
			global::System.Span<global::UnityEngine.Vector3> span4 = externalForces.AsSpan();
			if (hasExternalForces)
			{
				global::System.ReadOnlySpan<int> span5 = boneEnabledStates.AsReadOnlySpan();
				if (span.Length < 1)
				{
					return;
				}
				ulong num5 = (uint)span4.Length;
				ulong num6 = (uint)span5.Length;
				long num7 = (uint)span.Length;
				int num8 = 0;
				int num9 = 0;
				int num10 = 0;
				long num11 = (long)num6;
				long num12 = (long)num5;
				while (true)
				{
					if (num12 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (num11 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float z;
					float y2;
					float x2;
					if (System.Runtime.CompilerServices.Unsafe.Add(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(span5), (global::System.IntPtr)num10) != 0)
					{
						global::UnityEngine.Vector3 externalBoneForces = global::FUnit.SpringManager.GetExternalBoneForces(System.Runtime.CompilerServices.Unsafe.Add(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(span), (global::System.IntPtr)num9));
						float x = externalBoneForces.x;
						float y = externalBoneForces.y;
						z = externalBoneForces.z;
						y2 = y;
						x2 = x;
					}
					else
					{
						x2 = 0f;
						y2 = 0f;
						z = 0f;
					}
					System.Runtime.CompilerServices.Unsafe.Add(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(span4), (global::System.IntPtr)num8) = new global::UnityEngine.Vector3
					{
						x = x2,
						y = y2,
						z = z
					};
					if (num7 + -1L == 0L)
					{
						break;
					}
					num12 += -1L;
					num11 += -1L;
					num10++;
					num9++;
					num8++;
					num7 += -1L;
				}
			}
			else
			{
				if (span.Length < 1)
				{
					return;
				}
				ulong num13 = (uint)span4.Length;
				long num14 = (uint)span.Length;
				int num15 = 0;
				long num16 = (long)num13;
				while (true)
				{
					if (num16 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					System.Runtime.CompilerServices.Unsafe.Add(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(span4), (global::System.IntPtr)num15) = default;
					if (num14 == 1L)
					{
						break;
					}
					num16 += -1L;
					num15++;
					num14 += -1L;
				}
			}
		}

		public unsafe void Execute()
		{
			if (resetIterationCount >= 1)
			{
				int num = 0;
				while (true)
				{
					PerformIteration(resetDeltaTime, 0f, applyToResetTargetBones: true);
					if (num + 1 >= resetIterationCount)
					{
						break;
					}
					num++;
				}
				int length = ((global::Unity.Collections.NativeArray<global::UnityEngine.Vector3>)previousTailPositions).Length;
				if (length < 1)
				{
					PerformIteration(deltaTime, 1f);
					return;
				}
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					global::UnityEngine.Vector3 vector = *(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tailPositions) + num2 * (uint)sizeof(global::UnityEngine.Vector3));
					*(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(previousTailPositions) + num2 * (uint)sizeof(global::UnityEngine.Vector3)) = vector;
					if ((long)(uint)length * 12L == num3 + 12L)
					{
						break;
					}
					num2++;
					num3 += 12L;
				}
				PerformIteration(deltaTime, 1f);
			}
			else
			{
				PerformIteration(deltaTime, 1f);
			}
		}

		private unsafe void PerformIteration(float activeDeltaTime, float externalForceScale, bool applyToResetTargetBones = false)
		{
			int length = ((global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4>)worldMatrices).Length;
			if (length < 1)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			long num5 = 0L;
			while (true)
			{
				int num6 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(parentTransformIndices) + num * (uint)sizeof(int));
				if (num6 != -1)
				{
					void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(localPositions);
					void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(localRotations);
					int num7 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(springBoneIndices) + num * (uint)sizeof(int));
					global::UnityEngine.Vector3 vector = *(global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks + num2 * (uint)sizeof(global::UnityEngine.Vector3));
					float num8 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + num3 * (uint)sizeof(global::UnityEngine.Quaternion)))->x;
					float num9 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + num3 * (uint)sizeof(global::UnityEngine.Quaternion)))->y;
					float num10 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + num3 * (uint)sizeof(global::UnityEngine.Quaternion)))->z;
					float w = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + num3 * (uint)sizeof(global::UnityEngine.Quaternion)))->w;
					if (num7 != -1 && !isPaused)
					{
						int num11 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneEnabledStates) + (num7 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						if (((applyToResetTargetBones ? (((*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneResetTargetStates) + (num7 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) != 0) ? 1 : 0) & 1) : 0) | (((num11 != 0) ? 1 : 0) & 1)) != 0)
						{
							global::UnityEngine.Vector3 headPosition = ((global::UnityEngine.Matrix4x4)(*(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldMatrices) + (num6 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)))).MultiplyPoint(vector);
							global::UnityEngine.Vector3 vector2 = SatisfyConstraints(headPosition, ApplyForces(headPosition, num6, num7, activeDeltaTime, activeDeltaTime * activeDeltaTime, externalForceScale), num6, num7);
							global::UnityEngine.Quaternion quaternion = ComputeNewLocalRotation(headPosition, vector2, num6, num7);
							*(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tailPositions) + num7 * (uint)sizeof(global::UnityEngine.Vector3)) = vector2;
							*(global::UnityEngine.Quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(localRotations) + num3 * (uint)sizeof(global::UnityEngine.Quaternion)) = quaternion;
							float x = quaternion.x;
							float y = quaternion.y;
							float z = quaternion.z;
							w = quaternion.w;
							num10 = z;
							num9 = y;
							num8 = x;
						}
					}
					global::UnityEngine.Matrix4x4 matrix4x = *(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldMatrices) + (num6 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)) * global::UnityEngine.Matrix4x4.TRS(vector, new global::UnityEngine.Quaternion
					{
						x = num8,
						y = num9,
						z = num10,
						w = w
					}, new global::UnityEngine.Vector3
					{
						x = 1f,
						y = 1f,
						z = 1f
					});
					*(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldMatrices) + num4 * (uint)sizeof(global::UnityEngine.Matrix4x4)) = matrix4x;
					void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldRotations);
					float z2 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + (num6 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->z;
					float w2 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + (num6 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->w;
					float x2 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + (num6 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->x;
					float y2 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + (num6 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->y;
					*(global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + num3 * (uint)sizeof(global::UnityEngine.Quaternion)) = new global::UnityEngine.Quaternion
					{
						x = num10 * y2 + (w * x2 + num8 * w2) - num9 * z2,
						y = num8 * z2 + (w * y2 + num9 * w2) - num10 * x2,
						z = num9 * x2 + (w * z2 + num10 * w2) - num8 * y2,
						w = w * w2 - num8 * x2 - num9 * y2 - num10 * z2
					};
				}
				if ((ulong)(uint)length << 4 == (ulong)(num5 + 16L))
				{
					break;
				}
				num++;
				num2++;
				num3++;
				num4++;
				num5 += 16L;
			}
		}

		private unsafe global::UnityEngine.Vector3 ApplyForces(global::UnityEngine.Vector3 headPosition, int parentIndex, int boneIndex, float activeDeltaTime, float squaredDeltaTime, float externalForceScale)
		{
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rootPositionBoosts);
			void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(tailPositions);
			float num = *(float*)((byte*)unsafeBufferPointerWithoutChecks + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
			void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(previousTailPositions);
			float x = rootPositionMovement.x;
			float y = rootPositionMovement.y;
			float z = rootPositionMovement.z;
			float z2 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks2 + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)))->z;
			float x2 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks3 + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)))->x;
			float y2 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks3 + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)))->y;
			global::UnityEngine.Vector3 vector = *(global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks3 + boneIndex * (uint)sizeof(global::UnityEngine.Vector3));
			float z3 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks3 + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)))->z;
			global::UnityEngine.Quaternion quaternion = rootRotationMovement;
			float x3 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks2 + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)))->x;
			float y3 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks2 + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)))->y;
			global::UnityEngine.Vector3 vector2 = quaternion * vector;
			void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rootRotationBoosts);
			void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(previousTailPositions);
			float num2 = *(float*)((byte*)unsafeBufferPointerWithoutChecks4 + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
			*(global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks5 + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)) = new global::UnityEngine.Vector3
			{
				x = x3 - x * num + (vector2.x - x2) * num2,
				y = y3 - y * num + (vector2.y - y2) * num2,
				z = z2 - num * z + num2 * (vector2.z - z3)
			};
			void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldRotations);
			void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(initialLocalRotations);
			float z4 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (parentIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->z;
			float w = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (parentIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->w;
			float x4 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (boneIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->x;
			float y4 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (boneIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->y;
			float z5 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (boneIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->z;
			float w2 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (boneIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->w;
			float x5 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (parentIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->x;
			float y5 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (parentIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->y;
			global::UnityEngine.Vector3 vector3 = *(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneAxes) + boneIndex * (uint)sizeof(global::UnityEngine.Vector3));
			global::UnityEngine.Vector3 vector4 = new global::UnityEngine.Quaternion
			{
				x = y5 * z5 + (w * x4 + x5 * w2) - z4 * y4,
				y = z4 * x4 + (w * y4 + y5 * w2) - x5 * z5,
				z = x5 * y4 + (w * z5 + z4 * w2) - y5 * x4,
				w = w * w2 - x5 * x4 - y5 * y4 - z4 * z5
			} * vector3;
			void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneLengths);
			void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(strengths);
			float num3 = *(float*)((byte*)unsafeBufferPointerWithoutChecks8 + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
			void* unsafeBufferPointerWithoutChecks10 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dampingCoefficients);
			float num4 = dampingMultiplier;
			float num5 = *(float*)((byte*)unsafeBufferPointerWithoutChecks10 + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
			float num6 = strengthMultiplier;
			float num7 = *(float*)((byte*)unsafeBufferPointerWithoutChecks9 + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
			float num8 = velocityScale;
			float num9 = headPosition.z + vector4.z * num3 - (z2 - num * z + num2 * (vector2.z - z3));
			float num10 = headPosition.z + vector4.z * num3;
			float num11 = z2 - num * z + num2 * (vector2.z - z3) + (headPosition.z + vector4.z * num3 - (z2 - num * z + num2 * (vector2.z - z3))) * (num7 * num6 * squaredDeltaTime);
			float num12 = z2 - num * z + num2 * (vector2.z - z3) - z3;
			float num13 = num8 - num5 * num4 * activeDeltaTime;
			float num14 = 0f;
			float num15 = num13;
			uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
			float num18 = num9 * (num10 - (num11 + num12 * ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 & num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num17)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num16)) : ((!(num15 > num14)) ? num14 : num15))))))));
			float num19 = headPosition.x + vector4.x * num3 - (x3 - x * num + (vector2.x - x2) * num2);
			float num20 = headPosition.x + vector4.x * num3;
			float num21 = x3 - x * num + (vector2.x - x2) * num2 + (headPosition.x + vector4.x * num3 - (x3 - x * num + (vector2.x - x2) * num2)) * (num7 * num6 * squaredDeltaTime);
			float num22 = x3 - x * num + (vector2.x - x2) * num2 - x2;
			float num23 = num8 - num5 * num4 * activeDeltaTime;
			float num24 = 0f;
			float num25 = num23;
			uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
			uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
			float num28 = num19 * (num20 - (num21 + num22 * ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 & num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num27)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num26)) : ((!(num25 > num24)) ? num24 : num25))))))));
			float num29 = headPosition.y + vector4.y * num3 - (y3 - y * num + (vector2.y - y2) * num2);
			float num30 = headPosition.y + vector4.y * num3;
			float num31 = y3 - y * num + (vector2.y - y2) * num2 + (headPosition.y + vector4.y * num3 - (y3 - y * num + (vector2.y - y2) * num2)) * (num7 * num6 * squaredDeltaTime);
			float num32 = y3 - y * num + (vector2.y - y2) * num2 - y2;
			float num33 = num8 - num5 * num4 * activeDeltaTime;
			float num34 = 0f;
			float num35 = num33;
			uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
			uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
			float num114;
			float num115;
			float num116;
			if (num18 + (num28 + num29 * (num30 - (num31 + num32 * ((num35 == num34) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 & num37)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num37)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num36)) : ((!(num35 > num34)) ? num34 : num35))))))))) < 0f)
			{
				float num38 = headPosition.z + vector4.z * num3;
				float num39 = z2 - num * z + num2 * (vector2.z - z3) + (headPosition.z + vector4.z * num3 - (z2 - num * z + num2 * (vector2.z - z3))) * (num7 * num6 * squaredDeltaTime);
				float num40 = z2 - num * z + num2 * (vector2.z - z3) - z3;
				float num41 = num8 - num5 * num4 * activeDeltaTime;
				float num42 = 0f;
				float num43 = num41;
				uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
				uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
				float num46 = num38 - (num39 + num40 * ((num43 == num42) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 & num45)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num45)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num44)) : ((!(num43 > num42)) ? num42 : num43)))))));
				float num47 = headPosition.z + vector4.z * num3;
				float num48 = z2 - num * z + num2 * (vector2.z - z3) + (headPosition.z + vector4.z * num3 - (z2 - num * z + num2 * (vector2.z - z3))) * (num7 * num6 * squaredDeltaTime);
				float num49 = z2 - num * z + num2 * (vector2.z - z3) - z3;
				float num50 = num8 - num5 * num4 * activeDeltaTime;
				float num51 = 0f;
				float num52 = num50;
				uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
				uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
				float num55 = num46 * (num47 - (num48 + num49 * ((num52 == num51) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 & num54)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num54)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num53)) : ((!(num52 > num51)) ? num51 : num52))))))));
				float num56 = headPosition.x + vector4.x * num3;
				float num57 = x3 - x * num + (vector2.x - x2) * num2 + (headPosition.x + vector4.x * num3 - (x3 - x * num + (vector2.x - x2) * num2)) * (num7 * num6 * squaredDeltaTime);
				float num58 = x3 - x * num + (vector2.x - x2) * num2 - x2;
				float num59 = num8 - num5 * num4 * activeDeltaTime;
				float num60 = 0f;
				float num61 = num59;
				uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
				uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
				float num64 = num56 - (num57 + num58 * ((num61 == num60) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 & num63)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num63)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num62)) : ((!(num61 > num60)) ? num60 : num61)))))));
				float num65 = headPosition.x + vector4.x * num3;
				float num66 = x3 - x * num + (vector2.x - x2) * num2 + (headPosition.x + vector4.x * num3 - (x3 - x * num + (vector2.x - x2) * num2)) * (num7 * num6 * squaredDeltaTime);
				float num67 = x3 - x * num + (vector2.x - x2) * num2 - x2;
				float num68 = num8 - num5 * num4 * activeDeltaTime;
				float num69 = 0f;
				float num70 = num68;
				uint num71 = (uint)global::System.BitConverter.SingleToInt32Bits(num70);
				uint num72 = (uint)global::System.BitConverter.SingleToInt32Bits(num69);
				float num73 = num64 * (num65 - (num66 + num67 * ((num70 == num69) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 & num72)) : (((num71 & 0x7FFFFFFF) > 2139095040 && (num71 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040 && (num72 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040) ? (((num72 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num72)) : (((num72 & 0x7FFFFFFF) > 2139095040) ? (((num71 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num71)) : ((!(num70 > num69)) ? num69 : num70))))))));
				float num74 = headPosition.y + vector4.y * num3;
				float num75 = y3 - y * num + (vector2.y - y2) * num2 + (headPosition.y + vector4.y * num3 - (y3 - y * num + (vector2.y - y2) * num2)) * (num7 * num6 * squaredDeltaTime);
				float num76 = y3 - y * num + (vector2.y - y2) * num2 - y2;
				float num77 = num8 - num5 * num4 * activeDeltaTime;
				float num78 = 0f;
				float num79 = num77;
				uint num80 = (uint)global::System.BitConverter.SingleToInt32Bits(num79);
				uint num81 = (uint)global::System.BitConverter.SingleToInt32Bits(num78);
				float num82 = num74 - (num75 + num76 * ((num79 == num78) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 & num81)) : (((num80 & 0x7FFFFFFF) > 2139095040 && (num80 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040 && (num81 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num80 & 0x7FFFFFFF) > 2139095040) ? (((num81 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num81)) : (((num81 & 0x7FFFFFFF) > 2139095040) ? (((num80 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num80)) : ((!(num79 > num78)) ? num78 : num79)))))));
				float num83 = headPosition.y + vector4.y * num3;
				float num84 = y3 - y * num + (vector2.y - y2) * num2 + (headPosition.y + vector4.y * num3 - (y3 - y * num + (vector2.y - y2) * num2)) * (num7 * num6 * squaredDeltaTime);
				float num85 = y3 - y * num + (vector2.y - y2) * num2 - y2;
				float num86 = num8 - num5 * num4 * activeDeltaTime;
				float num87 = 0f;
				float num88 = num86;
				uint num89 = (uint)global::System.BitConverter.SingleToInt32Bits(num88);
				uint num90 = (uint)global::System.BitConverter.SingleToInt32Bits(num87);
				if (!(num55 + (num73 + num82 * (num83 - (num84 + num85 * ((num88 == num87) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 & num90)) : (((num89 & 0x7FFFFFFF) > 2139095040 && (num89 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : (((num90 & 0x7FFFFFFF) > 2139095040 && (num90 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : (((num89 & 0x7FFFFFFF) > 2139095040) ? (((num90 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num90)) : (((num90 & 0x7FFFFFFF) > 2139095040) ? (((num89 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num89)) : ((!(num88 > num87)) ? num87 : num88))))))))) > (headPosition.z + vector4.z * num3 - (z2 - num * z + num2 * (vector2.z - z3))) * (headPosition.z + vector4.z * num3 - (z2 - num * z + num2 * (vector2.z - z3))) + ((headPosition.y + vector4.y * num3 - (y3 - y * num + (vector2.y - y2) * num2)) * (headPosition.y + vector4.y * num3 - (y3 - y * num + (vector2.y - y2) * num2)) + ((headPosition.x + vector4.x * num3 - (x3 - x * num + (vector2.x - x2) * num2)) * (headPosition.x + vector4.x * num3 - (x3 - x * num + (vector2.x - x2) * num2)) + (1f / activeDeltaTime * (z2 - num * z + num2 * (vector2.z - z3) - z3) * (1f / activeDeltaTime * (z2 - num * z + num2 * (vector2.z - z3) - z3)) * ((!(num7 * num6 > 1E-05f)) ? 1f : (1f / (num7 * num6))) + ((x3 - x * num + (vector2.x - x2) * num2 - x2) * (1f / activeDeltaTime) * ((x3 - x * num + (vector2.x - x2) * num2 - x2) * (1f / activeDeltaTime)) * ((!(num7 * num6 > 1E-05f)) ? 1f : (1f / (num7 * num6))) + (y3 - y * num + (vector2.y - y2) * num2 - y2) * (1f / activeDeltaTime) * ((y3 - y * num + (vector2.y - y2) * num2 - y2) * (1f / activeDeltaTime)) * ((!(num7 * num6 > 1E-05f)) ? 1f : (1f / (num7 * num6)))))))))
				{
					float num91 = x3 - x * num + (vector2.x - x2) * num2 + (headPosition.x + vector4.x * num3 - (x3 - x * num + (vector2.x - x2) * num2)) * (num7 * num6 * squaredDeltaTime);
					float num92 = x3 - x * num + (vector2.x - x2) * num2 - x2;
					float num93 = num8 - num5 * num4 * activeDeltaTime;
					float num94 = 0f;
					float num95 = num93;
					uint num96 = (uint)global::System.BitConverter.SingleToInt32Bits(num95);
					uint num97 = (uint)global::System.BitConverter.SingleToInt32Bits(num94);
					float num98 = num91 + num92 * ((num95 == num94) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 & num97)) : (((num96 & 0x7FFFFFFF) > 2139095040 && (num96 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040 && (num97 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num96 & 0x7FFFFFFF) > 2139095040) ? (((num97 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num97)) : (((num97 & 0x7FFFFFFF) > 2139095040) ? (((num96 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num96)) : ((!(num95 > num94)) ? num94 : num95))))));
					float num99 = y3 - y * num + (vector2.y - y2) * num2 + (headPosition.y + vector4.y * num3 - (y3 - y * num + (vector2.y - y2) * num2)) * (num7 * num6 * squaredDeltaTime);
					float num100 = y3 - y * num + (vector2.y - y2) * num2 - y2;
					float num101 = num8 - num5 * num4 * activeDeltaTime;
					float num102 = 0f;
					float num103 = num101;
					uint num104 = (uint)global::System.BitConverter.SingleToInt32Bits(num103);
					uint num105 = (uint)global::System.BitConverter.SingleToInt32Bits(num102);
					float num106 = num99 + num100 * ((num103 == num102) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 & num105)) : (((num104 & 0x7FFFFFFF) > 2139095040 && (num104 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : (((num105 & 0x7FFFFFFF) > 2139095040 && (num105 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : (((num104 & 0x7FFFFFFF) > 2139095040) ? (((num105 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num105)) : (((num105 & 0x7FFFFFFF) > 2139095040) ? (((num104 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num104)) : ((!(num103 > num102)) ? num102 : num103))))));
					float num107 = z2 - num * z + num2 * (vector2.z - z3) + (headPosition.z + vector4.z * num3 - (z2 - num * z + num2 * (vector2.z - z3))) * (num7 * num6 * squaredDeltaTime);
					float num108 = z2 - num * z + num2 * (vector2.z - z3) - z3;
					float num109 = num8 - num5 * num4 * activeDeltaTime;
					float num110 = 0f;
					float num111 = num109;
					uint num112 = (uint)global::System.BitConverter.SingleToInt32Bits(num111);
					uint num113 = (uint)global::System.BitConverter.SingleToInt32Bits(num110);
					num114 = num107 + num108 * ((num111 == num110) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 & num113)) : (((num112 & 0x7FFFFFFF) > 2139095040 && (num112 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : (((num113 & 0x7FFFFFFF) > 2139095040 && (num113 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num112 & 0x7FFFFFFF) > 2139095040) ? (((num113 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num113)) : (((num113 & 0x7FFFFFFF) > 2139095040) ? (((num112 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num112)) : ((!(num111 > num110)) ? num110 : num111))))));
					num115 = num106;
					num116 = num98;
				}
				else
				{
					float num117 = headPosition.x + vector4.x * num3;
					float num118 = headPosition.y + vector4.y * num3;
					num114 = headPosition.z + vector4.z * num3;
					num115 = num118;
					num116 = num117;
				}
			}
			else
			{
				float num119 = x3 - x * num + (vector2.x - x2) * num2 + (headPosition.x + vector4.x * num3 - (x3 - x * num + (vector2.x - x2) * num2)) * (num7 * num6 * squaredDeltaTime);
				float num120 = x3 - x * num + (vector2.x - x2) * num2 - x2;
				float num121 = num8 - num5 * num4 * activeDeltaTime;
				float num122 = 0f;
				float num123 = num121;
				uint num124 = (uint)global::System.BitConverter.SingleToInt32Bits(num123);
				uint num125 = (uint)global::System.BitConverter.SingleToInt32Bits(num122);
				float num126 = num119 + num120 * ((num123 == num122) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 & num125)) : (((num124 & 0x7FFFFFFF) > 2139095040 && (num124 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040 && (num125 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num124 & 0x7FFFFFFF) > 2139095040) ? (((num125 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num124 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num125)) : (((num125 & 0x7FFFFFFF) > 2139095040) ? (((num124 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num124)) : ((!(num123 > num122)) ? num122 : num123))))));
				float num127 = y3 - y * num + (vector2.y - y2) * num2 + (headPosition.y + vector4.y * num3 - (y3 - y * num + (vector2.y - y2) * num2)) * (num7 * num6 * squaredDeltaTime);
				float num128 = y3 - y * num + (vector2.y - y2) * num2 - y2;
				float num129 = num8 - num5 * num4 * activeDeltaTime;
				float num130 = 0f;
				float num131 = num129;
				uint num132 = (uint)global::System.BitConverter.SingleToInt32Bits(num131);
				uint num133 = (uint)global::System.BitConverter.SingleToInt32Bits(num130);
				float num134 = num127 + num128 * ((num131 == num130) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 & num133)) : (((num132 & 0x7FFFFFFF) > 2139095040 && (num132 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : (((num133 & 0x7FFFFFFF) > 2139095040 && (num133 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : (((num132 & 0x7FFFFFFF) > 2139095040) ? (((num133 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num133)) : (((num133 & 0x7FFFFFFF) > 2139095040) ? (((num132 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num132)) : ((!(num131 > num130)) ? num130 : num131))))));
				float num135 = z2 - num * z + num2 * (vector2.z - z3) + (headPosition.z + vector4.z * num3 - (z2 - num * z + num2 * (vector2.z - z3))) * (num7 * num6 * squaredDeltaTime);
				float num136 = z2 - num * z + num2 * (vector2.z - z3) - z3;
				float num137 = num8 - num5 * num4 * activeDeltaTime;
				float num138 = 0f;
				float num139 = num137;
				uint num140 = (uint)global::System.BitConverter.SingleToInt32Bits(num139);
				uint num141 = (uint)global::System.BitConverter.SingleToInt32Bits(num138);
				num114 = num135 + num136 * ((num139 == num138) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 & num141)) : (((num140 & 0x7FFFFFFF) > 2139095040 && (num140 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : (((num141 & 0x7FFFFFFF) > 2139095040 && (num141 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : (((num140 & 0x7FFFFFFF) > 2139095040) ? (((num141 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num141)) : (((num141 & 0x7FFFFFFF) > 2139095040) ? (((num140 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num140)) : ((!(num139 > num138)) ? num138 : num139))))));
				num115 = num134;
				num116 = num126;
			}
			void* unsafeBufferPointerWithoutChecks11 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(gravities);
			void* unsafeBufferPointerWithoutChecks12 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(externalForces);
			float num142 = gravityMultiplier;
			float x6 = gravityDirection.x;
			float y6 = gravityDirection.y;
			float num143 = *(float*)((byte*)unsafeBufferPointerWithoutChecks11 + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
			float z6 = gravityDirection.z;
			float x7 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks12 + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)))->x;
			float y7 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks12 + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)))->y;
			float z7 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks12 + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)))->z;
			float x8;
			float y8;
			float z8;
			if (!((num116 + (x7 * externalForceScale + x6 * (num143 * num142)) * squaredDeltaTime - headPosition.x) * (num116 + (x7 * externalForceScale + x6 * (num143 * num142)) * squaredDeltaTime - headPosition.x) + (num115 + (y7 * externalForceScale + y6 * (num143 * num142)) * squaredDeltaTime - headPosition.y) * (num115 + (y7 * externalForceScale + y6 * (num143 * num142)) * squaredDeltaTime - headPosition.y) + (num114 + (z7 * externalForceScale + num143 * num142 * z6) * squaredDeltaTime - headPosition.z) * (num114 + (z7 * externalForceScale + num143 * num142 * z6) * squaredDeltaTime - headPosition.z) > num3 * num3))
			{
				x8 = num116 + (x7 * externalForceScale + x6 * (num143 * num142)) * squaredDeltaTime;
				y8 = num115 + (y7 * externalForceScale + y6 * (num143 * num142)) * squaredDeltaTime;
				z8 = num114 + (z7 * externalForceScale + num143 * num142 * z6) * squaredDeltaTime;
			}
			else
			{
				float num144 = headPosition.x + (num116 + (x7 * externalForceScale + x6 * (num143 * num142)) * squaredDeltaTime - headPosition.x) * (num3 / (float)global::System.Math.Sqrt((num116 + (x7 * externalForceScale + x6 * (num143 * num142)) * squaredDeltaTime - headPosition.x) * (num116 + (x7 * externalForceScale + x6 * (num143 * num142)) * squaredDeltaTime - headPosition.x) + (num115 + (y7 * externalForceScale + y6 * (num143 * num142)) * squaredDeltaTime - headPosition.y) * (num115 + (y7 * externalForceScale + y6 * (num143 * num142)) * squaredDeltaTime - headPosition.y) + (num114 + (z7 * externalForceScale + num143 * num142 * z6) * squaredDeltaTime - headPosition.z) * (num114 + (z7 * externalForceScale + num143 * num142 * z6) * squaredDeltaTime - headPosition.z)));
				float num145 = headPosition.y + (num115 + (y7 * externalForceScale + y6 * (num143 * num142)) * squaredDeltaTime - headPosition.y) * (num3 / (float)global::System.Math.Sqrt((num116 + (x7 * externalForceScale + x6 * (num143 * num142)) * squaredDeltaTime - headPosition.x) * (num116 + (x7 * externalForceScale + x6 * (num143 * num142)) * squaredDeltaTime - headPosition.x) + (num115 + (y7 * externalForceScale + y6 * (num143 * num142)) * squaredDeltaTime - headPosition.y) * (num115 + (y7 * externalForceScale + y6 * (num143 * num142)) * squaredDeltaTime - headPosition.y) + (num114 + (z7 * externalForceScale + num143 * num142 * z6) * squaredDeltaTime - headPosition.z) * (num114 + (z7 * externalForceScale + num143 * num142 * z6) * squaredDeltaTime - headPosition.z)));
				z8 = headPosition.z + (num114 + (z7 * externalForceScale + num143 * num142 * z6) * squaredDeltaTime - headPosition.z) * (num3 / (float)global::System.Math.Sqrt((num116 + (x7 * externalForceScale + x6 * (num143 * num142)) * squaredDeltaTime - headPosition.x) * (num116 + (x7 * externalForceScale + x6 * (num143 * num142)) * squaredDeltaTime - headPosition.x) + (num115 + (y7 * externalForceScale + y6 * (num143 * num142)) * squaredDeltaTime - headPosition.y) * (num115 + (y7 * externalForceScale + y6 * (num143 * num142)) * squaredDeltaTime - headPosition.y) + (num114 + (z7 * externalForceScale + num143 * num142 * z6) * squaredDeltaTime - headPosition.z) * (num114 + (z7 * externalForceScale + num143 * num142 * z6) * squaredDeltaTime - headPosition.z)));
				y8 = num145;
				x8 = num144;
			}
			return new global::UnityEngine.Vector3
			{
				x = x8,
				y = y8,
				z = z8
			};
		}

		private unsafe global::UnityEngine.Vector3 SatisfyConstraints(global::UnityEngine.Vector3 headPosition, global::UnityEngine.Vector3 tailPosition, int parentIndex, int boneIndex)
		{
			global::UnityEngine.Vector3 tailPos = tailPosition;
			int num = CheckForCollision(boneIndex, headPosition, ref tailPos);
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(yActive);
			void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(zActive);
			int num2 = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
			float z;
			float num3;
			float num4;
			if ((*(int*)((byte*)unsafeBufferPointerWithoutChecks2 + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) | num2) == 0)
			{
				float x = tailPos.x;
				float y = tailPos.y;
				z = tailPos.z;
				num3 = y;
				num4 = x;
			}
			else
			{
				global::UnityEngine.Vector3 vector = ApplyAngleLimits(headPosition, tailPos, boneIndex);
				float x2 = vector.x;
				float y2 = vector.y;
				z = vector.z;
				num3 = y2;
				num4 = x2;
			}
			float num5 = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneLengths) + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
			float num8;
			float num9;
			float num10;
			if ((num4 - headPosition.x) * (num4 - headPosition.x) + (num3 - headPosition.y) * (num3 - headPosition.y) + (z - headPosition.z) * (z - headPosition.z) > 9.999999E-09f)
			{
				float num6 = (num4 - headPosition.x) * (num5 / (float)global::System.Math.Sqrt((num4 - headPosition.x) * (num4 - headPosition.x) + (num3 - headPosition.y) * (num3 - headPosition.y) + (z - headPosition.z) * (z - headPosition.z)));
				float num7 = (num3 - headPosition.y) * (num5 / (float)global::System.Math.Sqrt((num4 - headPosition.x) * (num4 - headPosition.x) + (num3 - headPosition.y) * (num3 - headPosition.y) + (z - headPosition.z) * (z - headPosition.z)));
				num8 = (z - headPosition.z) * (num5 / (float)global::System.Math.Sqrt((num4 - headPosition.x) * (num4 - headPosition.x) + (num3 - headPosition.y) * (num3 - headPosition.y) + (z - headPosition.z) * (z - headPosition.z)));
				num9 = num7;
				num10 = num6;
			}
			else
			{
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldRotations);
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(initialLocalRotations);
				float z2 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + (parentIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->z;
				float w = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + (parentIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->w;
				float x3 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (boneIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->x;
				float y3 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (boneIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->y;
				float z3 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (boneIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->z;
				float w2 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (boneIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->w;
				float x4 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + (parentIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->x;
				float y4 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + (parentIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->y;
				global::UnityEngine.Vector3 vector2 = *(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneAxes) + boneIndex * (uint)sizeof(global::UnityEngine.Vector3));
				global::UnityEngine.Vector3 vector3 = new global::UnityEngine.Quaternion
				{
					x = y4 * z3 + (w * x3 + x4 * w2) - z2 * y3,
					y = z2 * x3 + (w * y3 + y4 * w2) - x4 * z3,
					z = x4 * y3 + (w * z3 + z2 * w2) - y4 * x3,
					w = w * w2 - x4 * x3 - y4 * y3 - z2 * z3
				} * vector2;
				float num11 = num5 * vector3.x;
				float num12 = num5 * vector3.y;
				num8 = num5 * vector3.z;
				num9 = num12;
				num10 = num11;
			}
			return new global::UnityEngine.Vector3
			{
				x = headPosition.x + num10,
				y = headPosition.y + num9,
				z = headPosition.z + num8
			};
		}

		private unsafe global::UnityEngine.Vector3 ApplyAngleLimits(global::UnityEngine.Vector3 headPosition, global::UnityEngine.Vector3 tailPosition, int boneIndex)
		{
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(yMin);
			void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(yMax);
			void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(zMin);
			void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(zMax);
			float num = *(float*)((byte*)unsafeBufferPointerWithoutChecks + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
			float num2 = *(float*)((byte*)unsafeBufferPointerWithoutChecks2 + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
			float num3 = *(float*)((byte*)unsafeBufferPointerWithoutChecks3 + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
			void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(pivotRotationIndices);
			void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(yActive);
			void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(zActive);
			float num4 = *(float*)((byte*)unsafeBufferPointerWithoutChecks4 + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
			int num5 = *(int*)((byte*)unsafeBufferPointerWithoutChecks5 + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
			int num6 = *(int*)((byte*)unsafeBufferPointerWithoutChecks6 + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
			int num7 = *(int*)((byte*)unsafeBufferPointerWithoutChecks7 + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
			float z;
			float y;
			float x;
			if (num3 > 0.9999f && num4 > 0.9999f && num > 0.9999f && num2 > 0.9999f && num6 != 0 && num7 != 0)
			{
				global::UnityEngine.Vector3 vector = *(global::UnityEngine.Quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldRotations) + (num5 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)) * new global::UnityEngine.Vector3
				{
					x = 1f
				};
				float num8 = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneLengths) + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				float num9 = headPosition.x - vector.x * (num8 / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)));
				float num10 = headPosition.y - vector.y * (num8 / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)));
				float num11 = headPosition.z - vector.z * (num8 / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)));
				float num12 = headPosition.x - vector.x * (num8 / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)));
				float num13 = headPosition.y - vector.y * (num8 / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)));
				z = headPosition.z - vector.z * (num8 / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)));
				y = num13;
				x = num12;
				float z2 = num11;
				float y2 = num10;
				float x2 = num9;
				*(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(previousTailPositions) + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)) = new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z2
				};
				return new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
			}
			global::UnityEngine.Vector3 vector2 = global::UnityEngine.Quaternion.Inverse(*(global::UnityEngine.Quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldRotations) + (num5 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion))) * new global::UnityEngine.Vector3
			{
				x = tailPosition.x - headPosition.x,
				y = tailPosition.y - headPosition.y,
				z = tailPosition.z - headPosition.z
			};
			float num14 = ((vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y) > 9.999999E-09f) ? (1f / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y))) : 1f);
			float pivX;
			float pivY;
			float pivZ;
			int num15;
			if (num6 != 0)
			{
				pivX = vector2.x * num14;
				pivY = vector2.y * num14;
				pivZ = vector2.z * num14;
				bool flag = ConstrainVector(num, num2, num > 0.9999f && num2 > 0.9999f, ref pivX, ref pivY, ref pivZ);
				if (num7 == 0)
				{
					num15 = (int)((flag ? 1u : 0u) << 31) >> 31;
					goto IL_089a;
				}
				num15 = (int)((flag ? 1u : 0u) << 31) >> 31;
			}
			else
			{
				if (num7 == 0)
				{
					float num16 = vector2.x * num14;
					float num17 = vector2.y * num14;
					pivZ = vector2.z * num14;
					pivY = num17;
					pivX = num16;
					num15 = 0;
					goto IL_089a;
				}
				float num18 = vector2.x * num14;
				float num19 = vector2.z * num14;
				float num20 = vector2.y * num14;
				num15 = 0;
				pivY = num20;
				pivZ = num19;
				pivX = num18;
			}
			int num21 = (ConstrainVector(num3, num4, num3 > 0.9999f && num4 > 0.9999f, ref pivX, ref pivZ, ref pivY) ? 1 : 0);
			IL_08fd:
			if (num21 == num15)
			{
				float x3 = tailPosition.x;
				float y3 = tailPosition.y;
				z = tailPosition.z;
				y = y3;
				x = x3;
			}
			else
			{
				global::UnityEngine.Vector3 vector3 = *(global::UnityEngine.Quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldRotations) + (num5 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)) * new global::UnityEngine.Vector3
				{
					x = pivX,
					y = pivY,
					z = pivZ
				};
				float num22 = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bounces) + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				float num23 = tailPosition.x * num22 + (1f - num22) * (headPosition.x + vector3.x * ((float)global::System.Math.Sqrt((tailPosition.z - headPosition.z) * (tailPosition.z - headPosition.z) + ((tailPosition.x - headPosition.x) * (tailPosition.x - headPosition.x) + (tailPosition.y - headPosition.y) * (tailPosition.y - headPosition.y))) / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y))));
				float num24 = tailPosition.y * num22 + (1f - num22) * (headPosition.y + vector3.y * ((float)global::System.Math.Sqrt((tailPosition.z - headPosition.z) * (tailPosition.z - headPosition.z) + ((tailPosition.x - headPosition.x) * (tailPosition.x - headPosition.x) + (tailPosition.y - headPosition.y) * (tailPosition.y - headPosition.y))) / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y))));
				float num25 = tailPosition.z * num22 + (1f - num22) * (headPosition.z + vector3.z * ((float)global::System.Math.Sqrt((tailPosition.z - headPosition.z) * (tailPosition.z - headPosition.z) + ((tailPosition.x - headPosition.x) * (tailPosition.x - headPosition.x) + (tailPosition.y - headPosition.y) * (tailPosition.y - headPosition.y))) / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y))));
				float num26 = headPosition.x + vector3.x * ((float)global::System.Math.Sqrt((tailPosition.z - headPosition.z) * (tailPosition.z - headPosition.z) + ((tailPosition.x - headPosition.x) * (tailPosition.x - headPosition.x) + (tailPosition.y - headPosition.y) * (tailPosition.y - headPosition.y))) / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)));
				float num27 = headPosition.y + vector3.y * ((float)global::System.Math.Sqrt((tailPosition.z - headPosition.z) * (tailPosition.z - headPosition.z) + ((tailPosition.x - headPosition.x) * (tailPosition.x - headPosition.x) + (tailPosition.y - headPosition.y) * (tailPosition.y - headPosition.y))) / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)));
				z = headPosition.z + vector3.z * ((float)global::System.Math.Sqrt((tailPosition.z - headPosition.z) * (tailPosition.z - headPosition.z) + ((tailPosition.x - headPosition.x) * (tailPosition.x - headPosition.x) + (tailPosition.y - headPosition.y) * (tailPosition.y - headPosition.y))) / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)));
				y = num27;
				x = num26;
				float z2 = num25;
				float y2 = num24;
				float x2 = num23;
				*(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(previousTailPositions) + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)) = new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z2
				};
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
			IL_089a:
			num21 = 0;
			goto IL_08fd;
			static bool ConstrainVector(float cosMin, float cosMax, bool bothLimitsAreZero, ref float reference, ref float reference2, ref float reference3)
			{
				float num28 = reference;
				float num29 = reference2;
				if (!(num28 * num28 + num29 * num29 < 9.999999E-09f) && !(-num28 / (float)global::System.Math.Sqrt(num28 * num28 + num29 * num29) >= ((!(num29 > 0f)) ? cosMax : cosMin)))
				{
					if (((!(num29 > 0f)) ? cosMax : cosMin) > 0.9999f)
					{
						float num30 = reference3;
						reference = ((num28 > 0f && bothLimitsAreZero) ? (-((!(1f - num30 * num30 > 1E-06f)) ? 0f : (-(float)global::System.Math.Sqrt(1f - num30 * num30)))) : ((!(1f - num30 * num30 > 1E-06f)) ? 0f : (-(float)global::System.Math.Sqrt(1f - num30 * num30))));
						reference2 = 0f;
					}
					else
					{
						float num31 = ((!(1f - ((!(num29 > 0f)) ? cosMax : cosMin) * ((!(num29 > 0f)) ? cosMax : cosMin) > 0.999999f)) ? ((!(1f - ((!(num29 > 0f)) ? cosMax : cosMin) * ((!(num29 > 0f)) ? cosMax : cosMin) <= 1E-06f)) ? ((float)global::System.Math.Sqrt(1f - ((!(num29 > 0f)) ? cosMax : cosMin) * ((!(num29 > 0f)) ? cosMax : cosMin))) : 0f) : 1f);
						reference = (float)global::System.Math.Sqrt(num28 * num28 + num29 * num29) * -((!(num29 > 0f)) ? cosMax : cosMin);
						reference2 = (float)global::System.Math.Sqrt(num28 * num28 + num29 * num29) * -((!(-num29 / (float)global::System.Math.Sqrt(num28 * num28 + num29 * num29) < 0f)) ? num31 : (-num31));
						float num32 = reference;
						float num33 = reference3;
						float num34 = (((float)global::System.Math.Sqrt(num28 * num28 + num29 * num29) * -((!(-num29 / (float)global::System.Math.Sqrt(num28 * num28 + num29 * num29) < 0f)) ? num31 : (-num31)) * ((float)global::System.Math.Sqrt(num28 * num28 + num29 * num29) * -((!(-num29 / (float)global::System.Math.Sqrt(num28 * num28 + num29 * num29) < 0f)) ? num31 : (-num31))) + num32 * num32 + num33 * num33 > 9.999999E-09f) ? (1f / (float)global::System.Math.Sqrt((float)global::System.Math.Sqrt(num28 * num28 + num29 * num29) * -((!(-num29 / (float)global::System.Math.Sqrt(num28 * num28 + num29 * num29) < 0f)) ? num31 : (-num31)) * ((float)global::System.Math.Sqrt(num28 * num28 + num29 * num29) * -((!(-num29 / (float)global::System.Math.Sqrt(num28 * num28 + num29 * num29) < 0f)) ? num31 : (-num31))) + num32 * num32 + num33 * num33)) : 1f);
						reference = num32 * num34;
						reference2 = num34 * reference2;
						reference3 = num34 * reference3;
					}
					return true;
				}
				return false;
			}
		}

		private unsafe global::UnityEngine.Quaternion ComputeNewLocalRotation(global::UnityEngine.Vector3 headPosition, global::UnityEngine.Vector3 tailPosition, int parentIndex, int boneIndex)
		{
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldRotations);
			void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(initialLocalRotations);
			float num = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (boneIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->z;
			float num2 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (boneIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->w;
			float z = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks + (parentIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->z;
			float w = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks + (parentIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->w;
			float num3 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (boneIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->x;
			float num4 = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (boneIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->y;
			float x = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks + (parentIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->x;
			float y = ((global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks + (parentIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion)))->y;
			global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.Inverse(new global::UnityEngine.Quaternion
			{
				x = num * y + (num2 * x + num3 * w) - num4 * z,
				y = num3 * z + (num2 * y + num4 * w) - num * x,
				z = num4 * x + (num2 * z + num * w) - num3 * y,
				w = num2 * w - num3 * x - num4 * y - num * z
			}) * new global::UnityEngine.Vector3
			{
				x = tailPosition.x - headPosition.x,
				y = tailPosition.y - headPosition.y,
				z = tailPosition.z - headPosition.z
			};
			if (!(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y) < 9.999999E-09f))
			{
				global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.FromToRotation(*(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneAxes) + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)), new global::UnityEngine.Vector3
				{
					x = vector.x * (1f / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y))),
					y = vector.y * (1f / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y))),
					z = vector.z * (1f / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)))
				});
				float num5 = num4 * quaternion.z + (num2 * quaternion.x + num3 * quaternion.w) - num * quaternion.y;
				float num6 = num * quaternion.x + (num2 * quaternion.y + num4 * quaternion.w) - num3 * quaternion.z;
				float num7 = num3 * quaternion.y + (num2 * quaternion.z + num * quaternion.w) - num4 * quaternion.x;
				num2 = num2 * quaternion.w - num3 * quaternion.x - num4 * quaternion.y - num * quaternion.z;
				num = num7;
				num4 = num6;
				num3 = num5;
			}
			return new global::UnityEngine.Quaternion
			{
				x = num3,
				y = num4,
				z = num,
				w = num2
			};
		}

		private unsafe int CheckForCollision(int boneIndex, global::UnityEngine.Vector3 headPosition, ref global::UnityEngine.Vector3 tailPos)
		{
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(previousTailPositions);
			void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(radii);
			void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldRotations);
			float z = tailPos.z;
			float x = *(float*)((byte*)unsafeBufferPointerWithoutChecks2 + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
			global::UnityEngine.Quaternion quaternion = *(global::UnityEngine.Quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + (boneIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Quaternion));
			float x2 = tailPos.x;
			float y = tailPos.y;
			float x3 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)))->x;
			float y2 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)))->y;
			float z2 = ((global::UnityEngine.Vector3*)((byte*)unsafeBufferPointerWithoutChecks + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)))->z;
			global::UnityEngine.Vector3 vector = quaternion * new global::UnityEngine.Vector3
			{
				x = x
			};
			void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneLengths);
			int length = ((global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4>)capsuleToWorld).Length;
			float num = *(float*)((byte*)unsafeBufferPointerWithoutChecks4 + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
			int num3;
			global::UnityEngine.Vector3 hitNormal;
			if (length >= 1)
			{
				uint num2 = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(capsuleColliderMasks) + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
				global::UnityEngine.Vector3 vector2 = new global::UnityEngine.Vector3
				{
					z = 1f
				};
				num3 = 0;
				hitNormal = vector2;
				long num4 = 0L;
				int num5 = 0;
				while (true)
				{
					if (((num2 >> num5 + 1) & 1) != 0 && *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(capsuleEnabled) + (num4 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) != 0)
					{
						num3 = ((global::FUnit.SpringCapsuleCollider.CheckForCollisionAndReact(*(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(capsuleToWorld) + (num4 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)), *(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldToCapsule) + (num4 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)), *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(capsuleRadii) + (num4 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)), *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(capsuleHeights) + (num4 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)), headPosition, ref tailPos, (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)), ref hitNormal) != global::FUnit.SpringBone.CollisionStatus.NoCollision) ? (num3 + 1) : num3);
					}
					if (num4 + 1L == (uint)length)
					{
						break;
					}
					num5++;
					num4++;
				}
			}
			else
			{
				global::UnityEngine.Vector3 vector3 = new global::UnityEngine.Vector3
				{
					z = 1f
				};
				num3 = 0;
				hitNormal = vector3;
			}
			int length2 = ((global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4>)sphereToWorld).Length;
			if (length2 >= 1)
			{
				uint num6 = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sphereColliderMasks) + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
				int num7 = 0;
				long num8 = 0L;
				while (true)
				{
					if (((num6 >> num7 + 1) & 1) != 0 && *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sphereEnabled) + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) != 0)
					{
						num3 = ((global::FUnit.SpringSphereCollider.CheckForCollisionAndReact(*(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sphereToWorld) + (num8 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)), *(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldToSphere) + (num8 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)), *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sphereRadii) + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)), headPosition, num, ref tailPos, (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)), ref hitNormal) != global::FUnit.SpringBone.CollisionStatus.NoCollision) ? (num3 + 1) : num3);
					}
					if (num8 + 1L == (uint)length2)
					{
						break;
					}
					num7++;
					num8++;
				}
			}
			int length3 = ((global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4>)panelToWorld).Length;
			if (length3 >= 1)
			{
				uint num9 = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(panelColliderMasks) + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
				int num10 = 0;
				long num11 = 0L;
				while (true)
				{
					if (((num9 >> num10 + 1) & 1) != 0 && *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(panelEnabled) + (num11 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) != 0)
					{
						num3 = ((global::FUnit.SpringPanelCollider.CheckForCollisionAndReact(*(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(panelToWorld) + (num11 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)), *(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(worldToPanel) + (num11 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)), *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(panelWidths) + (num11 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)), *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(panelHeights) + (num11 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)), headPosition, num, ref tailPos, (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)), ref hitNormal) != global::FUnit.SpringBone.CollisionStatus.NoCollision) ? (num3 + 1) : num3);
					}
					if (num11 + 1L == (uint)length3)
					{
						break;
					}
					num10++;
					num11++;
				}
			}
			int length4 = ((global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4>)sceneCapsuleToWorld).Length;
			if (length4 >= 1)
			{
				long num12 = 0L;
				while (true)
				{
					if (*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sceneCapsuleEnabled) + (num12 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) != 0)
					{
						num3 = ((global::FUnit.SpringCapsuleCollider.CheckForCollisionAndReact(*(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sceneCapsuleToWorld) + (num12 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)), *(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sceneWorldToCapsule) + (num12 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)), *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sceneCapsuleRadii) + (num12 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)), *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sceneCapsuleHeights) + (num12 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)), headPosition, ref tailPos, (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)), ref hitNormal) != global::FUnit.SpringBone.CollisionStatus.NoCollision) ? (num3 + 1) : num3);
					}
					if (num12 + 1L == (uint)length4)
					{
						break;
					}
					num12++;
				}
			}
			int length5 = ((global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4>)sceneSphereToWorld).Length;
			if (length5 >= 1)
			{
				long num13 = 0L;
				while (true)
				{
					if (*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sceneSphereEnabled) + (num13 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) != 0)
					{
						num3 = ((global::FUnit.SpringSphereCollider.CheckForCollisionAndReact(*(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sceneSphereToWorld) + (num13 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)), *(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sceneWorldToSphere) + (num13 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)), *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sceneSphereRadii) + (num13 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)), headPosition, num, ref tailPos, (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)), ref hitNormal) != global::FUnit.SpringBone.CollisionStatus.NoCollision) ? (num3 + 1) : num3);
					}
					if (num13 + 1L == (uint)length5)
					{
						break;
					}
					num13++;
				}
			}
			int length6 = ((global::Unity.Collections.NativeArray<global::UnityEngine.Matrix4x4>)scenePanelToWorld).Length;
			if (length6 >= 1)
			{
				long num14 = 0L;
				while (true)
				{
					if (*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(scenePanelEnabled) + (num14 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) != 0)
					{
						num3 = ((global::FUnit.SpringPanelCollider.CheckForCollisionAndReact(*(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(scenePanelToWorld) + (num14 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)), *(global::UnityEngine.Matrix4x4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sceneWorldToPanel) + (num14 & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Matrix4x4)), *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(scenePanelWidths) + (num14 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)), *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(scenePanelHeights) + (num14 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)), headPosition, num, ref tailPos, (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)), ref hitNormal) != global::FUnit.SpringBone.CollisionStatus.NoCollision) ? (num3 + 1) : num3);
					}
					if (num14 + 1L == (uint)length6)
					{
						break;
					}
					num14++;
				}
			}
			if (num3 >= 1)
			{
				float num15 = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bounces) + (boneIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				float x4 = tailPos.x;
				float y3 = tailPos.y;
				float z3 = tailPos.z;
				*(global::UnityEngine.Vector3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(previousTailPositions) + boneIndex * (uint)sizeof(global::UnityEngine.Vector3)) = new global::UnityEngine.Vector3
				{
					x = hitNormal.x * ((x2 - x3) * hitNormal.x + (y - y2) * hitNormal.y + (z - z2) * hitNormal.z) * num15 + (x4 - (x2 - x3 - hitNormal.x * ((x2 - x3) * hitNormal.x + (y - y2) * hitNormal.y + (z - z2) * hitNormal.z))),
					y = hitNormal.y * ((x2 - x3) * hitNormal.x + (y - y2) * hitNormal.y + (z - z2) * hitNormal.z) * num15 + (y3 - (y - y2 - hitNormal.y * ((x2 - x3) * hitNormal.x + (y - y2) * hitNormal.y + (z - z2) * hitNormal.z))),
					z = num15 * (hitNormal.z * ((x2 - x3) * hitNormal.x + (y - y2) * hitNormal.y + (z - z2) * hitNormal.z)) + (z3 - (z - z2 - hitNormal.z * ((x2 - x3) * hitNormal.x + (y - y2) * hitNormal.y + (z - z2) * hitNormal.z)))
				};
			}
			return ((num3 > 0) ? 1 : 0) & 1;
		}
	}
}
