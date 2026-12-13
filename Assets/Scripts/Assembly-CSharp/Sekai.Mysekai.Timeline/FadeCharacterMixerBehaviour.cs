using System.Linq;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class FadeCharacterMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Timeline.TimelineClip[] _clips;

		private FadeCharacterTrack _fadeCharacterTrack;

		public void Initialize(FadeCharacterTrack track)
		{
			_fadeCharacterTrack = track;
			_clips = (from clip in _fadeCharacterTrack.GetClips()
				orderby clip.end
				select clip).ToArray();
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			double currentTime = playable.GetGraph().GetRootPlayable(0).GetTime();
			if (_clips.FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) => clip.start < currentTime && clip.end > currentTime) == null)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = _clips.LastOrDefault((global::UnityEngine.Timeline.TimelineClip clip) => clip.end < currentTime);
				SetValue((timelineClip == null) ? 1f : ((FadeCharacterClip)timelineClip.asset).AnimationCurve.keys.LastOrDefault().value);
			}
		}

		private void SetValue(float value)
		{
			_fadeCharacterTrack.GetCurrentCharacter().SetDitherAlpha(value);
		}
	}
}
