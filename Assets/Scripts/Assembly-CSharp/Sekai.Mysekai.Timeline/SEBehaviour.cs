using System.Linq;
using CP;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class SEBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Timeline.TimelineClip _currentClip;

		private SETrack _seTrack;

		private uint _playbackId;

		private bool _stopOnClipExit;

		public void Initialize(SETrack seTrack)
		{
			_seTrack = seTrack;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (!(_seTrack == null))
			{
				global::UnityEngine.Playables.PlayableDirector playableDirector = playable.GetGraph().GetResolver() as global::UnityEngine.Playables.PlayableDirector;
				global::UnityEngine.Vector3 position = playableDirector.transform.position;
				float time = (float)playable.GetGraph().GetRootPlayable(0).GetTime();
				_currentClip = _seTrack.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) =>
				{
					float num = time;
					return clip.start <= (double)num && clip.end > (double)time;
				});
				global::UnityEngine.Timeline.TimelineClip currentClip = _currentClip;
				_playbackId = 0u;
				_stopOnClipExit = false;
				if (currentClip != null)
				{
					global::UnityEngine.Object asset = currentClip.asset;
					SEClip sEClip = ((asset is null) ? null : (asset as SEClip));
					_stopOnClipExit = sEClip != null && sEClip.StopOnClipExit;
					_playbackId = ((!(playableDirector.transform.parent.name == "CutSceneRoot")) ? PlaySE(sEClip?.CueName, null, position) : PlaySE(sEClip?.CueName, null, _stopOnClipExit));
				}
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			StopSEIfNeeded();
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableDestroy(playable);
			StopSEIfNeeded();
		}

		private void StopSEIfNeeded()
		{
			if (_playbackId == 0)
			{
				return;
			}
			if (_stopOnClipExit)
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.ExistsInstance)
				{
					_playbackId = 0u;
					return;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(_playbackId);
				_playbackId = 0u;
			}
			else
			{
				_playbackId = 0u;
			}
		}

		private uint PlaySE(string cueName, string assetBundleName, global::UnityEngine.Vector3 position)
		{
			if (string.IsNullOrEmpty(cueName))
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("指定されたSEは存在しませんでした", array);
					return 0u;
				}
				array[0] = cueName;
				global::CP.LogUtility.LogError("指定されたSEは存在しませんでした", array);
				return 0u;
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Play3DSE(cueName, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.Model.Listener, position);
		}

		private uint PlaySE(string cueName, string assetBundleName, bool stopOnClipExit)
		{
			if (string.IsNullOrEmpty(cueName))
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("指定されたSEは存在しませんでした", array);
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("指定されたSEは存在しませんでした", array);
				}
			}
			else
			{
				global::Sekai.SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
				if (stopOnClipExit)
				{
					return instance.PlaySE(cueName);
				}
				instance.PlaySEOneShot(cueName);
			}
			return 0u;
		}
	}
}
