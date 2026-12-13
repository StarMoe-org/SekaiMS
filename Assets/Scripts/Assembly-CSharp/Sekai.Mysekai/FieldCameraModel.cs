using CriWare;
using DG.Tweening;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FieldCameraModel
	{
		internal global::UnityEngine.Vector3 _Offset;

		private global::UnityEngine.Bounds _LookAtBounds;

		private global::UnityEngine.Bounds _MaxLookAtBounds;

		public global::DG.Tweening.Tween CurrentAction;

		public global::UnityEngine.Vector3 LookAt { get; set; }

		public global::UnityEngine.Vector3 Offset
		{
			get
			{
				return _Offset;
			}
			set
			{
				_Offset = value;
			}
		}

		public float FOV { get; set; }

		public float Distance { get; set; }

		public float MinDistance { get; set; }

		public float MaxDistance { get; set; }

		public float Yaw { get; set; }

		public float Pitch { get; set; }

		public float RotSensitivity { get; private set; }

		public float MinPitch { get; set; }

		public float MaxPitch { get; set; }

		public CameraParam CameraParam { get; set; }

		public global::UnityEngine.Bounds LookAtBounds
		{
			get
			{
				return _LookAtBounds;
			}
			set
			{
				_LookAtBounds = value;
			}
		}

		public global::UnityEngine.Bounds MaxLookAtBounds
		{
			get
			{
				return _MaxLookAtBounds;
			}
			set
			{
				_MaxLookAtBounds = value;
			}
		}

		public global::CriWare.CriAtomEx3dListener Listener { get; set; }

		public FieldCameraModel(CameraSetting setting, CameraParam cameraParam)
		{
			float x = global::UnityEngine.Vector3.zero.x;
			float y = global::UnityEngine.Vector3.zero.y;
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			float z = global::UnityEngine.Vector3.zero.z;
			_LookAtBounds.center = zero;
			_LookAtBounds.extents = new global::UnityEngine.Vector3
			{
				x = x * 0.5f,
				y = y * 0.5f,
				z = z * 0.5f
			};
			float x2 = global::UnityEngine.Vector3.zero.x;
			float y2 = global::UnityEngine.Vector3.zero.y;
			global::UnityEngine.Vector3 zero2 = global::UnityEngine.Vector3.zero;
			float z2 = global::UnityEngine.Vector3.zero.z;
			_MaxLookAtBounds.center = zero2;
			_MaxLookAtBounds.extents = new global::UnityEngine.Vector3
			{
				x = x2 * 0.5f,
				y = y2 * 0.5f,
				z = z2 * 0.5f
			};
			_Offset = setting.offset;
			Pitch = setting.initPitch;
			float distance = setting.distance;
			float minDistance = setting.minDistance;
			float maxDistance = setting.maxDistance;
			float initYaw = setting.initYaw;
			Distance = distance;
			MinDistance = minDistance;
			MaxDistance = maxDistance;
			Yaw = initYaw;
			float minPitch = setting.minPitch;
			float maxPitch = setting.maxPitch;
			MinPitch = minPitch;
			MaxPitch = maxPitch;
			FOV = setting.fov;
			RotSensitivity = setting.rotSensitivity;
			CameraParam = cameraParam;
			Listener = new global::CriWare.CriAtomEx3dListener();
		}

		public FieldCameraModel(FieldCameraModel other)
		{
			float x = global::UnityEngine.Vector3.zero.x;
			float y = global::UnityEngine.Vector3.zero.y;
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			float z = global::UnityEngine.Vector3.zero.z;
			_LookAtBounds.center = zero;
			_LookAtBounds.extents = new global::UnityEngine.Vector3
			{
				x = x * 0.5f,
				y = y * 0.5f,
				z = z * 0.5f
			};
			float x2 = global::UnityEngine.Vector3.zero.x;
			float y2 = global::UnityEngine.Vector3.zero.y;
			global::UnityEngine.Vector3 zero2 = global::UnityEngine.Vector3.zero;
			float z2 = global::UnityEngine.Vector3.zero.z;
			_MaxLookAtBounds.center = zero2;
			_MaxLookAtBounds.extents = new global::UnityEngine.Vector3
			{
				x = x2 * 0.5f,
				y = y2 * 0.5f,
				z = z2 * 0.5f
			};
			LookAt = other.LookAt;
			_Offset = other._Offset;
			float num = other.Yaw;
			float num2 = other.Pitch;
			Yaw = num;
			Pitch = num2;
			float num3 = other.MinPitch;
			float num4 = other.MaxPitch;
			MinPitch = num3;
			MaxPitch = num4;
			float num5 = other.FOV;
			float num6 = other.Distance;
			float num7 = other.MinDistance;
			float num8 = other.MaxDistance;
			FOV = num5;
			Distance = num6;
			MinDistance = num7;
			MaxDistance = num8;
			RotSensitivity = other.RotSensitivity;
			CameraParam = other.CameraParam;
		}

		public void UpdateListenerPosition(global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 forward, global::UnityEngine.Vector3 up)
		{
			Listener.SetPosition(position.x, position.y, position.z);
			Listener.SetOrientation(forward.x, forward.y, forward.z, up.x, up.y, up.z);
			Listener.Update();
		}
	}
}
