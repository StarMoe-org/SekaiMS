using CP;

namespace Sekai.Mysekai
{
	public class MysekaiBirthdayPartyContext : MysekaiContextBase
	{
		public class MysekaiBirthdayPartyParam : MysekaiContextParamBase
		{
		}

		private readonly PlayerActionButtonType[] _disableActionButtonTypes = new PlayerActionButtonType[18]
		{
			PlayerActionButtonType.GimmickFixture,
			PlayerActionButtonType.TimelineFixture,
			PlayerActionButtonType.HouseEntry,
			PlayerActionButtonType.OpenChest,
			PlayerActionButtonType.GateEdit,
			PlayerActionButtonType.GateInvitation,
			PlayerActionButtonType.OpenCraftTool,
			PlayerActionButtonType.OpenMysekaiInfo,
			PlayerActionButtonType.OpenMysekaiBGMSelect,
			PlayerActionButtonType.OpenMysekaiConvert,
			PlayerActionButtonType.OpenOtherMysekai,
			PlayerActionButtonType.OpenAvatarDressUp,
			PlayerActionButtonType.OpenSecretShop,
			PlayerActionButtonType.GoHomeSite,
			PlayerActionButtonType.LeaveMysekai,
			PlayerActionButtonType.Sketch,
			PlayerActionButtonType.Delivery,
			PlayerActionButtonType.BirthdayCutScene
		};

		public MysekaiBirthdayPartyContextType BirthdayContextType { get; private set; }

		public override MysekaiContextType MysekaiContextType => MysekaiContextType.Birthday;

		public MysekaiBirthdayPartyContext(MysekaiBirthdayPartyParam param)
			: base(param)
		{
			BirthdayContextType = MysekaiBirthdayPartyContextType.None;
		}

		public void SetAfterClosedStateType()
		{
			BirthdayContextType = MysekaiBirthdayPartyContextType.AfterClose;
		}

		public override void OnEnter()
		{
			BirthdayContextType = MysekaiBirthdayPartyContextType.InProgress;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ActionButtonRefresh, new ActionButtonEventData(_disableActionButtonTypes));
		}

		public override void OnExit()
		{
			BirthdayContextType = MysekaiBirthdayPartyContextType.Finished;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ActionButtonRefresh, new ActionButtonEventData());
		}
	}
}
