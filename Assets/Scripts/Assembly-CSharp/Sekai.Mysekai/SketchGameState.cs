using CP;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public sealed class SketchGameState : global::Sekai.FSM.IState
	{
		public void OnEnter()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeGameState, new ChangeGameStateEventData(GameStateType.Sketch));
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiSketchUI);
		}

		public void OnExit()
		{
		}

		public void OnUpdate()
		{
		}
	}
}
