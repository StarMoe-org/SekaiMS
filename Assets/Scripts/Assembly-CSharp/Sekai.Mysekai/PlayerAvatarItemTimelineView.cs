using System;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai
{
	public class PlayerAvatarItemTimelineView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		public void Setup(PlayerAvatarView playerAvatarView, global::System.Action onStop = null)
		{
			_playableDirector.stopped += (global::UnityEngine.Playables.PlayableDirector director) =>
			{
				onStop?.Invoke();
			};
			_playableDirector.Stop();
			BindPlayer(playerAvatarView);
		}

		public void Play()
		{
			_playableDirector.enabled = true;
			_playableDirector.Play();
		}

		public void Pause()
		{
			_playableDirector.Pause();
		}

		public void Stop()
		{
			_playableDirector.Stop();
		}

		public void MoveEndTime()
		{
			global::UnityEngine.Playables.PlayableDirector playableDirector = _playableDirector;
			playableDirector.time = playableDirector.duration;
		}

		public async global::Cysharp.Threading.Tasks.UniTask WaitForTimelineEnd(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => _playableDirector.state == global::UnityEngine.Playables.PlayState.Playing, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		public void ChangeLoopFlag(bool state)
		{
			global::UnityEngine.Timeline.TrackAsset trackAsset = ((global::UnityEngine.Timeline.TimelineAsset)_playableDirector.playableAsset).GetOutputTracks().FirstOrDefault((global::UnityEngine.Timeline.TrackAsset c) =>
			{
				if (c is not null)
				{
					bool flag = c is global::Sekai.Mysekai.Timeline.LoopFlagTrack;
					if (!flag)
					{
						return false;
					}
					global::Sekai.Mysekai.Timeline.LoopFlagTrack loopFlagTrack = c as global::Sekai.Mysekai.Timeline.LoopFlagTrack;
					return flag;
				}
				return false;
			});
			if (trackAsset == null)
			{
				return;
			}
			global::UnityEngine.Timeline.TimelineClip timelineClip = trackAsset.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) =>
			{
				UnityEngine.Object asset2 = clip.asset;
				return ((asset2 is null) ? null : (asset2 as global::Sekai.Mysekai.Timeline.LoopFlagClip)) != null;
			});
			global::Sekai.Mysekai.Timeline.LoopFlagClip loopFlagClip;
			int num;
			if (timelineClip != null)
			{
				UnityEngine.Object asset = timelineClip.asset;
				if (asset is null)
				{
					loopFlagClip = null;
					num = 1;
				}
				else
				{
					if (!(asset is global::Sekai.Mysekai.Timeline.LoopFlagClip))
					{
						throw new global::System.InvalidCastException();
					}
					loopFlagClip = asset as global::Sekai.Mysekai.Timeline.LoopFlagClip;
					num = 0;
				}
			}
			else
			{
				loopFlagClip = null;
				num = 1;
			}
			if (!(loopFlagClip == null))
			{
				global::UnityEngine.GameObject owner = gameObject;
				if (num != 0)
				{
					throw new global::System.NullReferenceException();
				}
				loopFlagClip.ChangeLoopFlagState(state, owner);
			}
		}

		public void BindSignalReceiver(global::UnityEngine.Timeline.SignalReceiver signalReceiver)
		{
			if (!_playableDirector.playableAsset.outputs.All((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName != "Signal Track"))
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = _playableDirector.playableAsset.outputs.First((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName == "Signal Track");
				_playableDirector.SetGenericBinding(playableBinding.sourceObject, signalReceiver);
			}
		}

		private void BindPlayer(global::Sekai.Mysekai.Timeline.ITimelinePlayerView playerAvatarPresenter)
		{
			if (!_playableDirector.playableAsset.outputs.All((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName != "CharacterAnimator"))
			{
				global::UnityEngine.Playables.PlayableBinding playableBinding = _playableDirector.playableAsset.outputs.First((global::UnityEngine.Playables.PlayableBinding c) => ((global::UnityEngine.Playables.PlayableBinding)c).streamName == "CharacterAnimator");
				_playableDirector.SetGenericBinding(playableBinding.sourceObject, playerAvatarPresenter.Animator);
			}
		}

		private void LateUpdate()
		{
			if (_playableDirector.state == global::UnityEngine.Playables.PlayState.Paused)
			{
				_playableDirector.Evaluate();
			}
		}
	}
}
