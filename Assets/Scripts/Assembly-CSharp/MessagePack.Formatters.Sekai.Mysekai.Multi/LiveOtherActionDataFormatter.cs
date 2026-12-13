using System;
using Sekai.Multiplay;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace MessagePack.Formatters.Sekai.Mysekai.Multi
{
	public sealed class LiveOtherActionDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.Mysekai.Multi.LiveOtherActionData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.Mysekai.Multi.LiveOtherActionData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.UserId, formatterResolver);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.UserName, formatterResolver);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.Multiplay.ActionType>().Serialize(ref bytes, num, value.ActionType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.ActionId);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::UnityEngine.Vector3>().Serialize(ref bytes, num, value.Vector, formatterResolver);
		}

		public global::Sekai.Mysekai.Multi.LiveOtherActionData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string userId;
				string userName;
				global::Sekai.Multiplay.ActionType actionType;
				int actionId;
				float x;
				float y;
				float z;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					userId = null;
					userName = null;
					actionType = global::Sekai.Multiplay.ActionType.Action;
					actionId = 0;
					x = 0f;
					y = 0f;
					z = 0f;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 4u)
						{
							switch (num3)
							{
							case 4:
							{
								global::UnityEngine.Vector3 vector = formatterResolver.GetFormatterWithVerify<global::UnityEngine.Vector3>().Deserialize(bytes, num4, formatterResolver, out readSize);
								float x2 = vector.x;
								float y2 = vector.y;
								z = vector.z;
								y = y2;
								x = x2;
								break;
							}
							case 3:
								actionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 2:
								actionType = formatterResolver.GetFormatterWithVerify<global::Sekai.Multiplay.ActionType>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 1:
								userName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							default:
								userId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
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
					userId = null;
					userName = null;
					actionType = global::Sekai.Multiplay.ActionType.Action;
					actionId = 0;
					x = 0f;
					y = 0f;
					z = 0f;
				}
				readSize = num6 - offset;
				return new global::Sekai.Mysekai.Multi.LiveOtherActionData
				{
					UserId = userId,
					UserName = userName,
					ActionType = actionType,
					ActionId = actionId,
					Vector = 
					{
						x = x,
						y = y,
						z = z
					}
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
