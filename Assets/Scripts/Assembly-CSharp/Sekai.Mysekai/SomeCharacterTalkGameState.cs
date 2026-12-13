using CP;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public class SomeCharacterTalkGameState : global::Sekai.FSM.IState
	{
		public void OnEnter()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeGameState, new ChangeGameStateEventData(GameStateType.SomeCharacterTalk));
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.SomeCharacterTalk);
		}

		public void OnExit()
		{
		}

		public void OnUpdate()
		{
		}
	}
}
