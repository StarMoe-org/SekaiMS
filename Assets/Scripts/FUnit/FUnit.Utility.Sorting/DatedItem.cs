using System;
using System.Collections.Generic;
using System.Text;

namespace FUnit.Utility.Sorting
{
	public readonly struct DatedItem
	{
		public class DateComparer : global::System.Collections.Generic.Comparer<global::FUnit.Utility.Sorting.DatedItem>
		{
			public override int Compare(DatedItem x, DatedItem y)
			{
				int num;
				int num2;
				int num3;
				if (y.year != x.year)
				{
					int year = x.year;
					int year2 = y.year;
					num = y.year - x.year;
					num2 = year2;
					num3 = year;
				}
				else
				{
					if (y.month == x.month)
					{
						return global::System.StringComparer.OrdinalIgnoreCase.Compare(x.Title, y.Title);
					}
					int month = x.month;
					int month2 = y.month;
					num = y.month - x.month;
					num2 = month2;
					num3 = month;
				}
				if (num3 != 0)
				{
					return (num2 == 0) ? 1 : num;
				}
				return -1;
			}
		}

		public const string DefaultDanceDateListPath = "Assets/FU/Viewer/DanceViewer/Data/DanceDates.csv";

		private readonly int year;

		private readonly int month;

		public string Title { get; }

		public global::System.Collections.Generic.List<string> SearchTokens { get; }

		public DatedItem(string title, global::System.Collections.Generic.IList<string> searchTokens)
		{
			Title = title;
			year = 0;
			month = 0;
			SearchTokens = ConvertSearchTokens(searchTokens);
		}

		public DatedItem(DatedItem sourceDate, global::System.Collections.Generic.IList<string> searchTokens)
		{
			Title = sourceDate.Title;
			year = sourceDate.year;
			month = sourceDate.month;
			SearchTokens = ConvertSearchTokens(searchTokens);
		}

		public DatedItem(string title, int year = 0, int month = 0, global::System.Collections.Generic.IList<string> searchTokens = null)
		{
			Title = title;
			this.year = year;
			this.month = month;
			SearchTokens = ConvertSearchTokens(searchTokens);
		}

		public string GetDateString()
		{
			int num = year;
			if ((uint)num >> 31 << 31 == 0)
			{
				if (num != 0)
				{
					if (month != 0)
					{
						return $"{num}年 {month}月";
					}
					return $"{num}年";
				}
				return "公開日不明";
			}
			return "その他";
		}

		public override string ToString()
		{
			return string.Format("{0} : Year: {1} Month: {2}", Title, year, month);
		}

		public static global::System.Collections.Generic.IDictionary<string, global::FUnit.Utility.Sorting.DatedItem> ReadDefaultDanceDateMap()
		{
			return ReadDanceDateMap("Assets/FU/Viewer/DanceViewer/Data/DanceDates.csv");
		}

		public static global::System.Collections.Generic.IDictionary<string, global::FUnit.Utility.Sorting.DatedItem> ReadDanceDateMap(string filePath)
		{
			global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> list = global::FUnit.TextRecordParsing.ParseRecordsFromFile(filePath, global::System.Text.Encoding.UTF8);
			global::System.Collections.Generic.Dictionary<string, global::FUnit.Utility.Sorting.DatedItem> dictionary = new global::System.Collections.Generic.Dictionary<string, global::FUnit.Utility.Sorting.DatedItem>(list.Count, global::System.StringComparer.OrdinalIgnoreCase);
			foreach (global::FUnit.TextRecordParsing.Record item in list)
			{
				if (item.Count != 0)
				{
					string text = item.GetString(0);
					if (!string.IsNullOrWhiteSpace(text))
					{
						int num = item.GetInt(1);
						int num2 = item.GetInt(2);
						DatedItem datedItem = default;
						dictionary[text] = new DatedItem(text, num, num2);
					}
				}
			}
			return dictionary;
		}

		private static global::System.Collections.Generic.List<string> ConvertSearchTokens(global::System.Collections.Generic.IList<string> sourceTokens)
		{
			if (sourceTokens != null)
			{
				bool flag = sourceTokens is global::System.Collections.Generic.List<string>;
				if (flag && flag)
				{
					return sourceTokens as global::System.Collections.Generic.List<string>;
				}
				return new global::System.Collections.Generic.List<string>(sourceTokens);
			}
			return new global::System.Collections.Generic.List<string>();
		}
	}
}
