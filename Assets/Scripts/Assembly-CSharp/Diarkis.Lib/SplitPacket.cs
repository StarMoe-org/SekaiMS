using System;
using System.Collections.Generic;
using System.Threading;

namespace Diarkis.Lib
{
	public class SplitPacket
	{
		private short _id;

		private global::System.Collections.Generic.List<byte[]> _bytes;

		private global::System.Collections.Generic.List<int> _seen;

		private int _totalCount;

		private int _currentCount;

		private int _totalSize;

		private bool _enableInsertLegacyCode;

		public static short GetSplitPacketID(byte[] bytes)
		{
			byte[] array = new byte[2];
			global::System.Buffer.BlockCopy(bytes, 4, array, 0, 2);
			global::System.Array.Reverse(array);
			return global::System.BitConverter.ToInt16(array, 0);
		}

		public static global::System.Collections.Generic.List<byte[]> Create(short id, byte[] bytes, int splitSize)
		{
			global::System.Collections.Generic.List<byte[]> list = new global::System.Collections.Generic.List<byte[]>();
			int num = (int)decimal.Ceiling((decimal)bytes.Length / (decimal)splitSize);
			if (num == 1)
			{
				byte[] array = new byte[bytes.Length + 10];
				int num2 = array.Length;
				array[0] = byte.MaxValue;
				array[1] = 254;
				array[2] = 253;
				array[3] = 252;
				byte[] bytes2 = global::System.BitConverter.GetBytes(id);
				global::System.Array.Reverse(bytes2);
				global::System.Buffer.BlockCopy(bytes2, 0, array, 4, 2);
				byte[] bytes3 = global::System.BitConverter.GetBytes((short)0);
				global::System.Array.Reverse(bytes3);
				global::System.Buffer.BlockCopy(bytes3, 0, array, 6, 2);
				byte[] bytes4 = global::System.BitConverter.GetBytes((short)1);
				global::System.Array.Reverse(bytes4);
				global::System.Buffer.BlockCopy(bytes4, 0, array, 8, 2);
				global::System.Buffer.BlockCopy(bytes, 0, array, 10, bytes.Length);
				list.Add(array);
			}
			else if (bytes.Length >= 1)
			{
				int num3 = splitSize;
				short num4 = 0;
				int num5 = 0;
				while (true)
				{
					byte[] array2 = new byte[num3 + 10];
					int num6 = array2.Length;
					array2[0] = byte.MaxValue;
					array2[1] = 254;
					array2[2] = 253;
					array2[3] = 252;
					byte[] bytes5 = global::System.BitConverter.GetBytes(id);
					global::System.Array.Reverse(bytes5);
					global::System.Buffer.BlockCopy(bytes5, 0, array2, 4, 2);
					byte[] bytes6 = global::System.BitConverter.GetBytes(num4);
					global::System.Array.Reverse(bytes6);
					global::System.Buffer.BlockCopy(bytes6, 0, array2, 6, 2);
					byte[] bytes7 = global::System.BitConverter.GetBytes((short)(ushort)(num & 0xFFFF));
					global::System.Array.Reverse(bytes7);
					global::System.Buffer.BlockCopy(bytes7, 0, array2, 8, 2);
					byte[] array3 = new byte[num3];
					global::System.Buffer.BlockCopy(bytes, num5, array3, 0, array3.Length);
					global::System.Buffer.BlockCopy(array3, 0, array2, 10, array3.Length);
					list.Add(array2);
					int num7 = bytes.Length;
					if (num7 <= num3 + num5)
					{
						break;
					}
					int num8 = ((num7 - (num3 + num5) >= num3) ? num3 : (num7 - (num3 + num5)));
					short num9 = (short)((ushort)num4 + (ushort)1);
					num5 = num3 + num5;
					num4 = num9;
					num3 = num8;
				}
			}
			return list;
		}

		public static bool IsSplitPacket(byte[] bytes)
		{
			if (bytes.Length >= 11)
			{
				if (bytes[0] != byte.MaxValue)
				{
					return false;
				}
				if (bytes[1] != 254)
				{
					return false;
				}
				if (bytes[2] != 253)
				{
					return false;
				}
				return bytes[3] == 252;
			}
			return false;
		}

		public SplitPacket(byte[] bytes, bool enableLegacyCode)
		{
			byte[] array = new byte[2];
			global::System.Buffer.BlockCopy(bytes, 4, array, 0, 2);
			global::System.Array.Reverse(array);
			_id = global::System.BitConverter.ToInt16(array, 0);
			global::System.Buffer.BlockCopy(bytes, 8, array, 0, 2);
			global::System.Array.Reverse(array);
			short num = global::System.BitConverter.ToInt16(array, 0);
			_currentCount = 0;
			_totalSize = 0;
			_totalCount = num;
			_bytes = new global::System.Collections.Generic.List<byte[]>();
			if (_totalCount >= 1)
			{
				int num2 = 0;
				while (true)
				{
					_bytes.Add(new byte[0]);
					if (num2 + 1 >= _totalCount)
					{
						break;
					}
					num2++;
				}
			}
			_seen = new global::System.Collections.Generic.List<int>();
			_enableInsertLegacyCode = enableLegacyCode;
			Add(bytes);
		}

		public void Add(byte[] bytes)
		{
			if (!IsSplitPacket(bytes))
			{
				return;
			}
			byte[] array = new byte[2];
			global::System.Buffer.BlockCopy(bytes, 4, array, 0, 2);
			global::System.Array.Reverse(array);
			short num = global::System.BitConverter.ToInt16(array, 0);
			if ((ushort)_id != (ushort)num)
			{
				return;
			}
			global::System.Buffer.BlockCopy(bytes, 6, array, 0, 2);
			global::System.Array.Reverse(array);
			short num2 = global::System.BitConverter.ToInt16(array, 0);
			if (_currentCount >= 1)
			{
				global::System.Collections.Generic.List<int> seen = _seen;
				bool lockTaken = default;
				try
				{
					lockTaken = false;
					global::System.Threading.Monitor.Enter(seen, ref lockTaken);
					global::System.Collections.Generic.List<int> seen2 = _seen;
					for (int num3 = 0; num3 < seen2.Count; num3++)
					{
						if (seen2[num3] == num2)
						{
							return;
						}
						seen2 = _seen;
					}
				}
				finally
				{
					if (lockTaken)
					{
						global::System.Threading.Monitor.Exit(seen);
					}
				}
			}
			byte[] array2 = new byte[bytes.Length + -10];
			global::System.Buffer.BlockCopy(bytes, 10, array2, 0, array2.Length);
			global::System.Collections.Generic.List<byte[]> bytes2 = _bytes;
			bool lockTaken2 = default;
			try
			{
				lockTaken2 = false;
				global::System.Threading.Monitor.Enter(bytes2, ref lockTaken2);
				bool enableInsertLegacyCode = _enableInsertLegacyCode;
				global::System.Collections.Generic.List<byte[]> bytes3 = _bytes;
				if (enableInsertLegacyCode)
				{
					bytes3.Insert(num2, array2);
				}
				else
				{
					bytes3[num2] = array2;
				}
			}
			finally
			{
				if (lockTaken2)
				{
					global::System.Threading.Monitor.Exit(bytes2);
				}
			}
			global::System.Collections.Generic.List<int> seen3 = _seen;
			bool lockTaken3 = default;
			try
			{
				lockTaken3 = false;
				global::System.Threading.Monitor.Enter(seen3, ref lockTaken3);
				_seen.Add(num2);
			}
			finally
			{
				if (lockTaken3)
				{
					global::System.Threading.Monitor.Exit(seen3);
				}
			}
			int currentCount = _currentCount;
			int totalSize = _totalSize;
			_currentCount = currentCount + 1;
			_totalSize = totalSize + array2.Length;
		}

		public byte[] GetBytes()
		{
			if (_totalCount == _currentCount)
			{
				byte[] array = new byte[_totalSize];
				global::System.Collections.Generic.List<byte[]> bytes = _bytes;
				bool lockTaken = default;
				try
				{
					lockTaken = false;
					global::System.Threading.Monitor.Enter(bytes, ref lockTaken);
					global::System.Collections.Generic.List<byte[]> bytes2 = _bytes;
					int num = 0;
					int num2 = 0;
					while (num < bytes2.Count)
					{
						global::System.Buffer.BlockCopy(bytes2[num], 0, array, num2, _bytes[num].Length);
						int num3 = _bytes[num].Length;
						bytes2 = _bytes;
						num++;
						num2 += num3;
					}
					return array;
				}
				finally
				{
					if (lockTaken)
					{
						global::System.Threading.Monitor.Exit(bytes);
					}
				}
			}
			return new byte[0];
		}

		public void EnableInsertLegacyCode(bool enable)
		{
			_enableInsertLegacyCode = enable;
		}
	}
}
