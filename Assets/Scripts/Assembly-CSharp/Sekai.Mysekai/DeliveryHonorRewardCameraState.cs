using System;
using CP;
using DG.Tweening;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class DeliveryHonorRewardCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private const float DURATION = 3f;

		private const float END_PITCH = 40f;

		private readonly FieldCameraModel _model;

		private readonly float _cameraDistance = global::Sekai.ClientConfig.Mysekai.DeliveryHonorRewardCameraDistance;

		private global::DG.Tweening.Sequence _sequence;

		public DeliveryHonorRewardCameraState(FieldCamera camera)
			: base(camera)
		{
			_model = new FieldCameraModel(camera.Model);
			FieldCamera owner = _owner;
			CameraSetting setting = owner.Setting;
			FieldCameraModel model = _model;
			float minPitch = setting.minPitch;
			float maxPitch = setting.maxPitch;
			model.MinPitch = minPitch;
			model.MaxPitch = maxPitch;
			model.MinDistance = owner.Model.MinDistance;
			model.MaxDistance = setting.maxDistance;
			model.Offset = setting.offset;
		}

		public void OnEnter()
		{
			FieldCamera owner = _owner;
			owner.SetLock(isLock: true);
			FieldCameraModel model = _model;
			FieldCameraModel model2 = owner.Model;
			if (model2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			float minPitch = model.MinPitch;
			float maxPitch = model.MaxPitch;
			model2.MinPitch = minPitch;
			model2.MaxPitch = maxPitch;
			model2.MinDistance = model.MinDistance;
			model2.MaxDistance = model.MinDistance;
			model2.Offset = model.Offset;
			if (_owner._stateMachine.PrevKey == CameraStateType.FPS)
			{
				PlayerAvatarPresenter followPlayer = GetFollowPlayer();
				if (!global::CP.GameObjectUtility.IsNull(followPlayer))
				{
					_owner.Model.LookAt = followPlayer.GetViewTransform().transform.position;
				}
			}
			_sequence = CreateAnimationSequence();
			_sequence.Play();
		}

		public void OnExit()
		{
			_owner.SetLock(isLock: false);
			global::DG.Tweening.Sequence sequence = _sequence;
			if (sequence != null)
			{
				sequence.Kill();
				_sequence = null;
			}
		}

		public void OnUpdate()
		{
			PlayerAvatarPresenter followPlayer = GetFollowPlayer();
			if (!global::CP.GameObjectUtility.IsNull(followPlayer))
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				FieldCameraModel model = _owner.Model;
				if (followPlayer == null)
				{
					throw new global::System.NullReferenceException();
				}
				float x = model.LookAt.x;
				float y = model.LookAt.y;
				float z = model.LookAt.z;
				global::UnityEngine.Vector3 position = followPlayer.GetViewTransform().transform.position;
				global::UnityEngine.Vector3 lookAt = default;
				float num = position.x - x;
				float num7;
				if (!(deltaTime / (1f / 60f) * 0.1f < 0f))
				{
					float num2 = deltaTime / (1f / 60f) * 0.1f;
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = 0f;
				}
				lookAt.x = x + num * num7;
				float num8 = position.y - y;
				float num14;
				if (!(deltaTime / (1f / 60f) * 0.1f < 0f))
				{
					float num9 = deltaTime / (1f / 60f) * 0.1f;
					float num10 = 1f;
					float num11 = num9;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
				}
				else
				{
					num14 = 0f;
				}
				lookAt.y = y + num8 * num14;
				float num20;
				if (!(deltaTime / (1f / 60f) * 0.1f < 0f))
				{
					float num15 = deltaTime / (1f / 60f) * 0.1f;
					float num16 = 1f;
					float num17 = num15;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
				}
				else
				{
					num20 = 0f;
				}
				lookAt.z = z + num20 * (position.z - z);
				model.LookAt = lookAt;
			}
			_owner.UpdatePosition();
			global::UnityEngine.Transform transform = _owner.ViewCamera.transform;
			FieldCameraModel model2 = _owner.Model;
			if (transform is null)
			{
				throw new global::System.NullReferenceException();
			}
			float z2 = model2.LookAt.z;
			float z3 = model2.Offset.z;
			float x2 = model2.LookAt.x;
			float y2 = model2.LookAt.y;
			float x3 = model2.Offset.x;
			float y3 = model2.Offset.y;
			transform.LookAt(new global::UnityEngine.Vector3
			{
				x = x2 + x3,
				y = y2 + y3,
				z = z2 + z3
			});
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

		private global::DG.Tweening.Sequence CreateAnimationSequence()
		{
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = sequence.Append(global::DG.Tweening.DOTween.To(() => _owner.Model.Distance, (float value) =>
			{
				_owner.Model.Distance = value;
			}, _cameraDistance, 3f).SetEase(global::DG.Tweening.Ease.OutQuint));
			global::DG.Tweening.Sequence sequence3 = sequence.Join(global::DG.Tweening.DOTween.To(() => _owner.Model.Pitch, (float value) =>
			{
				_owner.Model.Pitch = value;
			}, 40f, 3f).SetEase(global::DG.Tweening.Ease.OutQuint));
			return sequence;
		}

		private PlayerAvatarPresenter GetFollowPlayer()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance)
			{
				PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				return (!global::CP.GameObjectUtility.IsNull(player)) ? player : null;
			}
			return null;
		}
	}
}
