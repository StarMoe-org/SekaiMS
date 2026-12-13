using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PaperAirplaneView : global::UnityEngine.MonoBehaviour, ICollisionObject
	{
		private const string ANIMATION_STATE_NAME = "paper_airplane_movement";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _landingEffect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _paperAirplaneAnimator;

		[global::UnityEngine.SerializeField]
		private MysekaiCollisionType _collisionType;

		[global::UnityEngine.SerializeField]
		private float _radius;

		[global::UnityEngine.SerializeField]
		private float _paperAirplaneStartHeight = 5f;

		private HarvestBaseView _targetTreasureBox;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private const float TransitionToTreasureBoxTime = 1f;

		private bool _isFlying;

		private int _paperAirplaneShadowIndex;

		private SiteEnvironmentViewManager _siteEnvironmentViewManager;

		private global::UnityEngine.Vector3 _paperAirplaneEndPosition;

		private float _offsetX = 5f;

		public float Radius => _radius;

		public MysekaiCollisionType CollisionType => _collisionType;

		public global::UnityEngine.Vector3 Position => transform.position;

		public MysekaiUniqueID UniqueId { get; private set; }

		public void Setup(MysekaiUniqueID uid)
		{
			UniqueId = uid;
			_siteEnvironmentViewManager = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentViewManager>.Instance;
			gameObject.SetActive(value: false);
		}

		private global::UnityEngine.Vector3 GetStartPosition()
		{
			global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.transform.position;
			global::UnityEngine.Vector3 right = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.transform.right;
			float offsetX = _offsetX;
			float paperAirplaneStartHeight = _paperAirplaneStartHeight;
			return new global::UnityEngine.Vector3
			{
				x = position.x + right.x * offsetX,
				y = paperAirplaneStartHeight,
				z = position.z + right.z * offsetX
			};
		}

		public async global::Cysharp.Threading.Tasks.UniTask AppearAirplane(global::UnityEngine.Vector3 endPosition, global::System.Action onTransformation)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			SiteMapUtility.NotifyPaperAirplaneFlying();
			gameObject.SetActive(value: true);
			base.transform.position = endPosition;
			float num = UnityEngine.Random.Range(0f, 360f);
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.Vector3 vector = base.transform.localRotation.eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			global::UnityEngine.Vector3 vector3 = base.transform.localRotation.eulerAngles;
			global::UnityEngine.Vector3 vector4 = vector3;
			transform.localRotation = global::UnityEngine.Quaternion.Euler(vector2.x, num, vector4.z);
			_paperAirplaneAnimator.gameObject.SetActive(value: true);
			await global::Sekai.Extensions.AnimatorExtensions.PlayAsync(_paperAirplaneAnimator, "paper_airplane_movement", _cancellationTokenSource.Token).SuppressCancellationThrow();
			onTransformation?.Invoke();
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token).SuppressCancellationThrow();
			gameObject.SetActive(value: false);
		}

		private void RotateToMoveDirection(global::UnityEngine.Vector3 targetPosition)
		{
			global::UnityEngine.Vector3 position = transform.position;
			global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = targetPosition.x - position.x,
				y = targetPosition.y - position.y,
				z = targetPosition.z - position.z
			});
			transform.rotation = rotation;
		}

		private void Update()
		{
			if (_isFlying)
			{
				UpdatePaperAirplaneShadow();
				RotateToMoveDirection(_paperAirplaneEndPosition);
			}
		}

		private void UpdatePaperAirplaneShadow()
		{
			_siteEnvironmentViewManager.SetTreasureShadowIntensity(_paperAirplaneShadowIndex, 0.5f);
			_siteEnvironmentViewManager.SetTreasureShadowPosition(_paperAirplaneShadowIndex, transform.position);
		}

		private void HideShadow()
		{
			_siteEnvironmentViewManager.SetTreasureShadowIntensity(_paperAirplaneShadowIndex, 0f);
		}

		public void OnPlayerCollisionEnter()
		{
		}

		public void OnPlayerCollisionExit()
		{
		}

		private void OnDestroy()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
		}
	}
}
