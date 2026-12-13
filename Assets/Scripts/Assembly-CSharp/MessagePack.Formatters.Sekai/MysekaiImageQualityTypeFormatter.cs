using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MysekaiImageQualityTypeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MysekaiImageQualityType>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MysekaiImageQualityType value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.MysekaiImageQualityType Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.MysekaiImageQualityType)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
