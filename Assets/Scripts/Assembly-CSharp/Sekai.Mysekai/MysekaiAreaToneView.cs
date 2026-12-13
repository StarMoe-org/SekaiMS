using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiAreaToneView : HarvestBaseView, ISingleActionObject
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _toneFieldEffect;

		private string _getToneSeName;

		private uint _toneSEId;

		private global::System.Threading.CancellationTokenSource _toneEffectWaitCancellationTokenSource;

		private global::System.Threading.CancellationTokenSource _toneAreaBGMCancellationTokenSource;

		public override void Setup(MysekaiUniqueID uid, bool isRareFixture, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionEnterFunction = null, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionExitFunction = null)
		{
			base.Setup(uid, isRareFixture, onPlayerCollisionEnterFunction, onPlayerCollisionExitFunction);
			HarvestObjectModel harvestObjectModel = HarvestObjectDataManager.Instance.GetHarvestObjectModel(uid);
			if (harvestObjectModel != null)
			{
				_getToneSeName = "se_" + harvestObjectModel.AssetBundleName;
			}
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _toneEffectWaitCancellationTokenSource);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _toneAreaBGMCancellationTokenSource);
		}

		public override global::Cysharp.Threading.Tasks.UniTask OnPlayerActionStart(float animationSpeed)
		{
			_toneSEId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayEnvironmentSE(_getToneSeName, 0f, 1f, 6);
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask ChangeAfterObject()
		{
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(HarvestUtility.GetHarvestActionTime(null, global::Sekai.MysekaiSiteHarvestFixtureType.tone)), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _toneEffectWaitCancellationTokenSource.Token).SuppressCancellationThrow();
			_toneFieldEffect.Stop();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(_toneSEId);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.StartFade(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.InitialVolume).Forget();
		}

		public override void ForceChangeAfterObject()
		{
			_toneFieldEffect.Stop();
		}

		public void PlayDamageEffect()
		{
			_toneFieldEffect.Stop();
		}

		public void PlaySE()
		{
		}

		public void BoostOrEnhanceStaminaDamageEffect()
		{
		}

		public void OnCollisionEnter()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _toneAreaBGMCancellationTokenSource);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.StartFade(0f).Forget();
		}

		public void OnCollisionExit()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _toneAreaBGMCancellationTokenSource);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.StartFade(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.InitialVolume).Forget();
		}

		public global::Cysharp.Threading.Tasks.UniTask PostStartAction()
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public override void Dispose()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _toneAreaBGMCancellationTokenSource);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _toneEffectWaitCancellationTokenSource);
		}
	}
}
