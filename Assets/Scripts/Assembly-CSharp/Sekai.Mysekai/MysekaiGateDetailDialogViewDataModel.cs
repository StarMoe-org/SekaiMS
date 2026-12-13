using System.Collections.Generic;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateDetailDialogViewDataModel
	{
		public readonly global::System.Collections.Generic.Dictionary<int, float> CharacterVisitCountRateDictionary;

		public readonly float PowerBonusRate;

		public readonly bool IsMaxLevel;

		public readonly bool IsShuffleGate;

		public string GateName { get; }

		public int GateLevel { get; }

		public string ThumbnailAssetBundleName { get; }

		public string ThumbnailFileName { get; }

		public global::Sekai.UnitType UnitType { get; }

		public MysekaiGateDetailDialogViewDataModel(string gateName, int gateLevel, string thumbnailAssetBundleName, string thumbnailFileName, global::Sekai.UnitType unitType, global::System.Collections.Generic.Dictionary<int, float> characterVisitCountRateDictionary, float powerBonusRate, bool isMaxLevel, bool isShuffleGate = false)
		{
			GateName = gateName;
			GateLevel = gateLevel;
			ThumbnailAssetBundleName = thumbnailAssetBundleName;
			ThumbnailFileName = thumbnailFileName;
			CharacterVisitCountRateDictionary = characterVisitCountRateDictionary;
			UnitType = unitType;
			PowerBonusRate = powerBonusRate;
			IsMaxLevel = isMaxLevel;
			IsShuffleGate = isShuffleGate;
		}
	}
}
