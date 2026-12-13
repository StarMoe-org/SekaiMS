using System.Linq;
using CP;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class BGMBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Timeline.TimelineClip _currentClip;

		private BGMTrack _BGMTrack;

		public void Initialize(BGMTrack BGMTrack)
		{
			_BGMTrack = BGMTrack;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (!(_BGMTrack == null))
			{
				float time = (float)playable.GetGraph().GetRootPlayable(0).GetTime();
				_currentClip = _BGMTrack.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) =>
				{
					float num = time;
					return clip.start < (double)num && clip.end > (double)time;
				});
				global::UnityEngine.Timeline.TimelineClip currentClip = _currentClip;
				if (currentClip != null)
				{
					global::UnityEngine.Object asset = currentClip.asset;
					PlayBGM((asset is null) ? null : ((asset is BGMClip) ? (asset as BGMClip).CueName : null));
				}
			}
		}

		private void PlayBGM(string cueName)
		{
			if (string.IsNullOrEmpty(cueName))
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("指定されたBGMは存在しませんでした", array);
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("指定されたBGMは存在しませんでした", array);
				}
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayBGM(cueName);
			}
		}
	}
}
