using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class ScreenLayerMysekaiBGMSelect : global::Sekai.ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private MysekaiBGMSelectView _view;

		private BGMSelectPresenter _presenter;

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootData)
		{
			BootProcess((bootData == null) ? null : (bootData as ScreenLayerMysekaiBGMSelectBootData));
		}

		private void BootProcess(ScreenLayerMysekaiBGMSelectBootData bootData)
		{
			BGMSelectPresenter presenter = _presenter;
			if (bootData != null)
			{
				if (presenter == null)
				{
					_presenter = new BGMSelectPresenter(_view);
					presenter = _presenter;
				}
				presenter.LoadAssetBundle();
				_presenter.Initialize(musicPlayFixtureId: bootData.MusicPlayFixtureId, musicPlayFixtureColorId: bootData.MusicPlayFixtureColorId, mysekaiSiteId: bootData.MysekaiSiteId);
			}
			else if (presenter != null)
			{
				presenter.Resume();
			}
			else
			{
				global::CP.LogUtility.LogError("ScreenLayerMysekaiBGMSelectのBootDataがnullです。");
			}
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			_presenter.Setup();
		}

		protected override void OnFinishStartAnimation()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_enter_jukebox");
			_presenter.OnFinishStartAnimation();
		}

		public override void OnWillExit()
		{
			OnWillExitAsync().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnWillExitAsync()
		{
			_presenter.ExecuteMysekaiMusicPlaySetApiIfNeeded().Forget();
			ScreenWillExitDone();
		}

		protected override void OnExited()
		{
			_presenter.Dispose();
		}
	}
}
