using CP;

namespace Sekai.Mysekai
{
	public class CraftFixtureBonusViewData
	{
		private global::Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel _fixtureBonusModel { get; }

		public float BeforeFixtureRate { get; }

		public int TargetGameCharacterId => _fixtureBonusModel.TargetGameCharacterId;

		public int TargetCharacter2dId => _fixtureBonusModel.TargetCharacter2dId;

		public bool Exist => _fixtureBonusModel.Exist;

		public CraftFixtureBonusViewData(int craftTargetId)
		{
			_fixtureBonusModel = new global::Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId(craftTargetId));
			if (_fixtureBonusModel.Exist)
			{
				global::Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel masterMysekaiFixtureGameCharacterGroupPerformanceBonusModel = _fixtureBonusModel;
				if (masterMysekaiFixtureGameCharacterGroupPerformanceBonusModel.TargetGameCharacterId == 0)
				{
					global::CP.LogUtility.LogError("targetCharacterIdが見つかりません");
					masterMysekaiFixtureGameCharacterGroupPerformanceBonusModel = _fixtureBonusModel;
				}
				BeforeFixtureRate = global::Sekai.CardUtility.GetFixtureBonusRateSum(masterMysekaiFixtureGameCharacterGroupPerformanceBonusModel.TargetGameCharacterId);
			}
			else
			{
				global::CP.LogUtility.LogError($"家具ボーナス対象家具だが家具ボーナスマスタが見つからない craftTargetId: {craftTargetId}");
			}
		}
	}
}
