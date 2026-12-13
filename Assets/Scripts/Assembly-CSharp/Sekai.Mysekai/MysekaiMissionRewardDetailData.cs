using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public struct MysekaiMissionRewardDetailData
	{
		public enum Type
		{
			UserResource,
			ResourceBox,
			PlayerStatus
		}

		public Type RewardType { get; private set; }

		public global::Sekai.UserResource UserResource { get; private set; }

		public global::Sekai.MasterResourceBox ResourceBox { get; private set; }

		public global::Sekai.ApiData.MasterMysekaiNormalMissionReward PlayerStatus { get; private set; }

		public MysekaiMissionRewardDetailData(global::Sekai.UserResource reward)
		{
			RewardType = Type.UserResource;
			UserResource = reward;
			ResourceBox = null;
			PlayerStatus = null;
		}

		public MysekaiMissionRewardDetailData(global::Sekai.ApiData.MasterMysekaiNormalMissionReward reward)
		{
			RewardType = Type.PlayerStatus;
			UserResource = null;
			ResourceBox = null;
			PlayerStatus = reward;
		}

		public MysekaiMissionRewardDetailData(global::Sekai.MasterResourceBox reward)
		{
			RewardType = Type.ResourceBox;
			UserResource = null;
			ResourceBox = reward;
			PlayerStatus = null;
		}
	}
}
