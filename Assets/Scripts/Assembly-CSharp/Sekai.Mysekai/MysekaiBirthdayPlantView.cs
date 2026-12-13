using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiBirthdayPlantView : HarvestBaseView, ISingleActionObject
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _objectPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _objectParticle;

		public global::UnityEngine.GameObject ObjectPrefab
		{
			get
			{
				return _objectPrefab;
			}
			set
			{
				_objectPrefab = value;
			}
		}

		public global::UnityEngine.ParticleSystem ObjectParticle
		{
			get
			{
				return _objectParticle;
			}
			set
			{
				_objectParticle = value;
			}
		}

		public override void Setup(MysekaiUniqueID uid, bool isRareFixture, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionEnterFunction = null, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionExitFunction = null)
		{
			base.Setup(uid, isRareFixture, onPlayerCollisionEnterFunction, onPlayerCollisionExitFunction);
			if (_objectParticle != null)
			{
				_objectParticle.Play();
			}
		}

		public override async global::Cysharp.Threading.Tasks.UniTask OnPlayerActionStart(float animationSpeed)
		{
			if (_objectParticle != null)
			{
				_objectParticle.Stop();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_pick_birthday_plant");
		}

		public override global::Cysharp.Threading.Tasks.UniTask ChangeAfterObject()
		{
			_objectParticle.Stop();
			_objectPrefab.SetActive(value: false);
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public override void ForceChangeAfterObject()
		{
			ChangeAfterObject().Forget();
		}

		public void PlayDamageEffect()
		{
		}

		public void PlaySE()
		{
		}

		public void BoostOrEnhanceStaminaDamageEffect()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.UseBoostOrEnhanceStaminaObjectHitEffect_1, transform.position);
		}

		public void OnCollisionEnter()
		{
		}

		public void OnCollisionExit()
		{
		}

		public global::Cysharp.Threading.Tasks.UniTask PostStartAction()
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}
	}
}
