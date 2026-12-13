using System;
using CP;
using DG.Tweening;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SiteMoveActionCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private enum CameraMode
		{
			Normal,
			Hero
		}

		private enum PlayerRoot
		{
			Step,
			Root,
			Head
		}

		private float _startTime;

		private global::UnityEngine.Vector3 _velocity;

		private CameraMode _mode;

		private float _groundedTweenTime;

		public SiteMoveActionCameraState(FieldCamera camera)
			: base(camera)
		{
		}

		public void OnEnter()
		{
			FieldCameraModel model = _owner.Model;
			model.MinPitch = 0f;
			model.MaxPitch = 360f;
			_groundedTweenTime = 0f;
			global::UnityEngine.GameObject followTarget = GetFollowTarget(PlayerRoot.Root);
			if (!(followTarget == null) && _mode == CameraMode.Normal)
			{
				global::UnityEngine.Vector3 position = followTarget.transform.position;
				global::UnityEngine.Vector3 vector = followTarget.transform.rotation.eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				float fOV = _owner.Model.FOV;
				global::UnityEngine.Vector2 toRotate = new global::UnityEngine.Vector2
				{
					x = 10f
				};
				float y;
				if (!(vector2.y - (float)global::System.Math.Floor(vector2.y / 360f) * 360f < 0f))
				{
					float num = vector2.y - (float)global::System.Math.Floor(vector2.y / 360f) * 360f;
					float num2 = 360f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					y = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					y = 0f;
				}
				toRotate.y = y;
				DoTweenCameraSetting(position, toRotate, fOV, 8f, 0.5f, global::DG.Tweening.Ease.OutQuad);
			}
		}

		public void OnExit()
		{
		}

		public void OnUpdate()
		{
			global::UnityEngine.GameObject followTarget = GetFollowTarget(PlayerRoot.Step);
			global::UnityEngine.GameObject followTarget2 = GetFollowTarget(PlayerRoot.Root);
			global::UnityEngine.GameObject followTarget3 = GetFollowTarget(PlayerRoot.Head);
			string currentAnimationName = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.GetCurrentAnimationName();
			CameraMode mode = _mode;
			bool flag = currentAnimationName == "mov_u000_site_cannon01_s";
			if (mode != CameraMode.Normal)
			{
				if (flag)
				{
					goto IL_05a7;
				}
				FieldCamera owner;
				switch (currentAnimationName)
				{
				case "mov_u000_site_cannon01_l":
					_owner.ViewCamera.transform.position = global::UnityEngine.Vector3.SmoothDamp(_owner.ViewCamera.transform.position, followTarget.transform.position, deltaTime: global::UnityEngine.Time.deltaTime, currentVelocity: ref _velocity, smoothTime: 0.2f, maxSpeed: float.PositiveInfinity);
					owner = _owner;
					goto IL_04fe;
				case "mov_u000_site_cannon01_e":
				case "mov_u000_site_cannon02_e":
				{
					_owner.Model.LookAt = followTarget2.transform.position;
					FieldCameraModel model = _owner.Model;
					model.Pitch = 5f;
					global::UnityEngine.Vector3 vector = followTarget2.transform.rotation.eulerAngles;
					global::UnityEngine.Vector3 vector2 = vector;
					float yaw;
					if (!(vector2.y + -200f - (float)global::System.Math.Floor((vector2.y + -200f) / 360f) * 360f < 0f))
					{
						float num = vector2.y + -200f - (float)global::System.Math.Floor((vector2.y + -200f) / 360f) * 360f;
						float num2 = 360f;
						float num3 = num;
						uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
						uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
						yaw = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
					}
					else
					{
						yaw = 0f;
					}
					model.Yaw = yaw;
					FieldCamera owner2 = _owner;
					owner2.Model.Distance = 5f;
					owner2.UpdatePosition();
					owner = _owner;
					goto IL_04fe;
				}
				case "mov_u000_site_cannon01_s2":
					{
						owner = _owner;
						goto IL_04fe;
					}
					IL_04fe:
					owner.Model.LookAt = followTarget.transform.position;
					break;
				}
			}
			else
			{
				if (flag)
				{
					_owner.Model.LookAt = followTarget2.transform.position;
					_owner.UpdatePosition();
					goto IL_05a7;
				}
				FieldCamera owner3;
				switch (currentAnimationName)
				{
				case "mov_u000_site_cannon01_s2":
				{
					FieldCameraModel model6 = _owner.Model;
					if (followTarget is null)
					{
						throw new global::System.NullReferenceException();
					}
					float x3 = model6.LookAt.x;
					float y3 = model6.LookAt.y;
					float z3 = model6.LookAt.z;
					global::UnityEngine.Vector3 position3 = followTarget.transform.position;
					model6.LookAt = new global::UnityEngine.Vector3
					{
						x = x3 + (position3.x - x3) * 0.9f,
						y = y3 + (position3.y - y3) * 0.9f,
						z = z3 + (position3.z - z3) * 0.9f
					};
					owner3 = _owner;
					FieldCameraModel model7 = owner3.Model;
					float distance4 = model7.Distance;
					model7.Distance = distance4 + (5f - distance4) * 0.03f;
					break;
				}
				case "mov_u000_site_cannon01_l":
				{
					FieldCameraModel model4 = _owner.Model;
					if (followTarget is null)
					{
						throw new global::System.NullReferenceException();
					}
					float x2 = model4.LookAt.x;
					float y2 = model4.LookAt.y;
					float z2 = model4.LookAt.z;
					global::UnityEngine.Vector3 position2 = followTarget.transform.position;
					model4.LookAt = new global::UnityEngine.Vector3
					{
						x = x2 + (position2.x - x2) * 0.9f,
						y = y2 + (position2.y - y2) * 0.9f,
						z = z2 + (position2.z - z2) * 0.9f
					};
					owner3 = _owner;
					FieldCameraModel model5 = owner3.Model;
					float distance3 = model5.Distance;
					float pitch2 = model5.Pitch;
					model5.Distance = distance3 + (5f - distance3) * 0.03f;
					model5.Pitch = pitch2 + (-10f - pitch2) * 0.01f;
					break;
				}
				default:
					owner3 = _owner;
					break;
				case "mov_u000_site_cannon01_e":
				case "mov_u000_site_cannon02_e":
				{
					FieldCameraModel model2 = _owner.Model;
					if (followTarget is null)
					{
						throw new global::System.NullReferenceException();
					}
					float x = model2.LookAt.x;
					float y = model2.LookAt.y;
					float z = model2.LookAt.z;
					global::UnityEngine.Vector3 position = followTarget.transform.position;
					model2.LookAt = new global::UnityEngine.Vector3
					{
						x = x + (position.x - x) * 0.98f,
						y = y + (position.y - y) * 0.98f,
						z = z + (position.z - z) * 0.98f
					};
					owner3 = _owner;
					FieldCameraModel model3 = owner3.Model;
					float groundedTweenTime = _groundedTweenTime;
					float pitch = model3.Pitch;
					float num6 = 40f - pitch;
					float num7 = groundedTweenTime * groundedTweenTime;
					float num8 = 1f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					model3.Pitch = pitch + num6 * ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
					CameraSetting setting = owner3.Setting;
					float distance = model3.Distance;
					float distance2 = setting.distance;
					float num12 = groundedTweenTime * groundedTweenTime;
					float num13 = 1f;
					float num14 = num12;
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					model3.Distance = distance + ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 < num13)) ? num13 : num14)))))) * (distance2 - distance);
					if (groundedTweenTime < 1f)
					{
						_groundedTweenTime = groundedTweenTime + 1f / 120f;
					}
					break;
				}
				}
				owner3.UpdatePosition();
			}
			IL_0e71:
			FieldCamera owner4 = _owner;
			global::UnityEngine.Camera viewCamera = owner4.ViewCamera;
			FieldCameraModel model8 = owner4.Model;
			global::UnityEngine.Transform transform = viewCamera.transform;
			if (transform is null)
			{
				throw new global::System.NullReferenceException();
			}
			float z4 = model8.LookAt.z;
			float z5 = model8.Offset.z;
			float x4 = model8.LookAt.x;
			float y4 = model8.LookAt.y;
			float x5 = model8.Offset.x;
			float y5 = model8.Offset.y;
			transform.LookAt(new global::UnityEngine.Vector3
			{
				x = x4 + x5,
				y = y4 + y5,
				z = z4 + z5
			});
			return;
			IL_05a7:
			FieldCameraModel model9 = _owner.Model;
			if (followTarget3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			float x6 = model9.LookAt.x;
			float y6 = model9.LookAt.y;
			float z6 = model9.LookAt.z;
			global::UnityEngine.Vector3 position4 = followTarget3.transform.position;
			model9.LookAt = new global::UnityEngine.Vector3
			{
				x = x6 + (position4.x - x6) * 0.4f,
				y = y6 + (position4.y - y6) * 0.4f,
				z = z6 + (position4.z - z6) * 0.4f
			};
			goto IL_0e71;
		}

		public float InQuad(float t)
		{
			return t * t;
		}

		private global::UnityEngine.GameObject GetFollowTarget(PlayerRoot root)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance)
			{
				PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				if (global::CP.GameObjectUtility.IsNull(player))
				{
					return null;
				}
				return (root switch
				{
					PlayerRoot.Head => (global::UnityEngine.Component)player.PlayerAvatarView.GetAvatarHead(), 
					PlayerRoot.Step => player.PlayerAvatarView.Step, 
					_ => player.PlayerAvatarView.transform, 
				}).gameObject;
			}
			return null;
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
