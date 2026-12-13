using System;
using CP;
using ReSekai.Decompiler;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class BulkHarvestCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private enum ControlPhase
		{
			FollowTimeline,
			HoldLastAppliedPose,
			ReturnBlend
		}

		private const float ENTER_BLEND_SEC = 0.5f;

		private global::UnityEngine.Vector3 _enterPosition;

		private global::UnityEngine.Quaternion _enterRotation;

		private float _enterTime;

		private float _fixedYaw;

		private const float RETURN_BLEND_SEC = 0.3f;

		private ControlPhase _phase;

		private global::UnityEngine.Vector3 _lastAppliedPosition;

		private global::UnityEngine.Quaternion _lastAppliedRotation;

		private bool _inheritsPoseOnExit;

		private float _returnBlendStartTime;

		public BulkHarvestCameraState(FieldCamera camera)
			: base(camera)
		{
		}

		public void OnEnter()
		{
			global::UnityEngine.Transform transform = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera.transform;
			_enterPosition = transform.position;
			_enterRotation = transform.rotation;
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			float x = _enterPosition.x;
			float z = _enterPosition.z;
			_enterTime = realtimeSinceStartup;
			global::UnityEngine.Vector3 anchorPosition = GetAnchorPosition();
			float num = global::ReSekai.Decompiler.NativeImports.atan2f(x - anchorPosition.x, z - anchorPosition.z);
			global::UnityEngine.Vector3 enterPosition = _enterPosition;
			global::UnityEngine.Quaternion enterRotation = _enterRotation;
			_phase = ControlPhase.FollowTimeline;
			_lastAppliedPosition = enterPosition;
			_lastAppliedRotation = enterRotation;
			_fixedYaw = num * 57.29578f;
			_inheritsPoseOnExit = false;
		}

		public void StartReturnBlend()
		{
			_phase = ControlPhase.ReturnBlend;
			_returnBlendStartTime = global::UnityEngine.Time.realtimeSinceStartup;
			ApplyLastAppliedPose();
		}

		public void HoldLastAppliedPose()
		{
			_phase = ControlPhase.HoldLastAppliedPose;
			ApplyLastAppliedPose();
		}

		public void InheritPoseOnExit()
		{
			_inheritsPoseOnExit = true;
		}

		public void OnExit()
		{
			if (!_inheritsPoseOnExit)
			{
				return;
			}
			float x = _lastAppliedPosition.x;
			float y = _lastAppliedPosition.y;
			float z = _lastAppliedPosition.z;
			global::UnityEngine.Vector3 anchorPosition = GetAnchorPosition();
			if (!((float)global::System.Math.Sqrt((z - anchorPosition.z) * (z - anchorPosition.z) + ((x - anchorPosition.x) * (x - anchorPosition.x) + (y - anchorPosition.y) * (y - anchorPosition.y))) < 0.01f))
			{
				FieldCameraModel model = _owner.Model;
				if (model == null)
				{
					throw new global::System.NullReferenceException();
				}
				float value;
				if (!(-(y - anchorPosition.y) / (float)global::System.Math.Sqrt((z - anchorPosition.z) * (z - anchorPosition.z) + ((x - anchorPosition.x) * (x - anchorPosition.x) + (y - anchorPosition.y) * (y - anchorPosition.y))) < -1f))
				{
					float num = -(y - anchorPosition.y) / (float)global::System.Math.Sqrt((z - anchorPosition.z) * (z - anchorPosition.z) + ((x - anchorPosition.x) * (x - anchorPosition.x) + (y - anchorPosition.y) * (y - anchorPosition.y)));
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					value = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					value = -1f;
				}
				model.Pitch = global::ReSekai.Decompiler.NativeImports.asinf(value) * -57.29578f;
				float num6 = global::ReSekai.Decompiler.NativeImports.atan2f(-(x - anchorPosition.x) / (float)global::System.Math.Sqrt((z - anchorPosition.z) * (z - anchorPosition.z) + ((x - anchorPosition.x) * (x - anchorPosition.x) + (y - anchorPosition.y) * (y - anchorPosition.y))), -(z - anchorPosition.z) / (float)global::System.Math.Sqrt((z - anchorPosition.z) * (z - anchorPosition.z) + ((x - anchorPosition.x) * (x - anchorPosition.x) + (y - anchorPosition.y) * (y - anchorPosition.y))));
				float minDistance = model.MinDistance;
				float maxDistance = model.MaxDistance;
				model.Yaw = num6 * 57.29578f;
				model.Distance = (((float)global::System.Math.Sqrt((z - anchorPosition.z) * (z - anchorPosition.z) + ((x - anchorPosition.x) * (x - anchorPosition.x) + (y - anchorPosition.y) * (y - anchorPosition.y))) < minDistance) ? minDistance : ((!((float)global::System.Math.Sqrt((z - anchorPosition.z) * (z - anchorPosition.z) + ((x - anchorPosition.x) * (x - anchorPosition.x) + (y - anchorPosition.y) * (y - anchorPosition.y))) > maxDistance)) ? ((float)global::System.Math.Sqrt((z - anchorPosition.z) * (z - anchorPosition.z) + ((x - anchorPosition.x) * (x - anchorPosition.x) + (y - anchorPosition.y) * (y - anchorPosition.y)))) : maxDistance));
			}
		}

		public void OnUpdate()
		{
			switch (_phase)
			{
			case ControlPhase.FollowTimeline:
				OnFollowTimelineUpdate();
				break;
			case ControlPhase.HoldLastAppliedPose:
				ApplyLastAppliedPose();
				break;
			case ControlPhase.ReturnBlend:
				OnReturnBlendUpdate();
				break;
			}
		}

		private void OnFollowTimelineUpdate()
		{
			global::UnityEngine.Transform transform = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera.transform;
			global::UnityEngine.Vector3 anchorPosition = GetAnchorPosition();
			global::UnityEngine.Vector3 position = transform.position;
			float fixedYaw = _fixedYaw;
			float num = global::ReSekai.Decompiler.NativeImports.atan2f(position.x - anchorPosition.x, position.z - anchorPosition.z);
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(0f, fixedYaw + num * -57.29578f, 0f);
			global::UnityEngine.Vector3 vector = quaternion * new global::UnityEngine.Vector3
			{
				x = position.x - anchorPosition.x,
				y = position.y - anchorPosition.y,
				z = position.z - anchorPosition.z
			};
			global::UnityEngine.Quaternion rotation = transform.rotation;
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			float enterTime = _enterTime;
			float num2;
			float w;
			float z;
			float y;
			float x;
			float z2;
			float y2;
			float x2;
			if (realtimeSinceStartup - enterTime + (realtimeSinceStartup - enterTime) < 0f)
			{
				num2 = 0f;
			}
			else
			{
				if (!(realtimeSinceStartup - enterTime + (realtimeSinceStartup - enterTime) < 1f))
				{
					float num3 = anchorPosition.x + vector.x;
					float num4 = anchorPosition.y + vector.y;
					float num5 = anchorPosition.z + vector.z;
					float num6 = quaternion.y * rotation.z + (quaternion.w * rotation.x + quaternion.x * rotation.w) - quaternion.z * rotation.y;
					float num7 = quaternion.z * rotation.x + (quaternion.w * rotation.y + quaternion.y * rotation.w) - quaternion.x * rotation.z;
					float num8 = quaternion.x * rotation.y + (quaternion.w * rotation.z + quaternion.z * rotation.w) - quaternion.y * rotation.x;
					w = quaternion.w * rotation.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z;
					z = num8;
					y = num7;
					x = num6;
					z2 = num5;
					y2 = num4;
					x2 = num3;
					goto IL_7152;
				}
				num2 = realtimeSinceStartup - enterTime + (realtimeSinceStartup - enterTime);
			}
			float x3 = _enterPosition.x;
			float y3 = _enterPosition.y;
			float z3 = _enterPosition.z;
			global::UnityEngine.Quaternion enterRotation = _enterRotation;
			global::UnityEngine.Quaternion b = new global::UnityEngine.Quaternion
			{
				x = quaternion.y * rotation.z + (quaternion.w * rotation.x + quaternion.x * rotation.w) - quaternion.z * rotation.y,
				y = quaternion.z * rotation.x + (quaternion.w * rotation.y + quaternion.y * rotation.w) - quaternion.x * rotation.z,
				z = quaternion.x * rotation.y + (quaternion.w * rotation.z + quaternion.z * rotation.w) - quaternion.y * rotation.x,
				w = quaternion.w * rotation.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z
			};
			float num9 = num2;
			float num10 = 0f;
			float num11 = num9;
			uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
			uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
			float num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 > num10)) ? num10 : num11))))));
			float num15 = num2;
			float num16 = 0f;
			float num17 = num15;
			uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
			uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
			float num20 = num14 * (((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 & num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 > num16)) ? num16 : num17)))))) * 3f);
			float num21 = num2;
			float num22 = 0f;
			float num23 = num21;
			uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
			uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
			float num26 = ((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 & num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(num23 > num22)) ? num22 : num23))))));
			float num27 = num2;
			float num28 = 0f;
			float num29 = num27;
			uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
			uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
			float num32 = ((num29 == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 & num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : ((!(num29 > num28)) ? num28 : num29))))));
			float num33 = num2;
			float num34 = 0f;
			float num35 = num33;
			uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
			uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
			float num38 = ((num35 == num34) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 & num37)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : ((!(num35 > num34)) ? num34 : num35))))));
			float num39 = num2;
			float num40 = 0f;
			float num41 = num39;
			uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
			uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
			float num44 = num20 - num26 * (num32 * (num38 + ((num41 == num40) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 & num43)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : ((!(num41 > num40)) ? num40 : num41))))))));
			float num45 = num2;
			float num46 = 0f;
			float num47 = num45;
			uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num47);
			uint num49 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
			float num50 = ((num47 == num46) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 & num49)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040 && (num49 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : ((!(num47 > num46)) ? num46 : num47))))));
			float num51 = num2;
			float num52 = 0f;
			float num53 = num51;
			uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num53);
			uint num55 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
			float num56 = num50 * (((num53 == num52) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 & num55)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : ((!(num53 > num52)) ? num52 : num53)))))) * 3f);
			float num57 = num2;
			float num58 = 0f;
			float num59 = num57;
			uint num60 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
			uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num58);
			float num62 = ((num59 == num58) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 & num61)) : (((num60 & 0x7FFFFFFF) > 2139095040 && (num60 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : ((!(num59 > num58)) ? num58 : num59))))));
			float num63 = num2;
			float num64 = 0f;
			float num65 = num63;
			uint num66 = (uint)global::System.BitConverter.SingleToInt32Bits(num65);
			uint num67 = (uint)global::System.BitConverter.SingleToInt32Bits(num64);
			float num68 = ((num65 == num64) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 & num67)) : (((num66 & 0x7FFFFFFF) > 2139095040 && (num66 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040 && (num67 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : ((!(num65 > num64)) ? num64 : num65))))));
			float num69 = num2;
			float num70 = 0f;
			float num71 = num69;
			uint num72 = (uint)global::System.BitConverter.SingleToInt32Bits(num71);
			uint num73 = (uint)global::System.BitConverter.SingleToInt32Bits(num70);
			float num74 = ((num71 == num70) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 & num73)) : (((num72 & 0x7FFFFFFF) > 2139095040 && (num72 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num73 & 0x7FFFFFFF) > 2139095040 && (num73 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num73 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : ((!(num71 > num70)) ? num70 : num71))))));
			float num75 = num2;
			float num76 = 0f;
			float num77 = num75;
			uint num78 = (uint)global::System.BitConverter.SingleToInt32Bits(num77);
			uint num79 = (uint)global::System.BitConverter.SingleToInt32Bits(num76);
			global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.Slerp(enterRotation, b, num44 + (1f - (num56 - num62 * (num68 * (num74 + ((num77 == num76) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 & num79)) : (((num78 & 0x7FFFFFFF) > 2139095040 && (num78 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : (((num79 & 0x7FFFFFFF) > 2139095040 && (num79 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : (((num79 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : ((!(num77 > num76)) ? num76 : num77)))))))))) * 0f);
			float num80 = anchorPosition.x + vector.x - x3;
			float num81 = num2;
			float num82 = 0f;
			float num83 = num81;
			uint num84 = (uint)global::System.BitConverter.SingleToInt32Bits(num83);
			uint num85 = (uint)global::System.BitConverter.SingleToInt32Bits(num82);
			float num86 = ((num83 == num82) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 & num85)) : (((num84 & 0x7FFFFFFF) > 2139095040 && (num84 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num85 & 0x7FFFFFFF) > 2139095040 && (num85 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num85 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : ((!(num83 > num82)) ? num82 : num83))))));
			float num87 = num2;
			float num88 = 0f;
			float num89 = num87;
			uint num90 = (uint)global::System.BitConverter.SingleToInt32Bits(num89);
			uint num91 = (uint)global::System.BitConverter.SingleToInt32Bits(num88);
			float num92 = num86 * (((num89 == num88) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 & num91)) : (((num90 & 0x7FFFFFFF) > 2139095040 && (num90 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : (((num91 & 0x7FFFFFFF) > 2139095040 && (num91 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : (((num90 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : (((num91 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : ((!(num89 > num88)) ? num88 : num89)))))) * 3f);
			float num93 = num2;
			float num94 = 0f;
			float num95 = num93;
			uint num96 = (uint)global::System.BitConverter.SingleToInt32Bits(num95);
			uint num97 = (uint)global::System.BitConverter.SingleToInt32Bits(num94);
			float num98 = ((num95 == num94) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 & num97)) : (((num96 & 0x7FFFFFFF) > 2139095040 && (num96 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040 && (num97 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num96 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : ((!(num95 > num94)) ? num94 : num95))))));
			float num99 = num2;
			float num100 = 0f;
			float num101 = num99;
			uint num102 = (uint)global::System.BitConverter.SingleToInt32Bits(num101);
			uint num103 = (uint)global::System.BitConverter.SingleToInt32Bits(num100);
			float num104 = ((num101 == num100) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 & num103)) : (((num102 & 0x7FFFFFFF) > 2139095040 && (num102 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : (((num103 & 0x7FFFFFFF) > 2139095040 && (num103 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : (((num102 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : (((num103 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : ((!(num101 > num100)) ? num100 : num101))))));
			float num105 = num2;
			float num106 = 0f;
			float num107 = num105;
			uint num108 = (uint)global::System.BitConverter.SingleToInt32Bits(num107);
			uint num109 = (uint)global::System.BitConverter.SingleToInt32Bits(num106);
			float num110 = ((num107 == num106) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 & num109)) : (((num108 & 0x7FFFFFFF) > 2139095040 && (num108 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : (((num109 & 0x7FFFFFFF) > 2139095040 && (num109 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : (((num108 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : (((num109 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : ((!(num107 > num106)) ? num106 : num107))))));
			float num111 = num2;
			float num112 = 0f;
			float num113 = num111;
			uint num114 = (uint)global::System.BitConverter.SingleToInt32Bits(num113);
			uint num115 = (uint)global::System.BitConverter.SingleToInt32Bits(num112);
			float num116 = num92 - num98 * (num104 * (num110 + ((num113 == num112) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 & num115)) : (((num114 & 0x7FFFFFFF) > 2139095040 && (num114 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : (((num115 & 0x7FFFFFFF) > 2139095040 && (num115 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : (((num115 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | 0x400000)) : ((!(num113 > num112)) ? num112 : num113))))))));
			float num117 = num2;
			float num118 = 0f;
			float num119 = num117;
			uint num120 = (uint)global::System.BitConverter.SingleToInt32Bits(num119);
			uint num121 = (uint)global::System.BitConverter.SingleToInt32Bits(num118);
			float num122 = ((num119 == num118) ? global::System.BitConverter.Int32BitsToSingle((int)(num120 & num121)) : (((num120 & 0x7FFFFFFF) > 2139095040 && (num120 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num120 | 0x400000)) : (((num121 & 0x7FFFFFFF) > 2139095040 && (num121 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num121 | 0x400000)) : (((num120 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num120 | 0x400000)) : (((num121 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num121 | 0x400000)) : ((!(num119 > num118)) ? num118 : num119))))));
			float num123 = num2;
			float num124 = 0f;
			float num125 = num123;
			uint num126 = (uint)global::System.BitConverter.SingleToInt32Bits(num125);
			uint num127 = (uint)global::System.BitConverter.SingleToInt32Bits(num124);
			float num128 = num122 * (((num125 == num124) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 & num127)) : (((num126 & 0x7FFFFFFF) > 2139095040 && (num126 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num127 & 0x7FFFFFFF) > 2139095040 && (num127 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num127 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : ((!(num125 > num124)) ? num124 : num125)))))) * 3f);
			float num129 = num2;
			float num130 = 0f;
			float num131 = num129;
			uint num132 = (uint)global::System.BitConverter.SingleToInt32Bits(num131);
			uint num133 = (uint)global::System.BitConverter.SingleToInt32Bits(num130);
			float num134 = ((num131 == num130) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 & num133)) : (((num132 & 0x7FFFFFFF) > 2139095040 && (num132 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : (((num133 & 0x7FFFFFFF) > 2139095040 && (num133 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : (((num132 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : (((num133 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : ((!(num131 > num130)) ? num130 : num131))))));
			float num135 = num2;
			float num136 = 0f;
			float num137 = num135;
			uint num138 = (uint)global::System.BitConverter.SingleToInt32Bits(num137);
			uint num139 = (uint)global::System.BitConverter.SingleToInt32Bits(num136);
			float num140 = ((num137 == num136) ? global::System.BitConverter.Int32BitsToSingle((int)(num138 & num139)) : (((num138 & 0x7FFFFFFF) > 2139095040 && (num138 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num138 | 0x400000)) : (((num139 & 0x7FFFFFFF) > 2139095040 && (num139 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num139 | 0x400000)) : (((num138 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num138 | 0x400000)) : (((num139 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num139 | 0x400000)) : ((!(num137 > num136)) ? num136 : num137))))));
			float num141 = num2;
			float num142 = 0f;
			float num143 = num141;
			uint num144 = (uint)global::System.BitConverter.SingleToInt32Bits(num143);
			uint num145 = (uint)global::System.BitConverter.SingleToInt32Bits(num142);
			float num146 = ((num143 == num142) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 & num145)) : (((num144 & 0x7FFFFFFF) > 2139095040 && (num144 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | 0x400000)) : (((num145 & 0x7FFFFFFF) > 2139095040 && (num145 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num145 | 0x400000)) : (((num144 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | 0x400000)) : (((num145 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num145 | 0x400000)) : ((!(num143 > num142)) ? num142 : num143))))));
			float num147 = num2;
			float num148 = 0f;
			float num149 = num147;
			uint num150 = (uint)global::System.BitConverter.SingleToInt32Bits(num149);
			uint num151 = (uint)global::System.BitConverter.SingleToInt32Bits(num148);
			float num228;
			if (!(num116 + (1f - (num128 - num134 * (num140 * (num146 + ((num149 == num148) ? global::System.BitConverter.Int32BitsToSingle((int)(num150 & num151)) : (((num150 & 0x7FFFFFFF) > 2139095040 && (num150 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num150 | 0x400000)) : (((num151 & 0x7FFFFFFF) > 2139095040 && (num151 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : (((num150 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num150 | 0x400000)) : (((num151 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : ((!(num149 > num148)) ? num148 : num149)))))))))) * 0f < 0f))
			{
				float num152 = num2;
				float num153 = 0f;
				float num154 = num152;
				uint num155 = (uint)global::System.BitConverter.SingleToInt32Bits(num154);
				uint num156 = (uint)global::System.BitConverter.SingleToInt32Bits(num153);
				float num157 = ((num154 == num153) ? global::System.BitConverter.Int32BitsToSingle((int)(num155 & num156)) : (((num155 & 0x7FFFFFFF) > 2139095040 && (num155 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num155 | 0x400000)) : (((num156 & 0x7FFFFFFF) > 2139095040 && (num156 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num156 | 0x400000)) : (((num155 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num155 | 0x400000)) : (((num156 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num156 | 0x400000)) : ((!(num154 > num153)) ? num153 : num154))))));
				float num158 = num2;
				float num159 = 0f;
				float num160 = num158;
				uint num161 = (uint)global::System.BitConverter.SingleToInt32Bits(num160);
				uint num162 = (uint)global::System.BitConverter.SingleToInt32Bits(num159);
				float num163 = num157 * (((num160 == num159) ? global::System.BitConverter.Int32BitsToSingle((int)(num161 & num162)) : (((num161 & 0x7FFFFFFF) > 2139095040 && (num161 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num161 | 0x400000)) : (((num162 & 0x7FFFFFFF) > 2139095040 && (num162 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | 0x400000)) : (((num161 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num161 | 0x400000)) : (((num162 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | 0x400000)) : ((!(num160 > num159)) ? num159 : num160)))))) * 3f);
				float num164 = num2;
				float num165 = 0f;
				float num166 = num164;
				uint num167 = (uint)global::System.BitConverter.SingleToInt32Bits(num166);
				uint num168 = (uint)global::System.BitConverter.SingleToInt32Bits(num165);
				float num169 = ((num166 == num165) ? global::System.BitConverter.Int32BitsToSingle((int)(num167 & num168)) : (((num167 & 0x7FFFFFFF) > 2139095040 && (num167 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num167 | 0x400000)) : (((num168 & 0x7FFFFFFF) > 2139095040 && (num168 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | 0x400000)) : (((num167 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num167 | 0x400000)) : (((num168 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | 0x400000)) : ((!(num166 > num165)) ? num165 : num166))))));
				float num170 = num2;
				float num171 = 0f;
				float num172 = num170;
				uint num173 = (uint)global::System.BitConverter.SingleToInt32Bits(num172);
				uint num174 = (uint)global::System.BitConverter.SingleToInt32Bits(num171);
				float num175 = ((num172 == num171) ? global::System.BitConverter.Int32BitsToSingle((int)(num173 & num174)) : (((num173 & 0x7FFFFFFF) > 2139095040 && (num173 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num173 | 0x400000)) : (((num174 & 0x7FFFFFFF) > 2139095040 && (num174 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | 0x400000)) : (((num173 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num173 | 0x400000)) : (((num174 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | 0x400000)) : ((!(num172 > num171)) ? num171 : num172))))));
				float num176 = num2;
				float num177 = 0f;
				float num178 = num176;
				uint num179 = (uint)global::System.BitConverter.SingleToInt32Bits(num178);
				uint num180 = (uint)global::System.BitConverter.SingleToInt32Bits(num177);
				float num181 = ((num178 == num177) ? global::System.BitConverter.Int32BitsToSingle((int)(num179 & num180)) : (((num179 & 0x7FFFFFFF) > 2139095040 && (num179 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num179 | 0x400000)) : (((num180 & 0x7FFFFFFF) > 2139095040 && (num180 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num180 | 0x400000)) : (((num179 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num179 | 0x400000)) : (((num180 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num180 | 0x400000)) : ((!(num178 > num177)) ? num177 : num178))))));
				float num182 = num2;
				float num183 = 0f;
				float num184 = num182;
				uint num185 = (uint)global::System.BitConverter.SingleToInt32Bits(num184);
				uint num186 = (uint)global::System.BitConverter.SingleToInt32Bits(num183);
				float num187 = num163 - num169 * (num175 * (num181 + ((num184 == num183) ? global::System.BitConverter.Int32BitsToSingle((int)(num185 & num186)) : (((num185 & 0x7FFFFFFF) > 2139095040 && (num185 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num185 | 0x400000)) : (((num186 & 0x7FFFFFFF) > 2139095040 && (num186 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num186 | 0x400000)) : (((num185 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num185 | 0x400000)) : (((num186 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num186 | 0x400000)) : ((!(num184 > num183)) ? num183 : num184))))))));
				float num188 = num2;
				float num189 = 0f;
				float num190 = num188;
				uint num191 = (uint)global::System.BitConverter.SingleToInt32Bits(num190);
				uint num192 = (uint)global::System.BitConverter.SingleToInt32Bits(num189);
				float num193 = ((num190 == num189) ? global::System.BitConverter.Int32BitsToSingle((int)(num191 & num192)) : (((num191 & 0x7FFFFFFF) > 2139095040 && (num191 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num191 | 0x400000)) : (((num192 & 0x7FFFFFFF) > 2139095040 && (num192 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num192 | 0x400000)) : (((num191 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num191 | 0x400000)) : (((num192 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num192 | 0x400000)) : ((!(num190 > num189)) ? num189 : num190))))));
				float num194 = num2;
				float num195 = 0f;
				float num196 = num194;
				uint num197 = (uint)global::System.BitConverter.SingleToInt32Bits(num196);
				uint num198 = (uint)global::System.BitConverter.SingleToInt32Bits(num195);
				float num199 = num193 * (((num196 == num195) ? global::System.BitConverter.Int32BitsToSingle((int)(num197 & num198)) : (((num197 & 0x7FFFFFFF) > 2139095040 && (num197 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num197 | 0x400000)) : (((num198 & 0x7FFFFFFF) > 2139095040 && (num198 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num198 | 0x400000)) : (((num197 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num197 | 0x400000)) : (((num198 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num198 | 0x400000)) : ((!(num196 > num195)) ? num195 : num196)))))) * 3f);
				float num200 = num2;
				float num201 = 0f;
				float num202 = num200;
				uint num203 = (uint)global::System.BitConverter.SingleToInt32Bits(num202);
				uint num204 = (uint)global::System.BitConverter.SingleToInt32Bits(num201);
				float num205 = ((num202 == num201) ? global::System.BitConverter.Int32BitsToSingle((int)(num203 & num204)) : (((num203 & 0x7FFFFFFF) > 2139095040 && (num203 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num203 | 0x400000)) : (((num204 & 0x7FFFFFFF) > 2139095040 && (num204 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num204 | 0x400000)) : (((num203 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num203 | 0x400000)) : (((num204 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num204 | 0x400000)) : ((!(num202 > num201)) ? num201 : num202))))));
				float num206 = num2;
				float num207 = 0f;
				float num208 = num206;
				uint num209 = (uint)global::System.BitConverter.SingleToInt32Bits(num208);
				uint num210 = (uint)global::System.BitConverter.SingleToInt32Bits(num207);
				float num211 = ((num208 == num207) ? global::System.BitConverter.Int32BitsToSingle((int)(num209 & num210)) : (((num209 & 0x7FFFFFFF) > 2139095040 && (num209 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num209 | 0x400000)) : (((num210 & 0x7FFFFFFF) > 2139095040 && (num210 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num210 | 0x400000)) : (((num209 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num209 | 0x400000)) : (((num210 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num210 | 0x400000)) : ((!(num208 > num207)) ? num207 : num208))))));
				float num212 = num2;
				float num213 = 0f;
				float num214 = num212;
				uint num215 = (uint)global::System.BitConverter.SingleToInt32Bits(num214);
				uint num216 = (uint)global::System.BitConverter.SingleToInt32Bits(num213);
				float num217 = ((num214 == num213) ? global::System.BitConverter.Int32BitsToSingle((int)(num215 & num216)) : (((num215 & 0x7FFFFFFF) > 2139095040 && (num215 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num215 | 0x400000)) : (((num216 & 0x7FFFFFFF) > 2139095040 && (num216 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num216 | 0x400000)) : (((num215 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num215 | 0x400000)) : (((num216 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num216 | 0x400000)) : ((!(num214 > num213)) ? num213 : num214))))));
				float num218 = num2;
				float num219 = 0f;
				float num220 = num218;
				uint num221 = (uint)global::System.BitConverter.SingleToInt32Bits(num220);
				uint num222 = (uint)global::System.BitConverter.SingleToInt32Bits(num219);
				float num223 = num187 + (1f - (num199 - num205 * (num211 * (num217 + ((num220 == num219) ? global::System.BitConverter.Int32BitsToSingle((int)(num221 & num222)) : (((num221 & 0x7FFFFFFF) > 2139095040 && (num221 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num221 | 0x400000)) : (((num222 & 0x7FFFFFFF) > 2139095040 && (num222 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num222 | 0x400000)) : (((num221 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num221 | 0x400000)) : (((num222 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num222 | 0x400000)) : ((!(num220 > num219)) ? num219 : num220)))))))))) * 0f;
				float num224 = 1f;
				float num225 = num223;
				uint num226 = (uint)global::System.BitConverter.SingleToInt32Bits(num225);
				uint num227 = (uint)global::System.BitConverter.SingleToInt32Bits(num224);
				num228 = ((num225 == num224) ? global::System.BitConverter.Int32BitsToSingle((int)(num226 | num227)) : (((num226 & 0x7FFFFFFF) > 2139095040 && (num226 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num226 | 0x400000)) : (((num227 & 0x7FFFFFFF) > 2139095040 && (num227 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num227 | 0x400000)) : (((num226 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num226 | 0x400000)) : (((num227 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num227 | 0x400000)) : ((!(num225 < num224)) ? num224 : num225))))));
			}
			else
			{
				num228 = 0f;
			}
			float num229 = x3 + num80 * num228;
			float num230 = anchorPosition.y + vector.y - y3;
			float num231 = num2;
			float num232 = 0f;
			float num233 = num231;
			uint num234 = (uint)global::System.BitConverter.SingleToInt32Bits(num233);
			uint num235 = (uint)global::System.BitConverter.SingleToInt32Bits(num232);
			float num236 = ((num233 == num232) ? global::System.BitConverter.Int32BitsToSingle((int)(num234 & num235)) : (((num234 & 0x7FFFFFFF) > 2139095040 && (num234 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num234 | 0x400000)) : (((num235 & 0x7FFFFFFF) > 2139095040 && (num235 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num235 | 0x400000)) : (((num234 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num234 | 0x400000)) : (((num235 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num235 | 0x400000)) : ((!(num233 > num232)) ? num232 : num233))))));
			float num237 = num2;
			float num238 = 0f;
			float num239 = num237;
			uint num240 = (uint)global::System.BitConverter.SingleToInt32Bits(num239);
			uint num241 = (uint)global::System.BitConverter.SingleToInt32Bits(num238);
			float num242 = num236 * (((num239 == num238) ? global::System.BitConverter.Int32BitsToSingle((int)(num240 & num241)) : (((num240 & 0x7FFFFFFF) > 2139095040 && (num240 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num240 | 0x400000)) : (((num241 & 0x7FFFFFFF) > 2139095040 && (num241 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num241 | 0x400000)) : (((num240 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num240 | 0x400000)) : (((num241 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num241 | 0x400000)) : ((!(num239 > num238)) ? num238 : num239)))))) * 3f);
			float num243 = num2;
			float num244 = 0f;
			float num245 = num243;
			uint num246 = (uint)global::System.BitConverter.SingleToInt32Bits(num245);
			uint num247 = (uint)global::System.BitConverter.SingleToInt32Bits(num244);
			float num248 = ((num245 == num244) ? global::System.BitConverter.Int32BitsToSingle((int)(num246 & num247)) : (((num246 & 0x7FFFFFFF) > 2139095040 && (num246 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num246 | 0x400000)) : (((num247 & 0x7FFFFFFF) > 2139095040 && (num247 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num247 | 0x400000)) : (((num246 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num246 | 0x400000)) : (((num247 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num247 | 0x400000)) : ((!(num245 > num244)) ? num244 : num245))))));
			float num249 = num2;
			float num250 = 0f;
			float num251 = num249;
			uint num252 = (uint)global::System.BitConverter.SingleToInt32Bits(num251);
			uint num253 = (uint)global::System.BitConverter.SingleToInt32Bits(num250);
			float num254 = ((num251 == num250) ? global::System.BitConverter.Int32BitsToSingle((int)(num252 & num253)) : (((num252 & 0x7FFFFFFF) > 2139095040 && (num252 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num252 | 0x400000)) : (((num253 & 0x7FFFFFFF) > 2139095040 && (num253 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num253 | 0x400000)) : (((num252 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num252 | 0x400000)) : (((num253 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num253 | 0x400000)) : ((!(num251 > num250)) ? num250 : num251))))));
			float num255 = num2;
			float num256 = 0f;
			float num257 = num255;
			uint num258 = (uint)global::System.BitConverter.SingleToInt32Bits(num257);
			uint num259 = (uint)global::System.BitConverter.SingleToInt32Bits(num256);
			float num260 = ((num257 == num256) ? global::System.BitConverter.Int32BitsToSingle((int)(num258 & num259)) : (((num258 & 0x7FFFFFFF) > 2139095040 && (num258 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num258 | 0x400000)) : (((num259 & 0x7FFFFFFF) > 2139095040 && (num259 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num259 | 0x400000)) : (((num258 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num258 | 0x400000)) : (((num259 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num259 | 0x400000)) : ((!(num257 > num256)) ? num256 : num257))))));
			float num261 = num2;
			float num262 = 0f;
			float num263 = num261;
			uint num264 = (uint)global::System.BitConverter.SingleToInt32Bits(num263);
			uint num265 = (uint)global::System.BitConverter.SingleToInt32Bits(num262);
			float num266 = num242 - num248 * (num254 * (num260 + ((num263 == num262) ? global::System.BitConverter.Int32BitsToSingle((int)(num264 & num265)) : (((num264 & 0x7FFFFFFF) > 2139095040 && (num264 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num264 | 0x400000)) : (((num265 & 0x7FFFFFFF) > 2139095040 && (num265 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num265 | 0x400000)) : (((num264 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num264 | 0x400000)) : (((num265 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num265 | 0x400000)) : ((!(num263 > num262)) ? num262 : num263))))))));
			float num267 = num2;
			float num268 = 0f;
			float num269 = num267;
			uint num270 = (uint)global::System.BitConverter.SingleToInt32Bits(num269);
			uint num271 = (uint)global::System.BitConverter.SingleToInt32Bits(num268);
			float num272 = ((num269 == num268) ? global::System.BitConverter.Int32BitsToSingle((int)(num270 & num271)) : (((num270 & 0x7FFFFFFF) > 2139095040 && (num270 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num270 | 0x400000)) : (((num271 & 0x7FFFFFFF) > 2139095040 && (num271 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num271 | 0x400000)) : (((num270 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num270 | 0x400000)) : (((num271 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num271 | 0x400000)) : ((!(num269 > num268)) ? num268 : num269))))));
			float num273 = num2;
			float num274 = 0f;
			float num275 = num273;
			uint num276 = (uint)global::System.BitConverter.SingleToInt32Bits(num275);
			uint num277 = (uint)global::System.BitConverter.SingleToInt32Bits(num274);
			float num278 = num272 * (((num275 == num274) ? global::System.BitConverter.Int32BitsToSingle((int)(num276 & num277)) : (((num276 & 0x7FFFFFFF) > 2139095040 && (num276 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num276 | 0x400000)) : (((num277 & 0x7FFFFFFF) > 2139095040 && (num277 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num277 | 0x400000)) : (((num276 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num276 | 0x400000)) : (((num277 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num277 | 0x400000)) : ((!(num275 > num274)) ? num274 : num275)))))) * 3f);
			float num279 = num2;
			float num280 = 0f;
			float num281 = num279;
			uint num282 = (uint)global::System.BitConverter.SingleToInt32Bits(num281);
			uint num283 = (uint)global::System.BitConverter.SingleToInt32Bits(num280);
			float num284 = ((num281 == num280) ? global::System.BitConverter.Int32BitsToSingle((int)(num282 & num283)) : (((num282 & 0x7FFFFFFF) > 2139095040 && (num282 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num282 | 0x400000)) : (((num283 & 0x7FFFFFFF) > 2139095040 && (num283 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num283 | 0x400000)) : (((num282 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num282 | 0x400000)) : (((num283 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num283 | 0x400000)) : ((!(num281 > num280)) ? num280 : num281))))));
			float num285 = num2;
			float num286 = 0f;
			float num287 = num285;
			uint num288 = (uint)global::System.BitConverter.SingleToInt32Bits(num287);
			uint num289 = (uint)global::System.BitConverter.SingleToInt32Bits(num286);
			float num290 = ((num287 == num286) ? global::System.BitConverter.Int32BitsToSingle((int)(num288 & num289)) : (((num288 & 0x7FFFFFFF) > 2139095040 && (num288 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num288 | 0x400000)) : (((num289 & 0x7FFFFFFF) > 2139095040 && (num289 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num289 | 0x400000)) : (((num288 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num288 | 0x400000)) : (((num289 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num289 | 0x400000)) : ((!(num287 > num286)) ? num286 : num287))))));
			float num291 = num2;
			float num292 = 0f;
			float num293 = num291;
			uint num294 = (uint)global::System.BitConverter.SingleToInt32Bits(num293);
			uint num295 = (uint)global::System.BitConverter.SingleToInt32Bits(num292);
			float num296 = ((num293 == num292) ? global::System.BitConverter.Int32BitsToSingle((int)(num294 & num295)) : (((num294 & 0x7FFFFFFF) > 2139095040 && (num294 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num294 | 0x400000)) : (((num295 & 0x7FFFFFFF) > 2139095040 && (num295 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num295 | 0x400000)) : (((num294 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num294 | 0x400000)) : (((num295 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num295 | 0x400000)) : ((!(num293 > num292)) ? num292 : num293))))));
			float num297 = num2;
			float num298 = 0f;
			float num299 = num297;
			uint num300 = (uint)global::System.BitConverter.SingleToInt32Bits(num299);
			uint num301 = (uint)global::System.BitConverter.SingleToInt32Bits(num298);
			float num378;
			if (!(num266 + (1f - (num278 - num284 * (num290 * (num296 + ((num299 == num298) ? global::System.BitConverter.Int32BitsToSingle((int)(num300 & num301)) : (((num300 & 0x7FFFFFFF) > 2139095040 && (num300 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num300 | 0x400000)) : (((num301 & 0x7FFFFFFF) > 2139095040 && (num301 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num301 | 0x400000)) : (((num300 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num300 | 0x400000)) : (((num301 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num301 | 0x400000)) : ((!(num299 > num298)) ? num298 : num299)))))))))) * 0f < 0f))
			{
				float num302 = num2;
				float num303 = 0f;
				float num304 = num302;
				uint num305 = (uint)global::System.BitConverter.SingleToInt32Bits(num304);
				uint num306 = (uint)global::System.BitConverter.SingleToInt32Bits(num303);
				float num307 = ((num304 == num303) ? global::System.BitConverter.Int32BitsToSingle((int)(num305 & num306)) : (((num305 & 0x7FFFFFFF) > 2139095040 && (num305 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num305 | 0x400000)) : (((num306 & 0x7FFFFFFF) > 2139095040 && (num306 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num306 | 0x400000)) : (((num305 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num305 | 0x400000)) : (((num306 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num306 | 0x400000)) : ((!(num304 > num303)) ? num303 : num304))))));
				float num308 = num2;
				float num309 = 0f;
				float num310 = num308;
				uint num311 = (uint)global::System.BitConverter.SingleToInt32Bits(num310);
				uint num312 = (uint)global::System.BitConverter.SingleToInt32Bits(num309);
				float num313 = num307 * (((num310 == num309) ? global::System.BitConverter.Int32BitsToSingle((int)(num311 & num312)) : (((num311 & 0x7FFFFFFF) > 2139095040 && (num311 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num311 | 0x400000)) : (((num312 & 0x7FFFFFFF) > 2139095040 && (num312 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num312 | 0x400000)) : (((num311 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num311 | 0x400000)) : (((num312 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num312 | 0x400000)) : ((!(num310 > num309)) ? num309 : num310)))))) * 3f);
				float num314 = num2;
				float num315 = 0f;
				float num316 = num314;
				uint num317 = (uint)global::System.BitConverter.SingleToInt32Bits(num316);
				uint num318 = (uint)global::System.BitConverter.SingleToInt32Bits(num315);
				float num319 = ((num316 == num315) ? global::System.BitConverter.Int32BitsToSingle((int)(num317 & num318)) : (((num317 & 0x7FFFFFFF) > 2139095040 && (num317 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num317 | 0x400000)) : (((num318 & 0x7FFFFFFF) > 2139095040 && (num318 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num318 | 0x400000)) : (((num317 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num317 | 0x400000)) : (((num318 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num318 | 0x400000)) : ((!(num316 > num315)) ? num315 : num316))))));
				float num320 = num2;
				float num321 = 0f;
				float num322 = num320;
				uint num323 = (uint)global::System.BitConverter.SingleToInt32Bits(num322);
				uint num324 = (uint)global::System.BitConverter.SingleToInt32Bits(num321);
				float num325 = ((num322 == num321) ? global::System.BitConverter.Int32BitsToSingle((int)(num323 & num324)) : (((num323 & 0x7FFFFFFF) > 2139095040 && (num323 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num323 | 0x400000)) : (((num324 & 0x7FFFFFFF) > 2139095040 && (num324 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num324 | 0x400000)) : (((num323 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num323 | 0x400000)) : (((num324 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num324 | 0x400000)) : ((!(num322 > num321)) ? num321 : num322))))));
				float num326 = num2;
				float num327 = 0f;
				float num328 = num326;
				uint num329 = (uint)global::System.BitConverter.SingleToInt32Bits(num328);
				uint num330 = (uint)global::System.BitConverter.SingleToInt32Bits(num327);
				float num331 = ((num328 == num327) ? global::System.BitConverter.Int32BitsToSingle((int)(num329 & num330)) : (((num329 & 0x7FFFFFFF) > 2139095040 && (num329 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num329 | 0x400000)) : (((num330 & 0x7FFFFFFF) > 2139095040 && (num330 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num330 | 0x400000)) : (((num329 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num329 | 0x400000)) : (((num330 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num330 | 0x400000)) : ((!(num328 > num327)) ? num327 : num328))))));
				float num332 = num2;
				float num333 = 0f;
				float num334 = num332;
				uint num335 = (uint)global::System.BitConverter.SingleToInt32Bits(num334);
				uint num336 = (uint)global::System.BitConverter.SingleToInt32Bits(num333);
				float num337 = num313 - num319 * (num325 * (num331 + ((num334 == num333) ? global::System.BitConverter.Int32BitsToSingle((int)(num335 & num336)) : (((num335 & 0x7FFFFFFF) > 2139095040 && (num335 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num335 | 0x400000)) : (((num336 & 0x7FFFFFFF) > 2139095040 && (num336 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num336 | 0x400000)) : (((num335 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num335 | 0x400000)) : (((num336 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num336 | 0x400000)) : ((!(num334 > num333)) ? num333 : num334))))))));
				float num338 = num2;
				float num339 = 0f;
				float num340 = num338;
				uint num341 = (uint)global::System.BitConverter.SingleToInt32Bits(num340);
				uint num342 = (uint)global::System.BitConverter.SingleToInt32Bits(num339);
				float num343 = ((num340 == num339) ? global::System.BitConverter.Int32BitsToSingle((int)(num341 & num342)) : (((num341 & 0x7FFFFFFF) > 2139095040 && (num341 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num341 | 0x400000)) : (((num342 & 0x7FFFFFFF) > 2139095040 && (num342 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num342 | 0x400000)) : (((num341 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num341 | 0x400000)) : (((num342 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num342 | 0x400000)) : ((!(num340 > num339)) ? num339 : num340))))));
				float num344 = num2;
				float num345 = 0f;
				float num346 = num344;
				uint num347 = (uint)global::System.BitConverter.SingleToInt32Bits(num346);
				uint num348 = (uint)global::System.BitConverter.SingleToInt32Bits(num345);
				float num349 = num343 * (((num346 == num345) ? global::System.BitConverter.Int32BitsToSingle((int)(num347 & num348)) : (((num347 & 0x7FFFFFFF) > 2139095040 && (num347 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num347 | 0x400000)) : (((num348 & 0x7FFFFFFF) > 2139095040 && (num348 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num348 | 0x400000)) : (((num347 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num347 | 0x400000)) : (((num348 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num348 | 0x400000)) : ((!(num346 > num345)) ? num345 : num346)))))) * 3f);
				float num350 = num2;
				float num351 = 0f;
				float num352 = num350;
				uint num353 = (uint)global::System.BitConverter.SingleToInt32Bits(num352);
				uint num354 = (uint)global::System.BitConverter.SingleToInt32Bits(num351);
				float num355 = ((num352 == num351) ? global::System.BitConverter.Int32BitsToSingle((int)(num353 & num354)) : (((num353 & 0x7FFFFFFF) > 2139095040 && (num353 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num353 | 0x400000)) : (((num354 & 0x7FFFFFFF) > 2139095040 && (num354 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num354 | 0x400000)) : (((num353 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num353 | 0x400000)) : (((num354 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num354 | 0x400000)) : ((!(num352 > num351)) ? num351 : num352))))));
				float num356 = num2;
				float num357 = 0f;
				float num358 = num356;
				uint num359 = (uint)global::System.BitConverter.SingleToInt32Bits(num358);
				uint num360 = (uint)global::System.BitConverter.SingleToInt32Bits(num357);
				float num361 = ((num358 == num357) ? global::System.BitConverter.Int32BitsToSingle((int)(num359 & num360)) : (((num359 & 0x7FFFFFFF) > 2139095040 && (num359 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num359 | 0x400000)) : (((num360 & 0x7FFFFFFF) > 2139095040 && (num360 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num360 | 0x400000)) : (((num359 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num359 | 0x400000)) : (((num360 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num360 | 0x400000)) : ((!(num358 > num357)) ? num357 : num358))))));
				float num362 = num2;
				float num363 = 0f;
				float num364 = num362;
				uint num365 = (uint)global::System.BitConverter.SingleToInt32Bits(num364);
				uint num366 = (uint)global::System.BitConverter.SingleToInt32Bits(num363);
				float num367 = ((num364 == num363) ? global::System.BitConverter.Int32BitsToSingle((int)(num365 & num366)) : (((num365 & 0x7FFFFFFF) > 2139095040 && (num365 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num365 | 0x400000)) : (((num366 & 0x7FFFFFFF) > 2139095040 && (num366 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num366 | 0x400000)) : (((num365 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num365 | 0x400000)) : (((num366 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num366 | 0x400000)) : ((!(num364 > num363)) ? num363 : num364))))));
				float num368 = num2;
				float num369 = 0f;
				float num370 = num368;
				uint num371 = (uint)global::System.BitConverter.SingleToInt32Bits(num370);
				uint num372 = (uint)global::System.BitConverter.SingleToInt32Bits(num369);
				float num373 = num337 + (1f - (num349 - num355 * (num361 * (num367 + ((num370 == num369) ? global::System.BitConverter.Int32BitsToSingle((int)(num371 & num372)) : (((num371 & 0x7FFFFFFF) > 2139095040 && (num371 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num371 | 0x400000)) : (((num372 & 0x7FFFFFFF) > 2139095040 && (num372 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num372 | 0x400000)) : (((num371 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num371 | 0x400000)) : (((num372 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num372 | 0x400000)) : ((!(num370 > num369)) ? num369 : num370)))))))))) * 0f;
				float num374 = 1f;
				float num375 = num373;
				uint num376 = (uint)global::System.BitConverter.SingleToInt32Bits(num375);
				uint num377 = (uint)global::System.BitConverter.SingleToInt32Bits(num374);
				num378 = ((num375 == num374) ? global::System.BitConverter.Int32BitsToSingle((int)(num376 | num377)) : (((num376 & 0x7FFFFFFF) > 2139095040 && (num376 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num376 | 0x400000)) : (((num377 & 0x7FFFFFFF) > 2139095040 && (num377 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num377 | 0x400000)) : (((num376 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num376 | 0x400000)) : (((num377 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num377 | 0x400000)) : ((!(num375 < num374)) ? num374 : num375))))));
			}
			else
			{
				num378 = 0f;
			}
			float num379 = y3 + num230 * num378;
			float num380 = anchorPosition.z + vector.z - z3;
			float num381 = num2;
			float num382 = 0f;
			float num383 = num381;
			uint num384 = (uint)global::System.BitConverter.SingleToInt32Bits(num383);
			uint num385 = (uint)global::System.BitConverter.SingleToInt32Bits(num382);
			float num386 = ((num383 == num382) ? global::System.BitConverter.Int32BitsToSingle((int)(num384 & num385)) : (((num384 & 0x7FFFFFFF) > 2139095040 && (num384 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num384 | 0x400000)) : (((num385 & 0x7FFFFFFF) > 2139095040 && (num385 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num385 | 0x400000)) : (((num384 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num384 | 0x400000)) : (((num385 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num385 | 0x400000)) : ((!(num383 > num382)) ? num382 : num383))))));
			float num387 = num2;
			float num388 = 0f;
			float num389 = num387;
			uint num390 = (uint)global::System.BitConverter.SingleToInt32Bits(num389);
			uint num391 = (uint)global::System.BitConverter.SingleToInt32Bits(num388);
			float num392 = num386 * (((num389 == num388) ? global::System.BitConverter.Int32BitsToSingle((int)(num390 & num391)) : (((num390 & 0x7FFFFFFF) > 2139095040 && (num390 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num390 | 0x400000)) : (((num391 & 0x7FFFFFFF) > 2139095040 && (num391 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num391 | 0x400000)) : (((num390 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num390 | 0x400000)) : (((num391 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num391 | 0x400000)) : ((!(num389 > num388)) ? num388 : num389)))))) * 3f);
			float num393 = num2;
			float num394 = 0f;
			float num395 = num393;
			uint num396 = (uint)global::System.BitConverter.SingleToInt32Bits(num395);
			uint num397 = (uint)global::System.BitConverter.SingleToInt32Bits(num394);
			float num398 = ((num395 == num394) ? global::System.BitConverter.Int32BitsToSingle((int)(num396 & num397)) : (((num396 & 0x7FFFFFFF) > 2139095040 && (num396 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num396 | 0x400000)) : (((num397 & 0x7FFFFFFF) > 2139095040 && (num397 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num397 | 0x400000)) : (((num396 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num396 | 0x400000)) : (((num397 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num397 | 0x400000)) : ((!(num395 > num394)) ? num394 : num395))))));
			float num399 = num2;
			float num400 = 0f;
			float num401 = num399;
			uint num402 = (uint)global::System.BitConverter.SingleToInt32Bits(num401);
			uint num403 = (uint)global::System.BitConverter.SingleToInt32Bits(num400);
			float num404 = ((num401 == num400) ? global::System.BitConverter.Int32BitsToSingle((int)(num402 & num403)) : (((num402 & 0x7FFFFFFF) > 2139095040 && (num402 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num402 | 0x400000)) : (((num403 & 0x7FFFFFFF) > 2139095040 && (num403 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num403 | 0x400000)) : (((num402 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num402 | 0x400000)) : (((num403 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num403 | 0x400000)) : ((!(num401 > num400)) ? num400 : num401))))));
			float num405 = num2;
			float num406 = 0f;
			float num407 = num405;
			uint num408 = (uint)global::System.BitConverter.SingleToInt32Bits(num407);
			uint num409 = (uint)global::System.BitConverter.SingleToInt32Bits(num406);
			float num410 = ((num407 == num406) ? global::System.BitConverter.Int32BitsToSingle((int)(num408 & num409)) : (((num408 & 0x7FFFFFFF) > 2139095040 && (num408 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num408 | 0x400000)) : (((num409 & 0x7FFFFFFF) > 2139095040 && (num409 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num409 | 0x400000)) : (((num408 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num408 | 0x400000)) : (((num409 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num409 | 0x400000)) : ((!(num407 > num406)) ? num406 : num407))))));
			float num411 = num2;
			float num412 = 0f;
			float num413 = num411;
			uint num414 = (uint)global::System.BitConverter.SingleToInt32Bits(num413);
			uint num415 = (uint)global::System.BitConverter.SingleToInt32Bits(num412);
			float num416 = num392 - num398 * (num404 * (num410 + ((num413 == num412) ? global::System.BitConverter.Int32BitsToSingle((int)(num414 & num415)) : (((num414 & 0x7FFFFFFF) > 2139095040 && (num414 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num414 | 0x400000)) : (((num415 & 0x7FFFFFFF) > 2139095040 && (num415 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num415 | 0x400000)) : (((num414 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num414 | 0x400000)) : (((num415 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num415 | 0x400000)) : ((!(num413 > num412)) ? num412 : num413))))))));
			float num417 = num2;
			float num418 = 0f;
			float num419 = num417;
			uint num420 = (uint)global::System.BitConverter.SingleToInt32Bits(num419);
			uint num421 = (uint)global::System.BitConverter.SingleToInt32Bits(num418);
			float num422 = ((num419 == num418) ? global::System.BitConverter.Int32BitsToSingle((int)(num420 & num421)) : (((num420 & 0x7FFFFFFF) > 2139095040 && (num420 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num420 | 0x400000)) : (((num421 & 0x7FFFFFFF) > 2139095040 && (num421 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num421 | 0x400000)) : (((num420 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num420 | 0x400000)) : (((num421 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num421 | 0x400000)) : ((!(num419 > num418)) ? num418 : num419))))));
			float num423 = num2;
			float num424 = 0f;
			float num425 = num423;
			uint num426 = (uint)global::System.BitConverter.SingleToInt32Bits(num425);
			uint num427 = (uint)global::System.BitConverter.SingleToInt32Bits(num424);
			float num428 = num422 * (((num425 == num424) ? global::System.BitConverter.Int32BitsToSingle((int)(num426 & num427)) : (((num426 & 0x7FFFFFFF) > 2139095040 && (num426 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num426 | 0x400000)) : (((num427 & 0x7FFFFFFF) > 2139095040 && (num427 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num427 | 0x400000)) : (((num426 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num426 | 0x400000)) : (((num427 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num427 | 0x400000)) : ((!(num425 > num424)) ? num424 : num425)))))) * 3f);
			float num429 = num2;
			float num430 = 0f;
			float num431 = num429;
			uint num432 = (uint)global::System.BitConverter.SingleToInt32Bits(num431);
			uint num433 = (uint)global::System.BitConverter.SingleToInt32Bits(num430);
			float num434 = ((num431 == num430) ? global::System.BitConverter.Int32BitsToSingle((int)(num432 & num433)) : (((num432 & 0x7FFFFFFF) > 2139095040 && (num432 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num432 | 0x400000)) : (((num433 & 0x7FFFFFFF) > 2139095040 && (num433 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num433 | 0x400000)) : (((num432 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num432 | 0x400000)) : (((num433 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num433 | 0x400000)) : ((!(num431 > num430)) ? num430 : num431))))));
			float num435 = num2;
			float num436 = 0f;
			float num437 = num435;
			uint num438 = (uint)global::System.BitConverter.SingleToInt32Bits(num437);
			uint num439 = (uint)global::System.BitConverter.SingleToInt32Bits(num436);
			float num440 = ((num437 == num436) ? global::System.BitConverter.Int32BitsToSingle((int)(num438 & num439)) : (((num438 & 0x7FFFFFFF) > 2139095040 && (num438 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num438 | 0x400000)) : (((num439 & 0x7FFFFFFF) > 2139095040 && (num439 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num439 | 0x400000)) : (((num438 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num438 | 0x400000)) : (((num439 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num439 | 0x400000)) : ((!(num437 > num436)) ? num436 : num437))))));
			float num441 = num2;
			float num442 = 0f;
			float num443 = num441;
			uint num444 = (uint)global::System.BitConverter.SingleToInt32Bits(num443);
			uint num445 = (uint)global::System.BitConverter.SingleToInt32Bits(num442);
			float num446 = ((num443 == num442) ? global::System.BitConverter.Int32BitsToSingle((int)(num444 & num445)) : (((num444 & 0x7FFFFFFF) > 2139095040 && (num444 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num444 | 0x400000)) : (((num445 & 0x7FFFFFFF) > 2139095040 && (num445 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num445 | 0x400000)) : (((num444 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num444 | 0x400000)) : (((num445 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num445 | 0x400000)) : ((!(num443 > num442)) ? num442 : num443))))));
			float num447 = num2;
			float num448 = 0f;
			float num449 = num447;
			uint num450 = (uint)global::System.BitConverter.SingleToInt32Bits(num449);
			uint num451 = (uint)global::System.BitConverter.SingleToInt32Bits(num448);
			float num528;
			if (!(num416 + (1f - (num428 - num434 * (num440 * (num446 + ((num449 == num448) ? global::System.BitConverter.Int32BitsToSingle((int)(num450 & num451)) : (((num450 & 0x7FFFFFFF) > 2139095040 && (num450 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num450 | 0x400000)) : (((num451 & 0x7FFFFFFF) > 2139095040 && (num451 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num451 | 0x400000)) : (((num450 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num450 | 0x400000)) : (((num451 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num451 | 0x400000)) : ((!(num449 > num448)) ? num448 : num449)))))))))) * 0f < 0f))
			{
				float num452 = num2;
				float num453 = 0f;
				float num454 = num452;
				uint num455 = (uint)global::System.BitConverter.SingleToInt32Bits(num454);
				uint num456 = (uint)global::System.BitConverter.SingleToInt32Bits(num453);
				float num457 = ((num454 == num453) ? global::System.BitConverter.Int32BitsToSingle((int)(num455 & num456)) : (((num455 & 0x7FFFFFFF) > 2139095040 && (num455 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num455 | 0x400000)) : (((num456 & 0x7FFFFFFF) > 2139095040 && (num456 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num456 | 0x400000)) : (((num455 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num455 | 0x400000)) : (((num456 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num456 | 0x400000)) : ((!(num454 > num453)) ? num453 : num454))))));
				float num458 = num2;
				float num459 = 0f;
				float num460 = num458;
				uint num461 = (uint)global::System.BitConverter.SingleToInt32Bits(num460);
				uint num462 = (uint)global::System.BitConverter.SingleToInt32Bits(num459);
				float num463 = num457 * (((num460 == num459) ? global::System.BitConverter.Int32BitsToSingle((int)(num461 & num462)) : (((num461 & 0x7FFFFFFF) > 2139095040 && (num461 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num461 | 0x400000)) : (((num462 & 0x7FFFFFFF) > 2139095040 && (num462 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num462 | 0x400000)) : (((num461 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num461 | 0x400000)) : (((num462 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num462 | 0x400000)) : ((!(num460 > num459)) ? num459 : num460)))))) * 3f);
				float num464 = num2;
				float num465 = 0f;
				float num466 = num464;
				uint num467 = (uint)global::System.BitConverter.SingleToInt32Bits(num466);
				uint num468 = (uint)global::System.BitConverter.SingleToInt32Bits(num465);
				float num469 = ((num466 == num465) ? global::System.BitConverter.Int32BitsToSingle((int)(num467 & num468)) : (((num467 & 0x7FFFFFFF) > 2139095040 && (num467 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num467 | 0x400000)) : (((num468 & 0x7FFFFFFF) > 2139095040 && (num468 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num468 | 0x400000)) : (((num467 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num467 | 0x400000)) : (((num468 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num468 | 0x400000)) : ((!(num466 > num465)) ? num465 : num466))))));
				float num470 = num2;
				float num471 = 0f;
				float num472 = num470;
				uint num473 = (uint)global::System.BitConverter.SingleToInt32Bits(num472);
				uint num474 = (uint)global::System.BitConverter.SingleToInt32Bits(num471);
				float num475 = ((num472 == num471) ? global::System.BitConverter.Int32BitsToSingle((int)(num473 & num474)) : (((num473 & 0x7FFFFFFF) > 2139095040 && (num473 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num473 | 0x400000)) : (((num474 & 0x7FFFFFFF) > 2139095040 && (num474 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num474 | 0x400000)) : (((num473 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num473 | 0x400000)) : (((num474 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num474 | 0x400000)) : ((!(num472 > num471)) ? num471 : num472))))));
				float num476 = num2;
				float num477 = 0f;
				float num478 = num476;
				uint num479 = (uint)global::System.BitConverter.SingleToInt32Bits(num478);
				uint num480 = (uint)global::System.BitConverter.SingleToInt32Bits(num477);
				float num481 = ((num478 == num477) ? global::System.BitConverter.Int32BitsToSingle((int)(num479 & num480)) : (((num479 & 0x7FFFFFFF) > 2139095040 && (num479 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num479 | 0x400000)) : (((num480 & 0x7FFFFFFF) > 2139095040 && (num480 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num480 | 0x400000)) : (((num479 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num479 | 0x400000)) : (((num480 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num480 | 0x400000)) : ((!(num478 > num477)) ? num477 : num478))))));
				float num482 = num2;
				float num483 = 0f;
				float num484 = num482;
				uint num485 = (uint)global::System.BitConverter.SingleToInt32Bits(num484);
				uint num486 = (uint)global::System.BitConverter.SingleToInt32Bits(num483);
				float num487 = num463 - num469 * (num475 * (num481 + ((num484 == num483) ? global::System.BitConverter.Int32BitsToSingle((int)(num485 & num486)) : (((num485 & 0x7FFFFFFF) > 2139095040 && (num485 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num485 | 0x400000)) : (((num486 & 0x7FFFFFFF) > 2139095040 && (num486 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num486 | 0x400000)) : (((num485 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num485 | 0x400000)) : (((num486 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num486 | 0x400000)) : ((!(num484 > num483)) ? num483 : num484))))))));
				float num488 = num2;
				float num489 = 0f;
				float num490 = num488;
				uint num491 = (uint)global::System.BitConverter.SingleToInt32Bits(num490);
				uint num492 = (uint)global::System.BitConverter.SingleToInt32Bits(num489);
				float num493 = ((num490 == num489) ? global::System.BitConverter.Int32BitsToSingle((int)(num491 & num492)) : (((num491 & 0x7FFFFFFF) > 2139095040 && (num491 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num491 | 0x400000)) : (((num492 & 0x7FFFFFFF) > 2139095040 && (num492 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num492 | 0x400000)) : (((num491 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num491 | 0x400000)) : (((num492 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num492 | 0x400000)) : ((!(num490 > num489)) ? num489 : num490))))));
				float num494 = num2;
				float num495 = 0f;
				float num496 = num494;
				uint num497 = (uint)global::System.BitConverter.SingleToInt32Bits(num496);
				uint num498 = (uint)global::System.BitConverter.SingleToInt32Bits(num495);
				float num499 = num493 * (((num496 == num495) ? global::System.BitConverter.Int32BitsToSingle((int)(num497 & num498)) : (((num497 & 0x7FFFFFFF) > 2139095040 && (num497 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num497 | 0x400000)) : (((num498 & 0x7FFFFFFF) > 2139095040 && (num498 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num498 | 0x400000)) : (((num497 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num497 | 0x400000)) : (((num498 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num498 | 0x400000)) : ((!(num496 > num495)) ? num495 : num496)))))) * 3f);
				float num500 = num2;
				float num501 = 0f;
				float num502 = num500;
				uint num503 = (uint)global::System.BitConverter.SingleToInt32Bits(num502);
				uint num504 = (uint)global::System.BitConverter.SingleToInt32Bits(num501);
				float num505 = ((num502 == num501) ? global::System.BitConverter.Int32BitsToSingle((int)(num503 & num504)) : (((num503 & 0x7FFFFFFF) > 2139095040 && (num503 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num503 | 0x400000)) : (((num504 & 0x7FFFFFFF) > 2139095040 && (num504 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num504 | 0x400000)) : (((num503 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num503 | 0x400000)) : (((num504 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num504 | 0x400000)) : ((!(num502 > num501)) ? num501 : num502))))));
				float num506 = num2;
				float num507 = 0f;
				float num508 = num506;
				uint num509 = (uint)global::System.BitConverter.SingleToInt32Bits(num508);
				uint num510 = (uint)global::System.BitConverter.SingleToInt32Bits(num507);
				float num511 = ((num508 == num507) ? global::System.BitConverter.Int32BitsToSingle((int)(num509 & num510)) : (((num509 & 0x7FFFFFFF) > 2139095040 && (num509 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num509 | 0x400000)) : (((num510 & 0x7FFFFFFF) > 2139095040 && (num510 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num510 | 0x400000)) : (((num509 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num509 | 0x400000)) : (((num510 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num510 | 0x400000)) : ((!(num508 > num507)) ? num507 : num508))))));
				float num512 = num2;
				float num513 = 0f;
				float num514 = num512;
				uint num515 = (uint)global::System.BitConverter.SingleToInt32Bits(num514);
				uint num516 = (uint)global::System.BitConverter.SingleToInt32Bits(num513);
				float num517 = ((num514 == num513) ? global::System.BitConverter.Int32BitsToSingle((int)(num515 & num516)) : (((num515 & 0x7FFFFFFF) > 2139095040 && (num515 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num515 | 0x400000)) : (((num516 & 0x7FFFFFFF) > 2139095040 && (num516 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num516 | 0x400000)) : (((num515 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num515 | 0x400000)) : (((num516 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num516 | 0x400000)) : ((!(num514 > num513)) ? num513 : num514))))));
				float num518 = num2;
				float num519 = 0f;
				float num520 = num518;
				uint num521 = (uint)global::System.BitConverter.SingleToInt32Bits(num520);
				uint num522 = (uint)global::System.BitConverter.SingleToInt32Bits(num519);
				float num523 = num487 + (1f - (num499 - num505 * (num511 * (num517 + ((num520 == num519) ? global::System.BitConverter.Int32BitsToSingle((int)(num521 & num522)) : (((num521 & 0x7FFFFFFF) > 2139095040 && (num521 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num521 | 0x400000)) : (((num522 & 0x7FFFFFFF) > 2139095040 && (num522 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num522 | 0x400000)) : (((num521 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num521 | 0x400000)) : (((num522 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num522 | 0x400000)) : ((!(num520 > num519)) ? num519 : num520)))))))))) * 0f;
				float num524 = 1f;
				float num525 = num523;
				uint num526 = (uint)global::System.BitConverter.SingleToInt32Bits(num525);
				uint num527 = (uint)global::System.BitConverter.SingleToInt32Bits(num524);
				num528 = ((num525 == num524) ? global::System.BitConverter.Int32BitsToSingle((int)(num526 | num527)) : (((num526 & 0x7FFFFFFF) > 2139095040 && (num526 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num526 | 0x400000)) : (((num527 & 0x7FFFFFFF) > 2139095040 && (num527 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num527 | 0x400000)) : (((num526 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num526 | 0x400000)) : (((num527 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num527 | 0x400000)) : ((!(num525 < num524)) ? num524 : num525))))));
			}
			else
			{
				num528 = 0f;
			}
			float num529 = z3 + num380 * num528;
			float x4 = quaternion2.x;
			float y4 = quaternion2.y;
			float z4 = quaternion2.z;
			w = quaternion2.w;
			z = z4;
			y = y4;
			x = x4;
			z2 = num529;
			y2 = num379;
			x2 = num229;
			IL_7152:
			transform.position = new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			};
			transform.rotation = new global::UnityEngine.Quaternion
			{
				x = x,
				y = y,
				z = z,
				w = w
			};
			_lastAppliedPosition = new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			};
			_lastAppliedRotation = new global::UnityEngine.Quaternion
			{
				x = x,
				y = y,
				z = z,
				w = w
			};
		}

		private void OnHoldLastAppliedPoseUpdate()
		{
			ApplyLastAppliedPose();
		}

		private void ApplyLastAppliedPose()
		{
			global::UnityEngine.Transform transform = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera.transform;
			transform.position = _lastAppliedPosition;
			transform.rotation = _lastAppliedRotation;
		}

		private void OnReturnBlendUpdate()
		{
			global::UnityEngine.Vector3 vector = _owner.PredictionUpdatePosition();
			global::UnityEngine.Vector3 anchorPosition = GetAnchorPosition();
			global::UnityEngine.Quaternion b = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = anchorPosition.x - vector.x,
				y = anchorPosition.y - vector.y,
				z = anchorPosition.z - vector.z
			});
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			float returnBlendStartTime = _returnBlendStartTime;
			global::UnityEngine.Transform transform = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera.transform;
			float y = _lastAppliedPosition.y;
			float z = _lastAppliedPosition.z;
			float x = _lastAppliedPosition.x;
			global::UnityEngine.Vector3 position = default;
			float num6;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				num6 = 0f;
			}
			float num7 = 0f;
			float num8 = num6;
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			float num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 > num7)) ? num7 : num8))))));
			float num17;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num12 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num13 = 1f;
				float num14 = num12;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				num17 = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 < num13)) ? num13 : num14))))));
			}
			else
			{
				num17 = 0f;
			}
			float num18 = 0f;
			float num19 = num17;
			uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
			uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
			float num22 = num11 * (((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 & num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 > num18)) ? num18 : num19)))))) * 3f);
			float num28;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num23 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num24 = 1f;
				float num25 = num23;
				uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
				uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
				num28 = ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(num25 < num24)) ? num24 : num25))))));
			}
			else
			{
				num28 = 0f;
			}
			float num29 = 0f;
			float num30 = num28;
			uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
			uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
			float num33 = ((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 & num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : ((!(num30 > num29)) ? num29 : num30))))));
			float num39;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num34 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num35 = 1f;
				float num36 = num34;
				uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
				num39 = ((num36 == num35) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | num38)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : ((!(num36 < num35)) ? num35 : num36))))));
			}
			else
			{
				num39 = 0f;
			}
			float num40 = 0f;
			float num41 = num39;
			uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
			uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
			float num44 = ((num41 == num40) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 & num43)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : ((!(num41 > num40)) ? num40 : num41))))));
			float num50;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num45 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num46 = 1f;
				float num47 = num45;
				uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num47);
				uint num49 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
				num50 = ((num47 == num46) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | num49)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040 && (num49 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : ((!(num47 < num46)) ? num46 : num47))))));
			}
			else
			{
				num50 = 0f;
			}
			float num51 = 0f;
			float num52 = num50;
			uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
			uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
			float num55 = ((num52 == num51) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 & num54)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : ((!(num52 > num51)) ? num51 : num52))))));
			float num61;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num56 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num57 = 1f;
				float num58 = num56;
				uint num59 = (uint)global::System.BitConverter.SingleToInt32Bits(num58);
				uint num60 = (uint)global::System.BitConverter.SingleToInt32Bits(num57);
				num61 = ((num58 == num57) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | num60)) : (((num59 & 0x7FFFFFFF) > 2139095040 && (num59 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040 && (num60 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num59 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : ((!(num58 < num57)) ? num57 : num58))))));
			}
			else
			{
				num61 = 0f;
			}
			float num62 = 0f;
			float num63 = num61;
			uint num64 = (uint)global::System.BitConverter.SingleToInt32Bits(num63);
			uint num65 = (uint)global::System.BitConverter.SingleToInt32Bits(num62);
			float num66 = num22 - num33 * (num44 * (num55 + ((num63 == num62) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 & num65)) : (((num64 & 0x7FFFFFFF) > 2139095040 && (num64 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num65 & 0x7FFFFFFF) > 2139095040 && (num65 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num65 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : ((!(num63 > num62)) ? num62 : num63))))))));
			float num72;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num67 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num68 = 1f;
				float num69 = num67;
				uint num70 = (uint)global::System.BitConverter.SingleToInt32Bits(num69);
				uint num71 = (uint)global::System.BitConverter.SingleToInt32Bits(num68);
				num72 = ((num69 == num68) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | num71)) : (((num70 & 0x7FFFFFFF) > 2139095040 && (num70 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040 && (num71 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : ((!(num69 < num68)) ? num68 : num69))))));
			}
			else
			{
				num72 = 0f;
			}
			float num73 = 0f;
			float num74 = num72;
			uint num75 = (uint)global::System.BitConverter.SingleToInt32Bits(num74);
			uint num76 = (uint)global::System.BitConverter.SingleToInt32Bits(num73);
			float num77 = ((num74 == num73) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 & num76)) : (((num75 & 0x7FFFFFFF) > 2139095040 && (num75 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040 && (num76 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : ((!(num74 > num73)) ? num73 : num74))))));
			float num83;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num78 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num79 = 1f;
				float num80 = num78;
				uint num81 = (uint)global::System.BitConverter.SingleToInt32Bits(num80);
				uint num82 = (uint)global::System.BitConverter.SingleToInt32Bits(num79);
				num83 = ((num80 == num79) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | num82)) : (((num81 & 0x7FFFFFFF) > 2139095040 && (num81 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040 && (num82 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : ((!(num80 < num79)) ? num79 : num80))))));
			}
			else
			{
				num83 = 0f;
			}
			float num84 = 0f;
			float num85 = num83;
			uint num86 = (uint)global::System.BitConverter.SingleToInt32Bits(num85);
			uint num87 = (uint)global::System.BitConverter.SingleToInt32Bits(num84);
			float num88 = num77 * (((num85 == num84) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 & num87)) : (((num86 & 0x7FFFFFFF) > 2139095040 && (num86 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040 && (num87 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : (((num86 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : ((!(num85 > num84)) ? num84 : num85)))))) * 3f);
			float num94;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num89 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num90 = 1f;
				float num91 = num89;
				uint num92 = (uint)global::System.BitConverter.SingleToInt32Bits(num91);
				uint num93 = (uint)global::System.BitConverter.SingleToInt32Bits(num90);
				num94 = ((num91 == num90) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | num93)) : (((num92 & 0x7FFFFFFF) > 2139095040 && (num92 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : (((num93 & 0x7FFFFFFF) > 2139095040 && (num93 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num93 | 0x400000)) : (((num92 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : (((num93 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num93 | 0x400000)) : ((!(num91 < num90)) ? num90 : num91))))));
			}
			else
			{
				num94 = 0f;
			}
			float num95 = 0f;
			float num96 = num94;
			uint num97 = (uint)global::System.BitConverter.SingleToInt32Bits(num96);
			uint num98 = (uint)global::System.BitConverter.SingleToInt32Bits(num95);
			float num99 = ((num96 == num95) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 & num98)) : (((num97 & 0x7FFFFFFF) > 2139095040 && (num97 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040 && (num98 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : ((!(num96 > num95)) ? num95 : num96))))));
			float num105;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num100 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num101 = 1f;
				float num102 = num100;
				uint num103 = (uint)global::System.BitConverter.SingleToInt32Bits(num102);
				uint num104 = (uint)global::System.BitConverter.SingleToInt32Bits(num101);
				num105 = ((num102 == num101) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | num104)) : (((num103 & 0x7FFFFFFF) > 2139095040 && (num103 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : (((num104 & 0x7FFFFFFF) > 2139095040 && (num104 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : (((num103 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : (((num104 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : ((!(num102 < num101)) ? num101 : num102))))));
			}
			else
			{
				num105 = 0f;
			}
			float num106 = 0f;
			float num107 = num105;
			uint num108 = (uint)global::System.BitConverter.SingleToInt32Bits(num107);
			uint num109 = (uint)global::System.BitConverter.SingleToInt32Bits(num106);
			float num110 = ((num107 == num106) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 & num109)) : (((num108 & 0x7FFFFFFF) > 2139095040 && (num108 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : (((num109 & 0x7FFFFFFF) > 2139095040 && (num109 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : (((num108 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : (((num109 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : ((!(num107 > num106)) ? num106 : num107))))));
			float num116;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num111 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num112 = 1f;
				float num113 = num111;
				uint num114 = (uint)global::System.BitConverter.SingleToInt32Bits(num113);
				uint num115 = (uint)global::System.BitConverter.SingleToInt32Bits(num112);
				num116 = ((num113 == num112) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | num115)) : (((num114 & 0x7FFFFFFF) > 2139095040 && (num114 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : (((num115 & 0x7FFFFFFF) > 2139095040 && (num115 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : (((num115 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | 0x400000)) : ((!(num113 < num112)) ? num112 : num113))))));
			}
			else
			{
				num116 = 0f;
			}
			float num117 = 0f;
			float num118 = num116;
			uint num119 = (uint)global::System.BitConverter.SingleToInt32Bits(num118);
			uint num120 = (uint)global::System.BitConverter.SingleToInt32Bits(num117);
			float num121 = ((num118 == num117) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 & num120)) : (((num119 & 0x7FFFFFFF) > 2139095040 && (num119 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : (((num120 & 0x7FFFFFFF) > 2139095040 && (num120 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num120 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : (((num120 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num120 | 0x400000)) : ((!(num118 > num117)) ? num117 : num118))))));
			float num127;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num122 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num123 = 1f;
				float num124 = num122;
				uint num125 = (uint)global::System.BitConverter.SingleToInt32Bits(num124);
				uint num126 = (uint)global::System.BitConverter.SingleToInt32Bits(num123);
				num127 = ((num124 == num123) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | num126)) : (((num125 & 0x7FFFFFFF) > 2139095040 && (num125 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040 && (num126 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : ((!(num124 < num123)) ? num123 : num124))))));
			}
			else
			{
				num127 = 0f;
			}
			float num128 = 0f;
			float num129 = num127;
			uint num130 = (uint)global::System.BitConverter.SingleToInt32Bits(num129);
			uint num131 = (uint)global::System.BitConverter.SingleToInt32Bits(num128);
			float num268;
			if (!(num66 + (1f - (num88 - num99 * (num110 * (num121 + ((num129 == num128) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 & num131)) : (((num130 & 0x7FFFFFFF) > 2139095040 && (num130 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040 && (num131 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : (((num130 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : ((!(num129 > num128)) ? num128 : num129)))))))))) * 0f < 0f))
			{
				float num137;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num132 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num133 = 1f;
					float num134 = num132;
					uint num135 = (uint)global::System.BitConverter.SingleToInt32Bits(num134);
					uint num136 = (uint)global::System.BitConverter.SingleToInt32Bits(num133);
					num137 = ((num134 == num133) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | num136)) : (((num135 & 0x7FFFFFFF) > 2139095040 && (num135 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | 0x400000)) : (((num136 & 0x7FFFFFFF) > 2139095040 && (num136 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | 0x400000)) : (((num135 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | 0x400000)) : (((num136 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | 0x400000)) : ((!(num134 < num133)) ? num133 : num134))))));
				}
				else
				{
					num137 = 0f;
				}
				float num138 = 0f;
				float num139 = num137;
				uint num140 = (uint)global::System.BitConverter.SingleToInt32Bits(num139);
				uint num141 = (uint)global::System.BitConverter.SingleToInt32Bits(num138);
				float num142 = ((num139 == num138) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 & num141)) : (((num140 & 0x7FFFFFFF) > 2139095040 && (num140 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : (((num141 & 0x7FFFFFFF) > 2139095040 && (num141 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : (((num140 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : (((num141 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : ((!(num139 > num138)) ? num138 : num139))))));
				float num148;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num143 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num144 = 1f;
					float num145 = num143;
					uint num146 = (uint)global::System.BitConverter.SingleToInt32Bits(num145);
					uint num147 = (uint)global::System.BitConverter.SingleToInt32Bits(num144);
					num148 = ((num145 == num144) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 | num147)) : (((num146 & 0x7FFFFFFF) > 2139095040 && (num146 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 | 0x400000)) : (((num147 & 0x7FFFFFFF) > 2139095040 && (num147 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : (((num146 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 | 0x400000)) : (((num147 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : ((!(num145 < num144)) ? num144 : num145))))));
				}
				else
				{
					num148 = 0f;
				}
				float num149 = 0f;
				float num150 = num148;
				uint num151 = (uint)global::System.BitConverter.SingleToInt32Bits(num150);
				uint num152 = (uint)global::System.BitConverter.SingleToInt32Bits(num149);
				float num153 = num142 * (((num150 == num149) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 & num152)) : (((num151 & 0x7FFFFFFF) > 2139095040 && (num151 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : (((num152 & 0x7FFFFFFF) > 2139095040 && (num152 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : (((num151 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : (((num152 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : ((!(num150 > num149)) ? num149 : num150)))))) * 3f);
				float num159;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num154 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num155 = 1f;
					float num156 = num154;
					uint num157 = (uint)global::System.BitConverter.SingleToInt32Bits(num156);
					uint num158 = (uint)global::System.BitConverter.SingleToInt32Bits(num155);
					num159 = ((num156 == num155) ? global::System.BitConverter.Int32BitsToSingle((int)(num157 | num158)) : (((num157 & 0x7FFFFFFF) > 2139095040 && (num157 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num157 | 0x400000)) : (((num158 & 0x7FFFFFFF) > 2139095040 && (num158 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num158 | 0x400000)) : (((num157 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num157 | 0x400000)) : (((num158 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num158 | 0x400000)) : ((!(num156 < num155)) ? num155 : num156))))));
				}
				else
				{
					num159 = 0f;
				}
				float num160 = 0f;
				float num161 = num159;
				uint num162 = (uint)global::System.BitConverter.SingleToInt32Bits(num161);
				uint num163 = (uint)global::System.BitConverter.SingleToInt32Bits(num160);
				float num164 = ((num161 == num160) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 & num163)) : (((num162 & 0x7FFFFFFF) > 2139095040 && (num162 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | 0x400000)) : (((num163 & 0x7FFFFFFF) > 2139095040 && (num163 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num163 | 0x400000)) : (((num162 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | 0x400000)) : (((num163 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num163 | 0x400000)) : ((!(num161 > num160)) ? num160 : num161))))));
				float num170;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num165 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num166 = 1f;
					float num167 = num165;
					uint num168 = (uint)global::System.BitConverter.SingleToInt32Bits(num167);
					uint num169 = (uint)global::System.BitConverter.SingleToInt32Bits(num166);
					num170 = ((num167 == num166) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | num169)) : (((num168 & 0x7FFFFFFF) > 2139095040 && (num168 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | 0x400000)) : (((num169 & 0x7FFFFFFF) > 2139095040 && (num169 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num169 | 0x400000)) : (((num168 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | 0x400000)) : (((num169 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num169 | 0x400000)) : ((!(num167 < num166)) ? num166 : num167))))));
				}
				else
				{
					num170 = 0f;
				}
				float num171 = 0f;
				float num172 = num170;
				uint num173 = (uint)global::System.BitConverter.SingleToInt32Bits(num172);
				uint num174 = (uint)global::System.BitConverter.SingleToInt32Bits(num171);
				float num175 = ((num172 == num171) ? global::System.BitConverter.Int32BitsToSingle((int)(num173 & num174)) : (((num173 & 0x7FFFFFFF) > 2139095040 && (num173 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num173 | 0x400000)) : (((num174 & 0x7FFFFFFF) > 2139095040 && (num174 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | 0x400000)) : (((num173 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num173 | 0x400000)) : (((num174 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | 0x400000)) : ((!(num172 > num171)) ? num171 : num172))))));
				float num181;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num176 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num177 = 1f;
					float num178 = num176;
					uint num179 = (uint)global::System.BitConverter.SingleToInt32Bits(num178);
					uint num180 = (uint)global::System.BitConverter.SingleToInt32Bits(num177);
					num181 = ((num178 == num177) ? global::System.BitConverter.Int32BitsToSingle((int)(num179 | num180)) : (((num179 & 0x7FFFFFFF) > 2139095040 && (num179 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num179 | 0x400000)) : (((num180 & 0x7FFFFFFF) > 2139095040 && (num180 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num180 | 0x400000)) : (((num179 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num179 | 0x400000)) : (((num180 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num180 | 0x400000)) : ((!(num178 < num177)) ? num177 : num178))))));
				}
				else
				{
					num181 = 0f;
				}
				float num182 = 0f;
				float num183 = num181;
				uint num184 = (uint)global::System.BitConverter.SingleToInt32Bits(num183);
				uint num185 = (uint)global::System.BitConverter.SingleToInt32Bits(num182);
				float num186 = ((num183 == num182) ? global::System.BitConverter.Int32BitsToSingle((int)(num184 & num185)) : (((num184 & 0x7FFFFFFF) > 2139095040 && (num184 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num184 | 0x400000)) : (((num185 & 0x7FFFFFFF) > 2139095040 && (num185 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num185 | 0x400000)) : (((num184 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num184 | 0x400000)) : (((num185 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num185 | 0x400000)) : ((!(num183 > num182)) ? num182 : num183))))));
				float num192;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num187 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num188 = 1f;
					float num189 = num187;
					uint num190 = (uint)global::System.BitConverter.SingleToInt32Bits(num189);
					uint num191 = (uint)global::System.BitConverter.SingleToInt32Bits(num188);
					num192 = ((num189 == num188) ? global::System.BitConverter.Int32BitsToSingle((int)(num190 | num191)) : (((num190 & 0x7FFFFFFF) > 2139095040 && (num190 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num190 | 0x400000)) : (((num191 & 0x7FFFFFFF) > 2139095040 && (num191 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num191 | 0x400000)) : (((num190 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num190 | 0x400000)) : (((num191 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num191 | 0x400000)) : ((!(num189 < num188)) ? num188 : num189))))));
				}
				else
				{
					num192 = 0f;
				}
				float num193 = 0f;
				float num194 = num192;
				uint num195 = (uint)global::System.BitConverter.SingleToInt32Bits(num194);
				uint num196 = (uint)global::System.BitConverter.SingleToInt32Bits(num193);
				float num197 = num153 - num164 * (num175 * (num186 + ((num194 == num193) ? global::System.BitConverter.Int32BitsToSingle((int)(num195 & num196)) : (((num195 & 0x7FFFFFFF) > 2139095040 && (num195 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num195 | 0x400000)) : (((num196 & 0x7FFFFFFF) > 2139095040 && (num196 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num196 | 0x400000)) : (((num195 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num195 | 0x400000)) : (((num196 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num196 | 0x400000)) : ((!(num194 > num193)) ? num193 : num194))))))));
				float num203;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num198 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num199 = 1f;
					float num200 = num198;
					uint num201 = (uint)global::System.BitConverter.SingleToInt32Bits(num200);
					uint num202 = (uint)global::System.BitConverter.SingleToInt32Bits(num199);
					num203 = ((num200 == num199) ? global::System.BitConverter.Int32BitsToSingle((int)(num201 | num202)) : (((num201 & 0x7FFFFFFF) > 2139095040 && (num201 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num201 | 0x400000)) : (((num202 & 0x7FFFFFFF) > 2139095040 && (num202 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num202 | 0x400000)) : (((num201 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num201 | 0x400000)) : (((num202 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num202 | 0x400000)) : ((!(num200 < num199)) ? num199 : num200))))));
				}
				else
				{
					num203 = 0f;
				}
				float num204 = 0f;
				float num205 = num203;
				uint num206 = (uint)global::System.BitConverter.SingleToInt32Bits(num205);
				uint num207 = (uint)global::System.BitConverter.SingleToInt32Bits(num204);
				float num208 = ((num205 == num204) ? global::System.BitConverter.Int32BitsToSingle((int)(num206 & num207)) : (((num206 & 0x7FFFFFFF) > 2139095040 && (num206 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num206 | 0x400000)) : (((num207 & 0x7FFFFFFF) > 2139095040 && (num207 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num207 | 0x400000)) : (((num206 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num206 | 0x400000)) : (((num207 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num207 | 0x400000)) : ((!(num205 > num204)) ? num204 : num205))))));
				float num214;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num209 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num210 = 1f;
					float num211 = num209;
					uint num212 = (uint)global::System.BitConverter.SingleToInt32Bits(num211);
					uint num213 = (uint)global::System.BitConverter.SingleToInt32Bits(num210);
					num214 = ((num211 == num210) ? global::System.BitConverter.Int32BitsToSingle((int)(num212 | num213)) : (((num212 & 0x7FFFFFFF) > 2139095040 && (num212 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num212 | 0x400000)) : (((num213 & 0x7FFFFFFF) > 2139095040 && (num213 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num213 | 0x400000)) : (((num212 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num212 | 0x400000)) : (((num213 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num213 | 0x400000)) : ((!(num211 < num210)) ? num210 : num211))))));
				}
				else
				{
					num214 = 0f;
				}
				float num215 = 0f;
				float num216 = num214;
				uint num217 = (uint)global::System.BitConverter.SingleToInt32Bits(num216);
				uint num218 = (uint)global::System.BitConverter.SingleToInt32Bits(num215);
				float num219 = num208 * (((num216 == num215) ? global::System.BitConverter.Int32BitsToSingle((int)(num217 & num218)) : (((num217 & 0x7FFFFFFF) > 2139095040 && (num217 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num217 | 0x400000)) : (((num218 & 0x7FFFFFFF) > 2139095040 && (num218 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num218 | 0x400000)) : (((num217 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num217 | 0x400000)) : (((num218 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num218 | 0x400000)) : ((!(num216 > num215)) ? num215 : num216)))))) * 3f);
				float num225;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num220 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num221 = 1f;
					float num222 = num220;
					uint num223 = (uint)global::System.BitConverter.SingleToInt32Bits(num222);
					uint num224 = (uint)global::System.BitConverter.SingleToInt32Bits(num221);
					num225 = ((num222 == num221) ? global::System.BitConverter.Int32BitsToSingle((int)(num223 | num224)) : (((num223 & 0x7FFFFFFF) > 2139095040 && (num223 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num223 | 0x400000)) : (((num224 & 0x7FFFFFFF) > 2139095040 && (num224 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num224 | 0x400000)) : (((num223 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num223 | 0x400000)) : (((num224 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num224 | 0x400000)) : ((!(num222 < num221)) ? num221 : num222))))));
				}
				else
				{
					num225 = 0f;
				}
				float num226 = 0f;
				float num227 = num225;
				uint num228 = (uint)global::System.BitConverter.SingleToInt32Bits(num227);
				uint num229 = (uint)global::System.BitConverter.SingleToInt32Bits(num226);
				float num230 = ((num227 == num226) ? global::System.BitConverter.Int32BitsToSingle((int)(num228 & num229)) : (((num228 & 0x7FFFFFFF) > 2139095040 && (num228 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num228 | 0x400000)) : (((num229 & 0x7FFFFFFF) > 2139095040 && (num229 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num229 | 0x400000)) : (((num228 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num228 | 0x400000)) : (((num229 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num229 | 0x400000)) : ((!(num227 > num226)) ? num226 : num227))))));
				float num236;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num231 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num232 = 1f;
					float num233 = num231;
					uint num234 = (uint)global::System.BitConverter.SingleToInt32Bits(num233);
					uint num235 = (uint)global::System.BitConverter.SingleToInt32Bits(num232);
					num236 = ((num233 == num232) ? global::System.BitConverter.Int32BitsToSingle((int)(num234 | num235)) : (((num234 & 0x7FFFFFFF) > 2139095040 && (num234 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num234 | 0x400000)) : (((num235 & 0x7FFFFFFF) > 2139095040 && (num235 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num235 | 0x400000)) : (((num234 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num234 | 0x400000)) : (((num235 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num235 | 0x400000)) : ((!(num233 < num232)) ? num232 : num233))))));
				}
				else
				{
					num236 = 0f;
				}
				float num237 = 0f;
				float num238 = num236;
				uint num239 = (uint)global::System.BitConverter.SingleToInt32Bits(num238);
				uint num240 = (uint)global::System.BitConverter.SingleToInt32Bits(num237);
				float num241 = ((num238 == num237) ? global::System.BitConverter.Int32BitsToSingle((int)(num239 & num240)) : (((num239 & 0x7FFFFFFF) > 2139095040 && (num239 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num239 | 0x400000)) : (((num240 & 0x7FFFFFFF) > 2139095040 && (num240 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num240 | 0x400000)) : (((num239 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num239 | 0x400000)) : (((num240 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num240 | 0x400000)) : ((!(num238 > num237)) ? num237 : num238))))));
				float num247;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num242 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num243 = 1f;
					float num244 = num242;
					uint num245 = (uint)global::System.BitConverter.SingleToInt32Bits(num244);
					uint num246 = (uint)global::System.BitConverter.SingleToInt32Bits(num243);
					num247 = ((num244 == num243) ? global::System.BitConverter.Int32BitsToSingle((int)(num245 | num246)) : (((num245 & 0x7FFFFFFF) > 2139095040 && (num245 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num245 | 0x400000)) : (((num246 & 0x7FFFFFFF) > 2139095040 && (num246 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num246 | 0x400000)) : (((num245 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num245 | 0x400000)) : (((num246 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num246 | 0x400000)) : ((!(num244 < num243)) ? num243 : num244))))));
				}
				else
				{
					num247 = 0f;
				}
				float num248 = 0f;
				float num249 = num247;
				uint num250 = (uint)global::System.BitConverter.SingleToInt32Bits(num249);
				uint num251 = (uint)global::System.BitConverter.SingleToInt32Bits(num248);
				float num252 = ((num249 == num248) ? global::System.BitConverter.Int32BitsToSingle((int)(num250 & num251)) : (((num250 & 0x7FFFFFFF) > 2139095040 && (num250 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num250 | 0x400000)) : (((num251 & 0x7FFFFFFF) > 2139095040 && (num251 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num251 | 0x400000)) : (((num250 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num250 | 0x400000)) : (((num251 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num251 | 0x400000)) : ((!(num249 > num248)) ? num248 : num249))))));
				float num258;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num253 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num254 = 1f;
					float num255 = num253;
					uint num256 = (uint)global::System.BitConverter.SingleToInt32Bits(num255);
					uint num257 = (uint)global::System.BitConverter.SingleToInt32Bits(num254);
					num258 = ((num255 == num254) ? global::System.BitConverter.Int32BitsToSingle((int)(num256 | num257)) : (((num256 & 0x7FFFFFFF) > 2139095040 && (num256 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num256 | 0x400000)) : (((num257 & 0x7FFFFFFF) > 2139095040 && (num257 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num257 | 0x400000)) : (((num256 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num256 | 0x400000)) : (((num257 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num257 | 0x400000)) : ((!(num255 < num254)) ? num254 : num255))))));
				}
				else
				{
					num258 = 0f;
				}
				float num259 = 0f;
				float num260 = num258;
				uint num261 = (uint)global::System.BitConverter.SingleToInt32Bits(num260);
				uint num262 = (uint)global::System.BitConverter.SingleToInt32Bits(num259);
				float num263 = num197 + (1f - (num219 - num230 * (num241 * (num252 + ((num260 == num259) ? global::System.BitConverter.Int32BitsToSingle((int)(num261 & num262)) : (((num261 & 0x7FFFFFFF) > 2139095040 && (num261 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num261 | 0x400000)) : (((num262 & 0x7FFFFFFF) > 2139095040 && (num262 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num262 | 0x400000)) : (((num261 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num261 | 0x400000)) : (((num262 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num262 | 0x400000)) : ((!(num260 > num259)) ? num259 : num260)))))))))) * 0f;
				float num264 = 1f;
				float num265 = num263;
				uint num266 = (uint)global::System.BitConverter.SingleToInt32Bits(num265);
				uint num267 = (uint)global::System.BitConverter.SingleToInt32Bits(num264);
				num268 = ((num265 == num264) ? global::System.BitConverter.Int32BitsToSingle((int)(num266 | num267)) : (((num266 & 0x7FFFFFFF) > 2139095040 && (num266 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num266 | 0x400000)) : (((num267 & 0x7FFFFFFF) > 2139095040 && (num267 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num267 | 0x400000)) : (((num266 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num266 | 0x400000)) : (((num267 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num267 | 0x400000)) : ((!(num265 < num264)) ? num264 : num265))))));
			}
			else
			{
				num268 = 0f;
			}
			position.x = x + num268 * (vector.x - x);
			float num274;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num269 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num270 = 1f;
				float num271 = num269;
				uint num272 = (uint)global::System.BitConverter.SingleToInt32Bits(num271);
				uint num273 = (uint)global::System.BitConverter.SingleToInt32Bits(num270);
				num274 = ((num271 == num270) ? global::System.BitConverter.Int32BitsToSingle((int)(num272 | num273)) : (((num272 & 0x7FFFFFFF) > 2139095040 && (num272 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num272 | 0x400000)) : (((num273 & 0x7FFFFFFF) > 2139095040 && (num273 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num273 | 0x400000)) : (((num272 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num272 | 0x400000)) : (((num273 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num273 | 0x400000)) : ((!(num271 < num270)) ? num270 : num271))))));
			}
			else
			{
				num274 = 0f;
			}
			float num275 = 0f;
			float num276 = num274;
			uint num277 = (uint)global::System.BitConverter.SingleToInt32Bits(num276);
			uint num278 = (uint)global::System.BitConverter.SingleToInt32Bits(num275);
			float num279 = ((num276 == num275) ? global::System.BitConverter.Int32BitsToSingle((int)(num277 & num278)) : (((num277 & 0x7FFFFFFF) > 2139095040 && (num277 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num277 | 0x400000)) : (((num278 & 0x7FFFFFFF) > 2139095040 && (num278 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num278 | 0x400000)) : (((num277 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num277 | 0x400000)) : (((num278 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num278 | 0x400000)) : ((!(num276 > num275)) ? num275 : num276))))));
			float num285;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num280 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num281 = 1f;
				float num282 = num280;
				uint num283 = (uint)global::System.BitConverter.SingleToInt32Bits(num282);
				uint num284 = (uint)global::System.BitConverter.SingleToInt32Bits(num281);
				num285 = ((num282 == num281) ? global::System.BitConverter.Int32BitsToSingle((int)(num283 | num284)) : (((num283 & 0x7FFFFFFF) > 2139095040 && (num283 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num283 | 0x400000)) : (((num284 & 0x7FFFFFFF) > 2139095040 && (num284 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num284 | 0x400000)) : (((num283 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num283 | 0x400000)) : (((num284 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num284 | 0x400000)) : ((!(num282 < num281)) ? num281 : num282))))));
			}
			else
			{
				num285 = 0f;
			}
			float num286 = 0f;
			float num287 = num285;
			uint num288 = (uint)global::System.BitConverter.SingleToInt32Bits(num287);
			uint num289 = (uint)global::System.BitConverter.SingleToInt32Bits(num286);
			float num290 = num279 * (((num287 == num286) ? global::System.BitConverter.Int32BitsToSingle((int)(num288 & num289)) : (((num288 & 0x7FFFFFFF) > 2139095040 && (num288 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num288 | 0x400000)) : (((num289 & 0x7FFFFFFF) > 2139095040 && (num289 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num289 | 0x400000)) : (((num288 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num288 | 0x400000)) : (((num289 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num289 | 0x400000)) : ((!(num287 > num286)) ? num286 : num287)))))) * 3f);
			float num296;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num291 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num292 = 1f;
				float num293 = num291;
				uint num294 = (uint)global::System.BitConverter.SingleToInt32Bits(num293);
				uint num295 = (uint)global::System.BitConverter.SingleToInt32Bits(num292);
				num296 = ((num293 == num292) ? global::System.BitConverter.Int32BitsToSingle((int)(num294 | num295)) : (((num294 & 0x7FFFFFFF) > 2139095040 && (num294 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num294 | 0x400000)) : (((num295 & 0x7FFFFFFF) > 2139095040 && (num295 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num295 | 0x400000)) : (((num294 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num294 | 0x400000)) : (((num295 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num295 | 0x400000)) : ((!(num293 < num292)) ? num292 : num293))))));
			}
			else
			{
				num296 = 0f;
			}
			float num297 = 0f;
			float num298 = num296;
			uint num299 = (uint)global::System.BitConverter.SingleToInt32Bits(num298);
			uint num300 = (uint)global::System.BitConverter.SingleToInt32Bits(num297);
			float num301 = ((num298 == num297) ? global::System.BitConverter.Int32BitsToSingle((int)(num299 & num300)) : (((num299 & 0x7FFFFFFF) > 2139095040 && (num299 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num299 | 0x400000)) : (((num300 & 0x7FFFFFFF) > 2139095040 && (num300 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num300 | 0x400000)) : (((num299 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num299 | 0x400000)) : (((num300 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num300 | 0x400000)) : ((!(num298 > num297)) ? num297 : num298))))));
			float num307;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num302 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num303 = 1f;
				float num304 = num302;
				uint num305 = (uint)global::System.BitConverter.SingleToInt32Bits(num304);
				uint num306 = (uint)global::System.BitConverter.SingleToInt32Bits(num303);
				num307 = ((num304 == num303) ? global::System.BitConverter.Int32BitsToSingle((int)(num305 | num306)) : (((num305 & 0x7FFFFFFF) > 2139095040 && (num305 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num305 | 0x400000)) : (((num306 & 0x7FFFFFFF) > 2139095040 && (num306 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num306 | 0x400000)) : (((num305 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num305 | 0x400000)) : (((num306 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num306 | 0x400000)) : ((!(num304 < num303)) ? num303 : num304))))));
			}
			else
			{
				num307 = 0f;
			}
			float num308 = 0f;
			float num309 = num307;
			uint num310 = (uint)global::System.BitConverter.SingleToInt32Bits(num309);
			uint num311 = (uint)global::System.BitConverter.SingleToInt32Bits(num308);
			float num312 = ((num309 == num308) ? global::System.BitConverter.Int32BitsToSingle((int)(num310 & num311)) : (((num310 & 0x7FFFFFFF) > 2139095040 && (num310 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num310 | 0x400000)) : (((num311 & 0x7FFFFFFF) > 2139095040 && (num311 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num311 | 0x400000)) : (((num310 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num310 | 0x400000)) : (((num311 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num311 | 0x400000)) : ((!(num309 > num308)) ? num308 : num309))))));
			float num318;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num313 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num314 = 1f;
				float num315 = num313;
				uint num316 = (uint)global::System.BitConverter.SingleToInt32Bits(num315);
				uint num317 = (uint)global::System.BitConverter.SingleToInt32Bits(num314);
				num318 = ((num315 == num314) ? global::System.BitConverter.Int32BitsToSingle((int)(num316 | num317)) : (((num316 & 0x7FFFFFFF) > 2139095040 && (num316 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num316 | 0x400000)) : (((num317 & 0x7FFFFFFF) > 2139095040 && (num317 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num317 | 0x400000)) : (((num316 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num316 | 0x400000)) : (((num317 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num317 | 0x400000)) : ((!(num315 < num314)) ? num314 : num315))))));
			}
			else
			{
				num318 = 0f;
			}
			float num319 = 0f;
			float num320 = num318;
			uint num321 = (uint)global::System.BitConverter.SingleToInt32Bits(num320);
			uint num322 = (uint)global::System.BitConverter.SingleToInt32Bits(num319);
			float num323 = ((num320 == num319) ? global::System.BitConverter.Int32BitsToSingle((int)(num321 & num322)) : (((num321 & 0x7FFFFFFF) > 2139095040 && (num321 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num321 | 0x400000)) : (((num322 & 0x7FFFFFFF) > 2139095040 && (num322 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num322 | 0x400000)) : (((num321 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num321 | 0x400000)) : (((num322 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num322 | 0x400000)) : ((!(num320 > num319)) ? num319 : num320))))));
			float num329;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num324 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num325 = 1f;
				float num326 = num324;
				uint num327 = (uint)global::System.BitConverter.SingleToInt32Bits(num326);
				uint num328 = (uint)global::System.BitConverter.SingleToInt32Bits(num325);
				num329 = ((num326 == num325) ? global::System.BitConverter.Int32BitsToSingle((int)(num327 | num328)) : (((num327 & 0x7FFFFFFF) > 2139095040 && (num327 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num327 | 0x400000)) : (((num328 & 0x7FFFFFFF) > 2139095040 && (num328 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num328 | 0x400000)) : (((num327 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num327 | 0x400000)) : (((num328 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num328 | 0x400000)) : ((!(num326 < num325)) ? num325 : num326))))));
			}
			else
			{
				num329 = 0f;
			}
			float num330 = 0f;
			float num331 = num329;
			uint num332 = (uint)global::System.BitConverter.SingleToInt32Bits(num331);
			uint num333 = (uint)global::System.BitConverter.SingleToInt32Bits(num330);
			float num334 = num290 - num301 * (num312 * (num323 + ((num331 == num330) ? global::System.BitConverter.Int32BitsToSingle((int)(num332 & num333)) : (((num332 & 0x7FFFFFFF) > 2139095040 && (num332 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num332 | 0x400000)) : (((num333 & 0x7FFFFFFF) > 2139095040 && (num333 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num333 | 0x400000)) : (((num332 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num332 | 0x400000)) : (((num333 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num333 | 0x400000)) : ((!(num331 > num330)) ? num330 : num331))))))));
			float num340;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num335 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num336 = 1f;
				float num337 = num335;
				uint num338 = (uint)global::System.BitConverter.SingleToInt32Bits(num337);
				uint num339 = (uint)global::System.BitConverter.SingleToInt32Bits(num336);
				num340 = ((num337 == num336) ? global::System.BitConverter.Int32BitsToSingle((int)(num338 | num339)) : (((num338 & 0x7FFFFFFF) > 2139095040 && (num338 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num338 | 0x400000)) : (((num339 & 0x7FFFFFFF) > 2139095040 && (num339 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num339 | 0x400000)) : (((num338 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num338 | 0x400000)) : (((num339 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num339 | 0x400000)) : ((!(num337 < num336)) ? num336 : num337))))));
			}
			else
			{
				num340 = 0f;
			}
			float num341 = 0f;
			float num342 = num340;
			uint num343 = (uint)global::System.BitConverter.SingleToInt32Bits(num342);
			uint num344 = (uint)global::System.BitConverter.SingleToInt32Bits(num341);
			float num345 = ((num342 == num341) ? global::System.BitConverter.Int32BitsToSingle((int)(num343 & num344)) : (((num343 & 0x7FFFFFFF) > 2139095040 && (num343 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num343 | 0x400000)) : (((num344 & 0x7FFFFFFF) > 2139095040 && (num344 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num344 | 0x400000)) : (((num343 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num343 | 0x400000)) : (((num344 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num344 | 0x400000)) : ((!(num342 > num341)) ? num341 : num342))))));
			float num351;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num346 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num347 = 1f;
				float num348 = num346;
				uint num349 = (uint)global::System.BitConverter.SingleToInt32Bits(num348);
				uint num350 = (uint)global::System.BitConverter.SingleToInt32Bits(num347);
				num351 = ((num348 == num347) ? global::System.BitConverter.Int32BitsToSingle((int)(num349 | num350)) : (((num349 & 0x7FFFFFFF) > 2139095040 && (num349 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num349 | 0x400000)) : (((num350 & 0x7FFFFFFF) > 2139095040 && (num350 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num350 | 0x400000)) : (((num349 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num349 | 0x400000)) : (((num350 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num350 | 0x400000)) : ((!(num348 < num347)) ? num347 : num348))))));
			}
			else
			{
				num351 = 0f;
			}
			float num352 = 0f;
			float num353 = num351;
			uint num354 = (uint)global::System.BitConverter.SingleToInt32Bits(num353);
			uint num355 = (uint)global::System.BitConverter.SingleToInt32Bits(num352);
			float num356 = num345 * (((num353 == num352) ? global::System.BitConverter.Int32BitsToSingle((int)(num354 & num355)) : (((num354 & 0x7FFFFFFF) > 2139095040 && (num354 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num354 | 0x400000)) : (((num355 & 0x7FFFFFFF) > 2139095040 && (num355 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num355 | 0x400000)) : (((num354 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num354 | 0x400000)) : (((num355 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num355 | 0x400000)) : ((!(num353 > num352)) ? num352 : num353)))))) * 3f);
			float num362;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num357 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num358 = 1f;
				float num359 = num357;
				uint num360 = (uint)global::System.BitConverter.SingleToInt32Bits(num359);
				uint num361 = (uint)global::System.BitConverter.SingleToInt32Bits(num358);
				num362 = ((num359 == num358) ? global::System.BitConverter.Int32BitsToSingle((int)(num360 | num361)) : (((num360 & 0x7FFFFFFF) > 2139095040 && (num360 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num360 | 0x400000)) : (((num361 & 0x7FFFFFFF) > 2139095040 && (num361 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num361 | 0x400000)) : (((num360 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num360 | 0x400000)) : (((num361 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num361 | 0x400000)) : ((!(num359 < num358)) ? num358 : num359))))));
			}
			else
			{
				num362 = 0f;
			}
			float num363 = 0f;
			float num364 = num362;
			uint num365 = (uint)global::System.BitConverter.SingleToInt32Bits(num364);
			uint num366 = (uint)global::System.BitConverter.SingleToInt32Bits(num363);
			float num367 = ((num364 == num363) ? global::System.BitConverter.Int32BitsToSingle((int)(num365 & num366)) : (((num365 & 0x7FFFFFFF) > 2139095040 && (num365 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num365 | 0x400000)) : (((num366 & 0x7FFFFFFF) > 2139095040 && (num366 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num366 | 0x400000)) : (((num365 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num365 | 0x400000)) : (((num366 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num366 | 0x400000)) : ((!(num364 > num363)) ? num363 : num364))))));
			float num373;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num368 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num369 = 1f;
				float num370 = num368;
				uint num371 = (uint)global::System.BitConverter.SingleToInt32Bits(num370);
				uint num372 = (uint)global::System.BitConverter.SingleToInt32Bits(num369);
				num373 = ((num370 == num369) ? global::System.BitConverter.Int32BitsToSingle((int)(num371 | num372)) : (((num371 & 0x7FFFFFFF) > 2139095040 && (num371 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num371 | 0x400000)) : (((num372 & 0x7FFFFFFF) > 2139095040 && (num372 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num372 | 0x400000)) : (((num371 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num371 | 0x400000)) : (((num372 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num372 | 0x400000)) : ((!(num370 < num369)) ? num369 : num370))))));
			}
			else
			{
				num373 = 0f;
			}
			float num374 = 0f;
			float num375 = num373;
			uint num376 = (uint)global::System.BitConverter.SingleToInt32Bits(num375);
			uint num377 = (uint)global::System.BitConverter.SingleToInt32Bits(num374);
			float num378 = ((num375 == num374) ? global::System.BitConverter.Int32BitsToSingle((int)(num376 & num377)) : (((num376 & 0x7FFFFFFF) > 2139095040 && (num376 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num376 | 0x400000)) : (((num377 & 0x7FFFFFFF) > 2139095040 && (num377 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num377 | 0x400000)) : (((num376 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num376 | 0x400000)) : (((num377 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num377 | 0x400000)) : ((!(num375 > num374)) ? num374 : num375))))));
			float num384;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num379 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num380 = 1f;
				float num381 = num379;
				uint num382 = (uint)global::System.BitConverter.SingleToInt32Bits(num381);
				uint num383 = (uint)global::System.BitConverter.SingleToInt32Bits(num380);
				num384 = ((num381 == num380) ? global::System.BitConverter.Int32BitsToSingle((int)(num382 | num383)) : (((num382 & 0x7FFFFFFF) > 2139095040 && (num382 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num382 | 0x400000)) : (((num383 & 0x7FFFFFFF) > 2139095040 && (num383 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num383 | 0x400000)) : (((num382 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num382 | 0x400000)) : (((num383 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num383 | 0x400000)) : ((!(num381 < num380)) ? num380 : num381))))));
			}
			else
			{
				num384 = 0f;
			}
			float num385 = 0f;
			float num386 = num384;
			uint num387 = (uint)global::System.BitConverter.SingleToInt32Bits(num386);
			uint num388 = (uint)global::System.BitConverter.SingleToInt32Bits(num385);
			float num389 = ((num386 == num385) ? global::System.BitConverter.Int32BitsToSingle((int)(num387 & num388)) : (((num387 & 0x7FFFFFFF) > 2139095040 && (num387 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num387 | 0x400000)) : (((num388 & 0x7FFFFFFF) > 2139095040 && (num388 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num388 | 0x400000)) : (((num387 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num387 | 0x400000)) : (((num388 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num388 | 0x400000)) : ((!(num386 > num385)) ? num385 : num386))))));
			float num395;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num390 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num391 = 1f;
				float num392 = num390;
				uint num393 = (uint)global::System.BitConverter.SingleToInt32Bits(num392);
				uint num394 = (uint)global::System.BitConverter.SingleToInt32Bits(num391);
				num395 = ((num392 == num391) ? global::System.BitConverter.Int32BitsToSingle((int)(num393 | num394)) : (((num393 & 0x7FFFFFFF) > 2139095040 && (num393 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num393 | 0x400000)) : (((num394 & 0x7FFFFFFF) > 2139095040 && (num394 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num394 | 0x400000)) : (((num393 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num393 | 0x400000)) : (((num394 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num394 | 0x400000)) : ((!(num392 < num391)) ? num391 : num392))))));
			}
			else
			{
				num395 = 0f;
			}
			float num396 = 0f;
			float num397 = num395;
			uint num398 = (uint)global::System.BitConverter.SingleToInt32Bits(num397);
			uint num399 = (uint)global::System.BitConverter.SingleToInt32Bits(num396);
			float num536;
			if (!(num334 + (1f - (num356 - num367 * (num378 * (num389 + ((num397 == num396) ? global::System.BitConverter.Int32BitsToSingle((int)(num398 & num399)) : (((num398 & 0x7FFFFFFF) > 2139095040 && (num398 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num398 | 0x400000)) : (((num399 & 0x7FFFFFFF) > 2139095040 && (num399 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num399 | 0x400000)) : (((num398 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num398 | 0x400000)) : (((num399 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num399 | 0x400000)) : ((!(num397 > num396)) ? num396 : num397)))))))))) * 0f < 0f))
			{
				float num405;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num400 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num401 = 1f;
					float num402 = num400;
					uint num403 = (uint)global::System.BitConverter.SingleToInt32Bits(num402);
					uint num404 = (uint)global::System.BitConverter.SingleToInt32Bits(num401);
					num405 = ((num402 == num401) ? global::System.BitConverter.Int32BitsToSingle((int)(num403 | num404)) : (((num403 & 0x7FFFFFFF) > 2139095040 && (num403 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num403 | 0x400000)) : (((num404 & 0x7FFFFFFF) > 2139095040 && (num404 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num404 | 0x400000)) : (((num403 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num403 | 0x400000)) : (((num404 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num404 | 0x400000)) : ((!(num402 < num401)) ? num401 : num402))))));
				}
				else
				{
					num405 = 0f;
				}
				float num406 = 0f;
				float num407 = num405;
				uint num408 = (uint)global::System.BitConverter.SingleToInt32Bits(num407);
				uint num409 = (uint)global::System.BitConverter.SingleToInt32Bits(num406);
				float num410 = ((num407 == num406) ? global::System.BitConverter.Int32BitsToSingle((int)(num408 & num409)) : (((num408 & 0x7FFFFFFF) > 2139095040 && (num408 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num408 | 0x400000)) : (((num409 & 0x7FFFFFFF) > 2139095040 && (num409 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num409 | 0x400000)) : (((num408 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num408 | 0x400000)) : (((num409 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num409 | 0x400000)) : ((!(num407 > num406)) ? num406 : num407))))));
				float num416;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num411 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num412 = 1f;
					float num413 = num411;
					uint num414 = (uint)global::System.BitConverter.SingleToInt32Bits(num413);
					uint num415 = (uint)global::System.BitConverter.SingleToInt32Bits(num412);
					num416 = ((num413 == num412) ? global::System.BitConverter.Int32BitsToSingle((int)(num414 | num415)) : (((num414 & 0x7FFFFFFF) > 2139095040 && (num414 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num414 | 0x400000)) : (((num415 & 0x7FFFFFFF) > 2139095040 && (num415 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num415 | 0x400000)) : (((num414 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num414 | 0x400000)) : (((num415 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num415 | 0x400000)) : ((!(num413 < num412)) ? num412 : num413))))));
				}
				else
				{
					num416 = 0f;
				}
				float num417 = 0f;
				float num418 = num416;
				uint num419 = (uint)global::System.BitConverter.SingleToInt32Bits(num418);
				uint num420 = (uint)global::System.BitConverter.SingleToInt32Bits(num417);
				float num421 = num410 * (((num418 == num417) ? global::System.BitConverter.Int32BitsToSingle((int)(num419 & num420)) : (((num419 & 0x7FFFFFFF) > 2139095040 && (num419 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num419 | 0x400000)) : (((num420 & 0x7FFFFFFF) > 2139095040 && (num420 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num420 | 0x400000)) : (((num419 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num419 | 0x400000)) : (((num420 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num420 | 0x400000)) : ((!(num418 > num417)) ? num417 : num418)))))) * 3f);
				float num427;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num422 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num423 = 1f;
					float num424 = num422;
					uint num425 = (uint)global::System.BitConverter.SingleToInt32Bits(num424);
					uint num426 = (uint)global::System.BitConverter.SingleToInt32Bits(num423);
					num427 = ((num424 == num423) ? global::System.BitConverter.Int32BitsToSingle((int)(num425 | num426)) : (((num425 & 0x7FFFFFFF) > 2139095040 && (num425 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num425 | 0x400000)) : (((num426 & 0x7FFFFFFF) > 2139095040 && (num426 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num426 | 0x400000)) : (((num425 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num425 | 0x400000)) : (((num426 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num426 | 0x400000)) : ((!(num424 < num423)) ? num423 : num424))))));
				}
				else
				{
					num427 = 0f;
				}
				float num428 = 0f;
				float num429 = num427;
				uint num430 = (uint)global::System.BitConverter.SingleToInt32Bits(num429);
				uint num431 = (uint)global::System.BitConverter.SingleToInt32Bits(num428);
				float num432 = ((num429 == num428) ? global::System.BitConverter.Int32BitsToSingle((int)(num430 & num431)) : (((num430 & 0x7FFFFFFF) > 2139095040 && (num430 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num430 | 0x400000)) : (((num431 & 0x7FFFFFFF) > 2139095040 && (num431 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num431 | 0x400000)) : (((num430 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num430 | 0x400000)) : (((num431 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num431 | 0x400000)) : ((!(num429 > num428)) ? num428 : num429))))));
				float num438;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num433 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num434 = 1f;
					float num435 = num433;
					uint num436 = (uint)global::System.BitConverter.SingleToInt32Bits(num435);
					uint num437 = (uint)global::System.BitConverter.SingleToInt32Bits(num434);
					num438 = ((num435 == num434) ? global::System.BitConverter.Int32BitsToSingle((int)(num436 | num437)) : (((num436 & 0x7FFFFFFF) > 2139095040 && (num436 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num436 | 0x400000)) : (((num437 & 0x7FFFFFFF) > 2139095040 && (num437 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num437 | 0x400000)) : (((num436 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num436 | 0x400000)) : (((num437 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num437 | 0x400000)) : ((!(num435 < num434)) ? num434 : num435))))));
				}
				else
				{
					num438 = 0f;
				}
				float num439 = 0f;
				float num440 = num438;
				uint num441 = (uint)global::System.BitConverter.SingleToInt32Bits(num440);
				uint num442 = (uint)global::System.BitConverter.SingleToInt32Bits(num439);
				float num443 = ((num440 == num439) ? global::System.BitConverter.Int32BitsToSingle((int)(num441 & num442)) : (((num441 & 0x7FFFFFFF) > 2139095040 && (num441 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num441 | 0x400000)) : (((num442 & 0x7FFFFFFF) > 2139095040 && (num442 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num442 | 0x400000)) : (((num441 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num441 | 0x400000)) : (((num442 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num442 | 0x400000)) : ((!(num440 > num439)) ? num439 : num440))))));
				float num449;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num444 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num445 = 1f;
					float num446 = num444;
					uint num447 = (uint)global::System.BitConverter.SingleToInt32Bits(num446);
					uint num448 = (uint)global::System.BitConverter.SingleToInt32Bits(num445);
					num449 = ((num446 == num445) ? global::System.BitConverter.Int32BitsToSingle((int)(num447 | num448)) : (((num447 & 0x7FFFFFFF) > 2139095040 && (num447 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num447 | 0x400000)) : (((num448 & 0x7FFFFFFF) > 2139095040 && (num448 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num448 | 0x400000)) : (((num447 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num447 | 0x400000)) : (((num448 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num448 | 0x400000)) : ((!(num446 < num445)) ? num445 : num446))))));
				}
				else
				{
					num449 = 0f;
				}
				float num450 = 0f;
				float num451 = num449;
				uint num452 = (uint)global::System.BitConverter.SingleToInt32Bits(num451);
				uint num453 = (uint)global::System.BitConverter.SingleToInt32Bits(num450);
				float num454 = ((num451 == num450) ? global::System.BitConverter.Int32BitsToSingle((int)(num452 & num453)) : (((num452 & 0x7FFFFFFF) > 2139095040 && (num452 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num452 | 0x400000)) : (((num453 & 0x7FFFFFFF) > 2139095040 && (num453 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num453 | 0x400000)) : (((num452 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num452 | 0x400000)) : (((num453 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num453 | 0x400000)) : ((!(num451 > num450)) ? num450 : num451))))));
				float num460;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num455 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num456 = 1f;
					float num457 = num455;
					uint num458 = (uint)global::System.BitConverter.SingleToInt32Bits(num457);
					uint num459 = (uint)global::System.BitConverter.SingleToInt32Bits(num456);
					num460 = ((num457 == num456) ? global::System.BitConverter.Int32BitsToSingle((int)(num458 | num459)) : (((num458 & 0x7FFFFFFF) > 2139095040 && (num458 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num458 | 0x400000)) : (((num459 & 0x7FFFFFFF) > 2139095040 && (num459 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num459 | 0x400000)) : (((num458 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num458 | 0x400000)) : (((num459 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num459 | 0x400000)) : ((!(num457 < num456)) ? num456 : num457))))));
				}
				else
				{
					num460 = 0f;
				}
				float num461 = 0f;
				float num462 = num460;
				uint num463 = (uint)global::System.BitConverter.SingleToInt32Bits(num462);
				uint num464 = (uint)global::System.BitConverter.SingleToInt32Bits(num461);
				float num465 = num421 - num432 * (num443 * (num454 + ((num462 == num461) ? global::System.BitConverter.Int32BitsToSingle((int)(num463 & num464)) : (((num463 & 0x7FFFFFFF) > 2139095040 && (num463 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num463 | 0x400000)) : (((num464 & 0x7FFFFFFF) > 2139095040 && (num464 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num464 | 0x400000)) : (((num463 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num463 | 0x400000)) : (((num464 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num464 | 0x400000)) : ((!(num462 > num461)) ? num461 : num462))))))));
				float num471;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num466 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num467 = 1f;
					float num468 = num466;
					uint num469 = (uint)global::System.BitConverter.SingleToInt32Bits(num468);
					uint num470 = (uint)global::System.BitConverter.SingleToInt32Bits(num467);
					num471 = ((num468 == num467) ? global::System.BitConverter.Int32BitsToSingle((int)(num469 | num470)) : (((num469 & 0x7FFFFFFF) > 2139095040 && (num469 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num469 | 0x400000)) : (((num470 & 0x7FFFFFFF) > 2139095040 && (num470 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num470 | 0x400000)) : (((num469 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num469 | 0x400000)) : (((num470 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num470 | 0x400000)) : ((!(num468 < num467)) ? num467 : num468))))));
				}
				else
				{
					num471 = 0f;
				}
				float num472 = 0f;
				float num473 = num471;
				uint num474 = (uint)global::System.BitConverter.SingleToInt32Bits(num473);
				uint num475 = (uint)global::System.BitConverter.SingleToInt32Bits(num472);
				float num476 = ((num473 == num472) ? global::System.BitConverter.Int32BitsToSingle((int)(num474 & num475)) : (((num474 & 0x7FFFFFFF) > 2139095040 && (num474 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num474 | 0x400000)) : (((num475 & 0x7FFFFFFF) > 2139095040 && (num475 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num475 | 0x400000)) : (((num474 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num474 | 0x400000)) : (((num475 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num475 | 0x400000)) : ((!(num473 > num472)) ? num472 : num473))))));
				float num482;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num477 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num478 = 1f;
					float num479 = num477;
					uint num480 = (uint)global::System.BitConverter.SingleToInt32Bits(num479);
					uint num481 = (uint)global::System.BitConverter.SingleToInt32Bits(num478);
					num482 = ((num479 == num478) ? global::System.BitConverter.Int32BitsToSingle((int)(num480 | num481)) : (((num480 & 0x7FFFFFFF) > 2139095040 && (num480 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num480 | 0x400000)) : (((num481 & 0x7FFFFFFF) > 2139095040 && (num481 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num481 | 0x400000)) : (((num480 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num480 | 0x400000)) : (((num481 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num481 | 0x400000)) : ((!(num479 < num478)) ? num478 : num479))))));
				}
				else
				{
					num482 = 0f;
				}
				float num483 = 0f;
				float num484 = num482;
				uint num485 = (uint)global::System.BitConverter.SingleToInt32Bits(num484);
				uint num486 = (uint)global::System.BitConverter.SingleToInt32Bits(num483);
				float num487 = num476 * (((num484 == num483) ? global::System.BitConverter.Int32BitsToSingle((int)(num485 & num486)) : (((num485 & 0x7FFFFFFF) > 2139095040 && (num485 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num485 | 0x400000)) : (((num486 & 0x7FFFFFFF) > 2139095040 && (num486 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num486 | 0x400000)) : (((num485 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num485 | 0x400000)) : (((num486 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num486 | 0x400000)) : ((!(num484 > num483)) ? num483 : num484)))))) * 3f);
				float num493;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num488 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num489 = 1f;
					float num490 = num488;
					uint num491 = (uint)global::System.BitConverter.SingleToInt32Bits(num490);
					uint num492 = (uint)global::System.BitConverter.SingleToInt32Bits(num489);
					num493 = ((num490 == num489) ? global::System.BitConverter.Int32BitsToSingle((int)(num491 | num492)) : (((num491 & 0x7FFFFFFF) > 2139095040 && (num491 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num491 | 0x400000)) : (((num492 & 0x7FFFFFFF) > 2139095040 && (num492 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num492 | 0x400000)) : (((num491 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num491 | 0x400000)) : (((num492 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num492 | 0x400000)) : ((!(num490 < num489)) ? num489 : num490))))));
				}
				else
				{
					num493 = 0f;
				}
				float num494 = 0f;
				float num495 = num493;
				uint num496 = (uint)global::System.BitConverter.SingleToInt32Bits(num495);
				uint num497 = (uint)global::System.BitConverter.SingleToInt32Bits(num494);
				float num498 = ((num495 == num494) ? global::System.BitConverter.Int32BitsToSingle((int)(num496 & num497)) : (((num496 & 0x7FFFFFFF) > 2139095040 && (num496 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num496 | 0x400000)) : (((num497 & 0x7FFFFFFF) > 2139095040 && (num497 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num497 | 0x400000)) : (((num496 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num496 | 0x400000)) : (((num497 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num497 | 0x400000)) : ((!(num495 > num494)) ? num494 : num495))))));
				float num504;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num499 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num500 = 1f;
					float num501 = num499;
					uint num502 = (uint)global::System.BitConverter.SingleToInt32Bits(num501);
					uint num503 = (uint)global::System.BitConverter.SingleToInt32Bits(num500);
					num504 = ((num501 == num500) ? global::System.BitConverter.Int32BitsToSingle((int)(num502 | num503)) : (((num502 & 0x7FFFFFFF) > 2139095040 && (num502 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num502 | 0x400000)) : (((num503 & 0x7FFFFFFF) > 2139095040 && (num503 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num503 | 0x400000)) : (((num502 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num502 | 0x400000)) : (((num503 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num503 | 0x400000)) : ((!(num501 < num500)) ? num500 : num501))))));
				}
				else
				{
					num504 = 0f;
				}
				float num505 = 0f;
				float num506 = num504;
				uint num507 = (uint)global::System.BitConverter.SingleToInt32Bits(num506);
				uint num508 = (uint)global::System.BitConverter.SingleToInt32Bits(num505);
				float num509 = ((num506 == num505) ? global::System.BitConverter.Int32BitsToSingle((int)(num507 & num508)) : (((num507 & 0x7FFFFFFF) > 2139095040 && (num507 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num507 | 0x400000)) : (((num508 & 0x7FFFFFFF) > 2139095040 && (num508 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num508 | 0x400000)) : (((num507 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num507 | 0x400000)) : (((num508 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num508 | 0x400000)) : ((!(num506 > num505)) ? num505 : num506))))));
				float num515;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num510 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num511 = 1f;
					float num512 = num510;
					uint num513 = (uint)global::System.BitConverter.SingleToInt32Bits(num512);
					uint num514 = (uint)global::System.BitConverter.SingleToInt32Bits(num511);
					num515 = ((num512 == num511) ? global::System.BitConverter.Int32BitsToSingle((int)(num513 | num514)) : (((num513 & 0x7FFFFFFF) > 2139095040 && (num513 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num513 | 0x400000)) : (((num514 & 0x7FFFFFFF) > 2139095040 && (num514 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num514 | 0x400000)) : (((num513 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num513 | 0x400000)) : (((num514 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num514 | 0x400000)) : ((!(num512 < num511)) ? num511 : num512))))));
				}
				else
				{
					num515 = 0f;
				}
				float num516 = 0f;
				float num517 = num515;
				uint num518 = (uint)global::System.BitConverter.SingleToInt32Bits(num517);
				uint num519 = (uint)global::System.BitConverter.SingleToInt32Bits(num516);
				float num520 = ((num517 == num516) ? global::System.BitConverter.Int32BitsToSingle((int)(num518 & num519)) : (((num518 & 0x7FFFFFFF) > 2139095040 && (num518 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num518 | 0x400000)) : (((num519 & 0x7FFFFFFF) > 2139095040 && (num519 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num519 | 0x400000)) : (((num518 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num518 | 0x400000)) : (((num519 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num519 | 0x400000)) : ((!(num517 > num516)) ? num516 : num517))))));
				float num526;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num521 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num522 = 1f;
					float num523 = num521;
					uint num524 = (uint)global::System.BitConverter.SingleToInt32Bits(num523);
					uint num525 = (uint)global::System.BitConverter.SingleToInt32Bits(num522);
					num526 = ((num523 == num522) ? global::System.BitConverter.Int32BitsToSingle((int)(num524 | num525)) : (((num524 & 0x7FFFFFFF) > 2139095040 && (num524 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num524 | 0x400000)) : (((num525 & 0x7FFFFFFF) > 2139095040 && (num525 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num525 | 0x400000)) : (((num524 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num524 | 0x400000)) : (((num525 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num525 | 0x400000)) : ((!(num523 < num522)) ? num522 : num523))))));
				}
				else
				{
					num526 = 0f;
				}
				float num527 = 0f;
				float num528 = num526;
				uint num529 = (uint)global::System.BitConverter.SingleToInt32Bits(num528);
				uint num530 = (uint)global::System.BitConverter.SingleToInt32Bits(num527);
				float num531 = num465 + (1f - (num487 - num498 * (num509 * (num520 + ((num528 == num527) ? global::System.BitConverter.Int32BitsToSingle((int)(num529 & num530)) : (((num529 & 0x7FFFFFFF) > 2139095040 && (num529 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num529 | 0x400000)) : (((num530 & 0x7FFFFFFF) > 2139095040 && (num530 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num530 | 0x400000)) : (((num529 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num529 | 0x400000)) : (((num530 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num530 | 0x400000)) : ((!(num528 > num527)) ? num527 : num528)))))))))) * 0f;
				float num532 = 1f;
				float num533 = num531;
				uint num534 = (uint)global::System.BitConverter.SingleToInt32Bits(num533);
				uint num535 = (uint)global::System.BitConverter.SingleToInt32Bits(num532);
				num536 = ((num533 == num532) ? global::System.BitConverter.Int32BitsToSingle((int)(num534 | num535)) : (((num534 & 0x7FFFFFFF) > 2139095040 && (num534 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num534 | 0x400000)) : (((num535 & 0x7FFFFFFF) > 2139095040 && (num535 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num535 | 0x400000)) : (((num534 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num534 | 0x400000)) : (((num535 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num535 | 0x400000)) : ((!(num533 < num532)) ? num532 : num533))))));
			}
			else
			{
				num536 = 0f;
			}
			position.y = y + num536 * (vector.y - y);
			float num542;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num537 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num538 = 1f;
				float num539 = num537;
				uint num540 = (uint)global::System.BitConverter.SingleToInt32Bits(num539);
				uint num541 = (uint)global::System.BitConverter.SingleToInt32Bits(num538);
				num542 = ((num539 == num538) ? global::System.BitConverter.Int32BitsToSingle((int)(num540 | num541)) : (((num540 & 0x7FFFFFFF) > 2139095040 && (num540 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num540 | 0x400000)) : (((num541 & 0x7FFFFFFF) > 2139095040 && (num541 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num541 | 0x400000)) : (((num540 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num540 | 0x400000)) : (((num541 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num541 | 0x400000)) : ((!(num539 < num538)) ? num538 : num539))))));
			}
			else
			{
				num542 = 0f;
			}
			float num543 = 0f;
			float num544 = num542;
			uint num545 = (uint)global::System.BitConverter.SingleToInt32Bits(num544);
			uint num546 = (uint)global::System.BitConverter.SingleToInt32Bits(num543);
			float num547 = ((num544 == num543) ? global::System.BitConverter.Int32BitsToSingle((int)(num545 & num546)) : (((num545 & 0x7FFFFFFF) > 2139095040 && (num545 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num545 | 0x400000)) : (((num546 & 0x7FFFFFFF) > 2139095040 && (num546 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num546 | 0x400000)) : (((num545 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num545 | 0x400000)) : (((num546 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num546 | 0x400000)) : ((!(num544 > num543)) ? num543 : num544))))));
			float num553;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num548 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num549 = 1f;
				float num550 = num548;
				uint num551 = (uint)global::System.BitConverter.SingleToInt32Bits(num550);
				uint num552 = (uint)global::System.BitConverter.SingleToInt32Bits(num549);
				num553 = ((num550 == num549) ? global::System.BitConverter.Int32BitsToSingle((int)(num551 | num552)) : (((num551 & 0x7FFFFFFF) > 2139095040 && (num551 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num551 | 0x400000)) : (((num552 & 0x7FFFFFFF) > 2139095040 && (num552 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num552 | 0x400000)) : (((num551 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num551 | 0x400000)) : (((num552 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num552 | 0x400000)) : ((!(num550 < num549)) ? num549 : num550))))));
			}
			else
			{
				num553 = 0f;
			}
			float num554 = 0f;
			float num555 = num553;
			uint num556 = (uint)global::System.BitConverter.SingleToInt32Bits(num555);
			uint num557 = (uint)global::System.BitConverter.SingleToInt32Bits(num554);
			float num558 = num547 * (((num555 == num554) ? global::System.BitConverter.Int32BitsToSingle((int)(num556 & num557)) : (((num556 & 0x7FFFFFFF) > 2139095040 && (num556 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num556 | 0x400000)) : (((num557 & 0x7FFFFFFF) > 2139095040 && (num557 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num557 | 0x400000)) : (((num556 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num556 | 0x400000)) : (((num557 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num557 | 0x400000)) : ((!(num555 > num554)) ? num554 : num555)))))) * 3f);
			float num564;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num559 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num560 = 1f;
				float num561 = num559;
				uint num562 = (uint)global::System.BitConverter.SingleToInt32Bits(num561);
				uint num563 = (uint)global::System.BitConverter.SingleToInt32Bits(num560);
				num564 = ((num561 == num560) ? global::System.BitConverter.Int32BitsToSingle((int)(num562 | num563)) : (((num562 & 0x7FFFFFFF) > 2139095040 && (num562 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num562 | 0x400000)) : (((num563 & 0x7FFFFFFF) > 2139095040 && (num563 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num563 | 0x400000)) : (((num562 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num562 | 0x400000)) : (((num563 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num563 | 0x400000)) : ((!(num561 < num560)) ? num560 : num561))))));
			}
			else
			{
				num564 = 0f;
			}
			float num565 = 0f;
			float num566 = num564;
			uint num567 = (uint)global::System.BitConverter.SingleToInt32Bits(num566);
			uint num568 = (uint)global::System.BitConverter.SingleToInt32Bits(num565);
			float num569 = ((num566 == num565) ? global::System.BitConverter.Int32BitsToSingle((int)(num567 & num568)) : (((num567 & 0x7FFFFFFF) > 2139095040 && (num567 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num567 | 0x400000)) : (((num568 & 0x7FFFFFFF) > 2139095040 && (num568 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num568 | 0x400000)) : (((num567 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num567 | 0x400000)) : (((num568 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num568 | 0x400000)) : ((!(num566 > num565)) ? num565 : num566))))));
			float num575;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num570 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num571 = 1f;
				float num572 = num570;
				uint num573 = (uint)global::System.BitConverter.SingleToInt32Bits(num572);
				uint num574 = (uint)global::System.BitConverter.SingleToInt32Bits(num571);
				num575 = ((num572 == num571) ? global::System.BitConverter.Int32BitsToSingle((int)(num573 | num574)) : (((num573 & 0x7FFFFFFF) > 2139095040 && (num573 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num573 | 0x400000)) : (((num574 & 0x7FFFFFFF) > 2139095040 && (num574 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num574 | 0x400000)) : (((num573 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num573 | 0x400000)) : (((num574 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num574 | 0x400000)) : ((!(num572 < num571)) ? num571 : num572))))));
			}
			else
			{
				num575 = 0f;
			}
			float num576 = 0f;
			float num577 = num575;
			uint num578 = (uint)global::System.BitConverter.SingleToInt32Bits(num577);
			uint num579 = (uint)global::System.BitConverter.SingleToInt32Bits(num576);
			float num580 = ((num577 == num576) ? global::System.BitConverter.Int32BitsToSingle((int)(num578 & num579)) : (((num578 & 0x7FFFFFFF) > 2139095040 && (num578 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num578 | 0x400000)) : (((num579 & 0x7FFFFFFF) > 2139095040 && (num579 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num579 | 0x400000)) : (((num578 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num578 | 0x400000)) : (((num579 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num579 | 0x400000)) : ((!(num577 > num576)) ? num576 : num577))))));
			float num586;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num581 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num582 = 1f;
				float num583 = num581;
				uint num584 = (uint)global::System.BitConverter.SingleToInt32Bits(num583);
				uint num585 = (uint)global::System.BitConverter.SingleToInt32Bits(num582);
				num586 = ((num583 == num582) ? global::System.BitConverter.Int32BitsToSingle((int)(num584 | num585)) : (((num584 & 0x7FFFFFFF) > 2139095040 && (num584 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num584 | 0x400000)) : (((num585 & 0x7FFFFFFF) > 2139095040 && (num585 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num585 | 0x400000)) : (((num584 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num584 | 0x400000)) : (((num585 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num585 | 0x400000)) : ((!(num583 < num582)) ? num582 : num583))))));
			}
			else
			{
				num586 = 0f;
			}
			float num587 = 0f;
			float num588 = num586;
			uint num589 = (uint)global::System.BitConverter.SingleToInt32Bits(num588);
			uint num590 = (uint)global::System.BitConverter.SingleToInt32Bits(num587);
			float num591 = ((num588 == num587) ? global::System.BitConverter.Int32BitsToSingle((int)(num589 & num590)) : (((num589 & 0x7FFFFFFF) > 2139095040 && (num589 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num589 | 0x400000)) : (((num590 & 0x7FFFFFFF) > 2139095040 && (num590 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num590 | 0x400000)) : (((num589 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num589 | 0x400000)) : (((num590 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num590 | 0x400000)) : ((!(num588 > num587)) ? num587 : num588))))));
			float num597;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num592 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num593 = 1f;
				float num594 = num592;
				uint num595 = (uint)global::System.BitConverter.SingleToInt32Bits(num594);
				uint num596 = (uint)global::System.BitConverter.SingleToInt32Bits(num593);
				num597 = ((num594 == num593) ? global::System.BitConverter.Int32BitsToSingle((int)(num595 | num596)) : (((num595 & 0x7FFFFFFF) > 2139095040 && (num595 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num595 | 0x400000)) : (((num596 & 0x7FFFFFFF) > 2139095040 && (num596 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num596 | 0x400000)) : (((num595 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num595 | 0x400000)) : (((num596 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num596 | 0x400000)) : ((!(num594 < num593)) ? num593 : num594))))));
			}
			else
			{
				num597 = 0f;
			}
			float num598 = 0f;
			float num599 = num597;
			uint num600 = (uint)global::System.BitConverter.SingleToInt32Bits(num599);
			uint num601 = (uint)global::System.BitConverter.SingleToInt32Bits(num598);
			float num602 = num558 - num569 * (num580 * (num591 + ((num599 == num598) ? global::System.BitConverter.Int32BitsToSingle((int)(num600 & num601)) : (((num600 & 0x7FFFFFFF) > 2139095040 && (num600 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num600 | 0x400000)) : (((num601 & 0x7FFFFFFF) > 2139095040 && (num601 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num601 | 0x400000)) : (((num600 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num600 | 0x400000)) : (((num601 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num601 | 0x400000)) : ((!(num599 > num598)) ? num598 : num599))))))));
			float num608;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num603 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num604 = 1f;
				float num605 = num603;
				uint num606 = (uint)global::System.BitConverter.SingleToInt32Bits(num605);
				uint num607 = (uint)global::System.BitConverter.SingleToInt32Bits(num604);
				num608 = ((num605 == num604) ? global::System.BitConverter.Int32BitsToSingle((int)(num606 | num607)) : (((num606 & 0x7FFFFFFF) > 2139095040 && (num606 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num606 | 0x400000)) : (((num607 & 0x7FFFFFFF) > 2139095040 && (num607 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num607 | 0x400000)) : (((num606 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num606 | 0x400000)) : (((num607 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num607 | 0x400000)) : ((!(num605 < num604)) ? num604 : num605))))));
			}
			else
			{
				num608 = 0f;
			}
			float num609 = 0f;
			float num610 = num608;
			uint num611 = (uint)global::System.BitConverter.SingleToInt32Bits(num610);
			uint num612 = (uint)global::System.BitConverter.SingleToInt32Bits(num609);
			float num613 = ((num610 == num609) ? global::System.BitConverter.Int32BitsToSingle((int)(num611 & num612)) : (((num611 & 0x7FFFFFFF) > 2139095040 && (num611 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num611 | 0x400000)) : (((num612 & 0x7FFFFFFF) > 2139095040 && (num612 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num612 | 0x400000)) : (((num611 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num611 | 0x400000)) : (((num612 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num612 | 0x400000)) : ((!(num610 > num609)) ? num609 : num610))))));
			float num619;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num614 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num615 = 1f;
				float num616 = num614;
				uint num617 = (uint)global::System.BitConverter.SingleToInt32Bits(num616);
				uint num618 = (uint)global::System.BitConverter.SingleToInt32Bits(num615);
				num619 = ((num616 == num615) ? global::System.BitConverter.Int32BitsToSingle((int)(num617 | num618)) : (((num617 & 0x7FFFFFFF) > 2139095040 && (num617 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num617 | 0x400000)) : (((num618 & 0x7FFFFFFF) > 2139095040 && (num618 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num618 | 0x400000)) : (((num617 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num617 | 0x400000)) : (((num618 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num618 | 0x400000)) : ((!(num616 < num615)) ? num615 : num616))))));
			}
			else
			{
				num619 = 0f;
			}
			float num620 = 0f;
			float num621 = num619;
			uint num622 = (uint)global::System.BitConverter.SingleToInt32Bits(num621);
			uint num623 = (uint)global::System.BitConverter.SingleToInt32Bits(num620);
			float num624 = num613 * (((num621 == num620) ? global::System.BitConverter.Int32BitsToSingle((int)(num622 & num623)) : (((num622 & 0x7FFFFFFF) > 2139095040 && (num622 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num622 | 0x400000)) : (((num623 & 0x7FFFFFFF) > 2139095040 && (num623 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num623 | 0x400000)) : (((num622 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num622 | 0x400000)) : (((num623 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num623 | 0x400000)) : ((!(num621 > num620)) ? num620 : num621)))))) * 3f);
			float num630;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num625 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num626 = 1f;
				float num627 = num625;
				uint num628 = (uint)global::System.BitConverter.SingleToInt32Bits(num627);
				uint num629 = (uint)global::System.BitConverter.SingleToInt32Bits(num626);
				num630 = ((num627 == num626) ? global::System.BitConverter.Int32BitsToSingle((int)(num628 | num629)) : (((num628 & 0x7FFFFFFF) > 2139095040 && (num628 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num628 | 0x400000)) : (((num629 & 0x7FFFFFFF) > 2139095040 && (num629 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num629 | 0x400000)) : (((num628 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num628 | 0x400000)) : (((num629 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num629 | 0x400000)) : ((!(num627 < num626)) ? num626 : num627))))));
			}
			else
			{
				num630 = 0f;
			}
			float num631 = 0f;
			float num632 = num630;
			uint num633 = (uint)global::System.BitConverter.SingleToInt32Bits(num632);
			uint num634 = (uint)global::System.BitConverter.SingleToInt32Bits(num631);
			float num635 = ((num632 == num631) ? global::System.BitConverter.Int32BitsToSingle((int)(num633 & num634)) : (((num633 & 0x7FFFFFFF) > 2139095040 && (num633 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num633 | 0x400000)) : (((num634 & 0x7FFFFFFF) > 2139095040 && (num634 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num634 | 0x400000)) : (((num633 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num633 | 0x400000)) : (((num634 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num634 | 0x400000)) : ((!(num632 > num631)) ? num631 : num632))))));
			float num641;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num636 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num637 = 1f;
				float num638 = num636;
				uint num639 = (uint)global::System.BitConverter.SingleToInt32Bits(num638);
				uint num640 = (uint)global::System.BitConverter.SingleToInt32Bits(num637);
				num641 = ((num638 == num637) ? global::System.BitConverter.Int32BitsToSingle((int)(num639 | num640)) : (((num639 & 0x7FFFFFFF) > 2139095040 && (num639 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num639 | 0x400000)) : (((num640 & 0x7FFFFFFF) > 2139095040 && (num640 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num640 | 0x400000)) : (((num639 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num639 | 0x400000)) : (((num640 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num640 | 0x400000)) : ((!(num638 < num637)) ? num637 : num638))))));
			}
			else
			{
				num641 = 0f;
			}
			float num642 = 0f;
			float num643 = num641;
			uint num644 = (uint)global::System.BitConverter.SingleToInt32Bits(num643);
			uint num645 = (uint)global::System.BitConverter.SingleToInt32Bits(num642);
			float num646 = ((num643 == num642) ? global::System.BitConverter.Int32BitsToSingle((int)(num644 & num645)) : (((num644 & 0x7FFFFFFF) > 2139095040 && (num644 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num644 | 0x400000)) : (((num645 & 0x7FFFFFFF) > 2139095040 && (num645 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num645 | 0x400000)) : (((num644 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num644 | 0x400000)) : (((num645 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num645 | 0x400000)) : ((!(num643 > num642)) ? num642 : num643))))));
			float num652;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num647 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num648 = 1f;
				float num649 = num647;
				uint num650 = (uint)global::System.BitConverter.SingleToInt32Bits(num649);
				uint num651 = (uint)global::System.BitConverter.SingleToInt32Bits(num648);
				num652 = ((num649 == num648) ? global::System.BitConverter.Int32BitsToSingle((int)(num650 | num651)) : (((num650 & 0x7FFFFFFF) > 2139095040 && (num650 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num650 | 0x400000)) : (((num651 & 0x7FFFFFFF) > 2139095040 && (num651 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num651 | 0x400000)) : (((num650 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num650 | 0x400000)) : (((num651 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num651 | 0x400000)) : ((!(num649 < num648)) ? num648 : num649))))));
			}
			else
			{
				num652 = 0f;
			}
			float num653 = 0f;
			float num654 = num652;
			uint num655 = (uint)global::System.BitConverter.SingleToInt32Bits(num654);
			uint num656 = (uint)global::System.BitConverter.SingleToInt32Bits(num653);
			float num657 = ((num654 == num653) ? global::System.BitConverter.Int32BitsToSingle((int)(num655 & num656)) : (((num655 & 0x7FFFFFFF) > 2139095040 && (num655 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num655 | 0x400000)) : (((num656 & 0x7FFFFFFF) > 2139095040 && (num656 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num656 | 0x400000)) : (((num655 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num655 | 0x400000)) : (((num656 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num656 | 0x400000)) : ((!(num654 > num653)) ? num653 : num654))))));
			float num663;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num658 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num659 = 1f;
				float num660 = num658;
				uint num661 = (uint)global::System.BitConverter.SingleToInt32Bits(num660);
				uint num662 = (uint)global::System.BitConverter.SingleToInt32Bits(num659);
				num663 = ((num660 == num659) ? global::System.BitConverter.Int32BitsToSingle((int)(num661 | num662)) : (((num661 & 0x7FFFFFFF) > 2139095040 && (num661 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num661 | 0x400000)) : (((num662 & 0x7FFFFFFF) > 2139095040 && (num662 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num662 | 0x400000)) : (((num661 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num661 | 0x400000)) : (((num662 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num662 | 0x400000)) : ((!(num660 < num659)) ? num659 : num660))))));
			}
			else
			{
				num663 = 0f;
			}
			float num664 = 0f;
			float num665 = num663;
			uint num666 = (uint)global::System.BitConverter.SingleToInt32Bits(num665);
			uint num667 = (uint)global::System.BitConverter.SingleToInt32Bits(num664);
			float num804;
			if (!(num602 + (1f - (num624 - num635 * (num646 * (num657 + ((num665 == num664) ? global::System.BitConverter.Int32BitsToSingle((int)(num666 & num667)) : (((num666 & 0x7FFFFFFF) > 2139095040 && (num666 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num666 | 0x400000)) : (((num667 & 0x7FFFFFFF) > 2139095040 && (num667 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num667 | 0x400000)) : (((num666 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num666 | 0x400000)) : (((num667 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num667 | 0x400000)) : ((!(num665 > num664)) ? num664 : num665)))))))))) * 0f < 0f))
			{
				float num673;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num668 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num669 = 1f;
					float num670 = num668;
					uint num671 = (uint)global::System.BitConverter.SingleToInt32Bits(num670);
					uint num672 = (uint)global::System.BitConverter.SingleToInt32Bits(num669);
					num673 = ((num670 == num669) ? global::System.BitConverter.Int32BitsToSingle((int)(num671 | num672)) : (((num671 & 0x7FFFFFFF) > 2139095040 && (num671 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num671 | 0x400000)) : (((num672 & 0x7FFFFFFF) > 2139095040 && (num672 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num672 | 0x400000)) : (((num671 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num671 | 0x400000)) : (((num672 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num672 | 0x400000)) : ((!(num670 < num669)) ? num669 : num670))))));
				}
				else
				{
					num673 = 0f;
				}
				float num674 = 0f;
				float num675 = num673;
				uint num676 = (uint)global::System.BitConverter.SingleToInt32Bits(num675);
				uint num677 = (uint)global::System.BitConverter.SingleToInt32Bits(num674);
				float num678 = ((num675 == num674) ? global::System.BitConverter.Int32BitsToSingle((int)(num676 & num677)) : (((num676 & 0x7FFFFFFF) > 2139095040 && (num676 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num676 | 0x400000)) : (((num677 & 0x7FFFFFFF) > 2139095040 && (num677 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num677 | 0x400000)) : (((num676 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num676 | 0x400000)) : (((num677 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num677 | 0x400000)) : ((!(num675 > num674)) ? num674 : num675))))));
				float num684;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num679 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num680 = 1f;
					float num681 = num679;
					uint num682 = (uint)global::System.BitConverter.SingleToInt32Bits(num681);
					uint num683 = (uint)global::System.BitConverter.SingleToInt32Bits(num680);
					num684 = ((num681 == num680) ? global::System.BitConverter.Int32BitsToSingle((int)(num682 | num683)) : (((num682 & 0x7FFFFFFF) > 2139095040 && (num682 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num682 | 0x400000)) : (((num683 & 0x7FFFFFFF) > 2139095040 && (num683 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num683 | 0x400000)) : (((num682 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num682 | 0x400000)) : (((num683 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num683 | 0x400000)) : ((!(num681 < num680)) ? num680 : num681))))));
				}
				else
				{
					num684 = 0f;
				}
				float num685 = 0f;
				float num686 = num684;
				uint num687 = (uint)global::System.BitConverter.SingleToInt32Bits(num686);
				uint num688 = (uint)global::System.BitConverter.SingleToInt32Bits(num685);
				float num689 = num678 * (((num686 == num685) ? global::System.BitConverter.Int32BitsToSingle((int)(num687 & num688)) : (((num687 & 0x7FFFFFFF) > 2139095040 && (num687 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num687 | 0x400000)) : (((num688 & 0x7FFFFFFF) > 2139095040 && (num688 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num688 | 0x400000)) : (((num687 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num687 | 0x400000)) : (((num688 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num688 | 0x400000)) : ((!(num686 > num685)) ? num685 : num686)))))) * 3f);
				float num695;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num690 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num691 = 1f;
					float num692 = num690;
					uint num693 = (uint)global::System.BitConverter.SingleToInt32Bits(num692);
					uint num694 = (uint)global::System.BitConverter.SingleToInt32Bits(num691);
					num695 = ((num692 == num691) ? global::System.BitConverter.Int32BitsToSingle((int)(num693 | num694)) : (((num693 & 0x7FFFFFFF) > 2139095040 && (num693 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num693 | 0x400000)) : (((num694 & 0x7FFFFFFF) > 2139095040 && (num694 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num694 | 0x400000)) : (((num693 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num693 | 0x400000)) : (((num694 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num694 | 0x400000)) : ((!(num692 < num691)) ? num691 : num692))))));
				}
				else
				{
					num695 = 0f;
				}
				float num696 = 0f;
				float num697 = num695;
				uint num698 = (uint)global::System.BitConverter.SingleToInt32Bits(num697);
				uint num699 = (uint)global::System.BitConverter.SingleToInt32Bits(num696);
				float num700 = ((num697 == num696) ? global::System.BitConverter.Int32BitsToSingle((int)(num698 & num699)) : (((num698 & 0x7FFFFFFF) > 2139095040 && (num698 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num698 | 0x400000)) : (((num699 & 0x7FFFFFFF) > 2139095040 && (num699 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num699 | 0x400000)) : (((num698 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num698 | 0x400000)) : (((num699 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num699 | 0x400000)) : ((!(num697 > num696)) ? num696 : num697))))));
				float num706;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num701 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num702 = 1f;
					float num703 = num701;
					uint num704 = (uint)global::System.BitConverter.SingleToInt32Bits(num703);
					uint num705 = (uint)global::System.BitConverter.SingleToInt32Bits(num702);
					num706 = ((num703 == num702) ? global::System.BitConverter.Int32BitsToSingle((int)(num704 | num705)) : (((num704 & 0x7FFFFFFF) > 2139095040 && (num704 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num704 | 0x400000)) : (((num705 & 0x7FFFFFFF) > 2139095040 && (num705 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num705 | 0x400000)) : (((num704 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num704 | 0x400000)) : (((num705 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num705 | 0x400000)) : ((!(num703 < num702)) ? num702 : num703))))));
				}
				else
				{
					num706 = 0f;
				}
				float num707 = 0f;
				float num708 = num706;
				uint num709 = (uint)global::System.BitConverter.SingleToInt32Bits(num708);
				uint num710 = (uint)global::System.BitConverter.SingleToInt32Bits(num707);
				float num711 = ((num708 == num707) ? global::System.BitConverter.Int32BitsToSingle((int)(num709 & num710)) : (((num709 & 0x7FFFFFFF) > 2139095040 && (num709 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num709 | 0x400000)) : (((num710 & 0x7FFFFFFF) > 2139095040 && (num710 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num710 | 0x400000)) : (((num709 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num709 | 0x400000)) : (((num710 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num710 | 0x400000)) : ((!(num708 > num707)) ? num707 : num708))))));
				float num717;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num712 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num713 = 1f;
					float num714 = num712;
					uint num715 = (uint)global::System.BitConverter.SingleToInt32Bits(num714);
					uint num716 = (uint)global::System.BitConverter.SingleToInt32Bits(num713);
					num717 = ((num714 == num713) ? global::System.BitConverter.Int32BitsToSingle((int)(num715 | num716)) : (((num715 & 0x7FFFFFFF) > 2139095040 && (num715 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num715 | 0x400000)) : (((num716 & 0x7FFFFFFF) > 2139095040 && (num716 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num716 | 0x400000)) : (((num715 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num715 | 0x400000)) : (((num716 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num716 | 0x400000)) : ((!(num714 < num713)) ? num713 : num714))))));
				}
				else
				{
					num717 = 0f;
				}
				float num718 = 0f;
				float num719 = num717;
				uint num720 = (uint)global::System.BitConverter.SingleToInt32Bits(num719);
				uint num721 = (uint)global::System.BitConverter.SingleToInt32Bits(num718);
				float num722 = ((num719 == num718) ? global::System.BitConverter.Int32BitsToSingle((int)(num720 & num721)) : (((num720 & 0x7FFFFFFF) > 2139095040 && (num720 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num720 | 0x400000)) : (((num721 & 0x7FFFFFFF) > 2139095040 && (num721 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num721 | 0x400000)) : (((num720 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num720 | 0x400000)) : (((num721 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num721 | 0x400000)) : ((!(num719 > num718)) ? num718 : num719))))));
				float num728;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num723 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num724 = 1f;
					float num725 = num723;
					uint num726 = (uint)global::System.BitConverter.SingleToInt32Bits(num725);
					uint num727 = (uint)global::System.BitConverter.SingleToInt32Bits(num724);
					num728 = ((num725 == num724) ? global::System.BitConverter.Int32BitsToSingle((int)(num726 | num727)) : (((num726 & 0x7FFFFFFF) > 2139095040 && (num726 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num726 | 0x400000)) : (((num727 & 0x7FFFFFFF) > 2139095040 && (num727 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num727 | 0x400000)) : (((num726 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num726 | 0x400000)) : (((num727 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num727 | 0x400000)) : ((!(num725 < num724)) ? num724 : num725))))));
				}
				else
				{
					num728 = 0f;
				}
				float num729 = 0f;
				float num730 = num728;
				uint num731 = (uint)global::System.BitConverter.SingleToInt32Bits(num730);
				uint num732 = (uint)global::System.BitConverter.SingleToInt32Bits(num729);
				float num733 = num689 - num700 * (num711 * (num722 + ((num730 == num729) ? global::System.BitConverter.Int32BitsToSingle((int)(num731 & num732)) : (((num731 & 0x7FFFFFFF) > 2139095040 && (num731 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num731 | 0x400000)) : (((num732 & 0x7FFFFFFF) > 2139095040 && (num732 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num732 | 0x400000)) : (((num731 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num731 | 0x400000)) : (((num732 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num732 | 0x400000)) : ((!(num730 > num729)) ? num729 : num730))))))));
				float num739;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num734 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num735 = 1f;
					float num736 = num734;
					uint num737 = (uint)global::System.BitConverter.SingleToInt32Bits(num736);
					uint num738 = (uint)global::System.BitConverter.SingleToInt32Bits(num735);
					num739 = ((num736 == num735) ? global::System.BitConverter.Int32BitsToSingle((int)(num737 | num738)) : (((num737 & 0x7FFFFFFF) > 2139095040 && (num737 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num737 | 0x400000)) : (((num738 & 0x7FFFFFFF) > 2139095040 && (num738 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num738 | 0x400000)) : (((num737 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num737 | 0x400000)) : (((num738 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num738 | 0x400000)) : ((!(num736 < num735)) ? num735 : num736))))));
				}
				else
				{
					num739 = 0f;
				}
				float num740 = 0f;
				float num741 = num739;
				uint num742 = (uint)global::System.BitConverter.SingleToInt32Bits(num741);
				uint num743 = (uint)global::System.BitConverter.SingleToInt32Bits(num740);
				float num744 = ((num741 == num740) ? global::System.BitConverter.Int32BitsToSingle((int)(num742 & num743)) : (((num742 & 0x7FFFFFFF) > 2139095040 && (num742 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num742 | 0x400000)) : (((num743 & 0x7FFFFFFF) > 2139095040 && (num743 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num743 | 0x400000)) : (((num742 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num742 | 0x400000)) : (((num743 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num743 | 0x400000)) : ((!(num741 > num740)) ? num740 : num741))))));
				float num750;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num745 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num746 = 1f;
					float num747 = num745;
					uint num748 = (uint)global::System.BitConverter.SingleToInt32Bits(num747);
					uint num749 = (uint)global::System.BitConverter.SingleToInt32Bits(num746);
					num750 = ((num747 == num746) ? global::System.BitConverter.Int32BitsToSingle((int)(num748 | num749)) : (((num748 & 0x7FFFFFFF) > 2139095040 && (num748 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num748 | 0x400000)) : (((num749 & 0x7FFFFFFF) > 2139095040 && (num749 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num749 | 0x400000)) : (((num748 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num748 | 0x400000)) : (((num749 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num749 | 0x400000)) : ((!(num747 < num746)) ? num746 : num747))))));
				}
				else
				{
					num750 = 0f;
				}
				float num751 = 0f;
				float num752 = num750;
				uint num753 = (uint)global::System.BitConverter.SingleToInt32Bits(num752);
				uint num754 = (uint)global::System.BitConverter.SingleToInt32Bits(num751);
				float num755 = num744 * (((num752 == num751) ? global::System.BitConverter.Int32BitsToSingle((int)(num753 & num754)) : (((num753 & 0x7FFFFFFF) > 2139095040 && (num753 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num753 | 0x400000)) : (((num754 & 0x7FFFFFFF) > 2139095040 && (num754 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num754 | 0x400000)) : (((num753 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num753 | 0x400000)) : (((num754 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num754 | 0x400000)) : ((!(num752 > num751)) ? num751 : num752)))))) * 3f);
				float num761;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num756 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num757 = 1f;
					float num758 = num756;
					uint num759 = (uint)global::System.BitConverter.SingleToInt32Bits(num758);
					uint num760 = (uint)global::System.BitConverter.SingleToInt32Bits(num757);
					num761 = ((num758 == num757) ? global::System.BitConverter.Int32BitsToSingle((int)(num759 | num760)) : (((num759 & 0x7FFFFFFF) > 2139095040 && (num759 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num759 | 0x400000)) : (((num760 & 0x7FFFFFFF) > 2139095040 && (num760 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num760 | 0x400000)) : (((num759 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num759 | 0x400000)) : (((num760 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num760 | 0x400000)) : ((!(num758 < num757)) ? num757 : num758))))));
				}
				else
				{
					num761 = 0f;
				}
				float num762 = 0f;
				float num763 = num761;
				uint num764 = (uint)global::System.BitConverter.SingleToInt32Bits(num763);
				uint num765 = (uint)global::System.BitConverter.SingleToInt32Bits(num762);
				float num766 = ((num763 == num762) ? global::System.BitConverter.Int32BitsToSingle((int)(num764 & num765)) : (((num764 & 0x7FFFFFFF) > 2139095040 && (num764 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num764 | 0x400000)) : (((num765 & 0x7FFFFFFF) > 2139095040 && (num765 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num765 | 0x400000)) : (((num764 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num764 | 0x400000)) : (((num765 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num765 | 0x400000)) : ((!(num763 > num762)) ? num762 : num763))))));
				float num772;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num767 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num768 = 1f;
					float num769 = num767;
					uint num770 = (uint)global::System.BitConverter.SingleToInt32Bits(num769);
					uint num771 = (uint)global::System.BitConverter.SingleToInt32Bits(num768);
					num772 = ((num769 == num768) ? global::System.BitConverter.Int32BitsToSingle((int)(num770 | num771)) : (((num770 & 0x7FFFFFFF) > 2139095040 && (num770 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num770 | 0x400000)) : (((num771 & 0x7FFFFFFF) > 2139095040 && (num771 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num771 | 0x400000)) : (((num770 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num770 | 0x400000)) : (((num771 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num771 | 0x400000)) : ((!(num769 < num768)) ? num768 : num769))))));
				}
				else
				{
					num772 = 0f;
				}
				float num773 = 0f;
				float num774 = num772;
				uint num775 = (uint)global::System.BitConverter.SingleToInt32Bits(num774);
				uint num776 = (uint)global::System.BitConverter.SingleToInt32Bits(num773);
				float num777 = ((num774 == num773) ? global::System.BitConverter.Int32BitsToSingle((int)(num775 & num776)) : (((num775 & 0x7FFFFFFF) > 2139095040 && (num775 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num775 | 0x400000)) : (((num776 & 0x7FFFFFFF) > 2139095040 && (num776 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num776 | 0x400000)) : (((num775 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num775 | 0x400000)) : (((num776 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num776 | 0x400000)) : ((!(num774 > num773)) ? num773 : num774))))));
				float num783;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num778 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num779 = 1f;
					float num780 = num778;
					uint num781 = (uint)global::System.BitConverter.SingleToInt32Bits(num780);
					uint num782 = (uint)global::System.BitConverter.SingleToInt32Bits(num779);
					num783 = ((num780 == num779) ? global::System.BitConverter.Int32BitsToSingle((int)(num781 | num782)) : (((num781 & 0x7FFFFFFF) > 2139095040 && (num781 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num781 | 0x400000)) : (((num782 & 0x7FFFFFFF) > 2139095040 && (num782 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num782 | 0x400000)) : (((num781 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num781 | 0x400000)) : (((num782 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num782 | 0x400000)) : ((!(num780 < num779)) ? num779 : num780))))));
				}
				else
				{
					num783 = 0f;
				}
				float num784 = 0f;
				float num785 = num783;
				uint num786 = (uint)global::System.BitConverter.SingleToInt32Bits(num785);
				uint num787 = (uint)global::System.BitConverter.SingleToInt32Bits(num784);
				float num788 = ((num785 == num784) ? global::System.BitConverter.Int32BitsToSingle((int)(num786 & num787)) : (((num786 & 0x7FFFFFFF) > 2139095040 && (num786 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num786 | 0x400000)) : (((num787 & 0x7FFFFFFF) > 2139095040 && (num787 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num787 | 0x400000)) : (((num786 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num786 | 0x400000)) : (((num787 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num787 | 0x400000)) : ((!(num785 > num784)) ? num784 : num785))))));
				float num794;
				if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
				{
					float num789 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
					float num790 = 1f;
					float num791 = num789;
					uint num792 = (uint)global::System.BitConverter.SingleToInt32Bits(num791);
					uint num793 = (uint)global::System.BitConverter.SingleToInt32Bits(num790);
					num794 = ((num791 == num790) ? global::System.BitConverter.Int32BitsToSingle((int)(num792 | num793)) : (((num792 & 0x7FFFFFFF) > 2139095040 && (num792 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num792 | 0x400000)) : (((num793 & 0x7FFFFFFF) > 2139095040 && (num793 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num793 | 0x400000)) : (((num792 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num792 | 0x400000)) : (((num793 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num793 | 0x400000)) : ((!(num791 < num790)) ? num790 : num791))))));
				}
				else
				{
					num794 = 0f;
				}
				float num795 = 0f;
				float num796 = num794;
				uint num797 = (uint)global::System.BitConverter.SingleToInt32Bits(num796);
				uint num798 = (uint)global::System.BitConverter.SingleToInt32Bits(num795);
				float num799 = num733 + (1f - (num755 - num766 * (num777 * (num788 + ((num796 == num795) ? global::System.BitConverter.Int32BitsToSingle((int)(num797 & num798)) : (((num797 & 0x7FFFFFFF) > 2139095040 && (num797 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num797 | 0x400000)) : (((num798 & 0x7FFFFFFF) > 2139095040 && (num798 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num798 | 0x400000)) : (((num797 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num797 | 0x400000)) : (((num798 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num798 | 0x400000)) : ((!(num796 > num795)) ? num795 : num796)))))))))) * 0f;
				float num800 = 1f;
				float num801 = num799;
				uint num802 = (uint)global::System.BitConverter.SingleToInt32Bits(num801);
				uint num803 = (uint)global::System.BitConverter.SingleToInt32Bits(num800);
				num804 = ((num801 == num800) ? global::System.BitConverter.Int32BitsToSingle((int)(num802 | num803)) : (((num802 & 0x7FFFFFFF) > 2139095040 && (num802 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num802 | 0x400000)) : (((num803 & 0x7FFFFFFF) > 2139095040 && (num803 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num803 | 0x400000)) : (((num802 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num802 | 0x400000)) : (((num803 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num803 | 0x400000)) : ((!(num801 < num800)) ? num800 : num801))))));
			}
			else
			{
				num804 = 0f;
			}
			position.z = z + num804 * (vector.z - z);
			transform.position = position;
			global::UnityEngine.Quaternion lastAppliedRotation = _lastAppliedRotation;
			float num810;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num805 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num806 = 1f;
				float num807 = num805;
				uint num808 = (uint)global::System.BitConverter.SingleToInt32Bits(num807);
				uint num809 = (uint)global::System.BitConverter.SingleToInt32Bits(num806);
				num810 = ((num807 == num806) ? global::System.BitConverter.Int32BitsToSingle((int)(num808 | num809)) : (((num808 & 0x7FFFFFFF) > 2139095040 && (num808 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num808 | 0x400000)) : (((num809 & 0x7FFFFFFF) > 2139095040 && (num809 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num809 | 0x400000)) : (((num808 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num808 | 0x400000)) : (((num809 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num809 | 0x400000)) : ((!(num807 < num806)) ? num806 : num807))))));
			}
			else
			{
				num810 = 0f;
			}
			float num811 = 0f;
			float num812 = num810;
			uint num813 = (uint)global::System.BitConverter.SingleToInt32Bits(num812);
			uint num814 = (uint)global::System.BitConverter.SingleToInt32Bits(num811);
			float num815 = ((num812 == num811) ? global::System.BitConverter.Int32BitsToSingle((int)(num813 & num814)) : (((num813 & 0x7FFFFFFF) > 2139095040 && (num813 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num813 | 0x400000)) : (((num814 & 0x7FFFFFFF) > 2139095040 && (num814 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num814 | 0x400000)) : (((num813 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num813 | 0x400000)) : (((num814 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num814 | 0x400000)) : ((!(num812 > num811)) ? num811 : num812))))));
			float num821;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num816 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num817 = 1f;
				float num818 = num816;
				uint num819 = (uint)global::System.BitConverter.SingleToInt32Bits(num818);
				uint num820 = (uint)global::System.BitConverter.SingleToInt32Bits(num817);
				num821 = ((num818 == num817) ? global::System.BitConverter.Int32BitsToSingle((int)(num819 | num820)) : (((num819 & 0x7FFFFFFF) > 2139095040 && (num819 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num819 | 0x400000)) : (((num820 & 0x7FFFFFFF) > 2139095040 && (num820 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num820 | 0x400000)) : (((num819 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num819 | 0x400000)) : (((num820 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num820 | 0x400000)) : ((!(num818 < num817)) ? num817 : num818))))));
			}
			else
			{
				num821 = 0f;
			}
			float num822 = 0f;
			float num823 = num821;
			uint num824 = (uint)global::System.BitConverter.SingleToInt32Bits(num823);
			uint num825 = (uint)global::System.BitConverter.SingleToInt32Bits(num822);
			float num826 = num815 * (((num823 == num822) ? global::System.BitConverter.Int32BitsToSingle((int)(num824 & num825)) : (((num824 & 0x7FFFFFFF) > 2139095040 && (num824 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num824 | 0x400000)) : (((num825 & 0x7FFFFFFF) > 2139095040 && (num825 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num825 | 0x400000)) : (((num824 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num824 | 0x400000)) : (((num825 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num825 | 0x400000)) : ((!(num823 > num822)) ? num822 : num823)))))) * 3f);
			float num832;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num827 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num828 = 1f;
				float num829 = num827;
				uint num830 = (uint)global::System.BitConverter.SingleToInt32Bits(num829);
				uint num831 = (uint)global::System.BitConverter.SingleToInt32Bits(num828);
				num832 = ((num829 == num828) ? global::System.BitConverter.Int32BitsToSingle((int)(num830 | num831)) : (((num830 & 0x7FFFFFFF) > 2139095040 && (num830 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num830 | 0x400000)) : (((num831 & 0x7FFFFFFF) > 2139095040 && (num831 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num831 | 0x400000)) : (((num830 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num830 | 0x400000)) : (((num831 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num831 | 0x400000)) : ((!(num829 < num828)) ? num828 : num829))))));
			}
			else
			{
				num832 = 0f;
			}
			float num833 = 0f;
			float num834 = num832;
			uint num835 = (uint)global::System.BitConverter.SingleToInt32Bits(num834);
			uint num836 = (uint)global::System.BitConverter.SingleToInt32Bits(num833);
			float num837 = ((num834 == num833) ? global::System.BitConverter.Int32BitsToSingle((int)(num835 & num836)) : (((num835 & 0x7FFFFFFF) > 2139095040 && (num835 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num835 | 0x400000)) : (((num836 & 0x7FFFFFFF) > 2139095040 && (num836 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num836 | 0x400000)) : (((num835 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num835 | 0x400000)) : (((num836 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num836 | 0x400000)) : ((!(num834 > num833)) ? num833 : num834))))));
			float num843;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num838 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num839 = 1f;
				float num840 = num838;
				uint num841 = (uint)global::System.BitConverter.SingleToInt32Bits(num840);
				uint num842 = (uint)global::System.BitConverter.SingleToInt32Bits(num839);
				num843 = ((num840 == num839) ? global::System.BitConverter.Int32BitsToSingle((int)(num841 | num842)) : (((num841 & 0x7FFFFFFF) > 2139095040 && (num841 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num841 | 0x400000)) : (((num842 & 0x7FFFFFFF) > 2139095040 && (num842 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num842 | 0x400000)) : (((num841 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num841 | 0x400000)) : (((num842 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num842 | 0x400000)) : ((!(num840 < num839)) ? num839 : num840))))));
			}
			else
			{
				num843 = 0f;
			}
			float num844 = 0f;
			float num845 = num843;
			uint num846 = (uint)global::System.BitConverter.SingleToInt32Bits(num845);
			uint num847 = (uint)global::System.BitConverter.SingleToInt32Bits(num844);
			float num848 = ((num845 == num844) ? global::System.BitConverter.Int32BitsToSingle((int)(num846 & num847)) : (((num846 & 0x7FFFFFFF) > 2139095040 && (num846 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num846 | 0x400000)) : (((num847 & 0x7FFFFFFF) > 2139095040 && (num847 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num847 | 0x400000)) : (((num846 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num846 | 0x400000)) : (((num847 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num847 | 0x400000)) : ((!(num845 > num844)) ? num844 : num845))))));
			float num854;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num849 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num850 = 1f;
				float num851 = num849;
				uint num852 = (uint)global::System.BitConverter.SingleToInt32Bits(num851);
				uint num853 = (uint)global::System.BitConverter.SingleToInt32Bits(num850);
				num854 = ((num851 == num850) ? global::System.BitConverter.Int32BitsToSingle((int)(num852 | num853)) : (((num852 & 0x7FFFFFFF) > 2139095040 && (num852 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num852 | 0x400000)) : (((num853 & 0x7FFFFFFF) > 2139095040 && (num853 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num853 | 0x400000)) : (((num852 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num852 | 0x400000)) : (((num853 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num853 | 0x400000)) : ((!(num851 < num850)) ? num850 : num851))))));
			}
			else
			{
				num854 = 0f;
			}
			float num855 = 0f;
			float num856 = num854;
			uint num857 = (uint)global::System.BitConverter.SingleToInt32Bits(num856);
			uint num858 = (uint)global::System.BitConverter.SingleToInt32Bits(num855);
			float num859 = ((num856 == num855) ? global::System.BitConverter.Int32BitsToSingle((int)(num857 & num858)) : (((num857 & 0x7FFFFFFF) > 2139095040 && (num857 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num857 | 0x400000)) : (((num858 & 0x7FFFFFFF) > 2139095040 && (num858 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num858 | 0x400000)) : (((num857 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num857 | 0x400000)) : (((num858 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num858 | 0x400000)) : ((!(num856 > num855)) ? num855 : num856))))));
			float num865;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num860 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num861 = 1f;
				float num862 = num860;
				uint num863 = (uint)global::System.BitConverter.SingleToInt32Bits(num862);
				uint num864 = (uint)global::System.BitConverter.SingleToInt32Bits(num861);
				num865 = ((num862 == num861) ? global::System.BitConverter.Int32BitsToSingle((int)(num863 | num864)) : (((num863 & 0x7FFFFFFF) > 2139095040 && (num863 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num863 | 0x400000)) : (((num864 & 0x7FFFFFFF) > 2139095040 && (num864 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num864 | 0x400000)) : (((num863 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num863 | 0x400000)) : (((num864 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num864 | 0x400000)) : ((!(num862 < num861)) ? num861 : num862))))));
			}
			else
			{
				num865 = 0f;
			}
			float num866 = 0f;
			float num867 = num865;
			uint num868 = (uint)global::System.BitConverter.SingleToInt32Bits(num867);
			uint num869 = (uint)global::System.BitConverter.SingleToInt32Bits(num866);
			float num870 = num826 - num837 * (num848 * (num859 + ((num867 == num866) ? global::System.BitConverter.Int32BitsToSingle((int)(num868 & num869)) : (((num868 & 0x7FFFFFFF) > 2139095040 && (num868 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num868 | 0x400000)) : (((num869 & 0x7FFFFFFF) > 2139095040 && (num869 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num869 | 0x400000)) : (((num868 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num868 | 0x400000)) : (((num869 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num869 | 0x400000)) : ((!(num867 > num866)) ? num866 : num867))))))));
			float num876;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num871 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num872 = 1f;
				float num873 = num871;
				uint num874 = (uint)global::System.BitConverter.SingleToInt32Bits(num873);
				uint num875 = (uint)global::System.BitConverter.SingleToInt32Bits(num872);
				num876 = ((num873 == num872) ? global::System.BitConverter.Int32BitsToSingle((int)(num874 | num875)) : (((num874 & 0x7FFFFFFF) > 2139095040 && (num874 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num874 | 0x400000)) : (((num875 & 0x7FFFFFFF) > 2139095040 && (num875 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num875 | 0x400000)) : (((num874 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num874 | 0x400000)) : (((num875 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num875 | 0x400000)) : ((!(num873 < num872)) ? num872 : num873))))));
			}
			else
			{
				num876 = 0f;
			}
			float num877 = 0f;
			float num878 = num876;
			uint num879 = (uint)global::System.BitConverter.SingleToInt32Bits(num878);
			uint num880 = (uint)global::System.BitConverter.SingleToInt32Bits(num877);
			float num881 = ((num878 == num877) ? global::System.BitConverter.Int32BitsToSingle((int)(num879 & num880)) : (((num879 & 0x7FFFFFFF) > 2139095040 && (num879 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num879 | 0x400000)) : (((num880 & 0x7FFFFFFF) > 2139095040 && (num880 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num880 | 0x400000)) : (((num879 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num879 | 0x400000)) : (((num880 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num880 | 0x400000)) : ((!(num878 > num877)) ? num877 : num878))))));
			float num887;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num882 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num883 = 1f;
				float num884 = num882;
				uint num885 = (uint)global::System.BitConverter.SingleToInt32Bits(num884);
				uint num886 = (uint)global::System.BitConverter.SingleToInt32Bits(num883);
				num887 = ((num884 == num883) ? global::System.BitConverter.Int32BitsToSingle((int)(num885 | num886)) : (((num885 & 0x7FFFFFFF) > 2139095040 && (num885 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num885 | 0x400000)) : (((num886 & 0x7FFFFFFF) > 2139095040 && (num886 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num886 | 0x400000)) : (((num885 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num885 | 0x400000)) : (((num886 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num886 | 0x400000)) : ((!(num884 < num883)) ? num883 : num884))))));
			}
			else
			{
				num887 = 0f;
			}
			float num888 = 0f;
			float num889 = num887;
			uint num890 = (uint)global::System.BitConverter.SingleToInt32Bits(num889);
			uint num891 = (uint)global::System.BitConverter.SingleToInt32Bits(num888);
			float num892 = num881 * (((num889 == num888) ? global::System.BitConverter.Int32BitsToSingle((int)(num890 & num891)) : (((num890 & 0x7FFFFFFF) > 2139095040 && (num890 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num890 | 0x400000)) : (((num891 & 0x7FFFFFFF) > 2139095040 && (num891 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num891 | 0x400000)) : (((num890 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num890 | 0x400000)) : (((num891 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num891 | 0x400000)) : ((!(num889 > num888)) ? num888 : num889)))))) * 3f);
			float num898;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num893 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num894 = 1f;
				float num895 = num893;
				uint num896 = (uint)global::System.BitConverter.SingleToInt32Bits(num895);
				uint num897 = (uint)global::System.BitConverter.SingleToInt32Bits(num894);
				num898 = ((num895 == num894) ? global::System.BitConverter.Int32BitsToSingle((int)(num896 | num897)) : (((num896 & 0x7FFFFFFF) > 2139095040 && (num896 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num896 | 0x400000)) : (((num897 & 0x7FFFFFFF) > 2139095040 && (num897 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num897 | 0x400000)) : (((num896 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num896 | 0x400000)) : (((num897 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num897 | 0x400000)) : ((!(num895 < num894)) ? num894 : num895))))));
			}
			else
			{
				num898 = 0f;
			}
			float num899 = 0f;
			float num900 = num898;
			uint num901 = (uint)global::System.BitConverter.SingleToInt32Bits(num900);
			uint num902 = (uint)global::System.BitConverter.SingleToInt32Bits(num899);
			float num903 = ((num900 == num899) ? global::System.BitConverter.Int32BitsToSingle((int)(num901 & num902)) : (((num901 & 0x7FFFFFFF) > 2139095040 && (num901 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num901 | 0x400000)) : (((num902 & 0x7FFFFFFF) > 2139095040 && (num902 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num902 | 0x400000)) : (((num901 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num901 | 0x400000)) : (((num902 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num902 | 0x400000)) : ((!(num900 > num899)) ? num899 : num900))))));
			float num909;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num904 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num905 = 1f;
				float num906 = num904;
				uint num907 = (uint)global::System.BitConverter.SingleToInt32Bits(num906);
				uint num908 = (uint)global::System.BitConverter.SingleToInt32Bits(num905);
				num909 = ((num906 == num905) ? global::System.BitConverter.Int32BitsToSingle((int)(num907 | num908)) : (((num907 & 0x7FFFFFFF) > 2139095040 && (num907 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num907 | 0x400000)) : (((num908 & 0x7FFFFFFF) > 2139095040 && (num908 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num908 | 0x400000)) : (((num907 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num907 | 0x400000)) : (((num908 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num908 | 0x400000)) : ((!(num906 < num905)) ? num905 : num906))))));
			}
			else
			{
				num909 = 0f;
			}
			float num910 = 0f;
			float num911 = num909;
			uint num912 = (uint)global::System.BitConverter.SingleToInt32Bits(num911);
			uint num913 = (uint)global::System.BitConverter.SingleToInt32Bits(num910);
			float num914 = ((num911 == num910) ? global::System.BitConverter.Int32BitsToSingle((int)(num912 & num913)) : (((num912 & 0x7FFFFFFF) > 2139095040 && (num912 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num912 | 0x400000)) : (((num913 & 0x7FFFFFFF) > 2139095040 && (num913 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num913 | 0x400000)) : (((num912 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num912 | 0x400000)) : (((num913 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num913 | 0x400000)) : ((!(num911 > num910)) ? num910 : num911))))));
			float num920;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num915 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num916 = 1f;
				float num917 = num915;
				uint num918 = (uint)global::System.BitConverter.SingleToInt32Bits(num917);
				uint num919 = (uint)global::System.BitConverter.SingleToInt32Bits(num916);
				num920 = ((num917 == num916) ? global::System.BitConverter.Int32BitsToSingle((int)(num918 | num919)) : (((num918 & 0x7FFFFFFF) > 2139095040 && (num918 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num918 | 0x400000)) : (((num919 & 0x7FFFFFFF) > 2139095040 && (num919 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num919 | 0x400000)) : (((num918 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num918 | 0x400000)) : (((num919 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num919 | 0x400000)) : ((!(num917 < num916)) ? num916 : num917))))));
			}
			else
			{
				num920 = 0f;
			}
			float num921 = 0f;
			float num922 = num920;
			uint num923 = (uint)global::System.BitConverter.SingleToInt32Bits(num922);
			uint num924 = (uint)global::System.BitConverter.SingleToInt32Bits(num921);
			float num925 = ((num922 == num921) ? global::System.BitConverter.Int32BitsToSingle((int)(num923 & num924)) : (((num923 & 0x7FFFFFFF) > 2139095040 && (num923 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num923 | 0x400000)) : (((num924 & 0x7FFFFFFF) > 2139095040 && (num924 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num924 | 0x400000)) : (((num923 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num923 | 0x400000)) : (((num924 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num924 | 0x400000)) : ((!(num922 > num921)) ? num921 : num922))))));
			float num931;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num926 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num927 = 1f;
				float num928 = num926;
				uint num929 = (uint)global::System.BitConverter.SingleToInt32Bits(num928);
				uint num930 = (uint)global::System.BitConverter.SingleToInt32Bits(num927);
				num931 = ((num928 == num927) ? global::System.BitConverter.Int32BitsToSingle((int)(num929 | num930)) : (((num929 & 0x7FFFFFFF) > 2139095040 && (num929 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num929 | 0x400000)) : (((num930 & 0x7FFFFFFF) > 2139095040 && (num930 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num930 | 0x400000)) : (((num929 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num929 | 0x400000)) : (((num930 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num930 | 0x400000)) : ((!(num928 < num927)) ? num927 : num928))))));
			}
			else
			{
				num931 = 0f;
			}
			float num932 = 0f;
			float num933 = num931;
			uint num934 = (uint)global::System.BitConverter.SingleToInt32Bits(num933);
			uint num935 = (uint)global::System.BitConverter.SingleToInt32Bits(num932);
			transform.rotation = global::UnityEngine.Quaternion.Slerp(lastAppliedRotation, b, num870 + (1f - (num892 - num903 * (num914 * (num925 + ((num933 == num932) ? global::System.BitConverter.Int32BitsToSingle((int)(num934 & num935)) : (((num934 & 0x7FFFFFFF) > 2139095040 && (num934 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num934 | 0x400000)) : (((num935 & 0x7FFFFFFF) > 2139095040 && (num935 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num935 | 0x400000)) : (((num934 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num934 | 0x400000)) : (((num935 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num935 | 0x400000)) : ((!(num933 > num932)) ? num932 : num933)))))))))) * 0f);
			float num941;
			if (!((realtimeSinceStartup - returnBlendStartTime) / 0.3f < 0f))
			{
				float num936 = (realtimeSinceStartup - returnBlendStartTime) / 0.3f;
				float num937 = 1f;
				float num938 = num936;
				uint num939 = (uint)global::System.BitConverter.SingleToInt32Bits(num938);
				uint num940 = (uint)global::System.BitConverter.SingleToInt32Bits(num937);
				num941 = ((num938 == num937) ? global::System.BitConverter.Int32BitsToSingle((int)(num939 | num940)) : (((num939 & 0x7FFFFFFF) > 2139095040 && (num939 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num939 | 0x400000)) : (((num940 & 0x7FFFFFFF) > 2139095040 && (num940 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num940 | 0x400000)) : (((num939 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num939 | 0x400000)) : (((num940 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num940 | 0x400000)) : ((!(num938 < num937)) ? num937 : num938))))));
			}
			else
			{
				num941 = 0f;
			}
			if (num941 >= 1f)
			{
				_owner.ChangeState(CameraStateType.Normal);
			}
		}

		private global::UnityEngine.Vector3 GetAnchorPosition()
		{
			FieldCameraModel model = _owner.Model;
			float x = model.LookAt.x;
			float y = model.LookAt.y;
			float x2 = model.Offset.x;
			float y2 = model.Offset.y;
			float z = model.LookAt.z;
			float z2 = model.Offset.z;
			return new global::UnityEngine.Vector3
			{
				x = x + x2,
				y = y + y2,
				z = z + z2
			};
		}

		private static float GetYaw(global::UnityEngine.Vector3 toCamera)
		{
			return global::ReSekai.Decompiler.NativeImports.atan2f(toCamera.x, toCamera.z) * 57.29578f;
		}

		public override void ResetCameraSetting()
		{
		}

		public override void OnDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnDuoDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnPinch(float distance)
		{
		}
	}
}
