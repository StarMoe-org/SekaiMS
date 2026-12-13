using ReSekai.Decompiler;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class LoopParticleControlBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.GameObject _targetGameObject;

		private global::UnityEngine.ParticleSystem[] _particleSystems;

		private global::UnityEngine.ParticleSystem _rootParticle;

		private float[] _originalDurations;

		private bool _isIncludedLoop;

		private float _playablePreTime;

		private bool _isInitialized;

		private bool _hasPlayed;

		public override void OnPlayableCreate(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableCreate(playable);
			_isInitialized = false;
		}

		public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStart(playable);
			InitializeParticleSystems();
			_hasPlayed = false;
		}

		private void InitializeParticleSystems()
		{
			if (_targetGameObject == null || _isInitialized)
			{
				return;
			}
			_particleSystems = _targetGameObject.GetComponentsInChildren<global::UnityEngine.ParticleSystem>();
			global::UnityEngine.ParticleSystem[] particleSystems = _particleSystems;
			if (particleSystems == null)
			{
				return;
			}
			int num = particleSystems.Length;
			if (num == 0)
			{
				return;
			}
			_originalDurations = new float[num];
			global::UnityEngine.ParticleSystem[] particleSystems2 = _particleSystems;
			_isIncludedLoop = false;
			int num2 = 0;
			long num3 = 0L;
			while (num2 < particleSystems2.Length)
			{
				global::UnityEngine.ParticleSystem particleSystem = particleSystems2[(nint)num3];
				_originalDurations[(nint)num3] = particleSystem.main.duration;
				if (num2 == 0)
				{
					_rootParticle = particleSystem;
					_rootParticle.Stop();
				}
				if (particleSystem.main.loop)
				{
					_isIncludedLoop = true;
				}
				particleSystems2 = _particleSystems;
				num2++;
				num3++;
			}
			_isInitialized = true;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (_targetGameObject == null)
			{
				return;
			}
			InitializeParticleSystems();
			global::UnityEngine.ParticleSystem[] particleSystems = _particleSystems;
			if (particleSystems == null || particleSystems.Length == 0)
			{
				return;
			}
			if (!_targetGameObject.activeSelf)
			{
				_targetGameObject.SetActive(value: true);
			}
			double time = playable.GetTime();
			if (_particleSystems != null && !_isIncludedLoop)
			{
				double duration = playable.GetDuration();
				global::UnityEngine.ParticleSystem[] particleSystems2 = _particleSystems;
				int num = 0;
				long num2 = 0L;
				while (num < particleSystems2.Length)
				{
					global::UnityEngine.ParticleSystem.MainModule main = particleSystems2[(nint)num2].main;
					main.duration = (float)duration - (float)time;
					particleSystems2 = _particleSystems;
					num++;
					num2++;
				}
			}
			if (global::UnityEngine.Application.isPlaying)
			{
				if (!(_rootParticle != null))
				{
					_playablePreTime = (float)time;
					return;
				}
				float num3;
				if (!_isIncludedLoop)
				{
					num3 = (float)time;
				}
				else
				{
					float[] originalDurations = _originalDurations;
					if (originalDurations == null)
					{
						num3 = (float)time;
					}
					else if (originalDurations.Length == 0)
					{
						num3 = (float)time;
					}
					else
					{
						float num4 = originalDurations[0];
						num3 = ((num4 > 0f) ? global::ReSekai.Decompiler.NativeImports.fmodf((float)time, num4) : ((float)time));
					}
				}
				if (_hasPlayed)
				{
					if (num3 > 0.1f)
					{
						_rootParticle.Simulate(num3, withChildren: true, restart: true);
					}
					_rootParticle.Play();
					_playablePreTime = (float)time;
				}
				else
				{
					_rootParticle.Play(withChildren: true);
					_hasPlayed = true;
					_playablePreTime = (float)time;
				}
			}
			else
			{
				_playablePreTime = (float)time;
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			if (!(_targetGameObject == null) && playable.GetPlayState() == global::UnityEngine.Playables.PlayState.Paused && global::UnityEngine.Application.isPlaying && _rootParticle != null)
			{
				_rootParticle.Stop();
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (_targetGameObject == null || _rootParticle == null)
			{
				return;
			}
			if (!global::UnityEngine.Application.isPlaying)
			{
				double time = playable.GetTime();
				float playablePreTime = _playablePreTime;
				if ((float)time - playablePreTime == 0f)
				{
					global::UnityEngine.ParticleSystem rootParticle = _rootParticle;
					if (_hasPlayed)
					{
						rootParticle.Simulate((float)time - playablePreTime, withChildren: true, restart: false);
						return;
					}
					rootParticle.Simulate((float)time - playablePreTime, withChildren: true, restart: true);
					_hasPlayed = true;
				}
				else
				{
					_rootParticle.Simulate((float)time - playablePreTime, withChildren: true, restart: false);
				}
				_playablePreTime = (float)time;
			}
			base.ProcessFrame(playable, info, playerData);
		}

		public void SetTargetGameObject(global::UnityEngine.GameObject obj)
		{
			_targetGameObject = obj;
		}
	}
}
