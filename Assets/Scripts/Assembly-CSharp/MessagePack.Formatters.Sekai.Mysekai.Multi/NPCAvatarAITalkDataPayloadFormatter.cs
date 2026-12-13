using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.Mysekai;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace MessagePack.Formatters.Sekai.Mysekai.Multi
{
	public sealed class NPCAvatarAITalkDataPayloadFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public NPCAvatarAITalkDataPayloadFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "MasterMysekaiCharacterTalkId", 0 },
				{ "ForceLua", 1 },
				{ "TargetFixtureTimelineId", 2 },
				{ "TargetFixtureId", 3 },
				{ "TargetPosition", 4 },
				{ "NpcAvatarAITalkType", 5 },
				{ "MasterMysekaiSomeCharacterTalkDataId", 6 },
				{ "MainNpcAvatarCharacterId", 7 },
				{ "NPCAvatarCharacterIds", 8 },
				{ "MasterMysekaiCharacterTalkPreActionId", 9 },
				{ "FixtureNpcActionLocateDataList", 10 },
				{ "IsImmediatelyPlayTimeline", 11 },
				{ "WaitWithCommunication", 12 },
				{ "MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActionsId", 13 },
				{ "MasterMysekaiCharacterTalkHousingRoomSiteFirstEntryId", 14 },
				{ "TweetId", 15 }
			};
			____stringByteKeys = new byte[16][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MasterMysekaiCharacterTalkId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("ForceLua"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("TargetFixtureTimelineId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("TargetFixtureId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("TargetPosition"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("NpcAvatarAITalkType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MasterMysekaiSomeCharacterTalkDataId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MainNpcAvatarCharacterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("NPCAvatarCharacterIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MasterMysekaiCharacterTalkPreActionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("FixtureNpcActionLocateDataList"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("IsImmediatelyPlayTimeline"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("WaitWithCommunication"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActionsId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("MasterMysekaiCharacterTalkHousingRoomSiteFirstEntryId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("TweetId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 16) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.MasterMysekaiCharacterTalkId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.ForceLua, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.TargetFixtureTimelineId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.TargetFixtureId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<global::UnityEngine.Vector3>().Serialize(ref bytes, num, value.TargetPosition, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.NPCAvatarAITalkType>().Serialize(ref bytes, num, value.NpcAvatarAITalkType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.MasterMysekaiSomeCharacterTalkDataId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.MainNpcAvatarCharacterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.NPCAvatarCharacterIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.MasterMysekaiCharacterTalkPreActionId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData>>().Serialize(ref bytes, num, value.FixtureNpcActionLocateDataList, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsImmediatelyPlayTimeline);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.WaitWithCommunication);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActionsId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.MasterMysekaiCharacterTalkHousingRoomSiteFirstEntryId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.TweetId);
		}

		public global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload nPCAvatarAITalkDataPayload;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				nPCAvatarAITalkDataPayload = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int tweetId;
				bool waitWithCommunication;
				int masterMysekaiCharacterTalkHousingRoomSiteFirstEntryId;
				int masterMysekaiCharacterTalkNoTalkMysekaiFixtureActionsId;
				bool isImmediatelyPlayTimeline;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList;
				int? masterMysekaiCharacterTalkPreActionId;
				global::System.Collections.Generic.List<int> nPCAvatarCharacterIds;
				int mainNpcAvatarCharacterId;
				float z;
				int masterMysekaiSomeCharacterTalkDataId;
				global::Sekai.Mysekai.NPCAvatarAITalkType npcAvatarAITalkType;
				float y;
				float x;
				string targetFixtureId;
				int targetFixtureTimelineId;
				string forceLua;
				int masterMysekaiCharacterTalkId;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					tweetId = 0;
					waitWithCommunication = false;
					masterMysekaiCharacterTalkHousingRoomSiteFirstEntryId = 0;
					masterMysekaiCharacterTalkNoTalkMysekaiFixtureActionsId = 0;
					isImmediatelyPlayTimeline = false;
					fixtureNpcActionLocateDataList = null;
					masterMysekaiCharacterTalkPreActionId = null;
					nPCAvatarCharacterIds = null;
					mainNpcAvatarCharacterId = 0;
					z = 0f;
					masterMysekaiSomeCharacterTalkDataId = 0;
					npcAvatarAITalkType = global::Sekai.Mysekai.NPCAvatarAITalkType.None;
					y = 0f;
					x = 0f;
					targetFixtureId = null;
					targetFixtureTimelineId = 0;
					forceLua = null;
					masterMysekaiCharacterTalkId = 0;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 15u)
						{
							switch (value)
							{
							case 15:
								tweetId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 14:
								masterMysekaiCharacterTalkHousingRoomSiteFirstEntryId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 13:
								masterMysekaiCharacterTalkNoTalkMysekaiFixtureActionsId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 12:
								waitWithCommunication = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 11:
								isImmediatelyPlayTimeline = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 10:
								fixtureNpcActionLocateDataList = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 9:
								masterMysekaiCharacterTalkPreActionId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 8:
								nPCAvatarCharacterIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 7:
								mainNpcAvatarCharacterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 6:
								masterMysekaiSomeCharacterTalkDataId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 5:
								npcAvatarAITalkType = formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.NPCAvatarAITalkType>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
							{
								global::UnityEngine.Vector3 vector = formatterResolver.GetFormatterWithVerify<global::UnityEngine.Vector3>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								float x2 = vector.x;
								float y2 = vector.y;
								z = vector.z;
								y = y2;
								x = x2;
								break;
							}
							case 3:
								targetFixtureId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								targetFixtureTimelineId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								forceLua = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							default:
								masterMysekaiCharacterTalkId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					tweetId = 0;
					waitWithCommunication = false;
					masterMysekaiCharacterTalkHousingRoomSiteFirstEntryId = 0;
					masterMysekaiCharacterTalkNoTalkMysekaiFixtureActionsId = 0;
					isImmediatelyPlayTimeline = false;
					fixtureNpcActionLocateDataList = null;
					masterMysekaiCharacterTalkPreActionId = null;
					nPCAvatarCharacterIds = null;
					mainNpcAvatarCharacterId = 0;
					z = 0f;
					masterMysekaiSomeCharacterTalkDataId = 0;
					npcAvatarAITalkType = global::Sekai.Mysekai.NPCAvatarAITalkType.None;
					y = 0f;
					x = 0f;
					targetFixtureId = null;
					targetFixtureTimelineId = 0;
					forceLua = null;
					masterMysekaiCharacterTalkId = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				nPCAvatarAITalkDataPayload = new global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload();
				nPCAvatarAITalkDataPayload.MasterMysekaiCharacterTalkId = masterMysekaiCharacterTalkId;
				nPCAvatarAITalkDataPayload.ForceLua = forceLua;
				nPCAvatarAITalkDataPayload.TargetFixtureTimelineId = targetFixtureTimelineId;
				nPCAvatarAITalkDataPayload.TargetFixtureId = targetFixtureId;
				nPCAvatarAITalkDataPayload.TargetPosition.x = x;
				nPCAvatarAITalkDataPayload.TargetPosition.y = y;
				nPCAvatarAITalkDataPayload.NpcAvatarAITalkType = npcAvatarAITalkType;
				nPCAvatarAITalkDataPayload.MasterMysekaiSomeCharacterTalkDataId = masterMysekaiSomeCharacterTalkDataId;
				nPCAvatarAITalkDataPayload.TargetPosition.z = z;
				nPCAvatarAITalkDataPayload.MainNpcAvatarCharacterId = mainNpcAvatarCharacterId;
				nPCAvatarAITalkDataPayload.NPCAvatarCharacterIds = nPCAvatarCharacterIds;
				nPCAvatarAITalkDataPayload.MasterMysekaiCharacterTalkPreActionId = masterMysekaiCharacterTalkPreActionId;
				nPCAvatarAITalkDataPayload.FixtureNpcActionLocateDataList = fixtureNpcActionLocateDataList;
				nPCAvatarAITalkDataPayload.IsImmediatelyPlayTimeline = isImmediatelyPlayTimeline;
				nPCAvatarAITalkDataPayload.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActionsId = masterMysekaiCharacterTalkNoTalkMysekaiFixtureActionsId;
				nPCAvatarAITalkDataPayload.MasterMysekaiCharacterTalkHousingRoomSiteFirstEntryId = masterMysekaiCharacterTalkHousingRoomSiteFirstEntryId;
				nPCAvatarAITalkDataPayload.WaitWithCommunication = waitWithCommunication;
				nPCAvatarAITalkDataPayload.TweetId = tweetId;
			}
			return nPCAvatarAITalkDataPayload;
		}
	}
}
