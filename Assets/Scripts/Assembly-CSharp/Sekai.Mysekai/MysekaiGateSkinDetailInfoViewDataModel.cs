using System;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateSkinDetailInfoViewDataModel : IMysekaiGateDetailInfoViewDataModel
	{
		private bool _IsAbleToChange;

		public MysekaiGateSkinModel MysekaiGateSkinModel { get; }

		public MysekaiGateLevelUpMaterialCell.ViewData[] ReleaseMaterialCellViewDataArray { get; }

		public global::System.Action<global::Sekai.Mysekai.MysekaiGateSkinModel> OnReleaseGateSkin { get; }

		public global::System.Action<global::Sekai.Mysekai.MysekaiGateSkinModel> OnChangeGateSkin { get; }

		public bool IsReleased { get; }

		public bool IsAbleToRelease { get; }

		public bool IsAbleToChange => _IsAbleToChange;

		public bool ShowsInSetupInfo { get; }

		public string NotSetupMessage { get; }

		public MysekaiGateSkinDetailInfoViewDataModel(MysekaiGateSkinModel mysekaiGateSkinModel, bool isReleased, bool isSetting, bool isAbleToSetup, string notSetupMessage, MysekaiGateLevelUpMaterialCell.ViewData[] releaseMaterialCellViewDataArray, global::System.Action<global::Sekai.Mysekai.MysekaiGateSkinModel> onReleaseGateSkin, global::System.Action<global::Sekai.Mysekai.MysekaiGateSkinModel> onChangeGateSkin)
		{
			MysekaiGateSkinModel = mysekaiGateSkinModel;
			IsReleased = isReleased;
			bool isAbleToRelease = mysekaiGateSkinModel.IsAbleToRelease;
			ShowsInSetupInfo = isSetting;
			IsAbleToRelease = isAbleToRelease;
			NotSetupMessage = notSetupMessage;
			_IsAbleToChange = isAbleToSetup && !isSetting;
			ReleaseMaterialCellViewDataArray = releaseMaterialCellViewDataArray;
			OnReleaseGateSkin = onReleaseGateSkin;
			OnChangeGateSkin = onChangeGateSkin;
		}

		public void InvokeOnReleaseGateSkin()
		{
			OnReleaseGateSkin?.Invoke(MysekaiGateSkinModel);
		}

		public void InvokeOnChangeGateSkin()
		{
			OnChangeGateSkin?.Invoke(MysekaiGateSkinModel);
		}
	}
}
