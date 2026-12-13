using System;
using Sekai.Extensions;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateShuffleDetailInfoViewDataModel : IMysekaiGateDetailInfoViewDataModel
	{
		public MysekaiGateModel MysekaiGateModel { get; }

		public global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> OnSetupGate { get; }

		public global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> OnShowDetailGate { get; }

		public bool ShowsInSetup { get; }

		public bool IsAbleToSetup { get; }

		public MysekaiGateShuffleDetailInfoViewDataModel(MysekaiGateModel mysekaiGateModel, global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> onSetupGate, global::System.Action<global::Sekai.Mysekai.MysekaiGateModel> onShowDetailGate)
		{
			MysekaiGateModel = mysekaiGateModel;
			OnSetupGate = onSetupGate;
			OnShowDetailGate = onShowDetailGate;
			MysekaiGateModel mysekaiGateModel2 = MysekaiGateModel;
			ShowsInSetup = mysekaiGateModel2.IsSettingArea;
			IsAbleToSetup = IsAbleToSetupShuffleGate(mysekaiGateModel2);
		}

		private static bool IsAbleToSetupShuffleGate(MysekaiGateModel mysekaiGateModel)
		{
			if (!MysekaiTutorialManager.IsTutorial)
			{
				if (mysekaiGateModel.IsSettingArea)
				{
					return false;
				}
				return MysekaiGateUtility.IsAllowedToChangeGate();
			}
			return false;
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
			object[] array = new object[1];
			string text = MysekaiGateUtility.GetChangeGateWaitingTime().ToTimeString();
			if (text != null)
			{
				array[0] = text;
				return global::Sekai.WordingManager.GetFormat("MSG_MYSEKAI_GATE_CHANGE_INTERVAL_FORMAT", array);
			}
			array[0] = text;
			return global::Sekai.WordingManager.GetFormat("MSG_MYSEKAI_GATE_CHANGE_INTERVAL_FORMAT", array);
		}
	}
}
