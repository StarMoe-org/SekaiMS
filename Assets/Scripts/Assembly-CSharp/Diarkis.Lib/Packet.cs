using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Diarkis.Lib
{
	public class Packet
	{
		public class Header
		{
			public uint Ver;

			public uint Cmd;

			public uint Status;

			public int PayloadSize;
		}

		public class Error
		{
			private string message;

			private uint code;

			public string Message
			{
				get
				{
					return message;
				}
				set
				{
					message = value;
				}
			}

			public uint Code
			{
				get
				{
					return code;
				}
				set
				{
					code = value;
				}
			}
		}

		public class Notification
		{
			private uint _ver;

			private uint _cmd;

			private byte[] _message;

			public uint Ver => _ver;

			public uint Cmd => _cmd;

			public byte[] Message => _message;

			public Notification(uint ver, uint cmd, byte[] message)
			{
				_message = message;
				_ver = ver;
				_cmd = cmd;
			}
		}

		public struct UDPPacket
		{
			public bool Invalid;

			public uint Flag;

			public uint Seq;

			public byte[] Packet;

			public bool IsRUDP;
		}

		public struct Parsed
		{
			public bool Invalid;

			public Header Header;

			public byte[] Payload;

			public int ConsumedSize;
		}

		public struct Addr
		{
			public string Address;

			public int Port;
		}

		public struct P2PClientAddr
		{
			public string UserID;

			public string PublicAddr;

			public string[] LocalAddrs;

			public byte[] EncryptionKey;

			public byte[] EncryptionIV;

			public byte[] MacKey;
		}

		public const uint UDP_PROTO = 1u;

		public const uint RUDP_PROTO_SYN = 2u;

		public const uint RUDP_PROTO_DAT = 3u;

		public const uint RUDP_PROTO_ACK = 4u;

		public const uint RUDP_PROTO_RST = 5u;

		public const uint RUDP_PROTO_EACK = 6u;

		public const uint RUDP_PROTO_FIN = 7u;

		public const uint PUSH_STATUS = 255u;

		public const int REQ_HEADER_SIZE = 10;

		public const int RES_HEADER_SIZE = 11;

		public static P2PClientAddr[] GetP2PClientAddrs(byte[] bytes, string myAddr)
		{
			int num = bytes.Length;
			P2PClientAddr[] array2;
			if (num > 48)
			{
				string[] array = ToStringList(Slice(bytes, 48, num + -48));
				if (array.Length != 0)
				{
					byte[] buf = Slice(bytes, 0, 48);
					int num2 = array.Length;
					array2 = new P2PClientAddr[(int)((uint)((num2 < 0) ? (num2 + 1) : num2) >> 1 << 1) >> 1];
					int num3 = array.Length;
					int num6;
					if (num3 >= 1)
					{
						int num4 = 0;
						long num5 = 0L;
						num6 = 0;
						long num7 = 0L;
						while (true)
						{
							if ((uint)num4 >= (uint)num3)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)(1 | ((int)(((ulong)num5 >> 1) & 0x7FFFFFFFL) << 1)) >= (uint)num3)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							string userID = array[(nint)num5];
							string[] array3 = ToStringList(global::System.Convert.FromBase64String(array[(nint)(((long)((((((ulong)num4 >> 1) & 0xFFFFFFFFFFFFFFFL) * 2L) & 0xFFFFFFFFFFFFFFFL) << 4) >> 4) + 1L)]));
							byte[] encryptionKey = Slice(buf, 0, 16);
							byte[] encryptionIV = Slice(buf, 16, 16);
							byte[] macKey = Slice(buf, 32, 16);
							if (array3.Length != 0 && !(array3[0] == myAddr))
							{
								string publicAddr = array3[0];
								global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
								int num8 = array3.Length;
								if (num8 >= 2)
								{
									long num9 = 5L;
									uint num10 = (uint)num8;
									while (true)
									{
										if ((uint)(num9 + -4L) >= num10)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										if (list == null)
										{
											throw new global::System.NullReferenceException();
										}
										list.Add(array3[(nint)(num9 + -4L)]);
										int num11 = array3.Length;
										if (num9 + -3L >= num11)
										{
											break;
										}
										num9++;
										num10 = (uint)num11;
									}
								}
								string[] localAddrs = list.ToArray();
								if ((uint)num6 >= (uint)array2.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								array2[(nint)num7] = new P2PClientAddr
								{
									UserID = userID,
									PublicAddr = publicAddr,
									LocalAddrs = localAddrs,
									EncryptionKey = encryptionKey,
									EncryptionIV = encryptionIV,
									MacKey = macKey
								};
								num7 = (uint)(num6 + 1);
								num6++;
							}
							num3 = array.Length;
							if (num4 + 2 >= num3)
							{
								break;
							}
							num5 = (uint)(num4 + 2);
							num4 += 2;
						}
					}
					else
					{
						num6 = 0;
					}
					global::System.Array.Resize(ref array2, num6);
				}
				else
				{
					object[] array4 = new object[1];
					string text = string.Join(" ", bytes);
					string str;
					if (text != null)
					{
						array4[0] = text;
						str = "[GetP2PClientAddrs] address list is empty => {0}";
					}
					else
					{
						array4[0] = text;
						str = "[GetP2PClientAddrs] address list is empty => {0}";
					}
					global::Diarkis.Logger.Error(str, array4);
					array2 = null;
				}
			}
			else
			{
				object[] array4 = new object[1];
				string text2 = string.Join(" ", bytes);
				if (text2 != null)
				{
					array4[0] = text2;
					global::Diarkis.Logger.Error("[GetP2PClientAddrs] byte array too small => {0}", array4);
					array2 = null;
				}
				else
				{
					array4[0] = text2;
					global::Diarkis.Logger.Error("[GetP2PClientAddrs] byte array too small => {0}", array4);
					array2 = null;
				}
			}
			return array2;
		}

		public static Error ToError(byte[] bytes)
		{
			Error error;
			if (bytes.Length >= 9)
			{
				if (bytes[0] != 13)
				{
					error = null;
				}
				else if (bytes[1] != 14)
				{
					error = null;
				}
				else if (bytes[2] != 10)
				{
					error = null;
				}
				else if (bytes[3] != 15)
				{
					error = null;
				}
				else
				{
					error = new Error();
					byte[] array = Slice(bytes, 4, 4);
					global::System.Array.Reverse(array);
					error.Code = (uint)global::System.BitConverter.ToInt16(array, 0);
					error.Message = global::System.Text.Encoding.UTF8.GetString(Slice(bytes, 6, bytes.Length + -6));
				}
			}
			else
			{
				error = null;
			}
			return error;
		}

		public static string ExtractClientAddressFromKeepAlive(byte[] payload)
		{
			byte[] array = Slice(payload, payload.Length + -2, 2);
			global::System.Array.Reverse(array);
			ushort num = global::System.BitConverter.ToUInt16(array, 0);
			int num2 = payload.Length;
			if (num < num2)
			{
				byte[] array2 = Slice(payload, 0, num);
				byte[] array3 = new byte[array2.Length + -9];
				global::System.Buffer.BlockCopy(array2, 9, array3, 0, array3.Length);
				return global::System.Text.Encoding.UTF8.GetString(array3);
			}
			byte[] array4 = new byte[num2 + -9];
			global::System.Buffer.BlockCopy(payload, 9, array4, 0, array4.Length);
			return global::System.Text.Encoding.UTF8.GetString(array4);
		}

		public static byte[] ExtractAdditionalDataFromKeepAlive(byte[] payload)
		{
			int num = payload.Length;
			if (num > 2)
			{
				byte[] array = Slice(payload, num + -2, 2);
				global::System.Array.Reverse(array);
				ushort num2 = global::System.BitConverter.ToUInt16(array, 0);
				int num3 = payload.Length;
				if (num2 >= num3)
				{
					return new byte[0];
				}
				return Slice(payload, num2, num3 - num2 + -2);
			}
			return new byte[0];
		}

		public static Notification[] ExtractNotifications(byte[] bytes)
		{
			global::System.Collections.Generic.List<global::Diarkis.Lib.Packet.Notification> list = new global::System.Collections.Generic.List<global::Diarkis.Lib.Packet.Notification>();
			if (bytes.Length >= 1)
			{
				int num = 0;
				while (true)
				{
					ushort num2 = ToUInt16BE(bytes, num);
					list.Add(new Notification(bytes[num + 2], ToUInt16BE(bytes, num + 3), Slice(bytes, num + 5, num2 + -5)));
					if (num + num2 >= bytes.Length)
					{
						break;
					}
					num += num2;
				}
				return list.ToArray();
			}
			return list.ToArray();
		}

		public static ushort ToUInt16BE(byte[] bytes, int offset)
		{
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return (ushort)(bytes[offset + 1] | (ushort)(bytes[offset] << (8 & 0xF)));
		}

		public static byte[] AddrToBytes(string addr, int port)
		{
			byte[] bytes = global::System.BitConverter.GetBytes(port);
			global::System.Array.Reverse(bytes);
			return Combine(bytes, global::System.Text.Encoding.UTF8.GetBytes(addr));
		}

		public static Addr AddrFromBytes(byte[] bytes)
		{
			byte[] array = new byte[4];
			global::System.Buffer.BlockCopy(bytes, 0, array, 0, 4);
			global::System.Array.Reverse(array);
			int port = global::System.BitConverter.ToInt32(array, 0);
			byte[] array2 = new byte[bytes.Length + -4];
			global::System.Buffer.BlockCopy(bytes, 4, array2, 0, array2.Length);
			string address = global::System.Text.Encoding.UTF8.GetString(array2);
			return new Addr
			{
				Address = address,
				Port = port
			};
		}

		public static byte[] Combine(byte[] buf, byte[] packet)
		{
			if (buf.Length == 0)
			{
				return packet;
			}
			int num = packet.Length;
			if (num != 0)
			{
				return Combine(buf, packet, num);
			}
			return buf;
		}

		public static byte[] Combine(byte[] buf, byte[] packet, int packetLength)
		{
			byte[] array = new byte[buf.Length + packetLength];
			global::System.Buffer.BlockCopy(buf, 0, array, 0, buf.Length);
			global::System.Buffer.BlockCopy(packet, 0, array, buf.Length, packetLength);
			return array;
		}

		public static byte[] Slice(byte[] buf, int offset, int size)
		{
			byte[] array = new byte[size];
			global::System.Buffer.BlockCopy(buf, offset, array, 0, size);
			return array;
		}

		public static bool Equal(byte[] b1, int start1, int end1, byte[] b2, int start2, int end2)
		{
			if (end1 == end2)
			{
				int num = b1.Length;
				if (num <= start1)
				{
					return false;
				}
				if (end1 + start1 > num)
				{
					return false;
				}
				int num2 = b2.Length;
				if (num2 <= start2)
				{
					return false;
				}
				if (end2 + start2 > num2)
				{
					return false;
				}
				if (end1 >= 1)
				{
					long num3 = (((uint)num >= (uint)start1) ? ((uint)(num - start1)) : 0L);
					long num4 = (((uint)num2 >= (uint)start2) ? ((uint)(num2 - start2)) : 0L);
					ulong num5 = (uint)start1;
					ulong num6 = (uint)start2;
					long num7 = (uint)end1 + -1L;
					int num8 = start2;
					int num9 = start1;
					long num10 = num7;
					long num11 = (long)num6;
					long num12 = (long)num5;
					long num13 = num4;
					long num14 = num3;
					byte b3;
					byte b4;
					while (true)
					{
						if (num14 == 0L)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (num13 == 0L)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						b3 = b1[(nint)num12];
						b4 = b2[(nint)num11];
						if (num10 == 0L)
						{
							return b3 == b4;
						}
						if (b3 != b4)
						{
							break;
						}
						num14 += -1L;
						num13 += -1L;
						num12 = (uint)(num9 + 1);
						num11 = (uint)(num8 + 1);
						num10 += -1L;
						num9++;
						num8++;
					}
					return b3 == b4;
				}
				return true;
			}
			return false;
		}

		public static byte[] DictionaryToBytes(global::System.Collections.Generic.Dictionary<string, double> dic)
		{
			byte[] array = new byte[0];
			foreach (global::System.Collections.Generic.KeyValuePair<string, double> item in dic)
			{
				byte[] bytes = global::System.BitConverter.GetBytes(item.Value);
				global::System.Array.Reverse(bytes);
				byte[] bytes2 = global::System.Text.Encoding.UTF8.GetBytes(item.Key);
				if (bytes2.Length >= 256)
				{
					object[] array2 = new object[1];
					if (item.Key != null && !(item.Key is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[0] = item.Key;
					global::Diarkis.Logger.Error("DictionaryToBytes - Name must not be longer than 0xFF => {0}", array2);
					array = new byte[0];
					break;
				}
				byte[] packet = new byte[1] { (byte)(bytes2.Length & 0xFF) };
				array = Combine(array, bytes);
				array = Combine(array, packet);
				array = Combine(array, bytes2);
			}
			return array;
		}

		public static global::System.Collections.Generic.Dictionary<string, double> ToDictionary(byte[] bytes)
		{
			global::System.Collections.Generic.Dictionary<string, double> dictionary = new global::System.Collections.Generic.Dictionary<string, double>();
			if (bytes.Length >= 1)
			{
				int num = 0;
				while (true)
				{
					byte[] array = Slice(bytes, num, 8);
					global::System.Array.Reverse(array);
					byte b = bytes[num + 8];
					byte[] bytes2 = Slice(bytes, num + 9, b);
					double value = global::System.BitConverter.ToDouble(array, 0);
					dictionary[global::System.Text.Encoding.UTF8.GetString(bytes2)] = value;
					if (num + 9 + b >= bytes.Length)
					{
						break;
					}
					num = num + 9 + b;
				}
				return dictionary;
			}
			return dictionary;
		}

		public static byte[] StringListToBytes(global::System.Collections.Generic.List<string> list)
		{
			int count = list.Count;
			byte[] array = new byte[0];
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					string s = list[num];
					byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(s);
					byte[] bytes2 = global::System.BitConverter.GetBytes(bytes.Length);
					global::System.Array.Reverse(bytes2);
					array = Combine(array, Combine(bytes2, bytes));
					if (count == num + 1)
					{
						break;
					}
					num++;
				}
				return array;
			}
			return array;
		}

		public static string[] ToStringList(byte[] payload)
		{
			int num = payload.Length;
			string[] array = new string[0];
			if (num >= 5)
			{
				byte[] array2 = new byte[4];
				int num2 = payload.Length;
				if (num2 < 1)
				{
					return array;
				}
				int num3 = 0;
				long num4 = 0L;
				int num5 = 0;
				string[] array4;
				while (true)
				{
					if (num3 + 4 >= num2)
					{
						return array;
					}
					global::System.Buffer.BlockCopy(payload, num3, array2, 0, 4);
					global::System.Array.Reverse(array2);
					int num6 = global::System.BitConverter.ToInt32(array2, 0);
					if (num6 + (num3 + 4) > payload.Length)
					{
						return array;
					}
					byte[] array3 = new byte[num6];
					global::System.Buffer.BlockCopy(payload, num3 + 4, array3, 0, num6);
					array4 = new string[array.Length + 1];
					array.CopyTo(array4, 0);
					array4[(nint)num4] = global::System.Text.Encoding.UTF8.GetString(array3);
					num2 = payload.Length;
					if (num6 + (num3 + 4) >= num2)
					{
						break;
					}
					num3 = num6 + (num3 + 4);
					array = array4;
					num4 = (uint)(num5 + 1);
					num5++;
				}
				array = array4;
			}
			return array;
		}

		public static byte[] BytesListToBytesMin(global::System.Collections.Generic.List<byte[]> list)
		{
			int count = list.Count;
			byte[] array = new byte[1];
			byte[] array2 = new byte[0];
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					byte[] array3 = list[num];
					array[0] = (byte)(array3.Length & 0xFF);
					array2 = Combine(array2, Combine(array, array3));
					if (count == num + 1)
					{
						break;
					}
					num++;
				}
				return array2;
			}
			return array2;
		}

		public static global::System.Collections.Generic.List<byte[]> BytesToBytesListMin(byte[] bytes)
		{
			int num = bytes.Length;
			global::System.Collections.Generic.List<byte[]> list = new global::System.Collections.Generic.List<byte[]>();
			if (num >= 2)
			{
				int num2 = bytes.Length;
				if (num2 < 1)
				{
					return list;
				}
				int num3 = 0;
				long num4 = 0L;
				while (true)
				{
					if (num3 + 1 >= num2)
					{
						return list;
					}
					byte b = bytes[(nint)num4];
					if (num3 + 1 + b > num2)
					{
						return list;
					}
					byte[] array = new byte[b];
					global::System.Buffer.BlockCopy(bytes, num3 + 1, array, 0, b);
					list.Add(array);
					num2 = bytes.Length;
					if (num3 + 1 + b >= num2)
					{
						break;
					}
					num4 = (uint)(num3 + 1 + b);
					num3 = num3 + 1 + b;
				}
				return list;
			}
			return list;
		}

		public static byte[] BytesListToBytes(global::System.Collections.Generic.List<byte[]> list)
		{
			int count = list.Count;
			byte[] array = new byte[0];
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					byte[] array2 = list[num];
					byte[] bytes = global::System.BitConverter.GetBytes(array2.Length);
					global::System.Array.Reverse(bytes);
					array = Combine(array, Combine(bytes, array2));
					if (count == num + 1)
					{
						break;
					}
					num++;
				}
				return array;
			}
			return array;
		}

		public static global::System.Collections.Generic.List<byte[]> ToBytesList(byte[] payload)
		{
			int num = payload.Length;
			global::System.Collections.Generic.List<byte[]> list = new global::System.Collections.Generic.List<byte[]>();
			if (num >= 5)
			{
				byte[] array = new byte[4];
				int num2 = payload.Length;
				if (num2 < 1)
				{
					return list;
				}
				int num3 = 0;
				while (true)
				{
					if (num3 + 4 >= num2)
					{
						return list;
					}
					global::System.Buffer.BlockCopy(payload, num3, array, 0, 4);
					global::System.Array.Reverse(array);
					int num4 = global::System.BitConverter.ToInt32(array, 0);
					if (num4 + (num3 + 4) > payload.Length)
					{
						return list;
					}
					byte[] array2 = new byte[num4];
					global::System.Buffer.BlockCopy(payload, num3 + 4, array2, 0, num4);
					list.Add(array2);
					num2 = payload.Length;
					if (num4 + (num3 + 4) >= num2)
					{
						break;
					}
					num3 = num4 + (num3 + 4);
				}
				return list;
			}
			return list;
		}

		public static bool IsReconnectPayload(byte[] payload)
		{
			if (payload.Length >= 5)
			{
				byte[] array = new byte[4];
				global::System.Buffer.BlockCopy(payload, 0, array, 0, 4);
				if (array[0] != 190)
				{
					return false;
				}
				if (array[1] != 239)
				{
					return false;
				}
				if (array[2] != 254)
				{
					return false;
				}
				if (array[3] != 237)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public static string ParseReconnectPayload(byte[] payload)
		{
			if (payload.Length > 4)
			{
				if (!IsReconnectPayload(payload))
				{
					return "";
				}
				byte[] array = new byte[payload.Length + -4];
				global::System.Buffer.BlockCopy(payload, 4, array, 0, array.Length);
				return global::System.Text.Encoding.UTF8.GetString(array);
			}
			return "";
		}

		public static byte[] CreateUDPPacket(uint flag, uint seq, byte[] packet)
		{
			byte[] bytes = global::System.BitConverter.GetBytes((int)seq);
			bytes[3] = (byte)(flag & 0xFF);
			return Combine(bytes, packet);
		}

		public static byte[] Create(uint ver, uint cmd, byte[] payload)
		{
			byte[] array = new byte[payload.Length + 10];
			global::System.Buffer.BlockCopy(HeaderSymbol_(), 0, array, 0, 4);
			global::System.Buffer.BlockCopy(global::System.BitConverter.GetBytes(global::System.Net.IPAddress.HostToNetworkOrder(payload.Length)), 0, array, 4, 4);
			array[4] = (byte)(ver & 0xFF);
			global::System.Buffer.BlockCopy(global::System.BitConverter.GetBytes((int)global::System.Net.IPAddress.HostToNetworkOrder((short)(ushort)(cmd & 0xFFFF))), 0, array, 8, 2);
			global::System.Buffer.BlockCopy(payload, 0, array, 10, payload.Length);
			return array;
		}

		public static byte[] CreateSecurePayload(byte[] sid, byte[] key, byte[] iv, byte[] macKey, byte[] payload)
		{
			return CreateSecurePayload(sid, key, iv, macKey, payload, payload.Length);
		}

		public static byte[] CreateSecurePayload(byte[] sid, byte[] key, byte[] iv, byte[] macKey, byte[] payload, int payloadLength)
		{
			if (key != null)
			{
				if (iv == null)
				{
					return Combine(sid, payload, payloadLength);
				}
				if (macKey == null)
				{
					return Combine(sid, payload, payloadLength);
				}
				if (key.Length == 0)
				{
					return Combine(sid, payload, payloadLength);
				}
				if (iv.Length == 0)
				{
					return Combine(sid, payload, payloadLength);
				}
				if (macKey.Length == 0)
				{
					return Combine(sid, payload, payloadLength);
				}
				return Combine(sid, Encryption.EncryptAndSign(key, iv, macKey, payload, payloadLength));
			}
			return Combine(sid, payload, payloadLength);
		}

		public static byte[] DecryptSecurePayload(byte[] key, byte[] iv, byte[] macKey, byte[] payload)
		{
			if (key != null)
			{
				if (iv == null)
				{
					return payload;
				}
				if (macKey == null)
				{
					return payload;
				}
				if (key.Length == 0)
				{
					return payload;
				}
				if (iv.Length == 0)
				{
					return payload;
				}
				if (macKey.Length == 0)
				{
					return payload;
				}
				return Encryption.AuthAndDecrypt(key, iv, macKey, payload);
			}
			return payload;
		}

		private static bool IsSecureEnabled_(byte[] key, byte[] iv, byte[] macKey)
		{
			if (key != null)
			{
				if (iv == null)
				{
					return false;
				}
				if (macKey == null)
				{
					return false;
				}
				if (key.Length == 0)
				{
					return false;
				}
				if (iv.Length == 0)
				{
					return false;
				}
				if (macKey.Length == 0)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public static UDPPacket ParseUDPPacket(byte[] packet)
		{
			int seq;
			byte[] packet2;
			bool isRUDP;
			uint flag;
			bool invalid;
			if (packet.Length > 3)
			{
				byte[] array = new byte[4];
				global::System.Buffer.BlockCopy(packet, 0, array, 0, 4);
				byte b = array[3];
				array[3] = 0;
				seq = global::System.BitConverter.ToInt32(array, 0);
				packet2 = Slice(packet, 4, packet.Length + -4);
				byte num = b;
				isRUDP = b != 1;
				flag = num;
				invalid = false;
			}
			else
			{
				invalid = true;
				flag = 0u;
				seq = 0;
				packet2 = null;
				isRUDP = false;
			}
			return new UDPPacket
			{
				Invalid = invalid,
				Flag = flag,
				Seq = (uint)seq,
				Packet = packet2,
				IsRUDP = isRUDP
			};
		}

		public static Parsed Parse(byte[] packet)
		{
			Header header;
			byte[] array;
			bool invalid;
			int consumedSize;
			if (packet.Length > 10)
			{
				header = ParseHeader(packet);
				int num = packet.Length;
				int payloadSize = header.PayloadSize;
				if (payloadSize > num + -11)
				{
					throw new global::System.Exception("Invalid payload size");
				}
				array = new byte[payloadSize];
				global::System.Buffer.BlockCopy(packet, 11, array, 0, header.PayloadSize);
				int payloadSize2 = header.PayloadSize;
				invalid = false;
				consumedSize = payloadSize2 + 11;
			}
			else
			{
				invalid = true;
				header = null;
				array = null;
				consumedSize = 0;
			}
			return new Parsed
			{
				Invalid = invalid,
				Header = header,
				Payload = array,
				ConsumedSize = consumedSize
			};
		}

		public static Header ParseHeader(byte[] packet)
		{
			byte[] array = new byte[4];
			global::System.Buffer.BlockCopy(packet, 0, array, 0, 4);
			if (IsHeaderSymbol_(array))
			{
				global::System.Buffer.BlockCopy(packet, 4, array, 0, 4);
				global::System.Array.Reverse(array);
				array[3] = 0;
				int payloadSize = global::System.BitConverter.ToInt32(array, 0);
				Header header = new Header();
				header.PayloadSize = payloadSize;
				int num = array.Length;
				array[0] = 0;
				array[1] = 0;
				array[2] = 0;
				array[3] = 0;
				global::System.Buffer.BlockCopy(packet, 4, array, 0, 4);
				int num2 = array.Length;
				array[1] = 0;
				array[2] = 0;
				array[3] = 0;
				header.Ver = global::System.BitConverter.ToUInt32(array, 0);
				global::System.Buffer.BlockCopy(packet, 8, array, 0, 2);
				int num3 = array.Length;
				if (num3 == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (2u >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[2] = array[0];
				if (num3 == 3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[3] = array[1];
				global::System.Array.Reverse(array);
				header.Cmd = global::System.BitConverter.ToUInt16(array, 0);
				global::System.Buffer.BlockCopy(packet, 10, array, 0, 1);
				int num4 = array.Length;
				array[1] = 0;
				array[2] = 0;
				array[3] = 0;
				header.Status = global::System.BitConverter.ToUInt32(array, 0);
				return header;
			}
			throw new global::System.Exception("Invalid packet header symbol");
		}

		private static bool IsHeaderSymbol_(byte[] bytes)
		{
			byte[] array = HeaderSymbol_();
			int num = bytes.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num2 = array.Length;
			if (num2 == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (bytes[0] == array[0])
			{
				if (1u >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (1u >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (bytes[1] != array[1])
				{
					return false;
				}
				if (2u >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (2u >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (bytes[2] != array[2])
				{
					return false;
				}
				if (3u >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (3u >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (bytes[3] != array[3])
				{
					return false;
				}
				return true;
			}
			return false;
		}

		private static byte[] HeaderSymbol_()
		{
			return new byte[4] { 254, 190, 222, 239 };
		}
	}
}
