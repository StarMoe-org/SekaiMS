using CP;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public class HarvestGameState : global::Sekai.FSM.IState
	{
		public void OnEnter()
		{
			if (global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MysekaiCommon))
			{
				global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon).SetClickDetectorActive(isActive: true);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeGameState, new ChangeGameStateEventData(GameStateType.Harvest));
		}

		public void OnExit()
		{
			if (global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MysekaiCommon))
			{
				global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon).SetClickDetectorActive(isActive: false);
			}
		}

		public void OnUpdate()
		{
		}
	}
}
