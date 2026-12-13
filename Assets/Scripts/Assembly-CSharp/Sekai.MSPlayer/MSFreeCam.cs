using UnityEngine;
using Sekai.Mysekai;
using Sekai.Mysekai.Site;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// SekaiMS's free camera (F2, or the panel): a field camera state of its own (<see cref="CameraStateType.Free"/>) that
	/// flies the view camera anywhere. It enters only while walking around (game state Normal, camera Normal); the game's
	/// UI is hidden as with the HUD's hide button, so all input is read here; leaving hands the camera back to the Normal
	/// state, which puts the view back where it was. Objects between the camera and the player are not faded meanwhile.
	/// </summary>
	public static class MSFreeCam
	{
		public static float Speed = 4f;
		public static float Fov = 45f;

		public static bool Active => Camera()?.CurrentState == CameraStateType.Free;

		/// <summary>The VR's "free" place drives the view meanwhile: the free camera keeps its state but leaves the view alone.</summary>
		public static bool Driven;

		internal static MSFreeCameraState Current;

		/// <summary>Where the free camera carries on from (the VR's head when it stops).</summary>
		public static void SetPose(Vector3 position, float yaw, float pitch)
		{
			Current?.SetPose(position, yaw, pitch);
		}

		private static FieldCamera Camera()
		{
			return CP.SingletonMonoBehaviour<FieldCameraManager>.ExistsInstance ? CP.SingletonMonoBehaviour<FieldCameraManager>.Instance.FieldCamera : null;
		}

		public static bool CanEnter
		{
			get
			{
				FieldCamera camera = Camera();
				if (camera == null || camera.CurrentState != CameraStateType.Normal) return false;
				return CP.SingletonMonoBehaviour<GameStateManager>.ExistsInstance
					&& CP.SingletonMonoBehaviour<GameStateManager>.Instance.CurrentType == GameStateType.Normal;
			}
		}

		public static void Toggle()
		{
			FieldCamera camera = Camera();
			if (camera == null || MSVR.On) return;
			if (Active) camera.ChangeState(CameraStateType.Normal);
			else if (CanEnter) camera.ChangeState(CameraStateType.Free);
		}

		public static void Exit()
		{
			if (Active && !MSVR.On) Camera().ChangeState(CameraStateType.Normal);
		}
	}

	/// <summary>The free camera's state: WASD/arrows move, E/Space up, Q/C down, drag (left or right button) looks, the wheel moves forward and back, Shift ×3, Ctrl ×0.3.</summary>
	public sealed class MSFreeCameraState : FieldCameraStateBase, Sekai.FSM.IState
	{
		private const float LookDegreesPerScreenHeight = 160f;

		private Vector3 position;
		private float yaw, pitch, savedFov;
		private Vector3 lastMouse;

		public MSFreeCameraState(FieldCamera camera)
			: base(camera)
		{
		}

		public void OnEnter()
		{
			Transform view = _owner.ViewCamera.transform;
			position = view.position;
			Vector3 euler = view.rotation.eulerAngles;
			yaw = euler.y;
			pitch = Mathf.DeltaAngle(0f, euler.x);
			savedFov = _owner.ViewCamera.fieldOfView;
			MSFreeCam.Fov = savedFov;
			lastMouse = Input.mousePosition;
			SetDither(false);
			MysekaiUtility.SetScreenShotMode(OnUIScreenShotModeEventData.SituationType.Menu);
			MSFreeCam.Current = this;
		}

		internal void SetPose(Vector3 at, float newYaw, float newPitch)
		{
			position = at;
			yaw = newYaw;
			pitch = Mathf.Clamp(newPitch, -89f, 89f);
		}

		public void OnExit()
		{
			_owner.ViewCamera.fieldOfView = savedFov;
			SetDither(true);
			MysekaiUtility.ResetScreenShotMode();
			if (MSFreeCam.Current == this) MSFreeCam.Current = null;
		}

		/// <summary>Fading what stands between the camera and the player (off while the view is not the game's).</summary>
		internal static void SetDither(bool on)
		{
			if (CP.SingletonMonoBehaviour<SiteObjectManager>.ExistsInstance) CP.SingletonMonoBehaviour<SiteObjectManager>.Instance.SetCanUpdateDitherController(on);
			if (CP.SingletonMonoBehaviour<TreeFixtureDitherManager>.ExistsInstance) CP.SingletonMonoBehaviour<TreeFixtureDitherManager>.Instance.SetCanUpdate(on);
		}

		public void OnUpdate()
		{
			if (MSFreeCam.Driven)
			{
				lastMouse = Input.mousePosition;
				return;
			}
			float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
			// Look: a one-finger (left button) drag, or the right button.
			float degreesPerPixel = LookDegreesPerScreenHeight / Mathf.Max(1, Screen.height);
			Vector2 look = Vector2.zero;
			UnityEngine.Touch[] touches = NativeInput.Touches;
			if (touches.Length == 1 && touches[0].phase == TouchPhase.Moved) look = touches[0].deltaPosition;
			if (Input.GetMouseButton(1) && !MSPanel.PointerOver) look += (Vector2)(Input.mousePosition - lastMouse);
			lastMouse = Input.mousePosition;
			yaw += look.x * degreesPerPixel;
			pitch = Mathf.Clamp(pitch - look.y * degreesPerPixel, -89f, 89f);
			Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

			// Move: along the view (forward includes the pitch), up and down in the world.
			float speed = MSFreeCam.Speed;
			if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) speed *= 3f;
			if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) speed *= 0.3f;
			float up = 0f;
			if (!MSKeys.Typing)
			{
				if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Space)) up += 1f;
				if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.C)) up -= 1f;
			}
			Vector3 move = rotation * new Vector3(MSKeys.MoveAxis("Horizontal"), 0f, MSKeys.MoveAxis("Vertical")) + Vector3.up * up;
			position += move * speed * dt;
			position += rotation * Vector3.forward * (MSKeys.Wheel() * 0.15f * speed);

			Transform view = _owner.ViewCamera.transform;
			view.SetPositionAndRotation(position, rotation);
			_owner.ViewCamera.fieldOfView = MSFreeCam.Fov;
		}

		public override void ResetCameraSetting()
		{
		}

		// The game's gestures (drag, two-finger drag, pinch) do not reach here while the UI is hidden; all input is read in OnUpdate.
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
