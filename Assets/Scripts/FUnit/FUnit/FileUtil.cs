using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace FUnit
{
	public static class FileUtil
	{
		public static string ReadAllText(string filePath, global::System.Text.Encoding defaultEncoding)
		{
			global::System.Text.Encoding encoding = TryToDetectEncoding(filePath, defaultEncoding);
			try
			{
				using (global::System.IO.FileStream stream = new global::System.IO.FileStream(filePath, global::System.IO.FileMode.Open, global::System.IO.FileAccess.Read, global::System.IO.FileShare.ReadWrite))
				{
					string text = null;
					text = null;
					global::System.IO.StreamReader streamReader = new global::System.IO.StreamReader(stream, encoding);
					global::System.Exception ex2;
					try
					{
						text = streamReader.ReadToEnd();
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (streamReader != null)
						{
							text = null;
							goto IL_00a7;
						}
						text = null;
						goto IL_00b6;
					}
					ex2 = null;
					goto IL_00a7;
					IL_00b6:
					if (ex2 != null)
					{
						throw ex2;
					}
					return text;
					IL_00a7:
					((global::System.IDisposable)streamReader).Dispose();
					goto IL_00b6;
				}
			}
			catch (global::System.Exception arg)
			{
				global::UnityEngine.Debug.LogError($"ReadAllText failed\n{filePath}\n\n{arg}");
				return "";
			}
		}

		public static string ReadAllText(string filePath)
		{
			return ReadAllText(filePath, TryToDetectEncoding(filePath, global::System.Text.Encoding.Default));
		}

		public static bool TryReadAllLines(string filePath, global::System.Text.Encoding defaultEncoding, out global::System.Collections.Generic.IList<string> lines)
		{
			lines = default;
			int num = default;
			try
			{
				global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
				global::System.Text.Encoding encoding = TryToDetectEncoding(filePath, defaultEncoding);
				global::System.IO.FileStream fileStream = new global::System.IO.FileStream(filePath, global::System.IO.FileMode.Open, global::System.IO.FileAccess.Read, global::System.IO.FileShare.ReadWrite);
				bool flag;
				global::System.Exception ex4;
				try
				{
					num = 0;
					num = 0;
					global::System.IO.StreamReader streamReader = new global::System.IO.StreamReader(fileStream, encoding);
					global::System.Exception ex2;
					try
					{
						while ((uint)streamReader.Peek() >> 31 << 31 == 0)
						{
							list.Add(streamReader.ReadLine());
						}
						lines = list;
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (streamReader != null)
						{
							flag = true;
							num = 0;
							goto IL_0156;
						}
						flag = true;
						num = 0;
						goto IL_0165;
					}
					ex2 = null;
					flag = false;
					num = 1;
					goto IL_0156;
					IL_0165:
					if (ex2 != null)
					{
						throw ex2;
					}
					goto end_IL_0042;
					IL_0156:
					((global::System.IDisposable)streamReader).Dispose();
					goto IL_0165;
					end_IL_0042:;
				}
				catch (global::System.Exception ex3)
				{
					ex4 = ex3;
					goto IL_01b8;
				}
				ex4 = ((!flag) ? null : null);
				IL_01b8:
				((global::System.IDisposable)fileStream)?.Dispose();
				if (ex4 != null)
				{
					throw ex4;
				}
			}
			catch (global::System.Exception arg)
			{
				global::UnityEngine.Debug.LogError($"TryReadAllLines failed: <b>{filePath}</b>\n\n{arg}");
				lines = null;
				return false;
			}
			return num != 0;
		}

		public static bool TryReadAllLines(string filePath, out global::System.Collections.Generic.IList<string> lines)
		{
			return TryReadAllLines(filePath, global::System.Text.Encoding.Default, out lines);
		}

		public static string[] ReadAllLines(string filePath, global::System.Text.Encoding defaultEncoding)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			global::System.Text.Encoding encoding = TryToDetectEncoding(filePath, defaultEncoding);
			try
			{
				using (global::System.IO.FileStream stream = new global::System.IO.FileStream(filePath, global::System.IO.FileMode.Open, global::System.IO.FileAccess.Read, global::System.IO.FileShare.ReadWrite))
				{
					global::System.IO.StreamReader streamReader = new global::System.IO.StreamReader(stream, encoding);
					global::System.Exception ex2;
					try
					{
						while ((uint)streamReader.Peek() >> 31 << 31 == 0)
						{
							list.Add(streamReader.ReadLine());
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (streamReader == null)
						{
							goto IL_010a;
						}
						goto IL_00fb;
					}
					ex2 = null;
					goto IL_00fb;
					IL_010a:
					if (ex2 != null)
					{
						throw ex2;
					}
					goto end_IL_0042;
					IL_00fb:
					((global::System.IDisposable)streamReader).Dispose();
					goto IL_010a;
					end_IL_0042:;
				}
			}
			catch (global::System.Exception arg)
			{
				global::UnityEngine.Debug.LogError($"ReadAllLines failed\n{filePath}\n\n{arg}");
				int count = list.Count;
				list.Clear();
			}
			return list.ToArray();
		}

		public static string[] ReadAllLines(string filePath)
		{
			return ReadAllLines(filePath, TryToDetectEncoding(filePath, global::System.Text.Encoding.Default));
		}

		public static bool WriteAllText(string filePath, string text, global::System.Text.Encoding encoding = null)
		{
			global::System.Text.Encoding encoding2 = ((encoding == null) ? new global::System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: false) : encoding);
			try
			{
				global::System.IO.File.WriteAllText(filePath, text, encoding2);
			}
			catch (global::System.Exception arg)
			{
				global::UnityEngine.Debug.LogError($"保存失敗: {filePath}\n{arg}");
				return false;
			}
			return true;
		}

		public static void ExecuteFile(string path)
		{
			string.IsNullOrWhiteSpace(path);
		}

		public static void ExploreToDirectory(string directory)
		{
			string.IsNullOrWhiteSpace(directory);
		}

		public static void ExploreToPath(string path)
		{
			string.IsNullOrWhiteSpace(path);
		}

		public static bool AreContentsEqual(string pathA, string pathB)
		{
			global::System.IO.FileInfo fileInfo = new global::System.IO.FileInfo(pathA);
			global::System.IO.FileInfo fileInfo2 = new global::System.IO.FileInfo(pathB);
			global::System.IO.BinaryReader binaryReader;
			bool result = default;
			global::System.Exception ex4;
			if (fileInfo.Length == fileInfo2.Length)
			{
				long length = fileInfo.Length;
				binaryReader = new global::System.IO.BinaryReader(global::System.IO.File.OpenRead(pathA));
				bool flag2;
				try
				{
					result = false;
					global::System.IO.FileStream input = global::System.IO.File.OpenRead(pathB);
					result = false;
					result = false;
					global::System.IO.BinaryReader binaryReader2 = new global::System.IO.BinaryReader(input);
					byte b;
					byte b2;
					global::System.Exception ex2;
					int num2;
					if (length >= 1L)
					{
						try
						{
							int num = 1;
							while (true)
							{
								b = binaryReader.ReadByte();
								b2 = binaryReader2.ReadByte();
								if (b != b2)
								{
									break;
								}
								if (length <= num)
								{
									goto IL_0166;
								}
								num++;
							}
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							num2 = 0;
							goto IL_01e7;
						}
						bool flag = b == b2;
						num2 = 0;
						flag2 = flag;
						ex2 = null;
						result = num2 != 0;
						((global::System.IDisposable)binaryReader2).Dispose();
						goto IL_0274;
					}
					ex2 = null;
					num2 = 1;
					IL_01e7:
					if (binaryReader2 != null)
					{
						flag2 = length < 1L;
						result = num2 != 0;
						((global::System.IDisposable)binaryReader2).Dispose();
					}
					else
					{
						flag2 = length < 1L;
					}
					goto IL_0274;
					IL_0166:
					bool flag3 = b == b2;
					num2 = 1;
					flag2 = flag3;
					ex2 = null;
					result = num2 != 0;
					((global::System.IDisposable)binaryReader2).Dispose();
					IL_0274:
					if (ex2 != null)
					{
						result = num2 != 0;
						throw ex2;
					}
				}
				catch (global::System.Exception ex3)
				{
					ex4 = ex3;
					if (binaryReader == null)
					{
						goto IL_030d;
					}
					goto IL_02fe;
				}
				if (binaryReader != null)
				{
					ex4 = null;
					result = flag2;
					goto IL_02fe;
				}
				ex4 = null;
				result = flag2;
			}
			else
			{
				return false;
			}
			IL_030d:
			if (ex4 == null)
			{
				return result;
			}
			throw ex4;
			IL_02fe:
			((global::System.IDisposable)binaryReader).Dispose();
			goto IL_030d;
		}

		private static global::System.Text.Encoding TryToDetectEncoding(string filePath, global::System.Text.Encoding defaultEncoding)
		{
			byte[] token = new byte[3] { 239, 187, 191 };
			byte[] array = new byte[2];
			int num = array.Length;
			array[0] = byte.MaxValue;
			array[1] = 254;
			byte[] array2 = new byte[2];
			int num2 = array2.Length;
			array2[0] = 254;
			array2[1] = byte.MaxValue;
			byte[] token2 = new byte[4] { 60, 63, 120, 109 };
			byte[] token3 = new byte[2] { 60, 0 };
			byte[] token4 = new byte[2] { 0, 60 };
			var source = new[]
			{
				new
				{
					token = token,
					encoding = global::System.Text.Encoding.UTF8
				},
				new
				{
					token = array,
					encoding = global::System.Text.Encoding.Unicode
				},
				new
				{
					token = array2,
					encoding = global::System.Text.Encoding.BigEndianUnicode
				},
				new
				{
					token = token2,
					encoding = global::System.Text.Encoding.UTF8
				},
				new
				{
					token = token3,
					encoding = global::System.Text.Encoding.Unicode
				},
				new
				{
					token = token4,
					encoding = global::System.Text.Encoding.BigEndianUnicode
				}
			};
			byte[] fileStart = ReadFirstBytesOfFile(filePath, 4);
			var anon = source.FirstOrDefault(pair => CheckIfBufferStartsWithHeader(fileStart, pair.token));
			if (anon == null)
			{
				return defaultEncoding;
			}
			return anon.encoding;
			static bool CheckIfBufferStartsWithHeader(global::System.Collections.Generic.IReadOnlyList<byte> buffer, global::System.Collections.Generic.IReadOnlyList<byte> header)
			{
				if (buffer.Count < header.Count)
				{
					return false;
				}
				int num3 = 0;
				int count;
				while (true)
				{
					count = header.Count;
					if (num3 >= count)
					{
						break;
					}
					if (buffer[num3] != header[num3])
					{
						return num3 >= count;
					}
					num3++;
				}
				return num3 >= count;
			}
			static byte[] ReadFirstBytesOfFile(string path, int numBytesToRead)
			{
				byte[] array3 = new byte[numBytesToRead];
				int num3 = array3.Length;
				if ((long)((ulong)(uint)num3 << 32) >= 1L)
				{
					long num4 = 0L;
					int num5 = -32;
					while (true)
					{
						if ((uint)num4 >= (uint)num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array3[(nint)(num5 + 32L)] = 0;
						if (num4 + 1L >= num3)
						{
							break;
						}
						num4++;
						num5++;
					}
				}
				try
				{
					global::System.IO.FileStream fileStream = new global::System.IO.FileStream(path, global::System.IO.FileMode.Open, global::System.IO.FileAccess.Read, global::System.IO.FileShare.ReadWrite);
					global::System.Exception ex2;
					try
					{
						int num6 = fileStream.Read(array3, 0, numBytesToRead);
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (fileStream != null)
						{
							goto IL_0170;
						}
						goto IL_017f;
					}
					ex2 = null;
					goto IL_0170;
					IL_017f:
					if (ex2 != null)
					{
						throw ex2;
					}
					goto end_IL_00fe;
					IL_0170:
					((global::System.IDisposable)fileStream).Dispose();
					goto IL_017f;
					end_IL_00fe:;
				}
				catch (global::System.Exception ex3)
				{
					if (!(ex3 is object))
					{
						throw ex3;
					}
				}
				return array3;
			}
		}
	}
}
