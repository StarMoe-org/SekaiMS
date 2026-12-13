using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiSiteMove : global::Sekai.ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private ScreenLayerMysekaiSiteMoveView _view;

		private ScreenLayerMysekaiSiteMovePresenter _presenter;

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			_presenter = new ScreenLayerMysekaiSiteMovePresenter();
			_presenter.Setup(_view);
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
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
			if (_presenter == null)
			{
				throw new global::System.NullReferenceException();
			}
		}

		protected override void OnExitScene()
		{
		}
	}
}
