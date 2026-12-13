using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class DebugModelRoomGateSelectDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private MysekaiGateUnitListView _gateListView;

		private global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> _onClickOK;

		private MysekaiGateModel _selectedGateModel;

		public void Init(global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> onClickOK)
		{
			_onClickOK = onClickOK;
			SetupListView(MysekaiGateUtility.CreateUnitListCellViewDataArray(MysekaiGateUtility.GetGateModelInSetting().MysekaiGateId, OnSelectedGate));
		}

		private void SetupListView(MysekaiGateUnitListCell.ViewData[] unitListCellViewDataArray)
		{
			_gateListView.Setup(unitListCellViewDataArray);
		}

		private void OnSelectedGate(int gateId)
		{
			_selectedGateModel = MysekaiGateUtility.CreateMysekaiGateModel(gateId);
			SetupListView(MysekaiGateUtility.CreateUnitListCellViewDataArray(_selectedGateModel.MysekaiGateId, OnSelectedGate));
		}

		protected override void OnClickOK()
		{
			base.OnClickOK();
			_onClickOK?.Invoke(_selectedGateModel);
		}

		protected override void OnCloseExternal()
		{
			_onClickOK = null;
			Close();
		}
	}
}
