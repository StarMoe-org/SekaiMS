using System.Collections.Generic;
using CP;
using Sekai.Extensions;
using Sekai.Mysekai;
using Sekai.Mysekai.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Scripts
{
	public class FixtureIdleAnimationController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		private global::UnityEngine.Timeline.TimelineAsset _timelineAsset;

		private global::System.Collections.Generic.HashSet<string> _seBundleList = new global::System.Collections.Generic.HashSet<string>();

		public void Setup()
		{
			global::UnityEngine.Playables.PlayableAsset playableAsset = _playableDirector.playableAsset;
			global::UnityEngine.Timeline.TimelineAsset timelineAsset = ((playableAsset is null) ? null : (playableAsset as global::UnityEngine.Timeline.TimelineAsset));
			if (timelineAsset == null)
			{
				global::UnityEngine.Playables.PlayableDirector playableDirector = _playableDirector;
				global::CP.LogUtility.OnError("TimelineAsset is null. PlayableDirector: " + playableDirector.name);
			}
			else
			{
				_timelineAsset = timelineAsset;
				LoadSoundData();
			}
		}

		public void SetPlayableDirector(global::UnityEngine.Playables.PlayableDirector playableDirector)
		{
			_playableDirector = playableDirector;
		}

		public void BindAnimator(global::Sekai.Mysekai.FixtureIdleAnimation fixtureIdleAnimation)
		{
			if (_timelineAsset == null)
			{
				return;
			}
			global::Sekai.Mysekai.FixtureIdleAnimationItem componentInChildren = fixtureIdleAnimation.GetComponentInChildren<global::Sekai.Mysekai.FixtureIdleAnimationItem>();
			foreach (global::UnityEngine.Timeline.TrackAsset outputTrack in _timelineAsset.GetOutputTracks())
			{
				if (outputTrack is null)
				{
					continue;
				}
				if (outputTrack is global::Sekai.Mysekai.Timeline.FixtureIdleAnimationTrack)
				{
					_playableDirector.SetGenericBinding(outputTrack as global::Sekai.Mysekai.Timeline.FixtureIdleAnimationTrack, fixtureIdleAnimation.Animator);
				}
				if (outputTrack is global::Sekai.Mysekai.Timeline.FixtureIdleAnimationItemTrack)
				{
					global::Sekai.Mysekai.Timeline.FixtureIdleAnimationItemTrack key = outputTrack as global::Sekai.Mysekai.Timeline.FixtureIdleAnimationItemTrack;
					if (!(componentInChildren == null))
					{
						_playableDirector.SetGenericBinding(key, componentInChildren.Animator);
					}
				}
			}
		}

		public void BindFixtureCharacter(global::Sekai.Mysekai.FixtureIdleAnimation fixtureIdleAnimation)
		{
			if (_timelineAsset == null)
			{
				return;
			}
			global::Sekai.Mysekai.FixtureIdleAnimationItem componentInChildren = fixtureIdleAnimation.GetComponentInChildren<global::Sekai.Mysekai.FixtureIdleAnimationItem>();
			foreach (global::UnityEngine.Playables.PlayableBinding output in _timelineAsset.outputs)
			{
				if (output.outputTargetType == typeof(global::Sekai.Mysekai.FixtureIdleAnimation))
				{
					_playableDirector.SetGenericBinding(output.sourceObject, fixtureIdleAnimation);
				}
				if (output.outputTargetType == typeof(global::Sekai.Mysekai.FixtureIdleAnimationItem) && !(componentInChildren == null))
				{
					_playableDirector.SetGenericBinding(output.sourceObject, componentInChildren);
				}
			}
		}

		private void LoadSoundData()
		{
			_seBundleList = CollectSeBundle();
			if (_seBundleList.IsNullOrEmpty())
			{
				return;
			}
			foreach (string seBundle in _seBundleList)
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(seBundle))
				{
					bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(seBundle, unloadAssetLoader: false);
				}
			}
		}

		public void Play()
		{
			if (!(_playableDirector == null))
			{
				_playableDirector.Play();
			}
		}

		public void Stop()
		{
			if (!(_playableDirector == null))
			{
				_playableDirector.Stop();
			}
		}

		public bool IsAnimation()
		{
			if (_playableDirector.extrapolationMode == global::UnityEngine.Playables.DirectorWrapMode.None)
			{
				return _playableDirector.state == global::UnityEngine.Playables.PlayState.Playing;
			}
			return true;
		}

		private global::System.Collections.Generic.HashSet<string> CollectSeBundle()
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			if (_timelineAsset == null)
			{
				global::CP.LogUtility.LogError("TimelineAssetではありません");
				return hashSet;
			}
			foreach (global::UnityEngine.Timeline.TrackAsset outputTrack in _timelineAsset.GetOutputTracks())
			{
				foreach (global::UnityEngine.Timeline.TimelineClip clip in outputTrack.GetClips())
				{
					global::UnityEngine.Object asset = clip.asset;
					global::Sekai.Mysekai.Timeline.SEClip sEClip = ((asset is null || !(asset is global::Sekai.Mysekai.Timeline.SEClip)) ? null : (asset as global::Sekai.Mysekai.Timeline.SEClip));
					if (!(sEClip == null) && !sEClip.AssetBundleName.IsNullOrEmpty())
					{
						bool flag = hashSet.Add(sEClip.AssetBundleName);
					}
				}
			}
			return hashSet;
		}

		private void OnDestroy()
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.ExistsInstance || _seBundleList.IsNullOrEmpty())
			{
				return;
			}
			foreach (string seBundle in _seBundleList)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(seBundle);
			}
		}
	}
}
