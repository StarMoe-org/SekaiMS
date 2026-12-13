namespace Sekai.SuperVirtualLive
{
	public class PlayerPropertyConst
	{
		public enum Place
		{
			None,
			Matching,
			VirtualLiveLobby,
			VirtualLive,
			Moving
		}

		public enum LobbyStatus
		{
			None,
			Lobby,
			Ranking,
			Shop,
			AvatarSettings,
			TicketShop,
			CrystalShop,
			ShrineOffice,
			GoodsShop,
			LiveArchiveShop,
			LiveArchivePlayList,
			CollectionGachaResaleShop
		}

		public enum JoinRoute
		{
			Public,
			Private
		}

		public const string PLACE = "PLACE";

		public const string STATUS_FLAG = "FLAG";

		public const string AREA = "AREA";

		public const string BENCH = "BENCH";

		public const string SWING = "SWING";

		public const string SLIDE = "SLIDE";

		public const string BASIC_INFO = "BASIC_INFO";

		public const string AVATAR_COSTUME_ID = "A_CID";

		public const string AVATAR_SKIN_COLOR_ID = "A_SCID";

		public const string AVATAR_ACCESORY_ID = "A_AID";

		public const string AVATAR_COORDINATE_ID = "A_CDID";

		public const string AVATAR_PENLIGHT_ID = "A_PID";

		public const string AVATAR_MOTION_ID = "A_MID";

		public const string AVATAR_RIGHT_COLOR_ID = "A_RCID";

		public const string AVATAR_LEFT_COLOR_ID = "A_LCID";

		public const string AVATAR_LEFT_IS_SUB_CHARACTER_COLOR = "A_LISCC";

		public const string AVATAR_RIGHT_IS_SUB_CHARACTER_COLOR = "A_RISCC";

		public const string PENLIGHT_TALK_SELECT_COLOR_ID = "PENLIGHT_TALK_SELECT_COLOR_ID";

		public const string JOIN_ROUTE = "JR";

		public const string LOBBY_STATUS = "LS";

		public const int FLAG_START_API = 1;
	}
}
