using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiAreaJunkView : HarvestBaseView, ISingleActionObject
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _junkPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _junkStayEffect;

		public global::UnityEngine.GameObject JunkPrefab
		{
			get
			{
				return _junkPrefab;
			}
			set
			{
				_junkPrefab = value;
			}
		}

		public global::UnityEngine.ParticleSystem JunkStayEffect
		{
			get
			{
				return _junkStayEffect;
			}
			set
			{
				_junkStayEffect = value;
			}
		}

		public override void Setup(MysekaiUniqueID uid, bool isRareFixture, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionEnterFunction = null, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionExitFunction = null)
		{
			base.Setup(uid, isRareFixture, onPlayerCollisionEnterFunction, onPlayerCollisionExitFunction);
			_junkStayEffect.Play();
		}

		public override global::Cysharp.Threading.Tasks.UniTask OnPlayerActionStart(float animationSpeed)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_rustle");
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask ChangeAfterObject()
		{
			_junkPrefab.SetActive(value: false);
			_junkStayEffect.Stop();
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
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
			if (!(_junkPrefab == null))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_pick_item");
			}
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
