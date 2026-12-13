using System;
using System.IO;
using UnityEngine;

namespace FUnit
{
	public static class SaveToTGA
	{
		public static void WriteTGAFile(string filePath, int width, int height, global::UnityEngine.Color32[] colors)
		{
			global::System.IO.File.WriteAllBytes(filePath, BuildTGAData(width, height, colors));
		}

		public static void WriteTGAFile(string filePath, global::UnityEngine.Texture2D texture)
		{
			global::System.IO.File.WriteAllBytes(filePath, BuildTGAData(texture));
		}

		public static byte[] BuildTGAData(global::UnityEngine.Texture2D texture)
		{
			if (!(texture == null))
			{
				return BuildTGAData(texture.width, texture.height, texture.GetPixels32());
			}
			throw new global::System.ArgumentNullException("texture");
		}

		public static byte[] BuildTGAData(int width, int height, global::UnityEngine.Color32[] colors)
		{
			string message;
			string paramName;
			if ((uint)(width + -1) < 32767u)
			{
				if ((uint)(height + -1) < 32767u)
				{
					global::System.ArgumentException ex;
					if (colors != null)
					{
						if (height * width <= colors.Length)
						{
							return InternalBuildTGAData((short)(ushort)(width & 0xFFFF), (short)(ushort)(height & 0xFFFF), colors);
						}
						ex = new global::System.ArgumentException("colors must contain a number of entries greater than or equal to width times height", "colors");
					}
					else
					{
						ex = new global::System.ArgumentNullException("colors");
					}
					throw ex;
				}
				message = $"height must be must be between 1 and {short.MaxValue}";
				paramName = "height";
			}
			else
			{
				message = $"width must be between 1 and {short.MaxValue}";
				paramName = "width";
			}
			throw new global::System.ArgumentOutOfRangeException(paramName, message);
		}

		private static byte[] InternalBuildTGAData(short width, short height, global::UnityEngine.Color32[] colors)
		{
			global::System.IO.MemoryStream memoryStream = new global::System.IO.MemoryStream();
			using (global::System.IO.BinaryWriter writer = new global::System.IO.BinaryWriter(memoryStream))
			{
				BuildHeader(writer, width, height);
				WritePixels(writer, colors);
			}
			return memoryStream.ToArray();
			static void BuildHeader(global::System.IO.BinaryWriter binaryWriter, short value, short value2)
			{
				binaryWriter.Write('\0');
				binaryWriter.Write('\0');
				binaryWriter.Write('\u0002');
				binaryWriter.Write((short)0);
				binaryWriter.Write((short)0);
				binaryWriter.Write('\0');
				binaryWriter.Write((short)0);
				binaryWriter.Write((short)0);
				binaryWriter.Write(value);
				binaryWriter.Write(value2);
				binaryWriter.Write(' ');
				binaryWriter.Write('\0');
			}
			static void WritePixels(global::System.IO.BinaryWriter binaryWriter, global::UnityEngine.Color32[] array)
			{
				int num = array.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Color32 color = array[(nint)num2];
						binaryWriter.Write((byte)(((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 16) & 0xFF));
						binaryWriter.Write((byte)(((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 8) & 0xFF));
						binaryWriter.Write((byte)((color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) & 0xFF));
						binaryWriter.Write((byte)((uint)(color.r | (color.g << 8) | (color.b << 16) | (color.a << 24)) >> 24));
						int num4 = array.Length;
						if (num2 + 1L >= num4)
						{
							break;
						}
						num2++;
						num3 = (uint)num4;
					}
				}
			}
		}
	}
}
