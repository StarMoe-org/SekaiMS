using System.Linq;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class FadeCharacterBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private FadeCharacterTrack _track;

		private global::UnityEngine.Timeline.TimelineClip _currentClip;

		private double _startTime;

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			double currentTime = playable.GetGraph().GetRootPlayable(0).GetTime();
			_currentClip = _track.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) => clip.start <= currentTime && clip.end >= currentTime);
			_startTime = _currentClip.start;
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			double time = playable.GetGraph().GetRootPlayable(0).GetTime();
			global::UnityEngine.Timeline.TimelineClip currentClip = _currentClip;
			float ditherAlpha = ((FadeCharacterClip)currentClip.asset).AnimationCurve.Evaluate((float)(time - _startTime) / (float)currentClip.duration);
			global::Sekai.Mysekai.NPCAvatarView currentCharacter = _track.GetCurrentCharacter();
			if (currentCharacter != null)
			{
				currentCharacter.SetDitherAlpha(ditherAlpha);
			}
		}

		public void SetTrack(FadeCharacterTrack track)
		{
			_track = track;
		}
	}
}
