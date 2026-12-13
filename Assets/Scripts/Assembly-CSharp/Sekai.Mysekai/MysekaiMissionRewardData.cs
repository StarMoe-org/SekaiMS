using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public struct MysekaiMissionRewardData
	{
		public global::Sekai.ApiData.MasterMysekaiNormalMissionReward Reward { get; private set; }

		public MysekaiMissionRewardData(global::Sekai.ApiData.MasterMysekaiNormalMissionReward reward)
		{
			Reward = reward;
		}
	}
}
