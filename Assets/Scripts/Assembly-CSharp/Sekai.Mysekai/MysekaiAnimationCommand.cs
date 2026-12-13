using Beebyte.Obfuscator;
using CP;

namespace Sekai.Mysekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class MysekaiAnimationCommand : global::Sekai.CommandAnimator
	{
		private string _userId;

		public void Setup(string userId)
		{
			_userId = userId;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PublishFootSE()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(_userId).OnFootSEAnimationEvent();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PublishHarvestAction()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.HarvestAnimationEvent, new HarvestAnimationEventData(AnimationEventType.Hit));
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PublishHarvestActionHit()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(_userId).CurrentState == PlayerActionState.Harvest)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.HarvestAnimationEvent, new HarvestAnimationEventData(AnimationEventType.Hit));
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PublishHarvestActionObject()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.HarvestAnimationEvent, new HarvestAnimationEventData(AnimationEventType.PostStartAction));
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PublishHarvestActionEffectOnly()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(_userId).CurrentState == PlayerActionState.Harvest)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.HarvestAnimationEvent, new HarvestAnimationEventData(AnimationEventType.EffectOnly));
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PublishAvatarItemUseLeft(string ItemName)
		{
			AvatarItem item = global::CP.TextUtility.StringToEnum(ItemName, AvatarItem.None);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(_userId).OnAvatarItemUseEvent(new AvatarItemUseAnimationEventData(item, "Left"));
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PublishAvatarItemUseRight(string ItemName)
		{
			AvatarItem item = global::CP.TextUtility.StringToEnum(ItemName, AvatarItem.None);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindPlayer(_userId).OnAvatarItemUseEvent(new AvatarItemUseAnimationEventData(item, "Right"));
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PublishCurrentFixtureEffectPlay()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.FixtureEffectEvent, new FixtureEffectEventData(FixtureEffectEventData.FixtureEffectEventType.Play));
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PublishCurrentFixtureEffectEnd()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.FixtureEffectEvent, new FixtureEffectEventData(FixtureEffectEventData.FixtureEffectEventType.End));
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PublishFlyingEffectPlay()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.PlayerFlyingEffect, new PlayerEffectEventData(PlayerEffectEventData.PlayerEffectEventType.Play));
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void PublishFlyingEffectEnd()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.PlayerFlyingEffect, new PlayerEffectEventData(PlayerEffectEventData.PlayerEffectEventType.End));
		}
	}
}
