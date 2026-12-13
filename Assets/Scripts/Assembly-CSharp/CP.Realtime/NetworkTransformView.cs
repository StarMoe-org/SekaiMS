using System;
using UnityEngine;

namespace CP.Realtime
{
	[global::UnityEngine.RequireComponent(typeof(NetworkView))]
	public class NetworkTransformView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("同期インターバル")]
		private float _interval = 0.5f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("位置を同期する")]
		private bool _isSyncPosition = true;

		[global::UnityEngine.TooltipAttribute("回転を同期する")]
		[global::UnityEngine.SerializeField]
		private bool _isSyncRotation = true;

		[global::UnityEngine.TooltipAttribute("スケールを同期する")]
		[global::UnityEngine.SerializeField]
		private bool _isSyncScale;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _senderTarget;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _receiverTarget;

		[global::UnityEngine.SerializeField]
		private float _positionThreshold = 9.9E-05f;

		[global::UnityEngine.SerializeField]
		private float _rotationThreshold = 1f;

		[global::UnityEngine.SerializeField]
		private int _skipDurationThreshold = 2000;

		[global::UnityEngine.SerializeField]
		private bool _simpleInterpolation = true;

		[global::UnityEngine.SerializeField]
		private bool _isConsiderTeleport;

		[global::UnityEngine.SerializeField]
		private float _teleportIfDistanceGreaterThan = 3f;

		[global::UnityEngine.SerializeField]
		private float _teleportIfDeltaTimeGreaterThan = 1f;

		[global::UnityEngine.SerializeField]
		private float _rotationInterpolationSpeed = 10f;

		private TransformSender _transformSender;

		private TransformReceiver _transformReceiver;

		private float _nextSyncTime;

		public NetworkView NetworkView { get; protected set; }

		public float SyncInterval
		{
			get
			{
				return _interval;
			}
			set
			{
				TransformReceiver transformReceiver = _transformReceiver;
				_interval = value;
				transformReceiver?.SetSyncInterval(value);
			}
		}

		public global::System.Action OnReceiveHandler { get; set; }

		public bool IsMine
		{
			get
			{
				if (NetworkView == null)
				{
					return false;
				}
				return NetworkView.IsMine;
			}
		}

		public bool IsSyncPosition => _isSyncPosition;

		public bool IsSyncRotation => _isSyncRotation;

		public bool IsSyncScale => _isSyncScale;

		protected void Awake()
		{
			NetworkView = GetComponent<NetworkView>();
			NetworkView.RegisterListener(GetSyncTransformCommand(), OnReceive);
		}

		protected void OnDestroy()
		{
			if (NetworkView != null)
			{
				NetworkView.RemoveListener(GetSyncTransformCommand());
			}
		}

		protected void OnReceive(INetworkObjectSyncData data)
		{
			TransformReceiver transformReceiver = GetTransformReceiver();
			if (transformReceiver != null)
			{
				if (data == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (transformReceiver.SetSyncData((SyncTransformData)data))
				{
					OnReceiveHandler?.Invoke();
				}
			}
		}

		protected void Update()
		{
			SynchronizeTransform();
		}

		private void SynchronizeTransform()
		{
			TransformSender transformSender = GetTransformSender();
			if (transformSender != null)
			{
				bool flag = SendTransform(transformSender, 0);
			}
			GetTransformReceiver()?.UpdateTransform();
		}

		protected virtual uint GetSyncTransformCommand()
		{
			return 1550u;
		}

		private bool SendTransform(TransformSender sender, byte behavior, bool isForce = false)
		{
			if (sender != null)
			{
				if (!isForce && global::UnityEngine.Time.time < _nextSyncTime)
				{
					return false;
				}
				_nextSyncTime = global::UnityEngine.Time.time + _interval;
				sender.SetBehavihor(behavior);
				int syncData = sender.GetSyncData();
				if (syncData >= 1)
				{
					NetworkView.Send(GetSyncTransformCommand(), sender.Buffer, syncData);
				}
				return true;
			}
			return false;
		}

		public void ForceSend()
		{
			TransformSender transformSender = GetTransformSender();
			if (transformSender != null)
			{
				SendTransform(transformSender, 0, isForce: true);
			}
		}

		public void Warp()
		{
			TransformSender transformSender = GetTransformSender();
			if (transformSender != null)
			{
				SendTransform(transformSender, 1, isForce: true);
			}
		}

		public void UpdateSyncInfo(bool isSyncPosition, bool isSyncRotation, bool isSyncScale)
		{
			_isSyncPosition = isSyncPosition;
			_isSyncRotation = isSyncRotation;
			_isSyncScale = isSyncScale;
			_transformSender = null;
			_transformReceiver = null;
		}

		private void UpdateTransform(TransformReceiver receiver)
		{
			receiver?.UpdateTransform();
		}

		private TransformSender GetTransformSender()
		{
			TransformSender transformSender = _transformSender;
			if (transformSender == null)
			{
				if (!IsMine && _senderTarget == null)
				{
					return null;
				}
				_transformSender = TransformSender.Create((!(_senderTarget != null)) ? transform : _senderTarget, NetworkView.ViewId, _isSyncPosition, _isSyncRotation, _isSyncScale);
				transformSender = _transformSender;
				float positionThreshold = _positionThreshold;
				float rotationThreshold = _rotationThreshold;
				transformSender.PositionThreshold = positionThreshold;
				transformSender.RotationThreshold = rotationThreshold;
				transformSender.SkipDurationThreshold = _skipDurationThreshold;
			}
			return transformSender;
		}

		private TransformReceiver GetTransformReceiver()
		{
			TransformReceiver transformReceiver = _transformReceiver;
			if (transformReceiver == null)
			{
				if (IsMine && _receiverTarget == null)
				{
					return null;
				}
				_transformReceiver = TransformReceiver.Create((!(_receiverTarget != null)) ? transform : _receiverTarget, NetworkView.ViewId, _isSyncPosition, _isSyncRotation, _isSyncScale, _interval);
				transformReceiver = _transformReceiver;
				transformReceiver.SimpleInterpolation = _simpleInterpolation;
				transformReceiver.IsConsiderTeleport = _isConsiderTeleport;
				float teleportIfDistanceGreaterThan = _teleportIfDistanceGreaterThan;
				float teleportIfDeltaTimeGreaterThan = _teleportIfDeltaTimeGreaterThan;
				transformReceiver.TeleportIfDistanceGreaterThan = teleportIfDistanceGreaterThan;
				transformReceiver.TeleportIfDeltaTimeGreaterThan = teleportIfDeltaTimeGreaterThan;
				transformReceiver.RotationInterpolationSpeed = _rotationInterpolationSpeed;
			}
			return transformReceiver;
		}
	}
}
