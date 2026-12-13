using System;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class FixtureCharacterEmoticonBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private FixtureCharacterEmoticonTrack _track;

		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		private bool _isLoading;

		private global::Sekai.Mysekai.FixtureView _fixtureView;

		public void Initialize(FixtureCharacterEmoticonTrack track, global::UnityEngine.Playables.PlayableDirector playableDirector)
		{
			_track = track;
			_playableDirector = playableDirector;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			ShowEmoticon(playable).Forget();
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableDestroy(playable);
			TryClearEmoticon();
		}

		private global::Sekai.Mysekai.FixtureView GetFixture()
		{
			global::Sekai.Mysekai.FixtureIdleAnimation bindingFixtureCharacter = GetBindingFixtureCharacter();
			if (bindingFixtureCharacter == null)
			{
				return null;
			}
			global::Sekai.Mysekai.FixtureView component = bindingFixtureCharacter.GetComponent<global::Sekai.Mysekai.FixtureView>();
			return (!(component == null)) ? component : null;
		}

		private global::Sekai.Mysekai.FixtureIdleAnimation GetBindingFixtureCharacter()
		{
			if (_playableDirector == null)
			{
				return null;
			}
			UnityEngine.Object genericBinding = _playableDirector.GetGenericBinding(_track);
			if (genericBinding is null)
			{
				return null;
			}
			if (!(genericBinding is global::Sekai.Mysekai.FixtureIdleAnimation))
			{
				return null;
			}
			return genericBinding as global::Sekai.Mysekai.FixtureIdleAnimation;
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowEmoticon(global::UnityEngine.Playables.Playable playable, bool isPlaySE = true)
		{
			if (_isLoading)
			{
				return;
			}
			float time = (float)playable.GetGraph().GetRootPlayable(0).GetTime();
			global::UnityEngine.Timeline.TimelineClip timelineClip = _track.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) =>
			{
				return this.IsCurrentTargetClip(clip, time);
			});
			if (timelineClip == null)
			{
				return;
			}
			UnityEngine.Object asset = timelineClip.asset;
			FixtureCharacterEmoticonClip fixtureCharacterEmoticonClip = ((asset is null || !(asset is FixtureCharacterEmoticonClip)) ? null : (asset as FixtureCharacterEmoticonClip));
			if (!(fixtureCharacterEmoticonClip == null))
			{
				_fixtureView = GetFixture();
				if (!global::CP.GameObjectUtility.IsNull(_fixtureView))
				{
					_isLoading = true;
					string[] emoticonNameList = fixtureCharacterEmoticonClip.EmoticonNameList;
					await _fixtureView.ShowEmoticonAsync((emoticonNameList == null) ? null : emoticonNameList[fixtureCharacterEmoticonClip.SelectIndex], isPlaySE);
					_isLoading = false;
				}
			}
		}

		private bool IsCurrentTargetClip(global::UnityEngine.Timeline.TimelineClip clip, float time)
		{
			double start = clip.start;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			if (!(global::System.Math.Abs((float)start - time) < epsilon) || !(clip.end > (double)time))
			{
				double start2 = clip.start;
				if (start2 < (double)time)
				{
					double end = clip.end;
					float epsilon2 = global::UnityEngine.Mathf.Epsilon;
					if (global::System.Math.Abs((float)end - time) < epsilon2)
					{
						return true;
					}
					start2 = clip.start;
				}
				if (start2 < (double)time)
				{
					return clip.end > (double)time;
				}
				return false;
			}
			return true;
		}

		private void TryClearEmoticon()
		{
			if (!global::CP.GameObjectUtility.IsNull(_fixtureView))
			{
				_fixtureView.DeleteEmoticon();
				_fixtureView = null;
			}
		}
	}
}
