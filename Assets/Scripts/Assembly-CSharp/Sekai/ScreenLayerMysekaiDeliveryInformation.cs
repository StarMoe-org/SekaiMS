using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMysekaiDeliveryInformation : ScreenLayer
	{
		public sealed class BootData : BootArgBase
		{
			public int[] BirthdayPartyIds { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private ScreenLayerMysekaiDeliveryInformationView _view;

		private ScreenLayerMysekaiDeliveryInformationPresenter _presenter;

		protected override void OnBoot(BootArgBase bootArg)
		{
			if (bootArg != null)
			{
				if (!(bootArg is BootData))
				{
					global::CP.LogUtility.LogError("ScreenLayerMysekaiDeliveryInformation OnBoot arg error");
				}
				else
				{
					BootData bootData = bootArg as BootData;
					if (bootData.BirthdayPartyIds.IsNullOrEmpty())
					{
						global::CP.LogUtility.LogError("ScreenLayerMysekaiDeliveryInformation OnBoot arg error");
					}
					else
					{
						_presenter = new ScreenLayerMysekaiDeliveryInformationPresenter();
						_presenter.Setup(birthdayPartyIds: bootData.BirthdayPartyIds, view: _view);
					}
				}
			}
			else
			{
				global::CP.LogUtility.LogError("ScreenLayerMysekaiDeliveryInformation OnBoot arg error");
			}
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			_presenter.OnInitComponent();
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
