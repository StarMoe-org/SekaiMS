using CP;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public class TalkGameState : global::Sekai.FSM.IState
	{
		public void OnEnter()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeGameState, new ChangeGameStateEventData(GameStateType.Talk));
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.Talk);
		}

		public void OnExit()
		{
		}

		public void OnUpdate()
		{
		}
	}
}
