using System;
using Sekai.Extensions;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateUnitDetailInfoViewDataModel : IMysekaiGateDetailInfoViewDataModel
	{
		public MysekaiGateModel MysekaiGateModel { get; }

		public MysekaiGateLevelUpMaterialCell.ViewData[] LevelUpMaterialCellViewDataArray { get; }

		public global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> OnLevelUpGate { get; }

		public global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> OnSetupGate { get; }

		public global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> OnShowDetailGate { get; }

		public bool ShowsNotEnoughMaterial { get; }

		public bool IsMaxLevel { get; }

		public bool ShowsInSetup { get; }

		public bool IsAbleToSetup { get; }

		public MysekaiGateUnitDetailInfoViewDataModel(MysekaiGateModel mysekaiGateModel, MysekaiGateLevelUpMaterialCell.ViewData[] levelUpMaterialCellViewDataArray, global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> onLevelUpGate, global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> onSetupGate, global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> onShowDetailGate)
		{
			MysekaiGateModel = mysekaiGateModel;
			LevelUpMaterialCellViewDataArray = levelUpMaterialCellViewDataArray;
			OnLevelUpGate = onLevelUpGate;
			OnSetupGate = onSetupGate;
			OnShowDetailGate = onShowDetailGate;
			MysekaiGateModel mysekaiGateModel2 = MysekaiGateModel;
			IsMaxLevel = mysekaiGateModel2.IsMaxLevel;
			bool flag = !(ShowsInSetup = mysekaiGateModel2.IsSettingArea) && MysekaiGateUtility.IsAllowedToChangeGate();
			MysekaiGateModel mysekaiGateModel3 = MysekaiGateModel;
			IsAbleToSetup = flag;
			ShowsNotEnoughMaterial = !mysekaiGateModel3.IsMaxLevel && !mysekaiGateModel3.IsEnoughMaterial;
		}

		public void InvokeOnLevelUpGate()
		{
			OnLevelUpGate?.Invoke(MysekaiGateModel);
		}

		public void InvokeOnSetupGate()
		{
			OnSetupGate?.Invoke(MysekaiGateModel);
			MysekaiGateModel.ResetPutTime();
		}

		public void InvokeOnShowDetailGate()
		{
			OnShowDetailGate?.Invoke(MysekaiGateModel);
		}

		public string GetChangeGateWaitingTime()
		{
			return string.Format(global::Sekai.WordingManager.Get("MSG_MYSEKAI_GATE_CHANGE_INTERVAL_FORMAT"), MysekaiGateUtility.GetChangeGateWaitingTime().ToTimeString());
		}
	}
}
