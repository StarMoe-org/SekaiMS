using CP;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public sealed class SiteMoveGameState : global::Sekai.FSM.IState
	{
		public void OnEnter()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeGameState, new ChangeGameStateEventData(GameStateType.SiteMove));
			ScreenLayerMysekaiCommon layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
			if (layerComponent != null)
			{
				layerComponent.EnableGestureLayer(isActive: false);
			}
			global::Sekai.ScreenManager.Instance.ChangeUIScreen(global::Sekai.MenuScreenType.MysekaiSiteMove);
			global::Sekai.ScreenManager.Instance.DisableTapScreen(global::Sekai.ScreenManager.Instance);
		}

		public void OnExit()
		{
			ScreenLayerMysekaiCommon layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
			if (layerComponent != null)
			{
				layerComponent.EnableGestureLayer(isActive: true);
			}
			global::Sekai.ScreenManager.Instance.EnableTapScreen(global::Sekai.ScreenManager.Instance);
		}

		public void OnUpdate()
		{
		}
	}
}
