using System;

namespace Sekai.Mysekai.Multi
{
	[global::System.SerializableAttribute]
	public class PartyMember
	{
		public int PositionIndex;

		public string UserId;

		public string UserName;

		public PlayerPropertyConst.Place Place;

		public PlayerInfoData Detail;

		public AvatarInfoData Avatar;

		public global::System.Action<float> OnRecvJump { get; set; }

		public void Reset()
		{
			PositionIndex = -1;
			Detail = new PlayerInfoData();
			Avatar = new AvatarInfoData();
			UserId = string.Empty;
			UserName = string.Empty;
			Place = PlayerPropertyConst.Place.None;
		}
	}
}
