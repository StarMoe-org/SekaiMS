using System;
using System.Linq;
using CP;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Mysekai.Timeline
{
	public class PlayerEmoticonBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private PlayerEmoticonTrack _playerEmoticonTrack;

		private global::UnityEngine.Animator _animator;

		private double _startTime;

		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		private global::Sekai.Mysekai.AvatarEmoticonSpriteView _avatarEmoticonSpriteView;

		public void Initialize(PlayerEmoticonTrack playerEmoticonTrack, global::UnityEngine.Playables.PlayableDirector playableDirector)
		{
			_playerEmoticonTrack = playerEmoticonTrack;
			_playableDirector = playableDirector;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			_avatarEmoticonSpriteView = CreateAvatarEmoticonSpriteView(playable);
			_animator = _avatarEmoticonSpriteView.GetComponentInChildren<global::UnityEngine.Animator>();
			_avatarEmoticonSpriteView.gameObject.SetActive(value: true);
			if (!(_avatarEmoticonSpriteView == null))
			{
				_avatarEmoticonSpriteView.transform.localRotation = global::UnityEngine.Quaternion.identity;
				_startTime = playable.GetGraph().GetRootPlayable(0).GetTime();
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			TryClearEmoticon(playable);
		}

		private global::Sekai.Mysekai.AvatarEmoticonSpriteView CreateAvatarEmoticonSpriteView(global::UnityEngine.Playables.Playable playable, bool isPlaySE = true)
		{
			float time = (float)playable.GetGraph().GetRootPlayable(0).GetTime();
			global::UnityEngine.Timeline.TimelineClip timelineClip = _playerEmoticonTrack.GetClips().FirstOrDefault((global::UnityEngine.Timeline.TimelineClip clip) =>
			{
				float num = time;
				return clip.start < (double)num && clip.end > (double)time;
			});
			global::Sekai.Mysekai.AvatarEmoticonSpriteView result = null;
			UnityEngine.Object asset = timelineClip.asset;
			CreateEffectObject((asset is null) ? null : (asset as PlayerEmoticonClip), (global::Sekai.Mysekai.AvatarEmoticonSpriteView playerEmoticon) =>
			{
				if (playerEmoticon != null)
				{
					result = playerEmoticon;
				}
			}, isPlaySE);
			return result;
		}

		private global::Sekai.Mysekai.PlayerAvatarView GetPlayerAvatarView()
		{
			global::Sekai.Mysekai.PlayerAvatarView bindingCharacter = GetBindingCharacter();
			return (!(bindingCharacter == null)) ? bindingCharacter : null;
		}

		private global::Sekai.Mysekai.PlayerAvatarView GetBindingCharacter()
		{
			if (_playableDirector == null)
			{
				return null;
			}
			UnityEngine.Object genericBinding = _playableDirector.GetGenericBinding(_playerEmoticonTrack);
			if (genericBinding is null)
			{
				return null;
			}
			if (!(genericBinding is global::Sekai.Mysekai.PlayerAvatarView))
			{
				return null;
			}
			return genericBinding as global::Sekai.Mysekai.PlayerAvatarView;
		}

		private void CreateEffectObject(PlayerEmoticonClip clip, global::System.Action<global::Sekai.Mysekai.AvatarEmoticonSpriteView> callback, bool isPlaySE = true)
		{
			global::Sekai.Mysekai.PlayerAvatarView playerAvatarView = GetPlayerAvatarView();
			if (!global::CP.GameObjectUtility.IsNull(playerAvatarView))
			{
				ShowPlayerEmoticon(playerAvatarView, clip, callback, isPlaySE);
			}
		}

		private async void ShowPlayerEmoticon(global::Sekai.Mysekai.PlayerAvatarView playerAvatarView, PlayerEmoticonClip clip, global::System.Action<global::Sekai.Mysekai.AvatarEmoticonSpriteView> callback, bool isPlaySE = true)
		{
			string[] playerEmoticonNames = clip.PlayerEmoticonNames;
			if (string.IsNullOrEmpty((playerEmoticonNames == null) ? null : playerEmoticonNames[clip.SelectIndex]))
			{
				return;
			}
			string[] playerEmoticonNames2 = clip.PlayerEmoticonNames;
			global::Sekai.Mysekai.IAvatarEmoticonView avatarEmoticonView = await global::Sekai.Mysekai.EmoticonFactory.CreateEmoticonAsync((playerEmoticonNames2 == null) ? null : playerEmoticonNames2[clip.SelectIndex]);
			global::Sekai.Mysekai.AvatarEmoticonSpriteView avatarEmoticonSpriteView;
			if (avatarEmoticonView == null)
			{
				avatarEmoticonSpriteView = null;
			}
			else
			{
				bool flag = avatarEmoticonView is global::Sekai.Mysekai.AvatarEmoticonSpriteView;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				avatarEmoticonSpriteView = avatarEmoticonView as global::Sekai.Mysekai.AvatarEmoticonSpriteView;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			if (global::UnityEngine.Application.isPlaying)
			{
				playerAvatarView.ShowEmoticon(avatarEmoticonSpriteView, global::UnityEngine.Camera.main, isPlaySE);
			}
			else
			{
				playerAvatarView.ShowEmoticon(avatarEmoticonSpriteView, null, isPlaySE);
			}
			clip.EffectObject = avatarEmoticonSpriteView.gameObject;
			avatarEmoticonSpriteView.gameObject.SetActive(value: false);
			callback?.Invoke(avatarEmoticonSpriteView);
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (_animator != null)
			{
				if (global::UnityEngine.Application.isPlaying)
				{
					base.ProcessFrame(playable, info, playerData);
					return;
				}
				SimulateSpriteEmoticonAnimation(playable);
			}
			base.ProcessFrame(playable, info, playerData);
		}

		private void SimulateSpriteEmoticonAnimation(global::UnityEngine.Playables.Playable playable)
		{
			double time = playable.GetGraph().GetRootPlayable(0).GetTime();
			double duration = playable.GetDuration();
			global::UnityEngine.Animator animator = _animator;
			double startTime = _startTime;
			global::UnityEngine.AnimationClip[] animationClips = animator.runtimeAnimatorController.animationClips;
			global::UnityEngine.AnimationClip animationClip = animationClips.FirstOrDefault((global::UnityEngine.AnimationClip clip) => clip.name.Contains("_start"));
			global::UnityEngine.AnimationClip animationClip2 = animationClips.FirstOrDefault((global::UnityEngine.AnimationClip clip) => clip.name.Contains("_loop"));
			global::UnityEngine.AnimationClip animationClip3 = animationClips.FirstOrDefault((global::UnityEngine.AnimationClip clip) => clip.name.Contains("_end"));
			float length = animationClip.length;
			global::UnityEngine.AnimationClip animationClip4;
			global::UnityEngine.GameObject gameObject;
			float time2;
			if (!((float)((double)(float)time - startTime) / (float)duration <= length / (float)duration))
			{
				float length2 = animationClip3.length;
				global::UnityEngine.Animator animator2 = _animator;
				if (!((float)((double)(float)time - startTime) / (float)duration >= 1f - length2 / (float)duration))
				{
					animator2.Play(animationClip2.name);
					int num = animationClips.ToList().IndexOf(animationClip2);
					int num2 = animationClips.Length;
					global::UnityEngine.Animator animator3 = _animator;
					animationClip4 = animationClips[num];
					gameObject = animator3.gameObject;
					time2 = (float)((double)(float)time - startTime) / (float)duration;
				}
				else
				{
					animator2.Play(animationClip3.name);
					float length3 = animationClip3.length;
					float length4 = animationClip3.length;
					int num3 = animationClips.ToList().IndexOf(animationClip3);
					int num4 = animationClips.Length;
					global::UnityEngine.Animator animator4 = _animator;
					animationClip4 = animationClips[num3];
					gameObject = animator4.gameObject;
					time2 = (float)((double)(float)time - startTime - (double)((float)duration - length3)) / length4;
				}
			}
			else
			{
				_animator.Play(animationClip.name, 0);
				float length5 = animationClip.length;
				int num5 = animationClips.ToList().IndexOf(animationClip);
				int num6 = animationClips.Length;
				global::UnityEngine.Animator animator5 = _animator;
				animationClip4 = animationClips[num5];
				gameObject = animator5.gameObject;
				time2 = (float)((double)(float)time - startTime) / length5;
			}
			animationClip4.SampleAnimation(gameObject, time2);
		}

		private void TryClearEmoticon(global::UnityEngine.Playables.Playable playable)
		{
			if (!global::CP.GameObjectUtility.IsNull(_avatarEmoticonSpriteView))
			{
				double time = playable.GetTime();
				_avatarEmoticonSpriteView.Dispose();
			}
		}
	}
}
