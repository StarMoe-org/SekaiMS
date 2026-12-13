using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using FUnit.ListUtilExtensions;
using UnityEngine;

namespace FUnit
{
	public static class TextRecordParsing
	{
		[global::System.Diagnostics.DebuggerDisplayAttribute("{GetString(0)} Count = {Count}")]
		public class Record
		{
			private readonly string[] items;

			public int Count => items.Length;

			public global::System.Collections.Generic.IList<string> Items => items;

			public Record(global::System.Collections.Generic.IList<string> initialItems)
			{
				items = initialItems.CopyToArray();
			}

			public string GetString(int index)
			{
				return TextRecordParsing.GetString((global::System.Collections.Generic.IList<string>)items, index);
			}

			public bool GetBool(int index)
			{
				return TextRecordParsing.GetBool((global::System.Collections.Generic.IList<string>)items, index);
			}

			public int GetInt(int index)
			{
				string[] array = items;
				int output = 0;
				bool flag = TextRecordParsing.GetInt((global::System.Collections.Generic.IList<string>)array, index, ref output);
				return output;
			}

			public float GetFloat(int index)
			{
				string[] array = items;
				float output = 0f;
				bool flag = TextRecordParsing.GetFloat((global::System.Collections.Generic.IList<string>)array, index, ref output);
				return output;
			}

			public global::UnityEngine.Vector3 GetVector3(int startIndex)
			{
				string[] array = items;
				global::UnityEngine.Vector3 output = default;
				bool vector = TextRecordParsing.GetVector3((global::System.Collections.Generic.IList<string>)array, startIndex, ref output);
				return output;
			}

			public bool TryGetInt(int index, ref int output)
			{
				return TextRecordParsing.GetInt((global::System.Collections.Generic.IList<string>)items, index, ref output);
			}

			public bool TryGetFloat(int index, ref float output)
			{
				return TextRecordParsing.GetFloat((global::System.Collections.Generic.IList<string>)items, index, ref output);
			}

			public bool TryGetVector3(int startIndex, ref global::UnityEngine.Vector3 output)
			{
				return TextRecordParsing.GetVector3((global::System.Collections.Generic.IList<string>)items, startIndex, ref output);
			}

			public global::System.Collections.Generic.Queue<string> ToQueue()
			{
				return new global::System.Collections.Generic.Queue<string>(items);
			}
		}

		public const string DefaultSeparators = "\t,";

		public static string[] DefaultCommentPrefixes => new string[3] { "//", "#", ";" };

		public static string GetString(global::System.Collections.Generic.IList<string> items, int index)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				if (items.Count <= index)
				{
					return "";
				}
				return items[index];
			}
			return "";
		}

		public static bool GetBool(global::System.Collections.Generic.IList<string> items, int index)
		{
			string text = GetString(items, index).Trim();
			int length = text.Length;
			if (length == 0)
			{
				return (length & 1) != 0;
			}
			if (string.Equals(text, "0"))
			{
				return false;
			}
			return !string.Equals(text, "false", global::System.StringComparison.OrdinalIgnoreCase);
		}

		public static bool GetInt(global::System.Collections.Generic.IList<string> items, int index, ref int output)
		{
			bool flag = int.TryParse(GetString(items, index), out var result);
			if (flag)
			{
				output = result;
			}
			return flag;
		}

		public static bool GetFloat(global::System.Collections.Generic.IList<string> items, int index, ref float output)
		{
			bool flag = float.TryParse(GetString(items, index), out var result);
			if (flag)
			{
				output = result;
			}
			return flag;
		}

		public static bool GetVector3(global::System.Collections.Generic.IList<string> items, int startIndex, ref global::UnityEngine.Vector3 output)
		{
			if ((uint)startIndex >> 31 << 31 == 0)
			{
				if (startIndex + 2 >= items.Count)
				{
					return false;
				}
				if (!float.TryParse(items[startIndex], out var result))
				{
					return false;
				}
				if (!float.TryParse(items[startIndex + 1], out var result2))
				{
					return false;
				}
				if (!float.TryParse(items[startIndex + 2], out var result3))
				{
					return false;
				}
				output = new global::UnityEngine.Vector3
				{
					x = result,
					y = result2,
					z = result3
				};
				return true;
			}
			return false;
		}

		public static global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> ParseRecordsFromReader(global::System.IO.TextReader reader, string entrySeparators = "\t,", global::System.Collections.Generic.IList<string> commentPrefixes = null)
		{
			global::System.Collections.Generic.IList<string> commentPrefixes2 = ((commentPrefixes == null) ? DefaultCommentPrefixes : commentPrefixes);
			global::System.Collections.Generic.List<global::FUnit.TextRecordParsing.Record> list = new global::System.Collections.Generic.List<global::FUnit.TextRecordParsing.Record>();
			if (reader.Peek() != -1)
			{
				do
				{
					global::System.Collections.Generic.IList<string> list2 = TrimAllStrings(CSVUtilities.ReadNextCSVRow(reader, entrySeparators));
					if (list2.Count >= 1 && !IsTextCommentedOut(list2[0], commentPrefixes2))
					{
						list.Add(new Record(list2));
					}
				}
				while (reader.Peek() != -1);
				return list;
			}
			return list;
			static bool IsTextCommentedOut(string trimmedText, global::System.Collections.Generic.IList<string> list3)
			{
				global::System.Collections.Generic.IEnumerator<string> enumerator = list3.GetEnumerator();
				bool flag;
				global::System.Exception ex2;
				try
				{
					while (true)
					{
						flag = enumerator.MoveNext();
						if (!flag)
						{
							break;
						}
						string current = enumerator.Current;
						if (string.IsNullOrWhiteSpace(current) || !trimmedText.StartsWith(current))
						{
							continue;
						}
						goto IL_00a0;
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					goto IL_00d6;
				}
				ex2 = null;
				IL_00d6:
				if (enumerator != null)
				{
					flag = false;
					goto IL_0100;
				}
				flag = false;
				goto IL_010f;
				IL_00a0:
				if (enumerator != null)
				{
					ex2 = null;
					goto IL_0100;
				}
				ex2 = null;
				IL_010f:
				if (ex2 == null)
				{
					return flag;
				}
				throw ex2;
				IL_0100:
				enumerator.Dispose();
				goto IL_010f;
			}
			static global::System.Collections.Generic.IList<string> TrimAllStrings(global::System.Collections.Generic.IList<string> strings)
			{
				int count = strings.Count;
				string[] array = new string[strings.Count];
				if (count >= 1)
				{
					int num = 0;
					long num2 = 0L;
					while (true)
					{
						array[(nint)num2] = strings[num].Trim();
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

		public static global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> ParseRecordsFromFile(string sourcePath, global::System.Text.Encoding encoding, string entrySeparators = "\t,", global::System.Collections.Generic.IList<string> commentPrefixes = null)
		{
			global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> result;
			try
			{
				using (global::System.IO.FileStream stream = new global::System.IO.FileStream(sourcePath, global::System.IO.FileMode.Open, global::System.IO.FileAccess.Read, global::System.IO.FileShare.ReadWrite))
				{
					result = null;
					result = null;
					global::System.IO.StreamReader streamReader = new global::System.IO.StreamReader(stream, encoding);
					global::System.Exception ex2;
					bool flag;
					try
					{
						result = ParseRecordsFromReader(streamReader, entrySeparators, commentPrefixes);
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (streamReader != null)
						{
							flag = true;
							result = null;
							((global::System.IDisposable)streamReader).Dispose();
							goto IL_00e8;
						}
						flag = true;
						result = null;
						goto IL_00e8;
					}
					if (streamReader != null)
					{
						ex2 = null;
						flag = false;
						((global::System.IDisposable)streamReader).Dispose();
					}
					else
					{
						ex2 = null;
						flag = false;
					}
					IL_00e8:
					if (ex2 != null)
					{
						throw ex2;
					}
					if (!flag)
					{
					}
				}
			}
			catch (global::System.Exception arg)
			{
				global::UnityEngine.Debug.LogError($"TextRecordParsing 読み込みエラー: {sourcePath}\n{arg}");
				result = global::System.Array.Empty<Record>();
			}
			return result;
		}

		public static global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> ParseRecordsFromText(string sourceText, string entrySeparators = "\t,", global::System.Collections.Generic.IList<string> commentPrefixes = null)
		{
			global::System.IO.StringReader stringReader;
			global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> result;
			bool flag;
			object arg;
			try
			{
				stringReader = new global::System.IO.StringReader(sourceText);
				global::System.Exception ex2;
				try
				{
					result = ParseRecordsFromReader(stringReader, entrySeparators, commentPrefixes);
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (stringReader != null)
					{
						flag = true;
						result = null;
						((global::System.IDisposable)stringReader).Dispose();
						goto IL_00b8;
					}
					flag = true;
					result = null;
					goto IL_00b8;
				}
				if (stringReader != null)
				{
					ex2 = null;
					flag = false;
					((global::System.IDisposable)stringReader).Dispose();
				}
				else
				{
					ex2 = null;
					flag = false;
				}
				IL_00b8:
				if (ex2 != null)
				{
					throw ex2;
				}
			}
			catch (global::System.Exception ex3)
			{
				arg = ex3;
				goto IL_010b;
			}
			if (flag)
			{
				arg = stringReader;
			}
			else
			{
				return result;
			}
			IL_010b:
			global::UnityEngine.Debug.LogError($"TextRecordParsing 読み込みエラー\n{arg}");
			result = global::System.Array.Empty<Record>();
			return result;
		}

		public static global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> GetSectionRecords(global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> sourceRecords, string sectionName)
		{
			int count;
			if (string.IsNullOrEmpty(sectionName))
			{
				count = 0;
			}
			else
			{
				int num = FindSectionStartIndex(sourceRecords, sectionName);
				if (num == -1)
				{
					return global::System.Array.Empty<Record>();
				}
				count = num + 1;
			}
			return sourceRecords.Skip(count).TakeWhile(RowIsNotSectionStart).ToList();
			static int FindSectionStartIndex(global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> list, string text2)
			{
				string text = "[" + text2 + "]";
				int num2 = 0;
				while (true)
				{
					if (num2 >= list.Count)
					{
						num2 = -1;
						break;
					}
					if (text.Equals(GetString((string[])list[num2].Items, 0).Trim(), global::System.StringComparison.OrdinalIgnoreCase))
					{
						break;
					}
					num2++;
				}
				return num2;
			}
			static bool RowIsNotSectionStart(Record row)
			{
				return !GetString((string[])row.Items, 0).TrimStart().StartsWith("[");
			}
		}
	}
}
