using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace FUnit
{
	public static class StringUtil
	{
		public static bool Contains(this string text, string stringToFind, global::System.StringComparison stringComparison)
		{
			return (uint)text.IndexOf(stringToFind, stringComparison) >> 31 == 0;
		}

		public static string ReplaceIgnoreCase(this string text, string oldString, string newString)
		{
			return global::System.Text.RegularExpressions.Regex.Replace(text, global::System.Text.RegularExpressions.Regex.Escape(oldString), newString.Replace("$", "$$"), global::System.Text.RegularExpressions.RegexOptions.IgnoreCase);
		}

		public static bool GlobMatch(string stringToCheck, string pattern)
		{
			return new global::System.Text.RegularExpressions.Regex("^" + global::System.Text.RegularExpressions.Regex.Escape(pattern).Replace("\\*", ".*").Replace("\\?", ".") + "$", global::System.Text.RegularExpressions.RegexOptions.IgnoreCase | global::System.Text.RegularExpressions.RegexOptions.Singleline).IsMatch(stringToCheck);
		}

		public static string LineBreakLongString(string text, int charactersPerLine = 60)
		{
			if (charactersPerLine > 0)
			{
				int length = text.Length;
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				if (length >= 1)
				{
					int num = 0;
					string value = "";
					int num2 = length;
					while (true)
					{
						int length2 = global::System.Math.Min(charactersPerLine, num2);
						global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(value);
						global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append(text.Substring(num, length2));
						if (length <= num + charactersPerLine)
						{
							break;
						}
						int num3 = num2 - charactersPerLine;
						num += charactersPerLine;
						value = "\n";
						num2 = num3;
					}
				}
				return stringBuilder.ToString();
			}
			throw new global::System.ArgumentOutOfRangeException("charactersPerLine", "Must be greater than 0");
		}

		public static global::System.Collections.Generic.List<global::System.Collections.Generic.List<string>> SplitOnEmptyLines(this global::System.Collections.Generic.IList<string> source)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<string>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<string>>();
			string[] array = source.ToArray();
			int num = array.Length;
			while (num != 0)
			{
				string[] source2 = array.SkipWhile(string.IsNullOrWhiteSpace).ToArray();
				global::System.Collections.Generic.List<string> list2 = source2.TakeWhile((string item) => !string.IsNullOrWhiteSpace(item)).ToList();
				array = source2.Skip(list2.Count).ToArray();
				if (list2.Count >= 1)
				{
					list.Add(list2);
					num = array.Length;
				}
				else
				{
					num = array.Length;
				}
			}
			return list;
		}
	}
}
