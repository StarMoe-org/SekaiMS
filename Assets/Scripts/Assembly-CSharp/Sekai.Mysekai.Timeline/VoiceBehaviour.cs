using System;
using System.Collections.Generic;
using CP;
using CriWare;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class VoiceBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Timeline.TimelineClip _currentClip;

		private VoiceTrack _voiceTrack;

		private uint _playbackVoiceId;

		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		private bool _isPlayingVoice;

		private global::Sekai.Mysekai.NPCAvatarView NPCAvatarViewReference
		{
			get
			{
				if (_voiceTrack == null)
				{
					return null;
				}
				return _voiceTrack.GetBindingCharacter();
			}
		}

		public void Initialize(VoiceTrack voiceTrack, global::UnityEngine.Playables.PlayableDirector playableDirector)
		{
			_voiceTrack = voiceTrack;
			_playableDirector = playableDirector;
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			if (_playableDirector == null)
			{
				return;
			}
			global::UnityEngine.Playables.PlayableDirector playableDirector = _playableDirector;
			bool isPlayingVoice = _isPlayingVoice;
			global::UnityEngine.Playables.PlayState state = playableDirector.state;
			if (isPlayingVoice)
			{
				if (state == global::UnityEngine.Playables.PlayState.Paused)
				{
					StopVoice();
				}
			}
			else if (state != global::UnityEngine.Playables.PlayState.Paused)
			{
				_currentClip = GetClip(_voiceTrack, (float)playable.GetGraph().GetRootPlayable(0).GetTime());
				global::UnityEngine.Timeline.TimelineClip currentClip = _currentClip;
				if (currentClip != null)
				{
					UnityEngine.Object asset = currentClip.asset;
					PlayVoice((asset is null) ? null : ((asset is VoiceClip) ? (asset as VoiceClip).CueName : null), playable);
					_isPlayingVoice = true;
				}
			}
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::UnityEngine.Timeline.TimelineClip GetClip(VoiceTrack voiceTrack, float time)
		{
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TimelineClip> enumerator = voiceTrack.GetClips().GetEnumerator();
			global::UnityEngine.Timeline.TimelineClip timelineClip;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					timelineClip = enumerator.Current;
					if (timelineClip.start <= (double)time && timelineClip.end >= (double)time)
					{
						goto IL_00b4;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00ea;
			}
			ex2 = null;
			IL_00ea:
			if (enumerator != null)
			{
				timelineClip = null;
				goto IL_010c;
			}
			timelineClip = null;
			goto IL_011b;
			IL_00b4:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_010c;
			}
			ex2 = null;
			IL_011b:
			if (ex2 == null)
			{
				return timelineClip;
			}
			throw ex2;
			IL_010c:
			enumerator.Dispose();
			goto IL_011b;
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			if (!(_playableDirector == null))
			{
				StopVoice();
			}
		}

		private void StopVoice()
		{
			if (_playbackVoiceId != 0)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopVoice(_playbackVoiceId);
				_playbackVoiceId = 0u;
			}
		}

		private void PlayVoice(string cueName, global::UnityEngine.Playables.Playable playable)
		{
			if (string.IsNullOrEmpty(cueName))
			{
				object[] array = new object[1];
				if (cueName != null)
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("指定されたVoiceは存在しませんでした", array);
				}
				else
				{
					array[0] = cueName;
					global::CP.LogUtility.LogError("指定されたVoiceは存在しませんでした", array);
				}
			}
			else
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ExistsCueName(cueName))
				{
					return;
				}
				double time = playable.GetGraph().GetRootPlayable(0).GetTime();
				double start = _currentClip.start;
				_playbackVoiceId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoiceForMysekai(cueName, (float)((double)(float)time - start), 1f, (global::CriWare.CriAtomExOutputAnalyzer analyzer) =>
				{
					global::Sekai.Mysekai.NPCAvatarView nPCAvatarView = GetNPCAvatarView();
					if (!(nPCAvatarView == null))
					{
						nPCAvatarView.SetLipSyncEnabled(isEnabled: true, analyzer);
					}
				}, PlayVoiceOnFinish, PlayVoiceOnFinish);
			}
		}

		private global::Sekai.Mysekai.NPCAvatarView GetNPCAvatarView()
		{
			if (NPCAvatarViewReference == null)
			{
				return null;
			}
			return NPCAvatarViewReference;
		}

		private void PlayVoiceOnFinish()
		{
			global::Sekai.Mysekai.NPCAvatarView nPCAvatarView = GetNPCAvatarView();
			if (!(nPCAvatarView == null))
			{
				nPCAvatarView.SetLipSyncEnabled(isEnabled: false);
				_isPlayingVoice = false;
			}
		}
	}
}
