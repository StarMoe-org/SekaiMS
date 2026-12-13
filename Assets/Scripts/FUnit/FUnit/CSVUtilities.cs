using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace FUnit
{
	public static class CSVUtilities
	{
		private const string DefaultSeparators = ",\t";

		public static string BuildCSVItem(string source, string separatorCharacters = ",\t")
		{
			if (("\"\r\n" + separatorCharacters).ToCharArray().Any(source.Contains))
			{
				return "\"" + source.Replace("\"", "\"\"") + "\"";
			}
			return source;
		}

		public static global::System.Collections.Generic.List<global::System.Collections.Generic.List<string>> ReadCSVText(string sourceText, string separatorCharacters = ",\t")
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<string>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<string>>();
			global::System.IO.StringReader stringReader = new global::System.IO.StringReader(sourceText);
			global::System.Exception ex2;
			try
			{
				int num = 0;
				while (stringReader.Peek() != -1)
				{
					global::System.Collections.Generic.IList<string> source = ReadNextCSVRow(stringReader, separatorCharacters);
					if (source.Any())
					{
						list.Add(source.ToList());
						num = 0;
						continue;
					}
					if (num + 1 == 100)
					{
						goto IL_011b;
					}
					num++;
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (stringReader != null)
				{
					list = null;
					goto IL_0148;
				}
				list = null;
				goto IL_0157;
			}
			ex2 = null;
			IL_0148:
			((global::System.IDisposable)stringReader).Dispose();
			goto IL_0157;
			IL_011b:
			if (stringReader != null)
			{
				ex2 = null;
				goto IL_0148;
			}
			ex2 = null;
			IL_0157:
			if (ex2 == null)
			{
				return list;
			}
			throw ex2;
		}

		public static global::System.Collections.Generic.IList<string> ReadNextCSVRow(global::System.IO.TextReader reader, string separatorCharacters = ",\t")
		{
			int num = reader.Peek();
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (num != -1)
			{
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				while (true)
				{
					bool flag = false;
					int num2;
					while (true)
					{
						int num5;
						if (reader.Peek() != -1)
						{
							num2 = reader.Read();
							if (flag)
							{
								if ((num2 & 0xFFFF) == 34)
								{
									int num3 = reader.Peek();
									if (num3 == -1)
									{
										flag = false;
										continue;
									}
									if ((num3 & 0xFFFF) != 34)
									{
										flag = false;
										continue;
									}
									global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append('"');
									int num4 = reader.Read();
									flag = true;
								}
								else
								{
									global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append((char)(num2 & 0xFFFF));
									flag = true;
								}
								continue;
							}
							if ((num2 & 0xFFFF) != 10)
							{
								if ((num2 & 0xFFFF) != 13)
								{
									if (separatorCharacters.Contains((char)(num2 & 0xFFFF)))
									{
										num5 = 0;
										goto IL_031d;
									}
									if ((num2 & 0xFFFF) != 34)
									{
										break;
									}
									flag = true;
									continue;
								}
								if ((reader.Peek() & 0xFFFF) == 10)
								{
									int num6 = reader.Read();
								}
							}
						}
						if (list.Count != 0)
						{
							num5 = 1;
						}
						else
						{
							if (stringBuilder.Length == 0)
							{
								return list;
							}
							num5 = 1;
						}
						IL_031d:
						list.Add(stringBuilder.ToString());
						stringBuilder.Length = 0;
						if (num5 != 0)
						{
							goto end_IL_0041;
						}
						flag = flag;
					}
					global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append((char)(num2 & 0xFFFF));
					continue;
					end_IL_0041:
					break;
				}
			}
			return list;
		}
	}
}
