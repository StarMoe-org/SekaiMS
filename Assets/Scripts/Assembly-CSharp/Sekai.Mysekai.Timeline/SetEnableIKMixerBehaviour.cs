using System.Linq;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class SetEnableIKMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		private SetEnableIKTrack _track;

		private global::Sekai.Mysekai.NPCAvatarView _view;

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			_view = _track.GetBindingCharacter();
		}

		public void SetTrack(SetEnableIKTrack track)
		{
			_track = track;
		}

		public void SetPlayableDirector(global::UnityEngine.Playables.PlayableDirector director)
		{
			_playableDirector = director;
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			if (!(_track == null) && !(_view == null))
			{
				bool flag = WithInClip(playable.GetGraph().GetRootPlayable(0).GetTime());
				_view.SetCharacterIsEnableIK(flag ? true : false);
			}
		}

		private bool WithInClip(double currentTime)
		{
			return _track.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) => clip.start <= currentTime && clip.end >= currentTime) != null;
		}
	}
}
