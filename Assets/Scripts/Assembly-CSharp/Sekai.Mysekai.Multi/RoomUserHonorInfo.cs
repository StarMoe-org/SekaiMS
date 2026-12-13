using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class RoomUserHonorInfo
	{
		[global::MessagePack.KeyAttribute(0)]
		public int Type { get; set; }

		[global::MessagePack.KeyAttribute(1)]
		public int Id { get; set; }

		[global::MessagePack.KeyAttribute(2)]
		public int Level { get; set; }

		[global::MessagePack.KeyAttribute(3)]
		public int BondsWordId { get; set; }

		[global::MessagePack.KeyAttribute(4)]
		public int BondsViewType { get; set; }

		[global::MessagePack.KeyAttribute(5)]
		public int HonorMissionProgress { get; set; }

		[global::MessagePack.KeyAttribute(6)]
		public int HonorBackgroundId { get; set; }

		[global::MessagePack.KeyAttribute(7)]
		public int HonorWordId { get; set; }

		public RoomUserHonorInfo()
		{
			Type = 0;
			Id = 0;
			Level = 0;
			BondsWordId = 0;
			BondsViewType = 0;
			HonorMissionProgress = 0;
			HonorBackgroundId = 0;
			HonorWordId = 0;
		}

		public RoomUserHonorInfo(int id, int level, int honorMissionProgress)
		{
			Level = level;
			BondsWordId = 0;
			Type = 1;
			Id = id;
			BondsViewType = 0;
			HonorMissionProgress = honorMissionProgress;
		}

		public RoomUserHonorInfo(int id, int level, int honorMissionProgress, int bondsWordId, global::Sekai.HonorViewType viewType)
		{
			Level = level;
			BondsWordId = bondsWordId;
			Type = 2;
			Id = id;
			BondsViewType = (int)viewType;
			HonorMissionProgress = honorMissionProgress;
		}

		public RoomUserHonorInfo(global::Sekai.UserProfileHonor profileHonor, global::Sekai.UserHonorMission userHonorMission)
		{
			Type = (int)profileHonor.Type;
			Id = profileHonor.honorId;
			int bondsHonorWordId = profileHonor.bondsHonorWordId;
			Level = profileHonor.honorLevel;
			BondsWordId = bondsHonorWordId;
			BondsViewType = (int)profileHonor.BondsViewType;
			HonorMissionProgress = userHonorMission?.progress ?? 0;
			HonorBackgroundId = ((int?)profileHonor.honorBackgroundId).GetValueOrDefault();
			HonorWordId = ((int?)profileHonor.honorWordId).GetValueOrDefault();
		}
	}
}
