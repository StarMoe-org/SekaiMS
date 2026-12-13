using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiDelivery : global::Sekai.ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private ScreenLayerMysekaiDeliveryView _view;

		private ScreenLayerMysekaiDeliveryPresenter _presenter;

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			ScreenLayerMysekaiDeliveryPresenter presenter = _presenter;
			if (presenter == null)
			{
				_presenter = new ScreenLayerMysekaiDeliveryPresenter();
				presenter = _presenter;
			}
			presenter.Setup(_view);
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
			_presenter.Dispose();
		}

		protected override void OnExitScene()
		{
		}

		public void RegisterDeliveryStartAction(global::System.Action<int> action)
		{
			_presenter.RegisterDeliveryStartAction(action);
		}

		public void RegisterDeliveryEndAction(global::System.Action action)
		{
			_presenter.RegisterDeliveryEndAction(action);
		}

		public void RemoveAllAndAddInformationListener(global::System.Action action)
		{
			_presenter.RemoveAllAndAddInformationListener(action);
		}
	}
}
