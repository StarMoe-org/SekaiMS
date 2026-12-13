using System;
using System.Security.Cryptography;

namespace Diarkis.Lib
{
	public class Encryption
	{
		private const int _macLen = 32;

		private const int _aesBlockSize = 16;

		public static byte[] EncryptAndSign(byte[] key, byte[] iv, byte[] macKey, byte[] payload)
		{
			return EncryptAndSign(key, iv, macKey, payload, payload.Length);
		}

		public static byte[] EncryptAndSign(byte[] key, byte[] iv, byte[] macKey, byte[] payload, int payloadLength)
		{
			byte[] array = Encrypt(key, iv, payload, payloadLength);
			byte[] array2 = new byte[array.Length + 36];
			byte[] bytes = global::System.BitConverter.GetBytes(payloadLength);
			global::System.Array.Reverse(bytes);
			global::System.Buffer.BlockCopy(bytes, 0, array2, 0, 4);
			global::System.Buffer.BlockCopy(new global::System.Security.Cryptography.HMACSHA256(macKey).ComputeHash(array), 0, array2, 4, 32);
			global::System.Buffer.BlockCopy(array, 0, array2, 36, array.Length);
			return array2;
		}

		public static byte[] AuthAndDecrypt(byte[] key, byte[] iv, byte[] macKey, byte[] payload)
		{
			byte[] array = Slice_(payload, 0, 4);
			global::System.Array.Reverse(array);
			int size = global::System.BitConverter.ToInt32(array, 0);
			byte[] array2 = Slice_(payload, 4, payload.Length);
			byte[] array3 = Slice_(array2, 0, 32);
			global::System.Security.Cryptography.HMACSHA256 hMACSHA = new global::System.Security.Cryptography.HMACSHA256(macKey);
			byte[] array4 = Slice_(array2, 32, array2.Length);
			byte[] array5 = hMACSHA.ComputeHash(array4);
			if (BytesEqual_(array3, array5))
			{
				return Decrypt(key, iv, size, array4);
			}
			object[] array6 = new object[3]
			{
				Util.BytesToHexString(macKey),
				Util.BytesToHexString(array5),
				null
			};
			string text = Util.BytesToHexString(array3);
			if (text != null)
			{
				array6[2] = text;
				global::Diarkis.Logger.Error("AuthAndDecrypt Bad Signature =>\n  macKey=0x{0}\n cliHmac=0x{1}\n serverHmac=0x{2}", array6);
				throw new global::System.ArgumentException("Bad Signature");
			}
			array6[2] = text;
			global::Diarkis.Logger.Error("AuthAndDecrypt Bad Signature =>\n  macKey=0x{0}\n cliHmac=0x{1}\n serverHmac=0x{2}", array6);
			throw new global::System.ArgumentException("Bad Signature");
		}

		public static byte[] Encrypt(byte[] key, byte[] iv, byte[] payload, int payloadLength)
		{
			global::System.Security.Cryptography.Aes aes = global::System.Security.Cryptography.Aes.Create();
			aes.Mode = global::System.Security.Cryptography.CipherMode.CBC;
			aes.Key = key;
			aes.IV = iv;
			aes.Padding = global::System.Security.Cryptography.PaddingMode.None;
			global::System.Security.Cryptography.ICryptoTransform cryptoTransform = aes.CreateEncryptor();
			byte[] array = PaddingWithTrailingZero_(payload, payloadLength);
			return cryptoTransform.TransformFinalBlock(array, 0, array.Length);
		}

		public static byte[] Decrypt(byte[] key, byte[] iv, int size, byte[] payload)
		{
			global::System.Security.Cryptography.Aes aes = global::System.Security.Cryptography.Aes.Create();
			aes.Mode = global::System.Security.Cryptography.CipherMode.CBC;
			aes.Key = key;
			aes.IV = iv;
			aes.Padding = global::System.Security.Cryptography.PaddingMode.Zeros;
			return Slice_(aes.CreateDecryptor().TransformFinalBlock(payload, 0, payload.Length), 0, size);
		}

		private static byte[] Slice_(byte[] source, int start, int end)
		{
			byte[] array = new byte[(((uint)end >> 31 << 31 != 0) ? (source.Length + end) : end) - start];
			global::System.Array.Copy(source, start, array, 0, array.Length);
			return array;
		}

		public static byte[] _Combine(byte[] buf, byte[] packet)
		{
			int num = buf.Length;
			byte[] array = new byte[packet.Length + num];
			global::System.Buffer.BlockCopy(buf, 0, array, 0, buf.Length);
			global::System.Buffer.BlockCopy(packet, 0, array, buf.Length, packet.Length);
			return array;
		}

		private static byte[] PaddingWithTrailingZero_(byte[] bytes, int dataLen)
		{
			byte[] src = new byte[16 - ((dataLen <= 15) ? dataLen : (dataLen & 0xF))];
			byte[] array = new byte[16 - ((dataLen <= 15) ? dataLen : (dataLen & 0xF)) + dataLen];
			global::System.Buffer.BlockCopy(bytes, 0, array, 0, dataLen);
			global::System.Buffer.BlockCopy(src, 0, array, dataLen, 16 - ((dataLen <= 15) ? dataLen : (dataLen & 0xF)));
			return array;
		}

		private static bool BytesEqual_(byte[] a, byte[] b)
		{
			int num = a.Length;
			if (num == b.Length)
			{
				if (num >= 1)
				{
					int num2 = 0;
					long num3 = 0L;
					byte b2;
					byte b3;
					while (true)
					{
						if (0 - num + num2 == 0)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						b2 = a[(nint)num3];
						b3 = b[(nint)num3];
						if (0 - num + num2 == -1)
						{
							return b2 == b3;
						}
						if (b2 != b3)
						{
							break;
						}
						num3 = (uint)(num2 + 1);
						num2++;
					}
					return b2 == b3;
				}
				return true;
			}
			return false;
		}
	}
}
