using System.Collections.Generic;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class MysekaiMissionViewData
	{
		public global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardData> Rewards { get; private set; }

		public global::Sekai.ApiData.UserMysekaiNormalMission UserMissionStatusData { get; private set; }

		public global::Sekai.ApiData.MasterMysekaiNormalMission MasterNormalMission { get; private set; }

		public bool IsComplete { get; private set; }

		public int CurrentProgress { get; private set; }

		public int MaxProgress { get; private set; }

		public MysekaiMissionViewData(global::Sekai.ApiData.MasterMysekaiNormalMission masterData, global::Sekai.ApiData.UserMysekaiNormalMission userData, global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardData> rewards)
		{
			MasterNormalMission = masterData;
			UserMissionStatusData = userData;
			Rewards = rewards;
			MaxProgress = masterData.requirement1;
			CurrentProgress = userData.progress;
			IsComplete = (uint)(userData.MissionStatus + -1) < 2u;
		}

		public MysekaiMissionViewData()
		{
			MasterNormalMission = new global::Sekai.ApiData.MasterMysekaiNormalMission();
			UserMissionStatusData = new global::Sekai.ApiData.UserMysekaiNormalMission();
			Rewards = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionRewardData>();
			CurrentProgress = 0;
			MaxProgress = 0;
			IsComplete = false;
		}

		public void UpdateProgress(int progress)
		{
			int num = MaxProgress;
			CurrentProgress = progress;
			IsComplete = num <= progress;
		}

		public void ForceComplete(bool isComplete)
		{
			IsComplete = isComplete;
		}
	}
}
