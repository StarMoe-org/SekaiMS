using UnityEngine;
using ReSekai;
using Sekai.Mysekai;
using Sekai.Mysekai.Site;

namespace Sekai.MSPlayer
{
	/// <summary>
	/// SekaiMS's free camera (F2, the panel, or the gamepad): a field camera state of its own (<see cref="CameraStateType.Free"/>)
	/// that flies the view camera anywhere. It enters only while walking around (game state Normal, camera Normal); the
	/// game's UI is hidden as with the HUD's hide button, so all input is read here; leaving hands the camera back to the
	/// Normal state, which puts the view back where it was. Objects between the camera and the player are not faded meanwhile.
	/// </summary>
	public static class MSFreeCam
	{
		public const float DefaultSpeed = 4f, MinSpeed = 0.5f, MaxSpeed = 20f;

		/// <summary>
		/// Metres a second (Shift ×3, Ctrl ×0.3), kept across runs in ms-display.json (<see cref="MSQuality"/>; the panel
		/// writes it once a drag or a pad step is over).
		/// </summary>
		public static float Speed
		{
			get
			{
				MSQuality.Load();
				return MSQuality.FreeCamSpeed;
			}
			set
			{
				MSQuality.Load();
				MSQuality.FreeCamSpeed = Mathf.Clamp(value, MinSpeed, MaxSpeed);
			}
		}

		/// <summary>The field of view's range, as SekaiMV's free camera.</summary>
		public const float MinFov = 10f, MaxFov = 110f;

		/// <summary>The field of view now; while the free camera is on it is applied every frame.</summary>
		public static float Fov = 45f;

		/// <summary>The walking camera's field of view when the free camera was last entered (what 视野's reset goes back to).</summary>
		public static float GameFov = 45f;

		/// <summary>
		/// The field of view the free camera started with this time (the remembered one, or the game's), or the slider's
		/// since: what the pad's 视野复原 goes back to after zooming.
		/// </summary>
		public static float EntryFov = 45f;

		/// <summary>Sideways tilt in degrees, as SekaiMV's free camera's roll: the gamepad's RB with the right stick sideways; 0 at every entry.</summary>
		public static float Roll;

		/// <summary>The gamepad moves three times as fast (the left stick's click switches it, as Shift on the keyboard).</summary>
		public static bool PadFast;

		private const string RememberedFovPref = "FREECAM_FOV";

		/// <summary>NaN until first read: dev builds throw on PlayerPrefs in static initializers.</summary>
		private static float rememberedFov = float.NaN;

		/// <summary>
		/// The field of view the user chose with the panel's 视野 slider, kept across runs (FREECAM_FOV, as SekaiMV); 0 when
		/// none was chosen or it was reset: each entry then starts from the walking camera's view, as before. Only the slider,
		/// its reset and the remote control's panel tool set it; zooming with the gamepad changes the current field of view
		/// only. Set while a slider is dragged: kept in memory and in PlayerPrefs, written to disk by the panel once the drag
		/// is over (no PlayerPrefs.Save per frame).
		/// </summary>
		public static float RememberedFov
		{
			get
			{
				if (float.IsNaN(rememberedFov))
				{
					float saved = PlayerPrefs.GetFloat(RememberedFovPref, 0f);
					rememberedFov = saved > 0f ? Mathf.Clamp(saved, MinFov, MaxFov) : 0f;
				}
				return rememberedFov;
			}
			set
			{
				rememberedFov = value > 0f ? Mathf.Clamp(value, MinFov, MaxFov) : 0f;
				if (rememberedFov > 0f) PlayerPrefs.SetFloat(RememberedFovPref, rememberedFov);
				else PlayerPrefs.DeleteKey(RememberedFovPref);
			}
		}

		/// <summary>
		/// 视野: remembers the value for every entry and, with the free camera on, applies it now. 0 forgets it: the free
		/// camera goes back to the walking camera's view it started from, and later entries start from the game's view again.
		/// </summary>
		public static void ChooseFov(float value)
		{
			RememberedFov = value;
			if (Active) Fov = EntryFov = value > 0f ? RememberedFov : GameFov;
		}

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

	/// <summary>
	/// The free camera's state: WASD/arrows move, E/Space up, Q/C down, drag (left or right button) looks, the wheel moves
	/// forward and back, Shift ×3, Ctrl ×0.3. The gamepad (SekaiMV's steering): left stick moves, right stick looks, RT / LT
	/// up and down, RB held turns the right stick into zoom (the field of view) and tilt, LB held slow, the left stick's
	/// click fast.
	/// </summary>
	public sealed class MSFreeCameraState : FieldCameraStateBase, Sekai.FSM.IState
	{
		private const float LookDegreesPerScreenHeight = 160f;

		private const float PadEaseSeconds = 0.09f;
		private const float PadYawDegreesPerSecond = 120f;
		private const float PadPitchDegreesPerSecond = 85f;

		/// <summary>The wheel: metres per notch for each m/s of speed (0.6 m at the default), glided over about 0.12 s.</summary>
		private const float WheelMetresPerSpeed = 0.15f;
		private const float WheelEaseSeconds = 0.12f;
		/// <summary>At most this many seconds of travel at the current speed wait to be glided (a long trackpad fling).</summary>
		private const float WheelMaxSeconds = 1.5f;

		private Vector3 position;
		private float yaw, pitch, savedFov;
		private Vector3 lastMouse;
		private Vector2 padMove, padLook;
		private float padVertical;

		/// <summary>Distance along the view the wheel asked for and the camera has not travelled yet (metres, + forward).</summary>
		private float wheelPending;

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
			// The 视野 the user chose, else the walking camera's own (as before the setting existed).
			MSFreeCam.GameFov = savedFov;
			float remembered = MSFreeCam.RememberedFov;
			MSFreeCam.Fov = MSFreeCam.EntryFov = remembered > 0f ? remembered : savedFov;
			MSFreeCam.Roll = 0f;
			padMove = padLook = Vector2.zero;
			padVertical = 0f;
			wheelPending = 0f;
			lastMouse = Input.mousePosition;
			SetDither(false);
			MysekaiUtility.SetScreenShotMode(OnUIScreenShotModeEventData.SituationType.Menu);
			MSFreeCam.Current = this;
		}

		/// <summary>The view now, as the remote control's camera moves start from.</summary>
		internal (Vector3 position, float yaw, float pitch) Pose => (position, yaw, pitch);

		internal void SetPose(Vector3 at, float newYaw, float newPitch)
		{
			position = at;
			yaw = newYaw;
			pitch = Mathf.Clamp(newPitch, -89f, 89f);
			MSFreeCam.Roll = 0f;
			wheelPending = 0f;
		}

		public void OnExit()
		{
			_owner.ViewCamera.fieldOfView = savedFov;
			SetDither(true);
			MysekaiUtility.ResetScreenShotMode();
			if (MSFreeCam.Current == this) MSFreeCam.Current = null;
			MSCameraPath.Stop();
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
				padMove = padLook = Vector2.zero;
				padVertical = 0f;
				wheelPending = 0f;
				return;
			}
			if (MSCameraPath.Step(out MSCameraPath.Pose pose))
			{
				// The remote control's move: the pose goes as it is, and the user's input does nothing until it is over.
				SetPose(pose.Position, pose.Yaw, pose.Pitch);
				MSFreeCam.Roll = pose.Roll;
				MSFreeCam.Fov = pose.Fov;
				lastMouse = Input.mousePosition;
				Apply();
				return;
			}
			float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
			// Finer when zoomed in, so a narrow field of view stays steerable (SekaiMV's rule, for the mouse and the pad);
			// measured against the walking camera's view, so at the game's own field of view the mouse turns as it always did.
			float fine = Mathf.Clamp(MSFreeCam.Fov / Mathf.Max(1f, MSFreeCam.GameFov), 0.3f, 1.5f);
			// Look: a one-finger (left button) drag, or the right button.
			float degreesPerPixel = LookDegreesPerScreenHeight * fine / Mathf.Max(1, Screen.height);
			Vector2 look = Vector2.zero;
			UnityEngine.Touch[] touches = NativeInput.Touches;
			if (touches.Length == 1 && touches[0].phase == TouchPhase.Moved) look = touches[0].deltaPosition;
			if (Input.GetMouseButton(1) && !MSPanel.PointerOver) look += (Vector2)(Input.mousePosition - lastMouse);
			lastMouse = Input.mousePosition;
			yaw += look.x * degreesPerPixel;
			pitch = Mathf.Clamp(pitch - look.y * degreesPerPixel, -89f, 89f);

			// The gamepad, eased over about a tenth of a second (zero while it drives the panel: ReSekaiGamepad.InterfaceMode).
			float k = 1f - Mathf.Exp(-dt / PadEaseSeconds);
			padMove = Settle(Vector2.Lerp(padMove, ReSekaiGamepad.Move, k));
			padLook = Settle(Vector2.Lerp(padLook, ReSekaiGamepad.Look, k));
			padVertical = Mathf.Lerp(padVertical, ReSekaiGamepad.Vertical, k);
			if (Mathf.Abs(padVertical) < 0.002f) padVertical = 0f;
			if (padLook != Vector2.zero)
			{
				yaw += padLook.x * PadYawDegreesPerSecond * fine * dt;
				pitch = Mathf.Clamp(pitch - padLook.y * PadPitchDegreesPerSecond * fine * dt, -89f, 89f);
			}
			Vector2 zoomRoll = ReSekaiGamepad.ZoomRoll;
			if (zoomRoll != Vector2.zero)
			{
				// The current field of view only: the remembered one is the panel slider's.
				MSFreeCam.Fov = Mathf.Clamp(MSFreeCam.Fov - zoomRoll.y * 35f * dt, MSFreeCam.MinFov, MSFreeCam.MaxFov);
				MSFreeCam.Roll = Mathf.Repeat(MSFreeCam.Roll + zoomRoll.x * 40f * dt + 180f, 360f) - 180f;
			}
			// Moving ignores the tilt, as SekaiMV's free camera.
			Quaternion heading = Quaternion.Euler(pitch, yaw, 0f);

			// Move: along the view (forward includes the pitch), up and down in the world.
			float speed = MSFreeCam.Speed;
			if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) speed *= 3f;
			if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) speed *= 0.3f;
			if (MSFreeCam.PadFast) speed *= 3f;
			if (!ReSekaiGamepad.InterfaceMode && ReSekaiGamepad.FunctionHeld) speed *= 0.3f;
			float up = 0f;
			if (!MSKeys.Typing)
			{
				if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Space)) up += 1f;
				if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.C)) up -= 1f;
			}
			Vector3 move = heading * new Vector3(MSKeys.MoveAxis("Horizontal") + padMove.x, 0f, MSKeys.MoveAxis("Vertical") + padMove.y)
				+ Vector3.up * (up + padVertical);
			position += move * speed * dt;
			// The wheel: each notch (or a trackpad's fraction of one) adds its distance at the speed of the moment, and the
			// camera glides there instead of jumping, by the same share of the rest per unit of time at any frame rate.
			float wheelMax = speed * WheelMaxSeconds;
			wheelPending = Mathf.Clamp(wheelPending + MSKeys.Wheel() * WheelMetresPerSpeed * speed, -wheelMax, wheelMax);
			float glide = Mathf.Abs(wheelPending) < 0.002f ? wheelPending : wheelPending * (1f - Mathf.Exp(-dt / WheelEaseSeconds));
			wheelPending -= glide;
			position += heading * Vector3.forward * glide;
			Apply();
		}

		private void Apply()
		{
			Transform view = _owner.ViewCamera.transform;
			view.SetPositionAndRotation(position, Quaternion.Euler(pitch, yaw, MSFreeCam.Roll));
			_owner.ViewCamera.fieldOfView = MSFreeCam.Fov;
		}

		private static Vector2 Settle(Vector2 v) => v.sqrMagnitude < 4e-6f ? Vector2.zero : v;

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
