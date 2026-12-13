using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using Beebyte.Obfuscator;
using UnityEngine;

namespace CP.Realtime
{
	public class ActionLogger
	{
		public enum OutputDestination
		{
			None,
			Unity,
			Storage
		}

		public struct Data
		{
			public global::System.DateTime date;

			public int code;

			public string message;

			public Data(int code, string message)
			{
				date = global::System.DateTime.Now;
				this.code = code;
				this.message = message;
			}
		}

		public const string EMPTY_CODE = "0";

		private const string FILE_DIRECTORY = "Log{0}";

		private const string FILE_NAME_FORMAT = "{0}_log.txt";

		private global::System.Collections.Generic.List<global::CP.Realtime.ActionLogger.Data> logs;

		private int historySize;

		private string uniqueName;

		private global::System.IO.FileStream fileStream;

		private global::System.IO.StreamWriter streamWriter;

		private string directoryPath;

		private bool HistoryIsInfinity => historySize < 1;

		public ActionLogger(int historySize, string uniqueName)
		{
			this.uniqueName = uniqueName;
			this.historySize = historySize;
			logs = ((historySize < 1) ? new global::System.Collections.Generic.List<global::CP.Realtime.ActionLogger.Data>() : new global::System.Collections.Generic.List<global::CP.Realtime.ActionLogger.Data>(historySize));
		}

		public void CreateStorageFile()
		{
			if (!global::System.IO.Directory.Exists(directoryPath))
			{
				global::System.IO.DirectoryInfo directoryInfo = global::System.IO.Directory.CreateDirectory(directoryPath);
			}
			string message = "[Info]Name:" + global::UnityEngine.SystemInfo.deviceName + " Mode:" + global::UnityEngine.SystemInfo.deviceModel;
			Data data = default;
			data = new Data(0, message);
		}

		public void Destroy()
		{
			global::System.Collections.Generic.List<global::CP.Realtime.ActionLogger.Data> list = logs;
			int count = list.Count;
			list.Clear();
		}

		public void Log(int code, OutputDestination output = OutputDestination.None)
		{
			Log(code, string.Empty);
		}

		public void Log(int code, string message, OutputDestination output = OutputDestination.None)
		{
			try
			{
				Rotate();
				Data data = default;
				data = new Data(code, message);
				logs.Add(data);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("BUILD_DEVELOP")]
		private void OutputTo(ref Data log, OutputDestination output)
		{
			if (output == OutputDestination.Unity)
			{
				global::UnityEngine.Debug.Log(ConvertLogText(ref log));
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("BUILD_DEVELOP")]
		private void OutputToFile(ref Data log)
		{
			if (!global::System.IO.Directory.Exists(directoryPath))
			{
				global::System.IO.DirectoryInfo directoryInfo = global::System.IO.Directory.CreateDirectory(directoryPath);
			}
			streamWriter.WriteLine(ConvertLogText(ref log));
		}

		private string ConvertLogText(ref Data log)
		{
			return string.Format("{0} {1} {2}", log.date.ToString("HH:mm:ss"), log.code, log.message);
		}

		public Data GetLast(bool clearLog = true)
		{
			global::System.Collections.Generic.List<global::CP.Realtime.ActionLogger.Data> list = logs;
			int count = list.Count;
			Data result;
			if (count > 0)
			{
				result = list[count + -1];
				if (clearLog)
				{
					global::System.Collections.Generic.List<global::CP.Realtime.ActionLogger.Data> list2 = logs;
					int count2 = list2.Count;
					list2.Clear();
				}
			}
			else
			{
				string empty = string.Empty;
				result = default;
				result = new Data(0, empty);
			}
			return result;
		}

		public global::System.Collections.Generic.List<global::CP.Realtime.ActionLogger.Data> GetAll(bool clearLog = true)
		{
			global::System.Collections.Generic.List<global::CP.Realtime.ActionLogger.Data> list = logs;
			if (clearLog)
			{
				int count = list.Count;
				list.Clear();
			}
			return list;
		}

		public string GetAllCodeText(bool clearLog = true)
		{
			if (logs.Count > 0)
			{
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				global::System.Collections.Generic.List<global::CP.Realtime.ActionLogger.Data> list = logs;
				for (int num = 0; num < list.Count; num++)
				{
					global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(list[num].code.ToString());
					list = logs;
					if (num != list.Count + -1)
					{
						global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append(" ");
						list = logs;
					}
				}
				if (clearLog)
				{
					list.Clear();
				}
				return stringBuilder.ToString();
			}
			return "0";
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Clear()
		{
			global::System.Collections.Generic.List<global::CP.Realtime.ActionLogger.Data> list = logs;
			int count = list.Count;
			list.Clear();
		}

		public void DeleteFiles()
		{
			try
			{
				string path = GetDirectoryPath();
				if (!global::System.IO.Directory.Exists(path))
				{
					return;
				}
				string[] files = global::System.IO.Directory.GetFiles(path);
				if (files.Length < 1)
				{
					return;
				}
				long num = 0L;
				while (true)
				{
					global::System.IO.File.Delete(files[(nint)num]);
					if (num + 1L >= files.Length)
					{
						break;
					}
					num++;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private string GetDirectoryPath()
		{
			return string.Format(global::System.IO.Path.Combine(global::UnityEngine.Application.persistentDataPath, "Log{0}"), uniqueName);
		}

		[global::System.Diagnostics.ConditionalAttribute("BUILD_DEVELOP")]
		public void CreateStream()
		{
			fileStream = new global::System.IO.FileStream(global::System.IO.Path.Combine(path2: string.Format("{0}_log.txt", global::System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss")), path1: GetDirectoryPath()), global::System.IO.FileMode.OpenOrCreate, global::System.IO.FileAccess.Write, global::System.IO.FileShare.ReadWrite);
			streamWriter = new global::System.IO.StreamWriter(fileStream, global::System.Text.Encoding.UTF8);
			streamWriter.AutoFlush = true;
		}

		[global::System.Diagnostics.ConditionalAttribute("BUILD_DEVELOP")]
		private void DisposeStream()
		{
			streamWriter?.Dispose();
			fileStream?.Dispose();
			streamWriter = null;
			fileStream = null;
		}

		public void DumpToUnityLog()
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			foreach (Data log in logs)
			{
				global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append($"{((int)log.code).ToString()} {log.message}\n");
			}
			global::UnityEngine.Debug.Log(stringBuilder.ToString());
		}

		private void Rotate()
		{
			int num = historySize;
			if (num >= 1)
			{
				global::System.Collections.Generic.List<global::CP.Realtime.ActionLogger.Data> list = logs;
				if (list.Count + 1 >= num)
				{
					list.RemoveAt(0);
				}
			}
		}
	}
}
