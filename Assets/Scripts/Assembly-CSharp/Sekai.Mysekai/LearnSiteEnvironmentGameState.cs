using CP;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public class LearnSiteEnvironmentGameState : global::Sekai.FSM.IState
	{
		private ScreenLayerMysekaiCommon _mysekaiCommon;

		public void OnEnter()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeGameState, new ChangeGameStateEventData(GameStateType.LearnSiteEnvironment));
			_mysekaiCommon = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
			if (_mysekaiCommon != null)
			{
				_mysekaiCommon.EnableGestureLayer(isActive: false);
			}
		}

		public void OnExit()
		{
			_mysekaiCommon = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
			if (_mysekaiCommon != null)
			{
				_mysekaiCommon.EnableGestureLayer(isActive: true);
			}
		}

		public void OnUpdate()
		{
		}
	}
}
