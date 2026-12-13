using System;
using Sekai.ApiData;

namespace Sekai
{
	public class ScreenLayerMysekaiDeliveryInformationPresenter : global::System.IDisposable
	{
		private ScreenLayerMysekaiDeliveryInformationView _view;

		private ScreenLayerMysekaiDeliveryInformationModel _model;

		public void Setup(ScreenLayerMysekaiDeliveryInformationView view, int[] birthdayPartyIds)
		{
			_view = view;
			_model = new ScreenLayerMysekaiDeliveryInformationModel(birthdayPartyIds);
			_view.Setup(OnClickInformationButton, OnClickRewardInfoButton);
		}

		private void SetupSwitchButtons()
		{
			global::Sekai.ApiData.MasterBirthdayParty[] currentMasterBirthdayPartyList = _model.CurrentMasterBirthdayPartyList;
			if (currentMasterBirthdayPartyList.Length >= 2)
			{
				_view.SetupSwitchButtons(currentMasterBirthdayPartyList[0], currentMasterBirthdayPartyList[1], OnClickRightButton, OnClickLeftButton);
			}
		}

		public void OnInitComponent()
		{
			if (_model.CurrentMasterBirthdayPartyList.Length > 1)
			{
				SetupSwitchButtons();
			}
			else
			{
				ChangeView();
			}
		}

		private void OnClickRightButton()
		{
			_model.SetSelectedIndex(1);
			ChangeView();
			_view.UpdateSwitchButtons(isLeft: true);
		}

		private void OnClickLeftButton()
		{
			_model.SetSelectedIndex(0);
			ChangeView();
			_view.UpdateSwitchButtons(isLeft: false);
		}

		private void OnClickInformationButton()
		{
			
		}

		private void OnClickRewardInfoButton()
		{
			int id = _model.GetCurrentMasterBirthdayParty().id;
			ScreenManager instance = ScreenManager.Instance;
			string empty = string.Empty;
			instance.Show1ButtonDialog<MysekaiBirthdayRewardListDialog>(DialogType.MysekaiBirthdayRewardListDialog, empty, empty, "WORD_CLOSE", null).Setup(id, _model.CurrentMasterBirthdayPartyDeliveryTotalRewards);
		}

		public void ChangeView()
		{
			_view.Dispose();
			_model.LoadFixtures();
			_model.LoadRewards();
			ScreenLayerMysekaiDeliveryInformationModel model = _model;
			ScreenLayerMysekaiDeliveryInformationView view = _view;
			global::Sekai.ApiData.MasterBirthdayParty currentMasterBirthdayParty = model.GetCurrentMasterBirthdayParty();
			ScreenLayerMysekaiDeliveryInformationModel model2 = _model;
			view.UpdateView(currentMasterBirthdayParty, model2.CurrentMasterBirthdayPartyMysekaiFixtures, model2.CurrentMasterBirthdayPartyDeliveryTotalRewards);
		}

		public void Dispose()
		{
			_view.Dispose();
		}
	}
}
