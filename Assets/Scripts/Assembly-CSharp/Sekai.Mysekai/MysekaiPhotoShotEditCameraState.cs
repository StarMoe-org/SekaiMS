using System;
using CP;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public sealed class MysekaiPhotoShotEditCameraState : IMysekaiPhotoShotEditState, global::Sekai.FSM.IState, global::System.IDisposable
	{
		private global::System.Action _hideHUDCallback;

		public MysekaiPhotoShotEditCameraState(global::System.Action hideHUDCallback)
		{
			_hideHUDCallback = hideHUDCallback;
		}

		public void OnEnter()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.PhotoShot);
			Refresh();
			_hideHUDCallback?.Invoke();
		}

		public void Refresh()
		{
			MysekaiUtility.EnableGestureLayer(isEnable: true);
			MysekaiUtility.EnableJoyStick(isEnable: false);
		}

		public void OnUpdate()
		{
		}

		public void OnExit()
		{
		}

		public void Dispose()
		{
			_hideHUDCallback = null;
		}
	}
}
