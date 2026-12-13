using System.Collections.Generic;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class MysekaiMissionListViewData
	{
		public global::Sekai.ApiData.MasterMysekaiNormalMissionSheet MasterMissionSheet { get; private set; }

		public MysekaiMissionViewData CompleteMissionData { get; private set; }

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionViewData> MissionDataList { get; private set; }

		public MysekaiMissionListViewData(global::Sekai.ApiData.MasterMysekaiNormalMissionSheet masterSheet, MysekaiMissionViewData completeMissionData, global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiMissionViewData> missionDataList)
		{
			MasterMissionSheet = masterSheet;
			MissionDataList = missionDataList;
			CompleteMissionData = completeMissionData;
		}
	}
}
