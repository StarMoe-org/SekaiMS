using UnityEngine;

namespace Diarkis
{
	public class Logger
	{
		public const int VERB = 3;

		public const int INFO = 2;

		public const int WARN = 1;

		public const int ERR = 0;

		public const int DISABLE = -1;

		private const string VERB_NAME = "VERB";

		private const string INFO_NAME = "INFO";

		private const string WARN_NAME = "WARN";

		private const string ERR_NAME = "ERRO";

		private static int _lvl = 3;

		public static void Level(int lvl)
		{
			_lvl = lvl;
		}

		public static void Disable()
		{
			_lvl = -1;
		}

		public static void Verbose(string str, params object[] list)
		{
			if (_lvl >= 3)
			{
				Print_("VERB", str, list);
			}
		}

		public static void Info(string str, params object[] list)
		{
			if (_lvl >= 2)
			{
				Print_("INFO", str, list);
			}
		}

		public static void Warn(string str, params object[] list)
		{
			if (_lvl >= 1)
			{
				Print_("WARN", str, list);
			}
		}

		public static void Error(string str, params object[] list)
		{
			if ((uint)_lvl >> 31 << 31 == 0)
			{
				Print_("ERRO", str, list);
			}
		}

		private static void Print_(string name, string str, object[] list)
		{
			string message = Format_(name, str, list);
			if (name == "WARN")
			{
				global::UnityEngine.Debug.LogWarning(message);
			}
			else if (name == "ERRO")
			{
				global::UnityEngine.Debug.LogError(message);
			}
			else
			{
				global::UnityEngine.Debug.Log(message);
			}
		}

		private static string Format_(string name, string str, object[] list)
		{
			string text = $"[{name}] {str}";
			if (list.Length != 0)
			{
				return string.Format(text, list);
			}
			return text;
		}
	}
}
