using System;

namespace Sekai.Mysekai
{
	public struct MysekaiEventAction
	{
		public readonly MysekaiEventType EventType;

		public readonly global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase> Function;

		public MysekaiEventAction(MysekaiEventType type, global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase> func)
		{
			EventType = type;
			Function = func;
		}
	}
}
