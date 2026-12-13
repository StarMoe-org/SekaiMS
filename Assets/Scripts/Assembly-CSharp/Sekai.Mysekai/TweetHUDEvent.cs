using UnityEngine;

namespace Sekai.Mysekai
{
	public class TweetHUDEvent : MysekaiEventDataBase
	{
		public int CharacterUnitId { get; }

		public string Content { get; }

		public bool State { get; }

		public global::UnityEngine.Transform TargetTransform { get; }

		public bool DestroyParent { get; }

		public global::Sekai.MysekaiSiteType SiteType { get; }

		public TweetHUDEvent(MysekaiEventType type, int characterUnitId, string content, bool state, global::UnityEngine.Transform targetTransform, global::Sekai.MysekaiSiteType siteType, bool destroyParent = false)
			: base(type)
		{
			CharacterUnitId = characterUnitId;
			Content = content;
			TargetTransform = targetTransform;
			State = state;
			DestroyParent = destroyParent;
			SiteType = siteType;
		}
	}
}
