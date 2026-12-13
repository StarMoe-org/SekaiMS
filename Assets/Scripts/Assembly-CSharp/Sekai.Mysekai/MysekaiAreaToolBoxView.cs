using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiAreaToolBoxView : HarvestBaseView, ISingleActionObject
	{
		private static readonly int OpenAnimationHash = global::UnityEngine.Animator.StringToHash("IsOpen");

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _junkPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _junkNormalCutEffect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		public override void Setup(MysekaiUniqueID uid, bool isRareFixture, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionEnterFunction = null, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionExitFunction = null)
		{
			base.Setup(uid, isRareFixture, onPlayerCollisionEnterFunction, onPlayerCollisionExitFunction);
			_junkNormalCutEffect.Play();
		}

		public override async global::Cysharp.Threading.Tasks.UniTask OnPlayerActionStart(float animationSpeed)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_tresure_open");
			_animator.speed = animationSpeed;
			_animator.SetBool(OpenAnimationHash, value: true);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
			_junkPrefab.SetActive(value: false);
			_junkNormalCutEffect.Stop();
		}

		public override async global::Cysharp.Threading.Tasks.UniTask ChangeAfterObject()
		{
			await ChangeAfterObjectImpl();
		}

		public override void ForceChangeAfterObject()
		{
			ChangeAfterObjectImpl(immediate: true).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ChangeAfterObjectImpl(bool immediate = false)
		{
			if (!immediate)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy());
			}
			_junkPrefab.SetActive(value: false);
			if (_junkNormalCutEffect != null)
			{
				_junkNormalCutEffect.Stop();
			}
		}

		public void PlayDamageEffect()
		{
		}

		public void PlaySE()
		{
		}

		public void BoostOrEnhanceStaminaDamageEffect()
		{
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
