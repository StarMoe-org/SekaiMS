using CP;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class BodyLinkEffectBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private BodyLinkEffectClip _clip;

		private BodyLinkEffectTrack _track;

		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		private global::UnityEngine.GameObject _effectInstance;

		private global::UnityEngine.ParticleSystem _rootParticle;

		public void Initialize(BodyLinkEffectClip clip)
		{
			_clip = clip;
		}

		internal void BindContext(BodyLinkEffectTrack track, global::UnityEngine.Playables.PlayableDirector playableDirector)
		{
			_track = track;
			_playableDirector = playableDirector;
			if (_playableDirector != null)
			{
				_playableDirector.stopped += DestroyEffectInstance;
			}
		}

		public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStart(playable);
			SpawnEffect();
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (_effectInstance != null)
			{
				_effectInstance.SetActive(value: true);
			}
			else
			{
				SpawnEffect();
			}
			PlayEffect(default);
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			if (_effectInstance != null)
			{
				_effectInstance.SetActive(value: false);
			}
			if (_rootParticle != null)
			{
				_rootParticle.Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
			}
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableDestroy(playable);
			if (_playableDirector != null)
			{
				_playableDirector.stopped -= DestroyEffectInstance;
			}
			DestroyEffectInstance(null);
		}

		private void DestroyEffectInstance(global::UnityEngine.Playables.PlayableDirector director)
		{
			if (_effectInstance != null)
			{
				global::UnityEngine.Object.DestroyImmediate(_effectInstance);
				_effectInstance = null;
				_rootParticle = null;
			}
		}

		private void SpawnEffect()
		{
			if (_clip == null || _clip.effectPrefab == null || _effectInstance != null)
			{
				return;
			}
			global::Sekai.Mysekai.PlayerAvatarView playerAvatarView = GetPlayerAvatarView();
			if (playerAvatarView == null)
			{
				return;
			}
			global::UnityEngine.Transform transform = _clip.target switch
			{
				BodyLinkEffectClip.LinkTarget.Root => playerAvatarView.AvatarRoot, 
				BodyLinkEffectClip.LinkTarget.Hip => playerAvatarView.GetAvatarHip(), 
				BodyLinkEffectClip.LinkTarget.Head => playerAvatarView.GetAvatarHead(), 
				_ => null, 
			};
			if (transform == null)
			{
				global::CP.LogUtility.LogError("BodyLinkEffect: 紐付け先のTransformが見つかりませんでした");
				return;
			}
			_effectInstance = global::CP.GameObjectUtility.Instantiate(_clip.effectPrefab, transform);
			_effectInstance.transform.localPosition = global::UnityEngine.Vector3.zero;
			_effectInstance.transform.localRotation = global::UnityEngine.Quaternion.identity;
			global::UnityEngine.ParticleSystem[] componentsInChildren = _effectInstance.GetComponentsInChildren<global::UnityEngine.ParticleSystem>();
			if (componentsInChildren != null)
			{
				if (componentsInChildren.Length == 0)
				{
					_rootParticle = null;
				}
				else
				{
					_rootParticle = componentsInChildren[0];
					_rootParticle.Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
					_rootParticle.randomSeed = 0u;
				}
			}
			else
			{
				_rootParticle = null;
			}
			_effectInstance.SetActive(value: false);
		}

		private void PlayEffect(global::UnityEngine.Playables.Playable playable)
		{
			if (!(_rootParticle == null))
			{
				_rootParticle.Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
				_rootParticle.randomSeed = 0u;
				_rootParticle.Play();
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::Sekai.Mysekai.PlayerAvatarView GetPlayerAvatarView()
		{
			if (!(_track == null))
			{
				if (_playableDirector == null)
				{
					return null;
				}
				global::Sekai.Mysekai.PlayerAvatarView bindingCharacter = _track.GetBindingCharacter();
				return (!(bindingCharacter != null)) ? null : bindingCharacter;
			}
			return null;
		}
	}
}
