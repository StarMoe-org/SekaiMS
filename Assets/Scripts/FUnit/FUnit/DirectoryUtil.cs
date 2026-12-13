using System;
using System.Collections.Generic;
using System.IO;
using FUnit.PathUtilExtensions;
using UnityEngine;

namespace FUnit
{
	public static class DirectoryUtil
	{
		public struct PathPair
		{
			public string source;

			public string destination;

			public PathPair(string source, string destination)
			{
				this.source = source;
				this.destination = destination;
			}

			public override string ToString()
			{
				return source + " → " + destination;
			}
		}

		public static global::System.Collections.Generic.IList<string> GetDirectories(string path, string searchPattern = "*", global::System.IO.SearchOption searchOption = global::System.IO.SearchOption.TopDirectoryOnly)
		{
			string[] array;
			try
			{
				array = global::System.IO.Directory.GetDirectories(path, searchPattern, searchOption);
				int num = array.Length;
				if (num >= 1)
				{
					if (num == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						array[(nint)num2] = array[(nint)num2].Replace('\\', '/');
						if (num + -1 == num3)
						{
							break;
						}
						if ((uint)(num3 + 1) >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is global::System.IO.DirectoryNotFoundException))
				{
					string format;
					if (ex is global::System.IO.PathTooLongException)
					{
						format = "{0}\nパスが長すぎます\n\n{1}";
					}
					else if (ex is global::System.IO.IOException)
					{
						format = "{0}\nディレクトリーにアクセスできませんでした\n\n{1}";
					}
					else
					{
						if (!(ex is global::System.UnauthorizedAccessException))
						{
							throw ex;
						}
						format = "{0}\nディレクトリーにアクセスする権限がありません\n\n{1}";
					}
					global::UnityEngine.Debug.LogError(string.Format(format, path, ex));
				}
				array = global::System.Array.Empty<string>();
			}
			return array;
		}

		public static global::System.Collections.Generic.IList<string> GetFilesRecursively(string path, string searchPattern = "*.*")
		{
			return GetFiles(path, searchPattern, global::System.IO.SearchOption.AllDirectories);
		}

		public static global::System.Collections.Generic.IList<string> GetFiles(string path, global::System.Collections.Generic.IList<string> patterns, global::System.IO.SearchOption searchOption = global::System.IO.SearchOption.TopDirectoryOnly)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (string pattern in patterns)
			{
				list.AddRange(GetFiles(path, pattern, searchOption));
			}
			return list;
		}

		public static global::System.Collections.Generic.IList<string> GetFiles(string path, string searchPattern = "*", global::System.IO.SearchOption searchOption = global::System.IO.SearchOption.TopDirectoryOnly)
		{
			string[] array;
			try
			{
				array = global::System.IO.Directory.GetFiles(path, searchPattern, searchOption);
				int num = array.Length;
				if (num >= 1)
				{
					if (num == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						array[(nint)num2] = array[(nint)num2].Replace('\\', '/');
						if (num + -1 == num3)
						{
							break;
						}
						if ((uint)(num3 + 1) >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is global::System.IO.DirectoryNotFoundException))
				{
					string format;
					if (ex is global::System.IO.PathTooLongException)
					{
						format = "{0}\nパスが長すぎます\n\n{1}";
					}
					else if (ex is global::System.IO.IOException)
					{
						format = "{0}\nディレクトリーにアクセスできませんでした\n\n{1}";
					}
					else
					{
						if (!(ex is global::System.UnauthorizedAccessException))
						{
							throw ex;
						}
						format = "{0}\nディレクトリーにアクセスする権限がありません\n\n{1}";
					}
					global::UnityEngine.Debug.LogError(string.Format(format, path, ex));
				}
				array = global::System.Array.Empty<string>();
			}
			return array;
		}

		public static bool TryToCreateDirectory(string directoryName)
		{
			string text = directoryName.ToNormalizedPath();
			if (!global::System.IO.Directory.Exists(text))
			{
				try
				{
					global::System.IO.DirectoryInfo directoryInfo = global::System.IO.Directory.CreateDirectory(text);
				}
				catch (global::System.Exception ex)
				{
					string text2;
					if (ex is global::System.IO.IOException)
					{
						text2 = "パスが無効です";
					}
					else if (ex is global::System.UnauthorizedAccessException)
					{
						text2 = "アクセス権限がありません";
					}
					else if (ex is global::System.ArgumentException)
					{
						text2 = ((text.Length != 0) ? "パスに無効の文字が入っています" : "パスが空になっています");
					}
					else
					{
						if (!(ex is global::System.NotSupportedException))
						{
							throw ex;
						}
						text2 = "パスは対応されていません";
					}
					global::UnityEngine.Debug.LogError("ディレクトリーを作成できません: <b>" + text + "</b>\n" + text2);
					return false;
				}
			}
			return true;
		}

		public static global::System.Collections.Generic.IList<global::FUnit.DirectoryUtil.PathPair> GetCopyPaths(string sourceDirectory, string destinationDirectory, string pattern = "*")
		{
			global::System.Collections.Generic.IList<string> files = GetFiles(sourceDirectory, pattern, global::System.IO.SearchOption.AllDirectories);
			int count = files.Count;
			PathPair[] array = new PathPair[count];
			if (count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					string text = files[num];
					string destination = destinationDirectory.AppendPath(PathUtil.GetRelativePath(sourceDirectory, text));
					array[(nint)num2] = new PathPair
					{
						source = text,
						destination = destination
					};
					if (num2 + 1L == (uint)count)
					{
						break;
					}
					num++;
					num2++;
				}
				return array;
			}
			return array;
		}
	}
}
