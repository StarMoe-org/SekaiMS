using System;

namespace Sekai.Mysekai.Multi
{
	[global::System.SerializableAttribute]
	public class PlayerInfoData
	{
		public int CardId;

		public int CardLevel;

		public int CardMRank;

		public int TotalPower;

		public string DefaultImage;

		public bool IsTranining;

		public RoomUserHonorInfo MainHonor;

		public RoomUserHonorInfo[] SubHonors;
	}
}
