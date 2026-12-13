using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai
{
	public class DeliveryPlaceObjectView : DeliveryCollisionObjectView
	{
		[global::UnityEngine.SerializeField]
		private float _deliveryAnimationRadius = 1.6f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		private bool _isFlowered;

		public float DeliveryAnimationRadius => _deliveryAnimationRadius;

		private void Awake()
		{
			_playableDirector.paused += OnPaused;
			_playableDirector.stopped += OnStopped;
		}

		public void ResetView()
		{
			global::UnityEngine.Playables.PlayableDirector playableDirector = _playableDirector;
			_isFlowered = false;
			playableDirector.Pause();
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAnimation()
		{
			if (!_isFlowered)
			{
				global::UnityEngine.Playables.PlayableDirector playableDirector = _playableDirector;
				_isFlowered = true;
				playableDirector.Play();
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _playableDirector.time >= _playableDirector.duration, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, gameObject.GetCancellationTokenOnDestroy());
				_playableDirector.Pause();
			}
		}

		private void LateUpdate()
		{
			if (gameObject.activeSelf && _playableDirector.state == global::UnityEngine.Playables.PlayState.Paused)
			{
				_playableDirector.Evaluate();
			}
		}

		private void OnPaused(global::UnityEngine.Playables.PlayableDirector _)
		{
			SetAnimationStopTime();
		}

		private void OnStopped(global::UnityEngine.Playables.PlayableDirector _)
		{
			SetAnimationStopTime();
		}

		private void SetAnimationStopTime()
		{
			bool isFlowered = _isFlowered;
			global::UnityEngine.Playables.PlayableDirector playableDirector = _playableDirector;
			playableDirector.time = ((!isFlowered) ? 0.0 : playableDirector.duration);
		}

		private void OnDestroy()
		{
			_playableDirector.paused -= OnPaused;
			_playableDirector.stopped -= OnStopped;
		}
	}
}
