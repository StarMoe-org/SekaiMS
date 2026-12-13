using System.Collections.Generic;
using MessagePack;
using UnityEngine;

namespace Sekai.Mysekai.Multi
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class NPCAvatarAITalkDataPayload
	{
		[global::MessagePack.KeyAttribute("MasterMysekaiCharacterTalkId")]
		public int MasterMysekaiCharacterTalkId;

		[global::MessagePack.KeyAttribute("ForceLua")]
		public string ForceLua;

		[global::MessagePack.KeyAttribute("TargetFixtureTimelineId")]
		public int TargetFixtureTimelineId;

		[global::MessagePack.KeyAttribute("TargetFixtureId")]
		public string TargetFixtureId;

		[global::MessagePack.KeyAttribute("TargetPosition")]
		public global::UnityEngine.Vector3 TargetPosition;

		[global::MessagePack.KeyAttribute("NpcAvatarAITalkType")]
		public global::Sekai.Mysekai.NPCAvatarAITalkType NpcAvatarAITalkType;

		[global::MessagePack.KeyAttribute("MasterMysekaiSomeCharacterTalkDataId")]
		public int MasterMysekaiSomeCharacterTalkDataId;

		[global::MessagePack.KeyAttribute("MainNpcAvatarCharacterId")]
		public int MainNpcAvatarCharacterId;

		[global::MessagePack.KeyAttribute("NPCAvatarCharacterIds")]
		public global::System.Collections.Generic.List<int> NPCAvatarCharacterIds;

		[global::MessagePack.KeyAttribute("MasterMysekaiCharacterTalkPreActionId")]
		public int? MasterMysekaiCharacterTalkPreActionId;

		[global::MessagePack.KeyAttribute("FixtureNpcActionLocateDataList")]
		public global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> FixtureNpcActionLocateDataList;

		[global::MessagePack.KeyAttribute("IsImmediatelyPlayTimeline")]
		public bool IsImmediatelyPlayTimeline;

		[global::MessagePack.KeyAttribute("WaitWithCommunication")]
		public bool WaitWithCommunication;

		[global::MessagePack.KeyAttribute("MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActionsId")]
		public int MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActionsId;

		[global::MessagePack.KeyAttribute("MasterMysekaiCharacterTalkHousingRoomSiteFirstEntryId")]
		public int MasterMysekaiCharacterTalkHousingRoomSiteFirstEntryId;

		[global::MessagePack.KeyAttribute("TweetId")]
		public int TweetId;
	}
}
