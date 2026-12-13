using UnityEngine;
using Sekai.Mysekai;
using Sekai.Mysekai.Site;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// The field camera state of the VR's first-person place (<see cref="CameraStateType.VR"/>): as the game's own first
	/// person (FPSCameraState) the player's character is hidden, every wall is shown and the house is not cut open; the
	/// game's UI is hidden as with the free camera (the eyes do not show it). The view itself is the VR's: until the eyes
	/// start (SteamVR can take seconds) it waits at the character's eyes, looking level the way the view looked.
	/// </summary>
	public sealed class MSVRCameraState : FieldCameraStateBase, Sekai.FSM.IState
	{
		private float yaw;

		public MSVRCameraState(FieldCamera camera)
			: base(camera)
		{
		}

		public void OnEnter()
		{
			yaw = _owner.ViewCamera.transform.eulerAngles.y;
			MSVR.Player()?.SetVisible(isVisible: false);
			MSFreeCameraState.SetDither(false);
			if (CP.SingletonMonoBehaviour<SiteObjectManager>.ExistsInstance) CP.SingletonMonoBehaviour<SiteObjectManager>.Instance.ShowAll();
			ResetHouseDither(forceReset: true);
			MysekaiUtility.SetScreenShotMode(OnUIScreenShotModeEventData.SituationType.Menu);
		}

		public void OnExit()
		{
			MSVR.Player()?.SetVisible(isVisible: true);
			MSFreeCameraState.SetDither(true);
			MysekaiUtility.ResetScreenShotMode();
		}

		public void OnUpdate()
		{
			MSVR vr = MSVR.Instance;
			if (vr == null || vr.IsRendering) return;
			if (vr.Anchor(out Vector3 eyes)) _owner.ViewCamera.transform.SetPositionAndRotation(eyes, Quaternion.Euler(0f, yaw, 0f));
		}

		public override void ResetCameraSetting()
		{
		}

		// The game's gestures do not reach here while its UI is hidden; the VR reads its own input.
		public override void OnDrag(Vector2 pos, Vector2 delta)
		{
		}

		public override void OnDuoDrag(Vector2 pos, Vector2 delta)
		{
		}

		public override void OnPinch(float distance)
		{
		}
	}
}
