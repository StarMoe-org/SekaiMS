using System;
using System.Collections.Generic;

namespace Sekai.Mysekai
{
	public class MysekaiEventLogger
	{
		public static readonly MysekaiEventLogger Instance = new MysekaiEventLogger();

		private const int MaxHistoryCount = 30;

		[global::System.NonSerializedAttribute]
		private readonly global::System.Collections.Generic.Queue<global::Sekai.Mysekai.MysekaiEventLogData> _logHistory = new global::System.Collections.Generic.Queue<global::Sekai.Mysekai.MysekaiEventLogData>(30);

		public global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.MysekaiEventLogData> LogHistory => _logHistory;

		public bool IsEmpty => _logHistory.Count == 0;

		public void Append(MysekaiEventDataBase eventData)
		{
		}

		public void Clear()
		{
			_logHistory.Clear();
		}
	}
}
