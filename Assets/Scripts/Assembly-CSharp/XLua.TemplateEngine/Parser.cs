using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace XLua.TemplateEngine
{
	public class Parser
	{
		public static string RegexString { get; private set; }

		static Parser()
		{
			RegexString = GetRegexString();
		}

		private static string EscapeString(string input)
		{
			return input.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\"", "\\\"")
				.Replace("\n", "\\n")
				.Replace("\t", "\\t")
				.Replace("\r", "\\r")
				.Replace("\b", "\\b")
				.Replace("\f", "\\f")
				.Replace("\a", "\\a")
				.Replace("\v", "\\v")
				.Replace("\0", "\\0");
		}

		private static string GetRegexString()
		{
			return "(" + "(?<error>((?!<%).)*%>)" + "|" + "(?<text>((?!<%).)+)" + "|" + "(?<nocode><%=?%>)" + "|" + "<%(?<code>[^=]((?!<%|%>).)*)%>" + "|" + "<%=(?<eval>((?!<%|%>).)*)%>" + "|" + "(?<error><%.*)" + "|" + "(?<error>^$)" + ")*";
		}

		public static global::System.Collections.Generic.List<global::XLua.TemplateEngine.Chunk> Parse(string snippet)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(Parser).TypeHandle);
			global::System.Text.RegularExpressions.Match match = new global::System.Text.RegularExpressions.Regex(RegexString, global::System.Text.RegularExpressions.RegexOptions.ExplicitCapture | global::System.Text.RegularExpressions.RegexOptions.Singleline).Match(snippet);
			if (match.Groups["error"].Length < 1)
			{
				global::System.Collections.Generic.List<global::XLua.TemplateEngine.Chunk> list = (from m in (from global::System.Text.RegularExpressions.Capture p in match.Groups["code"].Captures
						select new
						{
							Type = TokenType.Code,
							Value = p.Value,
							Index = p.Index
						}).Concat(from global::System.Text.RegularExpressions.Capture p in match.Groups["text"].Captures
						select new
						{
							Type = TokenType.Text,
							Value = EscapeString(p.Value),
							Index = p.Index
						}).Concat(from global::System.Text.RegularExpressions.Capture p in match.Groups["eval"].Captures
						select new
						{
							Type = TokenType.Eval,
							Value = p.Value,
							Index = p.Index
						})
					orderby m.Index
					select new Chunk(m.Type, m.Value)).ToList();
				if (list.Count != 0)
				{
					return list;
				}
			}
			throw new TemplateFormatException(null);
		}
	}
}
