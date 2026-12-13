using CP;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public class LevelUpMyRoomSiteGameState : global::Sekai.FSM.IState
	{
		public void OnEnter()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeGameState, new ChangeGameStateEventData(GameStateType.LevelUpMyRoomSite));
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.None);
		}

		public void OnExit()
		{
		}

		public void OnUpdate()
		{
		}
	}
}
