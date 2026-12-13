using CP;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMysekaiConvertFurniture : ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.MysekaiConvertFurniturePresenter _presenter;

		protected override void OnBoot(BootArgBase bootArg)
		{
			BootProcess(bootArg);
		}

		private void BootProcess(BootArgBase _)
		{
			_presenter.Initialize();
			_presenter.LoadAssetBundle();
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			_presenter.Setup();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_enter_converter");
			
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
			_presenter.Dispose();
		}

		protected override void OnExitScene()
		{
		}
	}
}
