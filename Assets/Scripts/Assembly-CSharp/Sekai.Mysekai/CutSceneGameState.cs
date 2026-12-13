using CP;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public class CutSceneGameState : global::Sekai.FSM.IState
	{
		private global::Sekai.MenuScreenType _prevScreenType;

		public void OnEnter()
		{
			_prevScreenType = global::Sekai.ScreenManager.Instance.GetCurrentUIScreenType();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeGameState, new ChangeGameStateEventData(GameStateType.CutScene));
			if (!global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MysekaiCutScene))
			{
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiCutScene);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.CutScene);
		}

		public void OnExit()
		{
		}

		public void OnUpdate()
		{
		}
	}
}
