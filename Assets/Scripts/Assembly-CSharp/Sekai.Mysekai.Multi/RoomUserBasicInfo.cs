using MessagePack;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class RoomUserBasicInfo
	{
		[global::MessagePack.KeyAttribute(0)]
		public int CardId { get; set; }

		[global::MessagePack.KeyAttribute(1)]
		public int CardLevel { get; set; }

		[global::MessagePack.KeyAttribute(2)]
		public int CardMasterRank { get; set; }

		[global::MessagePack.KeyAttribute(3)]
		public int TotalPowerIncludeBuff { get; set; }

		[global::MessagePack.KeyAttribute(4)]
		public string DefaultImage { get; set; }

		[global::MessagePack.KeyAttribute(5)]
		public bool IsTraining { get; set; }

		[global::MessagePack.KeyAttribute(6)]
		public RoomUserHonorInfo MainHonor { get; set; }

		[global::MessagePack.KeyAttribute(7)]
		public RoomUserHonorInfo[] SubHonors { get; set; }
	}
}
