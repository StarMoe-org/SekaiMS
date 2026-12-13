using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using ReSekai.Decompiler;
using Sekai.FSM;
using Sekai.Mysekai.Event;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SomeCharacterTalkCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private global::System.Collections.Generic.List<global::UnityEngine.Transform> _targetGameObjects;

		private readonly FieldCameraModel _model;

		private float _minPitchAtMaxZoom;

		private global::UnityEngine.Vector3 _targetPos;

		public static float DistanceValue = 3.7f;

		private bool _isCompletedZoom;

		public static float CameraOffsetAngle = 37f;

		public static float CameraOffsetPitch = 16f;

		public static float MinPitchValue = 15f;

		public static float MaxPitchValue = 80f;

		private float _ditherRange = 45f;

		public SomeCharacterTalkCameraState(FieldCamera camera)
			: base(camera)
		{
			_model = new FieldCameraModel(camera.Model);
			_model.MinPitch = MinPitchValue;
			_model.MaxPitch = MaxPitchValue;
		}

		public void OnEnter()
		{
			FieldCamera owner = _owner;
			owner.SetLock(isLock: false);
			FieldCameraModel model = _model;
			FieldCameraModel model2 = owner.Model;
			if (model2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			float minDistance = model.MinDistance;
			float maxDistance = model.MaxDistance;
			model2.MinDistance = minDistance;
			model2.MaxDistance = maxDistance;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ShowTalkCameraPosition, OnShowTalkCamera);
		}

		private void OnShowTalkCamera(MysekaiEventDataBase mysekaiEventDataBase)
		{
			global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData changeTalkCameraPositionEventData;
			if (mysekaiEventDataBase != null)
			{
				changeTalkCameraPositionEventData = mysekaiEventDataBase as global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData;
				if (mysekaiEventDataBase is global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData)
				{
					global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData changeTalkCameraPositionEventData2 = mysekaiEventDataBase as global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData;
				}
			}
			else
			{
				changeTalkCameraPositionEventData = null;
			}
			global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData changeTalkCameraPositionEventData3 = changeTalkCameraPositionEventData;
			if (changeTalkCameraPositionEventData3 != null)
			{
				_targetGameObjects = changeTalkCameraPositionEventData3.TargetGameObjects.ToList();
				global::UnityEngine.Vector3 targetPos = CalcCenterPos(changeTalkCameraPositionEventData.TargetGameObjects.Where((global::UnityEngine.Transform obj) => obj != changeTalkCameraPositionEventData.PlayerTransform).ToArray());
				FieldCamera owner = _owner;
				_targetPos = targetPos;
				global::System.Collections.Generic.List<global::UnityEngine.Transform> targetGameObjects = _targetGameObjects;
				owner.Model.LookAt = targetGameObjects[0].transform.position;
				float startCameraAngle = GetStartCameraAngle(_targetGameObjects);
				global::UnityEngine.Vector3 targetPos2 = _targetPos;
				float fOV = _model.FOV;
				float cameraOffsetPitch = CameraOffsetPitch;
				DoTweenCameraSetting(distance: DistanceValue, onCompleted: () =>
				{
					_isCompletedZoom = true;
				}, to: targetPos2, toRotate: new global::UnityEngine.Vector2
				{
					x = cameraOffsetPitch,
					y = startCameraAngle
				}, toFov: fOV, duration: 1f);
			}
		}

		private float GetStartCameraAngle(global::System.Collections.Generic.List<global::UnityEngine.Transform> targetGameObjects)
		{
			global::UnityEngine.Vector3 position = targetGameObjects[1].transform.position;
			global::UnityEngine.Vector3 position2 = targetGameObjects[0].transform.position;
			global::UnityEngine.Vector3 position3 = _owner.ViewCamera.transform.position;
			global::UnityEngine.Vector3 position4 = targetGameObjects[0].position;
			float num;
			if ((float)global::System.Math.Sqrt(((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) * ((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + 0f))) < 1E-15f)
			{
				num = 0f;
			}
			else
			{
				float num7;
				if (!(((position.z - position2.z) * (position3.z - position4.z) + ((position.x - position2.x) * (position3.x - position4.x) + 0f)) / (float)global::System.Math.Sqrt(((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) * ((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + 0f))) < -1f))
				{
					float num2 = ((position.z - position2.z) * (position3.z - position4.z) + ((position.x - position2.x) * (position3.x - position4.x) + 0f)) / (float)global::System.Math.Sqrt(((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) * ((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + 0f)));
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = -1f;
				}
				num = (float)global::ReSekai.Decompiler.NativeImports.acos(num7) * 57.29578f;
			}
			float yaw = _owner.Model.Yaw;
			float cameraOffsetAngle = CameraOffsetAngle;
			return yaw + -180f - ((!((position.z - position2.z) * (position3.x - position4.x) - (position.x - position2.x) * (position3.z - position4.z) < 0f)) ? num : (-num)) + ((!(((!((position.z - position2.z) * (position3.x - position4.x) - (position.x - position2.x) * (position3.z - position4.z) < 0f)) ? num : (-num)) > 0f)) ? (-cameraOffsetAngle) : cameraOffsetAngle) + 180f;
		}

		private void SetPlayerDitherValue()
		{
			FieldCameraModel model = _owner.Model;
			PlayerAvatarPresenter player;
			float num;
			if (model.Distance - model.MinDistance > 1f)
			{
				player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				num = 1f;
			}
			else
			{
				global::UnityEngine.Transform transform = _targetGameObjects[0];
				global::UnityEngine.Transform[] array = _targetGameObjects.Skip(1).ToArray();
				if (array.Any(global::CP.GameObjectUtility.IsNull))
				{
					return;
				}
				if (array.Length >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					num = 1f;
					while (true)
					{
						global::UnityEngine.Vector3 position = transform.position;
						global::UnityEngine.Vector3 position2 = array[(nint)num2].position;
						global::UnityEngine.Vector3 position3 = _owner.ViewCamera.transform.position;
						global::UnityEngine.Vector3 position4 = array[(nint)num2].position;
						float num4;
						if ((float)global::System.Math.Sqrt(((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) * ((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + 0f))) < 1E-15f)
						{
							num4 = 0f;
						}
						else
						{
							float num10;
							if (!(((position.z - position2.z) * (position3.z - position4.z) + ((position.x - position2.x) * (position3.x - position4.x) + 0f)) / (float)global::System.Math.Sqrt(((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) * ((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + 0f))) < -1f))
							{
								float num5 = ((position.z - position2.z) * (position3.z - position4.z) + ((position.x - position2.x) * (position3.x - position4.x) + 0f)) / (float)global::System.Math.Sqrt(((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + 0f)) * ((position3.z - position4.z) * (position3.z - position4.z) + ((position3.x - position4.x) * (position3.x - position4.x) + 0f)));
								float num6 = 1f;
								float num7 = num5;
								uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
								uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
								num10 = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7))))));
							}
							else
							{
								num10 = -1f;
							}
							num4 = (float)global::ReSekai.Decompiler.NativeImports.acos(num10) * 57.29578f;
						}
						float ditherRange = _ditherRange;
						if ((((!((position.z - position2.z) * (position3.x - position4.x) - (position.x - position2.x) * (position3.z - position4.z) < 0f)) ? num4 : (-num4)) >= -180f && ((!((position.z - position2.z) * (position3.x - position4.x) - (position.x - position2.x) * (position3.z - position4.z) < 0f)) ? num4 : (-num4)) < ditherRange + -180f) || (((!((position.z - position2.z) * (position3.x - position4.x) - (position.x - position2.x) * (position3.z - position4.z) < 0f)) ? num4 : (-num4)) <= 180f && ((!((position.z - position2.z) * (position3.x - position4.x) - (position.x - position2.x) * (position3.z - position4.z) < 0f)) ? num4 : (-num4)) > 180f - ditherRange))
						{
							float ditherRange2 = _ditherRange;
							double num11 = global::System.Math.Pow(1f - (ditherRange2 - (180f - global::System.Math.Abs(num4))) / ditherRange2, 5.0);
							num = ((!(num < 1f - (float)(1.0 - num11))) ? (1f - (float)(1.0 - num11)) : num);
						}
						if (num3 + 1 >= array.Length)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
				}
				else
				{
					num = 1f;
				}
				player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				if (!(num < 1f))
				{
					num = 1f;
				}
			}
			player.SetDitherValue(num);
		}

		private global::UnityEngine.Vector3 CalcCenterPos(global::UnityEngine.Transform[] targets)
		{
			int num = targets.Length;
			float num2 = global::UnityEngine.Vector3.zero.y;
			float num3 = global::UnityEngine.Vector3.zero.z;
			float num4 = global::UnityEngine.Vector3.zero.x;
			if (num >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				global::UnityEngine.Vector3 position;
				while (true)
				{
					position = targets[(nint)num5].position;
					num = targets.Length;
					if (num6 + 1 >= num)
					{
						break;
					}
					ulong num7 = (uint)(num6 + 1);
					int num8 = num6 + 1;
					float num9 = num4 + position.x;
					float num10 = num2 + position.y;
					num3 += position.z;
					num2 = num10;
					num4 = num9;
					num6 = num8;
					num5 = (long)num7;
				}
				float num11 = num4 + position.x;
				float num12 = num2 + position.y;
				num3 += position.z;
				num2 = num12;
				num4 = num11;
				return new global::UnityEngine.Vector3
				{
					x = num4 / (float)num,
					y = num2 / (float)num,
					z = num3 / (float)num
				};
			}
			return new global::UnityEngine.Vector3
			{
				x = num4 / (float)num,
				y = num2 / (float)num,
				z = num3 / (float)num
			};
		}

		public void OnExit()
		{
			FieldCameraModel model = _owner.Model;
			FieldCameraModel model2 = _model;
			if (model2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			model2.LookAt = model.LookAt;
			FieldCameraModel model3 = _owner.Model;
			_model.Distance = model3.Distance;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.SetDitherValue(1f);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.ShowTalkCameraPosition, OnShowTalkCamera);
		}

		public void OnUpdate()
		{
			float x = _targetPos.x;
			float y = _targetPos.y;
			float z = _targetPos.z;
			float x2 = global::UnityEngine.Vector3.zero.x;
			float y2 = global::UnityEngine.Vector3.zero.y;
			float z2 = global::UnityEngine.Vector3.zero.z;
			if (!((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)) < 9.9999994E-11f))
			{
				_owner.UpdatePosition();
				global::UnityEngine.Transform transform = _owner.ViewCamera.transform;
				FieldCameraModel model = _owner.Model;
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				float z3 = model.LookAt.z;
				float z4 = model.Offset.z;
				float x3 = model.LookAt.x;
				float y3 = model.LookAt.y;
				float x4 = model.Offset.x;
				float y4 = model.Offset.y;
				transform.LookAt(new global::UnityEngine.Vector3
				{
					x = x3 + x4,
					y = y3 + y4,
					z = z3 + z4
				});
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player != null)
				{
					SetPlayerDitherValue();
				}
			}
		}

		public override void ResetCameraSetting()
		{
		}

		public override void OnDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
			if (_isCompletedZoom)
			{
				_owner.UpdateAngle(delta.x, delta.y);
			}
		}

		public override void OnDuoDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnPinch(float distance)
		{
			if (!_isCompletedZoom)
			{
				return;
			}
			AddDistance(addDistanceRatioConfig * -distance);
			FieldCameraModel model = _owner.Model;
			float minDistance = model.MinDistance;
			float maxDistance = model.MaxDistance;
			float num;
			if (minDistance == maxDistance)
			{
				num = 0f;
			}
			else
			{
				float distance2 = model.Distance;
				if ((distance2 - minDistance) / (maxDistance - minDistance) < 0f)
				{
					num = 0f;
				}
				else
				{
					float num2 = (distance2 - minDistance) / (maxDistance - minDistance);
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
			}
			FieldCameraModel model2 = _model;
			float minPitchAtMaxZoom = _minPitchAtMaxZoom;
			float maxPitch = model.MaxPitch;
			float num7 = num;
			float num8 = 0f;
			float num9 = num7;
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			float maxPitch2;
			if (minPitchAtMaxZoom + ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 > num8)) ? num8 : num9)))))) * (maxPitch - minPitchAtMaxZoom) < maxPitch)
			{
				float num12 = num;
				float num13 = 0f;
				float num14 = num12;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				maxPitch2 = minPitchAtMaxZoom + ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 & num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 > num13)) ? num13 : num14)))))) * (maxPitch - minPitchAtMaxZoom);
			}
			else
			{
				maxPitch2 = maxPitch;
			}
			model2.MaxPitch = maxPitch2;
			float minPitchValue = MinPitchValue;
			float num17 = num;
			float num18 = 0f;
			float num19 = num17;
			uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
			uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
			float minPitch;
			if (!(minPitchValue < minPitchAtMaxZoom + ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 & num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 > num18)) ? num18 : num19)))))) * (maxPitch - minPitchAtMaxZoom)))
			{
				float num22 = num;
				float num23 = 0f;
				float num24 = num22;
				uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
				uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
				minPitch = minPitchAtMaxZoom + ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 & num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 > num23)) ? num23 : num24)))))) * (maxPitch - minPitchAtMaxZoom);
			}
			else
			{
				minPitch = MinPitchValue;
			}
			model2.MinPitch = minPitch;
		}
	}
}
