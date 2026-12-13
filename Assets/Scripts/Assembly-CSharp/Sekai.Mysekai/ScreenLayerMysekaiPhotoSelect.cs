using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiPhotoSelect : global::Sekai.ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private MysekaiPhotoSelectPresenter _photoSelectPresenter;

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			OnBootAsync(bootArg).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnBootAsync(global::Sekai.ScreenLayer.BootArgBase _)
		{
			await _photoSelectPresenter.SetupAsync();
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			global::Cysharp.Threading.Tasks.UniTask<bool> uniTask = _photoSelectPresenter.PlayAnimationAsync(this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			_photoSelectPresenter.Dispose();
		}

		protected override void OnExitScene()
		{
		}
	}
}
