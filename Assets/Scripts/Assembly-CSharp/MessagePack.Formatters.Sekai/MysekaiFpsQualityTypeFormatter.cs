using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MysekaiFpsQualityTypeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MysekaiFpsQualityType>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MysekaiFpsQualityType value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.MysekaiFpsQualityType Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.MysekaiFpsQualityType)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
