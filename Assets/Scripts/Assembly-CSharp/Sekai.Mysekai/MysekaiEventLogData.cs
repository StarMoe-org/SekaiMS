using System;

namespace Sekai.Mysekai
{
	public class MysekaiEventLogData
	{
		public readonly MysekaiEventDataBase EventData;

		public readonly global::System.DateTimeOffset TimeStamp;

		public MysekaiEventLogData(MysekaiEventDataBase eventData, global::System.DateTimeOffset timeStamp)
		{
			EventData = eventData;
			TimeStamp = timeStamp;
		}
	}
}
