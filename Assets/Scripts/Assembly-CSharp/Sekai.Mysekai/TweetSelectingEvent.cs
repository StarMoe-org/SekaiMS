using System;

namespace Sekai.Mysekai
{
	public class TweetSelectingEvent : MysekaiEventDataBase
	{
		public bool State { get; }

		public MysekaiUniqueID UID { get; }

		public global::System.Action<bool> OnClick { get; }

		public TweetSelectingEvent(MysekaiEventType type, bool state, MysekaiUniqueID uid, global::System.Action<bool> onClick)
			: base(type)
		{
			State = state;
			UID = uid;
			OnClick = onClick;
		}
	}
}
