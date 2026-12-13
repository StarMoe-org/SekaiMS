using System.Linq;
using CP;
using Sekai.Mysekai.Event;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class ChangeEnvironmentBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Timeline.TimelineClip _currentClip;

		private ChangeEnvironmentTrack _changeEnvironmentTrack;

		public void Initialize(ChangeEnvironmentTrack textTrack)
		{
			_changeEnvironmentTrack = textTrack;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (!(_changeEnvironmentTrack == null))
			{
				float time = (float)playable.GetGraph().GetRootPlayable(0).GetTime();
				_currentClip = _changeEnvironmentTrack.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) =>
				{
					float num2 = time;
					return clip.start < (double)num2 && clip.end > (double)time;
				});
				_changeEnvironmentTrack.RefreshBindings();
				global::UnityEngine.Timeline.TimelineClip currentClip = _currentClip;
				if (currentClip != null)
				{
					int environmentId = (currentClip.asset as ChangeEnvironmentClip).EnvironmentId;
					global::Sekai.Mysekai.EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
					int? num = null;
					instance.Publish(global::Sekai.Mysekai.MysekaiEventType.ChangeSiteEnvironment, new global::Sekai.Mysekai.Event.ChangeSiteEnvironmentEventData(environmentId));
				}
			}
		}
	}
}
