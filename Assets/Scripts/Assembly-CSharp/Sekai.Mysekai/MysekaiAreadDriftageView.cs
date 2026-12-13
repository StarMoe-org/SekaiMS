using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class MysekaiAreadDriftageView : HarvestBaseView, ISingleActionObject
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _driftageObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _driftageStayEffect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AI.NavMeshObstacle _navmeshObstacle;

		private static readonly int BreakAnimationHash = global::UnityEngine.Animator.StringToHash("IsBreak");

		public override void Setup(MysekaiUniqueID uid, bool isRareFixture, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionEnterFunction = null, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionExitFunction = null)
		{
			base.Setup(uid, isRareFixture, onPlayerCollisionEnterFunction, onPlayerCollisionExitFunction);
			if (_driftageStayEffect != null)
			{
				_driftageStayEffect.Play();
			}
		}

		public override global::Cysharp.Threading.Tasks.UniTask OnPlayerActionStart(float animationSpeed)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_broken_barrel");
			_animator.speed = animationSpeed;
			_animator.SetBool(BreakAnimationHash, value: true);
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask ChangeAfterObject()
		{
			if (_navmeshObstacle != null)
			{
				_navmeshObstacle.enabled = false;
			}
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
			_driftageObject.SetActive(value: false);
			_driftageStayEffect.Stop();
		}

		public override void ForceChangeAfterObject()
		{
			ChangeAfterObject().Forget();
		}

		public void PlayDamageEffect()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.DeleteBarrel, transform.position);
		}

		public void PlaySE()
		{
			if (!(_driftageObject == null))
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
