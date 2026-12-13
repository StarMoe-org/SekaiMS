using Cysharp.Threading.Tasks;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMysekaiPhotoAlbum : ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.MysekaiPhotoAlbumPresenter _photoAlbumPresenter;

		protected override void OnBoot(BootArgBase bootArg)
		{
			global::Sekai.Mysekai.MysekaiUtility.HideMysekaiMultiplayUI();
			OnBootAsync(null).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnBootAsync(BootArgBase _)
		{
			await _photoAlbumPresenter.SetupAsync();
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			_photoAlbumPresenter.PlayAnimationAsync(this.GetCancellationTokenOnDestroy()).Forget();
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			global::Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI();
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			_photoAlbumPresenter.Dispose();
		}

		protected override void OnExitScene()
		{
		}
	}
}
