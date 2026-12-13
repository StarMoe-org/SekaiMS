using System.Runtime.CompilerServices;
using Sekai.Mysekai.Multi;

namespace MessagePack.Formatters.Sekai.Mysekai.Multi
{
	public sealed class RoomUserBasicInfoFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.Multi.RoomUserBasicInfo>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.Multi.RoomUserBasicInfo value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.CardId);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.CardLevel);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.CardMasterRank);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.TotalPowerIncludeBuff);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.DefaultImage, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.IsTraining);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.Multi.RoomUserHonorInfo>().Serialize(ref bytes, num, value.MainHonor, formatterResolver);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.Multi.RoomUserHonorInfo[]>().Serialize(ref bytes, num, value.SubHonors, formatterResolver);
		}

		public global::Sekai.Mysekai.Multi.RoomUserBasicInfo Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.Mysekai.Multi.RoomUserBasicInfo roomUserBasicInfo;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				roomUserBasicInfo = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int cardId;
				int cardLevel;
				int cardMasterRank;
				int totalPowerIncludeBuff;
				string defaultImage;
				bool isTraining;
				global::Sekai.Mysekai.Multi.RoomUserHonorInfo mainHonor;
				global::Sekai.Mysekai.Multi.RoomUserHonorInfo[] subHonors;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					cardId = 0;
					cardLevel = 0;
					cardMasterRank = 0;
					totalPowerIncludeBuff = 0;
					defaultImage = null;
					isTraining = false;
					mainHonor = null;
					subHonors = null;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 7u)
						{
							switch (num3)
							{
							case 7:
								subHonors = formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.Multi.RoomUserHonorInfo[]>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 6:
								mainHonor = formatterResolver.GetFormatterWithVerify<global::Sekai.Mysekai.Multi.RoomUserHonorInfo>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 5:
								isTraining = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								break;
							case 4:
								defaultImage = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 3:
								totalPowerIncludeBuff = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 2:
								cardMasterRank = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 1:
								cardLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							default:
								cardId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
						}
						num5 = readSize;
						if (num3 + 1 == num)
						{
							break;
						}
						num3++;
						num4 = num5 + num4;
					}
					num6 = num5 + num4;
				}
				else
				{
					num6 = num2 + offset;
					cardId = 0;
					cardLevel = 0;
					cardMasterRank = 0;
					totalPowerIncludeBuff = 0;
					defaultImage = null;
					isTraining = false;
					mainHonor = null;
					subHonors = null;
				}
				readSize = num6 - offset;
				roomUserBasicInfo = new global::Sekai.Mysekai.Multi.RoomUserBasicInfo();
				roomUserBasicInfo.CardId = cardId;
				roomUserBasicInfo.CardLevel = cardLevel;
				roomUserBasicInfo.CardMasterRank = cardMasterRank;
				roomUserBasicInfo.TotalPowerIncludeBuff = totalPowerIncludeBuff;
				roomUserBasicInfo.DefaultImage = defaultImage;
				roomUserBasicInfo.IsTraining = isTraining;
				roomUserBasicInfo.MainHonor = mainHonor;
				roomUserBasicInfo.SubHonors = subHonors;
			}
			return roomUserBasicInfo;
		}
	}
}
