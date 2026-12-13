using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

namespace FUnit
{
	public class SectionalDatabase
	{
		public class SectionEntry
		{
			private string _Name;

			public string Name => _Name;

			public global::System.Collections.Generic.List<string> Values { get; }

			public SectionEntry(string name, global::System.Collections.Generic.IList<string> values)
			{
				_Name = ((name != null) ? name : "");
				global::System.Collections.Generic.List<string> list = values?.ToList();
				if (list == null)
				{
					list = new global::System.Collections.Generic.List<string>();
				}
				Values = list;
			}

			public SectionEntry(global::System.Collections.Generic.IList<string> lineItems)
			{
				if (lineItems != null)
				{
					if (lineItems.Count < 1)
					{
						_Name = "";
						Values = new global::System.Collections.Generic.List<string>();
					}
					else
					{
						_Name = lineItems[0];
						Values = lineItems.Skip(1).ToList();
					}
				}
				else
				{
					_Name = "";
					Values = new global::System.Collections.Generic.List<string>();
				}
			}

			public string GetValue(int index)
			{
				if ((uint)index >> 31 << 31 == 0)
				{
					global::System.Collections.Generic.List<string> list = Values;
					if (list.Count <= index)
					{
						return "";
					}
					return list[index];
				}
				return "";
			}

			public bool GetBool(int index)
			{
				return TextRecordParsing.GetBool(Values, index);
			}

			public bool TryGetInt(int index, ref int output)
			{
				return TextRecordParsing.GetInt(Values, index, ref output);
			}

			public bool TryGetFloat(int index, ref float output)
			{
				return TextRecordParsing.GetFloat(Values, index, ref output);
			}

			public bool TryGetVector3(int startIndex, ref global::UnityEngine.Vector3 output)
			{
				return TextRecordParsing.GetVector3(Values, startIndex, ref output);
			}

			public string ValuesToString(string separator = "\t")
			{
				return string.Join(separator, Values.ToArray());
			}

			public override string ToString()
			{
				return $"{_Name} : Value Count: {Values?.Count ?? 0}";
			}
		}

		public class Section
		{
			private string _Name;

			internal global::System.Collections.Generic.List<global::FUnit.SectionalDatabase.SectionEntry> _Entries;

			public string Name => _Name;

			public global::System.Collections.Generic.List<global::FUnit.SectionalDatabase.SectionEntry> Entries => _Entries;

			public Section(string name)
			{
				_Name = ((name != null) ? name : "");
				_Entries = new global::System.Collections.Generic.List<global::FUnit.SectionalDatabase.SectionEntry>();
			}

			public SectionEntry GetEntry(string entryName)
			{
				return _Entries.Find((SectionEntry item) => item.Name == entryName);
			}

			public bool GetBool(string entryName, bool defaultValue = false)
			{
				SectionEntry entry = GetEntry(entryName);
				if (entry == null)
				{
					return defaultValue;
				}
				global::System.Collections.Generic.List<string> values = entry.Values;
				if (values.Count < 1)
				{
					return defaultValue;
				}
				string text = values[0].Trim();
				if (text.Equals("0", global::System.StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
				return !text.Equals("false", global::System.StringComparison.OrdinalIgnoreCase);
			}

			public string GetString(string entryName, string defaultValue = "")
			{
				SectionEntry entry = GetEntry(entryName);
				if (entry != null)
				{
					global::System.Collections.Generic.List<string> values = entry.Values;
					if (values.Count < 1)
					{
						return defaultValue;
					}
					return values[0];
				}
				return defaultValue;
			}

			public bool TryGetString(string entryName, ref string value)
			{
				SectionEntry entry = GetEntry(entryName);
				if (entry == null)
				{
					return false;
				}
				global::System.Collections.Generic.List<string> values = entry.Values;
				if (values.Count >= 1)
				{
					value = values[0];
					return true;
				}
				return false;
			}

			public bool TryGetEntryFirstValue(string entryName, ref string outValue)
			{
				return TryGetString(entryName, ref outValue);
			}

			public int GetInt(string key, int defaultValue = 0)
			{
				string value = "";
				if (!TryGetString(key, ref value))
				{
					return defaultValue;
				}
				int result;
				return (!int.TryParse(value, out result)) ? defaultValue : result;
			}

			public float GetFloat(string key, float defaultValue = 0f)
			{
				string value = "";
				if (!TryGetString(key, ref value))
				{
					return defaultValue;
				}
				float result;
				return (!float.TryParse(value, out result)) ? defaultValue : result;
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal struct _003C_003Ec__DisplayClass11_0
		{
			public string[] commentTokens;
		}

		private const string DefaultSeparators = "\t,";

		private global::System.Collections.Generic.Dictionary<string, global::FUnit.SectionalDatabase.Section> sections = new global::System.Collections.Generic.Dictionary<string, global::FUnit.SectionalDatabase.Section>();

		public global::System.Collections.Generic.IList<string> GetSectionNames()
		{
			return new global::System.Collections.Generic.List<string>(sections.Keys);
		}

		public global::System.Collections.Generic.IList<global::FUnit.SectionalDatabase.Section> GetSections()
		{
			global::System.Collections.Generic.List<global::FUnit.SectionalDatabase.Section> list = new global::System.Collections.Generic.List<global::FUnit.SectionalDatabase.Section>(sections.Count);
			foreach (Section value in sections.Values)
			{
				list.Add(value);
			}
			return list;
		}

		public Section GetRootSection()
		{
			return GetSection("");
		}

		public Section GetSection(string name)
		{
			bool flag = sections.TryGetValue(name, out var value);
			return value;
		}

		public static SectionalDatabase FromText(string text, string separators = "\t,")
		{
			SectionalDatabase sectionalDatabase = new SectionalDatabase();
			bool flag = sectionalDatabase.ReadFromText(text, separators);
			return sectionalDatabase;
		}

		public static SectionalDatabase FromFile(string path)
		{
			return FromFile(path, "\t,", global::System.Text.Encoding.UTF8);
		}

		public static SectionalDatabase FromFile(string path, string separators, global::System.Text.Encoding encoding)
		{
			SectionalDatabase sectionalDatabase = new SectionalDatabase();
			return (!sectionalDatabase.ReadFile(path, separators, encoding)) ? null : sectionalDatabase;
		}

		public bool ReadFile(string path)
		{
			return ReadFile(path, "\t,", global::System.Text.Encoding.UTF8);
		}

		public bool ReadFile(string path, global::System.Text.Encoding encoding)
		{
			return ReadFile(path, "\t,", encoding);
		}

		public bool ReadFile(string path, string separators, global::System.Text.Encoding encoding)
		{
			if (!string.IsNullOrEmpty(path) && global::System.IO.File.Exists(path))
			{
				try
				{
					using global::System.IO.StreamReader reader = new global::System.IO.StreamReader(path, encoding, detectEncodingFromByteOrderMarks: false);
					return ReadFromTextReader(reader, separators);
				}
				catch (global::System.Exception ex)
				{
					global::UnityEngine.Debug.LogError(ex.ToString());
				}
			}
			return false;
		}

		public bool ReadFromText(string text, string separators = "\t,")
		{
			if (text != null)
			{
				using (global::System.IO.StringReader reader = new global::System.IO.StringReader(text))
				{
					return ReadFromTextReader(reader, separators);
				}
			}
			return false;
		}

		public bool ReadFromTextReader(global::System.IO.TextReader reader, string separators)
		{
			string[] commentTokens = new string[3] { ";", "#", "//" };
			char[] separatorList = separators.ToCharArray();
			global::System.Collections.Generic.Dictionary<string, global::FUnit.SectionalDatabase.Section> dictionary = new global::System.Collections.Generic.Dictionary<string, global::FUnit.SectionalDatabase.Section>();
			Section section = new Section("");
			string text = reader.ReadLine();
			bool result;
			bool flag2;
			if (text == null)
			{
				bool flag = section == null;
				result = text == null;
				flag2 = flag;
			}
			else
			{
				bool flag3 = section == null;
				ref global::System.Collections.Generic.List<global::FUnit.SectionalDatabase.SectionEntry> entries = ref section._Entries;
				_003C_003Ec__DisplayClass11_0 obj = new _003C_003Ec__DisplayClass11_0
				{
					commentTokens = commentTokens
				};
				result = text == null;
				_003C_003Ec__DisplayClass11_0 obj2 = obj;
				ref global::System.Collections.Generic.List<global::FUnit.SectionalDatabase.SectionEntry> reference = ref entries;
				flag2 = flag3;
				while (true)
				{
					string text2 = text.Trim();
					if (!_003CReadFromTextReader_003Eg__ShouldSkipLine_007C11_0(text2, ref obj2))
					{
						if (text2.StartsWith("["))
						{
							Section section2 = _003CReadFromTextReader_003Eg__StartNewSection_007C11_1(text2);
							if (section2 == null)
							{
								break;
							}
							if (flag2)
							{
								throw new global::System.NullReferenceException();
							}
							dictionary[section.Name] = section;
							text = reader.ReadLine();
							if (text == null)
							{
								result = text == null;
								section = section2;
								flag2 = false;
								goto IL_02cf;
							}
							ref global::System.Collections.Generic.List<global::FUnit.SectionalDatabase.SectionEntry> entries2 = ref section2._Entries;
							result = text == null;
							section = section2;
							reference = ref entries2;
							flag2 = false;
							continue;
						}
						global::System.Collections.Generic.IList<string> list = _003CReadFromTextReader_003Eg__SplitLineItems_007C11_2(text2, separatorList);
						if (list.Count >= 1)
						{
							if (flag2)
							{
								throw new global::System.NullReferenceException();
							}
							reference.Add(new SectionEntry(list));
						}
					}
					text = reader.ReadLine();
					if (text == null)
					{
						result = text == null;
						goto IL_02cf;
					}
					result = text == null;
				}
				return result;
			}
			IL_02cf:
			if (flag2)
			{
				throw new global::System.NullReferenceException();
			}
			dictionary[section.Name] = section;
			sections = dictionary;
			return result;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private static bool _003CReadFromTextReader_003Eg__ShouldSkipLine_007C11_0(string trimmedLine, ref _003C_003Ec__DisplayClass11_0 P_1)
		{
			bool flag;
			if (string.IsNullOrEmpty(trimmedLine))
			{
				flag = true;
			}
			else
			{
				string[] array = P_1.commentTokens;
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
						if (trimmedLine == null)
						{
							throw new global::System.NullReferenceException();
						}
						flag = trimmedLine.StartsWith(array[(nint)num2]);
						if (flag)
						{
							break;
						}
						int num4 = array.Length;
						if (num2 + 1L >= num4)
						{
							break;
						}
						num2++;
						num3 = (uint)num4;
					}
				}
				else
				{
					flag = false;
				}
			}
			return flag;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal static Section _003CReadFromTextReader_003Eg__StartNewSection_007C11_1(string trimmedLine)
		{
			if (trimmedLine.EndsWith("]"))
			{
				return new Section(trimmedLine.Substring(1, trimmedLine.Length + -2).Trim());
			}
			global::UnityEngine.Debug.LogError("セクション定義が無効になってます： " + trimmedLine);
			return null;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal static global::System.Collections.Generic.IList<string> _003CReadFromTextReader_003Eg__SplitLineItems_007C11_2(string line, char[] separatorList)
		{
			string[] source = line.Split(separatorList, global::System.StringSplitOptions.RemoveEmptyEntries);
			return source.Select(_003C_003Ec._003C_003E9._003CReadFromTextReader_003Eb__11_3).ToArray();
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			internal string _003CReadFromTextReader_003Eb__11_3(string item)
			{
				return item.Trim();
			}
		}
	}
}
