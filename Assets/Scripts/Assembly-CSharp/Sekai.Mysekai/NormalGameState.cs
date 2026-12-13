using CP;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public class NormalGameState : global::Sekai.FSM.IState
	{
		public void OnEnter()
		{
			ScreenLayerMysekaiCommon layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
			if (layerComponent != null)
			{
				layerComponent.SetClickDetectorActive(isActive: true);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeGameState, new ChangeGameStateEventData(GameStateType.Normal));
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			if (fieldCamera.PrevState != CameraStateType.CutScene)
			{
				if (fieldCamera.PrevState == CameraStateType.None)
				{
					fieldCamera.ForceChangeState(CameraStateType.Normal);
				}
				else
				{
					fieldCamera.ChangeState(CameraStateType.Normal);
				}
			}
			else
			{
				fieldCamera.ForceChangeState(CameraStateType.Normal);
			}
		}

		public void OnExit()
		{
			if (!(global::Sekai.ScreenManager.Instance == null))
			{
				ScreenLayerMysekaiCommon layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
				if (layerComponent != null)
				{
					layerComponent.SetClickDetectorActive(isActive: false);
				}
			}
		}

		public void OnUpdate()
		{
		}
	}
}
