using System;
using CP;
using DG.Tweening;
using ReSekai.Decompiler;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FieldCamera : global::UnityEngine.MonoBehaviour
	{
		private const float DEFAULT_NEAR_CLIP_PLANE = 0.3f;

		private const float DEFAULT_FAR_CLIP_PLANE = 1000f;

		[global::UnityEngine.SerializeField]
		private CameraParam _cameraParam;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera _view;

		[global::UnityEngine.SerializeField]
		private CameraSetting _setting;

		private FieldCameraModel _model;

		private global::UnityEngine.Vector3 _initialOffset;

		private global::DG.Tweening.Sequence _shakeSequence;

		internal FieldCameraStateMachine _stateMachine;

		private bool _isLock;

		public global::UnityEngine.Camera ViewCamera => _view;

		public FieldCameraModel Model => _model;

		public CameraSetting Setting => _setting;

		public CameraStateType CurrentState => _stateMachine.CurrentKey;

		public global::Sekai.FSM.IState CurrentStateInstance => _stateMachine.CurrentState;

		public CameraStateType PrevState => _stateMachine.PrevKey;

		public global::UnityEngine.Vector3 LockAt => _model.LookAt;

		public float Pitch => _model.Pitch;

		public float Yaw => _model.Yaw;

		public bool IsLock => _isLock;

		public CameraParam CameraParam => _cameraParam;

		public global::UnityEngine.Vector3 Position => _view.transform.position;

		public global::UnityEngine.Vector3 Forward => _view.transform.forward;

		public global::UnityEngine.Vector3 Right => _view.transform.right;

		public void Setup()
		{
			SetupModel();
			global::UnityEngine.StreamingController streamingController = _view.gameObject.AddComponent<global::UnityEngine.StreamingController>();
			_stateMachine = new FieldCameraStateMachine(this);
		}

		private void SetupModel()
		{
			_model = new FieldCameraModel(_setting, _cameraParam);
		}

		public void ResetCameraSetting()
		{
			global::Sekai.FSM.IState currentState = _stateMachine.CurrentState;
			if (currentState != null && currentState is FieldCameraStateBase)
			{
				(currentState as FieldCameraStateBase).ResetCameraSetting();
			}
		}

		private void LateUpdate()
		{
			if (!global::CP.GameObjectUtility.IsNull(_stateMachine))
			{
				_stateMachine.Update();
				global::UnityEngine.Camera view = _view;
				_model.UpdateListenerPosition(view.transform.position, _view.transform.forward, _view.transform.up);
			}
		}

		public void ChangeState(CameraStateType nextType)
		{
			FieldCameraStateMachine stateMachine = _stateMachine;
			CameraStateType currentKey = stateMachine.CurrentKey;
			if (currentKey != nextType)
			{
				stateMachine.PrevKey = currentKey;
				stateMachine.ChangeTo(nextType);
			}
		}

		public void ForceChangeState(CameraStateType nextType)
		{
			FieldCameraStateMachine stateMachine = _stateMachine;
			stateMachine.PrevKey = stateMachine.CurrentKey;
			stateMachine.ChangeTo(nextType);
		}

		public void UpdateAngle(float x, float y)
		{
			FieldCameraModel model = _model;
			float rotSensitivity = model.RotSensitivity;
			float yaw = model.Yaw;
			float num = global::ReSekai.Decompiler.NativeImports.fmodf(yaw + rotSensitivity * x, 360f);
			float pitch = model.Pitch;
			float minPitch = model.MinPitch;
			float maxPitch = model.MaxPitch;
			model.Yaw = ((!(global::System.Math.Abs(yaw + rotSensitivity * x) > 360f)) ? (yaw + rotSensitivity * x) : num);
			model.Pitch = ((pitch - rotSensitivity * y < minPitch) ? minPitch : ((!(pitch - rotSensitivity * y > maxPitch)) ? (pitch - rotSensitivity * y) : maxPitch));
		}

		public global::UnityEngine.Vector3 PredictionUpdatePosition()
		{
			FieldCameraModel model = _model;
			float yaw = model.Yaw;
			float pitch = model.Pitch;
			float x = model.LookAt.x;
			float y = model.LookAt.y;
			float z = model.LookAt.z;
			float x2 = model.Offset.x;
			float y2 = model.Offset.y;
			float z2 = model.Offset.z;
			float distance = model.Distance;
			global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.Euler(pitch, yaw, 0f) * new global::UnityEngine.Vector3
			{
				z = -distance
			};
			return new global::UnityEngine.Vector3
			{
				x = x + x2 + vector.x,
				y = y + y2 + vector.y,
				z = z + z2 + vector.z
			};
		}

		public void UpdatePosition()
		{
			global::UnityEngine.Transform transform = _view.transform;
			FieldCameraModel model = _model;
			transform.position = GetPosition(yaw: model.Yaw, pitch: model.Pitch, lookAt: model.LookAt, offset: model.Offset, distance: model.Distance);
		}

		public global::UnityEngine.Vector3 GetPosition(float pitch, float yaw, global::UnityEngine.Vector3 lookAt, global::UnityEngine.Vector3 offset, float distance)
		{
			global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.Euler(pitch, yaw, 0f) * new global::UnityEngine.Vector3
			{
				z = -distance
			};
			return new global::UnityEngine.Vector3
			{
				x = lookAt.x + offset.x + vector.x,
				y = lookAt.y + offset.y + vector.y,
				z = lookAt.z + offset.z + vector.z
			};
		}

		public void UpdatePosition(float distance, float yaw, float pitch, global::UnityEngine.Vector3 offset)
		{
			FieldCameraModel model = _model;
			float x = model.LookAt.x;
			float y = model.LookAt.y;
			float z = model.LookAt.z;
			float yaw2 = model.Yaw;
			float pitch2 = model.Pitch;
			float distance2 = model.Distance;
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(pitch2 + pitch, yaw2 + yaw, 0f);
			global::UnityEngine.Transform transform = _view.transform;
			global::UnityEngine.Vector3 vector = quaternion * new global::UnityEngine.Vector3
			{
				z = -(distance2 + distance)
			};
			transform.position = new global::UnityEngine.Vector3
			{
				x = offset.x + x + vector.x,
				y = offset.y + y + vector.y,
				z = offset.z + z + vector.z
			};
		}

		public void UpdatePositionFixedY(float y)
		{
			UpdatePosition();
			global::UnityEngine.Transform transform = _view.transform;
			global::UnityEngine.Vector3 position = transform.position;
			transform.position = new global::UnityEngine.Vector3
			{
				x = position.x,
				y = y,
				z = position.z
			};
		}

		public void UpdateLookAt()
		{
			transform.LookAt(_model.LookAt);
		}

		public void UpdateRotation(global::UnityEngine.Quaternion quaternion)
		{
			_view.transform.rotation = quaternion;
		}

		public void UpdateFOV()
		{
			FieldCameraModel model = _model;
			_view.fieldOfView = model.FOV;
		}

		public void ResetRotation()
		{
			_view.transform.rotation = global::UnityEngine.Quaternion.identity;
		}

		public void SetNearClipPlane(float nearClipPlane)
		{
			_view.nearClipPlane = nearClipPlane;
		}

		public void ResetNearClipPlane()
		{
			_view.nearClipPlane = 0.3f;
		}

		public void SetFarClipPlane(float farClipPlane)
		{
			_view.farClipPlane = farClipPlane;
		}

		public void ResetFarClipPlane()
		{
			_view.farClipPlane = 1000f;
		}

		public void SetLock(bool isLock)
		{
			_isLock = isLock;
		}

		public void ShakeCamera(float shakeRange, float duration, int vibrato, bool fadeOut = false)
		{
			CancelShake();
			_initialOffset = _model.Offset;
			global::DG.Tweening.Sequence sequence = _shakeSequence.Append(global::DG.Tweening.DOTween.Shake(() => _model.Offset, (global::UnityEngine.Vector3 x) =>
			{
				_model.Offset = x;
			}, duration / (float)vibrato, shakeRange, vibrato, 90f, ignoreZAxis: true, fadeOut));
			_shakeSequence.OnComplete(() =>
			{
				_shakeSequence = null;
			});
		}

		private void CancelShake()
		{
			global::DG.Tweening.Sequence shakeSequence = _shakeSequence;
			if (shakeSequence != null && shakeSequence.IsActive())
			{
				shakeSequence.Kill();
				_model.Offset = _initialOffset;
				_shakeSequence = null;
			}
		}

		public void OnDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
			global::Sekai.FSM.IState currentState = _stateMachine.CurrentState;
			if (currentState != null && currentState is FieldCameraStateBase)
			{
				(currentState as FieldCameraStateBase).OnDrag(pos, delta);
			}
		}

		public void OnDuoDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
			global::Sekai.FSM.IState currentState = _stateMachine.CurrentState;
			if (currentState != null && currentState is FieldCameraStateBase)
			{
				(currentState as FieldCameraStateBase).OnDuoDrag(pos, delta);
			}
		}

		public void OnPinch(float distance)
		{
			global::Sekai.FSM.IState currentState = _stateMachine.CurrentState;
			if (currentState != null && currentState is FieldCameraStateBase)
			{
				(currentState as FieldCameraStateBase).OnPinch(distance);
			}
		}
	}
}
