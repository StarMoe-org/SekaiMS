using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public abstract class ManagedEffect : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.ParticleSystem _particleSystem;

		public EffectModel Model { get; protected set; }

		public EffectType EffectType => Model.EffectType;

		public bool IsActive { get; protected set; }

		public abstract void Emit(EffectModel model);

		protected void Play(EffectModel model)
		{
			Model = model;
			IsActive = true;
			gameObject.SetActive(value: true);
			_particleSystem.Play();
		}

		public void Pause()
		{
			global::UnityEngine.ParticleSystem particleSystem = _particleSystem;
			IsActive = false;
			particleSystem.Pause();
		}

		public void Stop()
		{
			global::UnityEngine.ParticleSystem particleSystem = _particleSystem;
			IsActive = false;
			particleSystem.Stop();
			Model?.OnStop?.Invoke(this);
		}

		public virtual void Finish()
		{
			EffectModel effectModel = Model;
			if (effectModel != null)
			{
				global::System.Action<global::Sekai.Mysekai.ManagedEffect> onFinish = effectModel.OnFinish;
				if (onFinish == null)
				{
					gameObject.SetActive(value: false);
					return;
				}
				onFinish(this);
			}
			gameObject.SetActive(value: false);
		}
	}
}
