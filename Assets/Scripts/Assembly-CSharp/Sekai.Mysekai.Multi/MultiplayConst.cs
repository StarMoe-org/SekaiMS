namespace Sekai.Mysekai.Multi
{
	public class MultiplayConst
	{
		public enum ObjectType
		{
			User,
			Npc
		}

		public enum MatchingStep
		{
			SearchRoom,
			MatchingRoom,
			ComeBack,
			JoinFailed
		}

		public const uint MYSEKAI_CUSTOM_SELECT_ROOM_JOIN_OR_CREATE_CMD = 8000u;

		public const uint MYSEKAI_CUSTOM_SELECT_ROOM_JOIN_CMD = 8001u;

		public const uint MYSEKAI_INSTANTIATE_NETWORK_OBJECT_CMD = 8010u;

		public const uint MYSEKAI_INSTANTIATE_NETWORK_OBJECT_REJOIN_CMD = 8020u;

		public const uint MYSEKAI_NETWORK_OBJECT_SYNC_TRANSFORM_CMD = 8030u;

		public const uint MYSEKAI_ROOM_SYNC_MINIMAL_CMD = 8050u;

		public const uint MYSEKAI_BROADCAST_UPDATE_SITE_LAYOUT_CMD = 8060u;

		public const uint MYSEKAI_PLAYER_INFO_CMD = 8040u;

		public const uint MYSEKAI_KICKOUT_ANNOUNCE_CMD = 8070u;

		public const uint MYSEKAI_JOIN_AFTER_CMD = 8100u;

		public const uint MYSEKAI_DESTROY_NETWORK_OBJECT_CMD = 8110u;

		public const uint MYSEKAI_ROOM_MIGRATE_COMPLETE_CMD = 20u;

		public const int MESSAGE_PEER_ACTION = 1;

		public const int MESSAGE_LOBBY_STAMP = 2;

		public const int MESSAGE_LOBBY_CHAT = 3;

		public const int MYSEKAI_NPC_STATE_CHANGES = 4;

		public const int MYSEKAI_NPC_TALK_CHANGES = 5;

		public const int MYSEKAI_PLAYER_FIXTURE_GIMMICK_OCCURED = 6;

		public const int MESSAGE_ROOM_MIGRATE = 7;

		public const int NPC_TALK_REQUEST = 8;

		public const int NPC_TALK_RESPONSE = 9;

		public const int NPC_TALK_END_REQUEST = 10;

		public const int USE_FIXTURE_TIMELINE_REQUEST = 11;

		public const int USE_ROOM_DOOR = 12;

		public const int ALL_NPC_WARP_AND_DESTROY = 13;

		public const int USE_FIXTURE_TIMELINE_RESPONSE = 14;

		public const int MYSEKAI_NPC_EMOTION = 15;

		public const int NPC_FIXTURE_TIMELINE_CANCEL_REQUEST = 16;

		public const int ALL_NPC_WARP_IMMEDIATELY_AND_DESTROY = 17;

		public const int MYSEKAI_NPC_PHOTO_SHOT_CALL = 18;

		public const int MYSEKAI_JOIN_TIMEOUT_MILLI_SEC = 2000;

		public const string MYSEKAI_MUSIC_PLAY_LIST = "mysekaiMusicPlayList";
	}
}
