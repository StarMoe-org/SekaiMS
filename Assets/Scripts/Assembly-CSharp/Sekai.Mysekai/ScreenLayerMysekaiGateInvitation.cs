using System;
using System.Threading;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiGateInvitation : global::Sekai.ScreenLayer
	{
		public class BootArg : global::Sekai.ScreenLayer.BootArgBase
		{
			public global::System.Threading.CancellationToken CancellationToken;
		}

		[global::UnityEngine.SerializeField]
		private ScreenLayerMysekaiGateInvitationView _view;

		private ScreenLayerMysekaiGateInvitationPresenter _presenter;

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			BootArg bootArg2 = ((bootArg == null) ? null : (bootArg as BootArg));
			_presenter = new ScreenLayerMysekaiGateInvitationPresenter();
			_presenter.Setup(_view, bootArg2?.CancellationToken ?? default(global::System.Threading.CancellationToken));
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			_presenter.SetupAnimation();
			_presenter.PlayViewInAnimationWithSE();
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
			_presenter.ShowTutorialSlide(false);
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
