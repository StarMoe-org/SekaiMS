using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class FixtureIdleAnimationLoopFlagBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private double _startTime;

		private int _loopCount;

		private int _currentLoopCount;

		private FixtureIdleAnimationLoopFlagTrack _track;

		public void Initialize(FixtureIdleAnimationLoopFlagTrack track, int loopCount, double startTime)
		{
			_track = track;
			_startTime = startTime;
			_loopCount = loopCount;
			_currentLoopCount = 0;
		}

		public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStart(playable);
			_currentLoopCount = 0;
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			global::UnityEngine.IExposedPropertyTable resolver = playable.GetGraph().GetResolver();
			if (resolver == null || !(resolver is global::UnityEngine.Playables.PlayableDirector))
			{
				return;
			}
			global::UnityEngine.Playables.PlayableDirector playableDirector = resolver as global::UnityEngine.Playables.PlayableDirector;
			double time = playableDirector.time;
			double startTime = _startTime;
			if (!(time < startTime))
			{
				int loopCount = _loopCount;
				int currentLoopCount = _currentLoopCount;
				_currentLoopCount = currentLoopCount + 1;
				if (currentLoopCount + 1 < loopCount)
				{
					playable.SetTime(startTime);
					playableDirector.time = _startTime;
				}
			}
		}

		private bool CanLoop()
		{
			int loopCount = _loopCount;
			return _currentLoopCount < loopCount;
		}
	}
}
