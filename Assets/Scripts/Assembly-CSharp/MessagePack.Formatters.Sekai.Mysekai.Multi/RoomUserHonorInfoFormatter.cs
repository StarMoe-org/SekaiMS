using System.Runtime.CompilerServices;
using Sekai.Mysekai.Multi;

namespace MessagePack.Formatters.Sekai.Mysekai.Multi
{
	public sealed class RoomUserHonorInfoFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.Multi.RoomUserHonorInfo>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.Multi.RoomUserHonorInfo value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.Type);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.Id);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.Level);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.BondsWordId);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.BondsViewType);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.HonorMissionProgress);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.HonorBackgroundId);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.HonorWordId);
		}

		public global::Sekai.Mysekai.Multi.RoomUserHonorInfo Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.Mysekai.Multi.RoomUserHonorInfo roomUserHonorInfo;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				roomUserHonorInfo = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int type;
				int id;
				int level;
				int bondsWordId;
				int bondsViewType;
				int honorMissionProgress;
				int honorBackgroundId;
				int honorWordId;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					type = 0;
					id = 0;
					level = 0;
					bondsWordId = 0;
					bondsViewType = 0;
					honorMissionProgress = 0;
					honorBackgroundId = 0;
					honorWordId = 0;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 7u)
						{
							switch (num3)
							{
							case 7:
								honorWordId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 6:
								honorBackgroundId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 5:
								honorMissionProgress = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 4:
								bondsViewType = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 3:
								bondsWordId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 2:
								level = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 1:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							default:
								type = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
						}
						num5 = readSize;
						if (num == num3 + 1)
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
					type = 0;
					id = 0;
					level = 0;
					bondsWordId = 0;
					bondsViewType = 0;
					honorMissionProgress = 0;
					honorBackgroundId = 0;
					honorWordId = 0;
				}
				readSize = num6 - offset;
				roomUserHonorInfo = new global::Sekai.Mysekai.Multi.RoomUserHonorInfo();
				roomUserHonorInfo.Type = type;
				roomUserHonorInfo.Id = id;
				roomUserHonorInfo.Level = level;
				roomUserHonorInfo.BondsWordId = bondsWordId;
				roomUserHonorInfo.BondsViewType = bondsViewType;
				roomUserHonorInfo.HonorMissionProgress = honorMissionProgress;
				roomUserHonorInfo.HonorBackgroundId = honorBackgroundId;
				roomUserHonorInfo.HonorWordId = honorWordId;
			}
			return roomUserHonorInfo;
		}
	}
}
