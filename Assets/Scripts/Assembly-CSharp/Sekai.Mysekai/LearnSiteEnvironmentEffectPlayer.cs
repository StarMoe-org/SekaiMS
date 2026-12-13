using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class LearnSiteEnvironmentEffectPlayer
	{
		private readonly global::Sekai.ApiData.MasterMysekaiPhenomena _phenomena;

		private readonly FieldCamera _fieldCamera;

		public LearnSiteEnvironmentEffectPlayer(global::Sekai.ApiData.MasterMysekaiPhenomena phenomena)
		{
			_phenomena = phenomena;
		}

		public async global::Cysharp.Threading.Tasks.UniTask Play()
		{
			global::System.Threading.CancellationToken token = default;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.LearnSiteEnvironment);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(1.2999999523162842), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			bool isFinished = false;
			HarvestUtility.ShowLearnPhenomenaDialog(_phenomena, () =>
			{
				isFinished = true;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.Normal);
		}
	}
}
