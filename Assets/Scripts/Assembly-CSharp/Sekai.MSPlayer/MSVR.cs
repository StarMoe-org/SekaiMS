using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using ReSekai;
using Sekai.Mysekai;
using Sekai.Rendering.Mysekai;

namespace Sekai.MSPlayer
{
	public enum MSVRPlace { FirstPerson, Free }

	/// <summary>
	/// SekaiMS's VR (Windows): MySEKAI through the player's own eyes, walking with the character (第一人称), or flying about as
	/// the free camera does (自由). The headset, the preview and the eye rendering are the shared <see cref="ReSekaiVRBase"/>,
	/// as in SekaiVL; this is MySEKAI's part:
	/// - the view camera is MySEKAI's field camera, the game's UI (an overlay camera stacked on it) is left out of the eyes,
	///   the pipeline renders them at the headset's size (MysekaiRenderSettings.TargetSizeOverride) and the dynamic resolution
	///   (ResoDynamix) is off meanwhile;
	/// - first person: the camera state <see cref="CameraStateType.VR"/>; the head rides at the character's eyes, the left
	///   stick and WASD walk the character with the game's own walking (along the head's view), the head may lean a little
	///   away from it; when the game takes the view for a while it is taken back once the game is walking again;
	/// - free: the free camera's state, which leaves the view to the VR; turning VR off leaves the free camera at the head;
	/// - size: by default the world is scaled so that the character's eyes are at the wearer's own eye height.
	/// </summary>
	[DefaultExecutionOrder(1000)]
	public sealed class MSVR : ReSekaiVRBase
	{
		public const string PreviewHelp = "拖动画面转头；WASD 走动（自由位置时 E/Q 升降），Tab 换位置，R 回到起点，Esc 关 VR";
		public const string HeadsetHelp = "左摇杆走动；右摇杆左右扳转 30°（自由位置时上下扳升降）；B 换位置，按下左摇杆回到起点。键盘同预览（拖动画面转身）";
		public static readonly string[] PlaceLabels = { "第一人称", "自由" };
		public static readonly string[] SizeLabels = { "角色身高", "1 单位 = 1 米" };

		private const float RealEyeHeight = 1.6f; // metres, when the headset gives none (the preview)
		private const float LeashMetres = 0.3f; // how far the head may lean away from the character's eyes
		private const float DefaultEyeHeight = 0.6f;

		public static MSVR Instance { get; private set; }

		/// <summary>VR is on (any mode, also while SteamVR starts).</summary>
		public static bool On => Instance != null && Instance.IsActive;

		private MSVRPlace place;
		private float eyeHeight = DefaultEyeHeight;
		private float headBone = float.NaN, topOfHead = float.NaN;
		private Vector3 lastAnchor;
		private bool anchored;
		private Vector3 freeStart;
		private float freeStartYaw;
		private bool freeStartSet;
		private ResoDynamix.Runtime.Scripts.ResoDynamixController reso;
		private bool resoWasEnabled;
		private MSVRFlatEffects flat;
		private readonly List<Camera> savedStack = new List<Camera>();
		private Texture shownMirror;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Create()
		{
			if (!Supported) return;
			var go = new GameObject("MSVR");
			DontDestroyOnLoad(go);
			Instance = go.AddComponent<MSVR>();
			Instance.place = (MSVRPlace)Mathf.Clamp(PlayerPrefs.GetInt("VR_PLACE", 0), 0, 1);
		}

		/// <summary>Where the body is: with the character or free.</summary>
		public MSVRPlace Place => place;

		public override string SpotLabel => PlaceLabels[(int)place];

		/// <summary>An index into <see cref="SizeLabels"/>.</summary>
		public int SizeIndex
		{
			get => Mathf.Clamp(PlayerPrefs.GetInt("VR_SIZE", 0), 0, SizeLabels.Length - 1);
			set
			{
				int wanted = Mathf.Clamp(value, 0, SizeLabels.Length - 1);
				if (wanted == SizeIndex) return;
				PlayerPrefs.SetInt("VR_SIZE", wanted);
				if (!IsRendering) return;
				// Same head, new size.
				Vector3 head = HeadPosition;
				float yaw = HeadRotation.eulerAngles.y;
				ComputeScale();
				PlaceHead(head, yaw);
			}
		}

		/// <summary>The character's eyes above its feet (world units), as measured when VR started.</summary>
		public float EyeHeight => eyeHeight;

		public void SetPlace(MSVRPlace wanted)
		{
			if (wanted == place) return;
			place = wanted;
			PlayerPrefs.SetInt("VR_PLACE", (int)place);
			if (!IsRendering) return;
			// Free starts where the head is (from first person a step back and up, out of the character's head, which shows
			// again); first person goes back to the character's eyes.
			freeStartYaw = HeadRotation.eulerAngles.y;
			freeStart = HeadPosition;
			if (place == MSVRPlace.Free) freeStart += Quaternion.Euler(0f, freeStartYaw, 0f) * new Vector3(0f, 0.3f, -1f);
			freeStartSet = true;
			EnterPlace();
			PlaceAtStart();
		}

		public override void NextSpot(int step = 1)
		{
			if (IsRendering) SetPlace(place == MSVRPlace.FirstPerson ? MSVRPlace.Free : MSVRPlace.FirstPerson);
		}

		// ------------------------------------------------------------------ MySEKAI

		private static FieldCamera Field()
		{
			return CP.SingletonMonoBehaviour<FieldCameraManager>.ExistsInstance ? CP.SingletonMonoBehaviour<FieldCameraManager>.Instance.FieldCamera : null;
		}

		internal static PlayerAvatarPresenter Player()
		{
			if (!CP.SingletonMonoBehaviour<AvatarDataStore>.ExistsInstance) return null;
			PlayerAvatarPresenter player = CP.SingletonMonoBehaviour<AvatarDataStore>.Instance.Player;
			return CP.GameObjectUtility.IsNull(player) ? null : player;
		}

		/// <summary>The game is in its walking-about state (no editor, photo mode, talk…).</summary>
		private static bool Walking => CP.SingletonMonoBehaviour<GameStateManager>.ExistsInstance
			&& CP.SingletonMonoBehaviour<GameStateManager>.Instance.CurrentType == GameStateType.Normal;

		/// <summary>Camera states the VR may take the view from.</summary>
		private static bool Ours(CameraStateType state) => state == CameraStateType.Normal || state == CameraStateType.Free || state == CameraStateType.VR;

		/// <summary>The character's eyes.</summary>
		internal bool Anchor(out Vector3 eyes)
		{
			PlayerAvatarPresenter player = Player();
			if (player == null)
			{
				eyes = default;
				return false;
			}
			eyes = player.Position + Vector3.up * eyeHeight;
			return true;
		}

		/// <summary>Puts the field camera in the place's state (the game's own states are left alone: taken back later).</summary>
		private void EnterPlace()
		{
			FieldCamera field = Field();
			if (field == null) return;
			MSFreeCam.Driven = place == MSVRPlace.Free;
			CameraStateType state = field.CurrentState;
			if (!Ours(state)) return;
			CameraStateType wanted = place == MSVRPlace.Free ? CameraStateType.Free : CameraStateType.VR;
			if (state != wanted) field.ChangeState(wanted);
		}

		/// <summary>The character's eyes above its feet: a little up the head from the head bone (SD heads are big).</summary>
		private void MeasureEyeHeight()
		{
			PlayerAvatarView view = Player()?.PlayerAvatarView;
			if (view == null) return;
			float feet = view.transform.position.y;
			Transform head = view.GetAvatarHead();
			float top = float.MinValue;
			foreach (Renderer r in view.GetComponentsInChildren<Renderer>())
			{
				if (r is ParticleSystemRenderer || !r.enabled || r.bounds.size.y < 0.01f) continue;
				top = Mathf.Max(top, r.bounds.max.y);
			}
			headBone = head != null ? head.position.y - feet : float.NaN;
			topOfHead = top > feet ? top - feet : float.NaN;
			float eye;
			if (!float.IsNaN(headBone) && !float.IsNaN(topOfHead) && topOfHead > headBone + 0.05f) eye = headBone + 0.4f * (topOfHead - headBone);
			else if (!float.IsNaN(headBone)) eye = headBone + 0.08f;
			else eye = DefaultEyeHeight;
			eyeHeight = Mathf.Clamp(eye, 0.2f, 2.5f);
		}

		private void ComputeScale()
		{
			if (SizeIndex == 1)
			{
				WorldScale = 1f;
				return;
			}
			float real = Mode == ReSekaiVRMode.SteamVR && HmdLocalPosition.y > 0.8f ? HmdLocalPosition.y : RealEyeHeight;
			WorldScale = Mathf.Clamp(eyeHeight / real, 0.05f, 2f);
		}

		// ------------------------------------------------------------------ MySEKAI's part of the VR

		protected override Camera EyeCamera => Field()?.ViewCamera;

		protected override string CannotStart()
		{
			FieldCamera field = Field();
			if (field == null || Player() == null) return "请在进入 MYSEKAI 后再开启 VR";
			if (!Ours(field.CurrentState) || !Walking) return "仅在场地上自由走动时可开启 VR（请先关闭编辑、拍照等界面）";
			return null;
		}

		protected override bool KeepRunning(out string reason)
		{
			reason = null;
			return Field() != null;
		}

		protected override void OnRenderingStarted(Camera camera)
		{
			reso = FindObjectOfType<ResoDynamix.Runtime.Scripts.ResoDynamixController>();
			if (reso != null)
			{
				resoWasEnabled = reso.enabled;
				reso.enabled = false;
			}
			flat = new MSVRFlatEffects(camera);
			MeasureEyeHeight();
			anchored = false;
			freeStartSet = false;
			EnterPlace();
		}

		protected override void OnRenderingStopped(Vector3 head, float yaw)
		{
			flat?.Dispose();
			flat = null;
			if (reso != null) reso.enabled = resoWasEnabled;
			reso = null;
			MSKeys.StickMove = Vector2.zero;
			MSShot.ResetBuffers();
			MSFreeCam.Driven = false;
			FieldCamera field = Field();
			if (field == null) return;
			field.ResetNearClipPlane();
			// Free: the free camera carries on from the head. First person: the game's view again.
			if (field.CurrentState == CameraStateType.Free) MSFreeCam.SetPose(head, yaw, 0f);
			else if (field.CurrentState == CameraStateType.VR) field.ChangeState(CameraStateType.Normal);
		}

		protected override void PlaceAtStart()
		{
			ComputeScale();
			if (place == MSVRPlace.FirstPerson && Anchor(out Vector3 eyes))
			{
				PlaceHead(eyes, ViewYaw());
				lastAnchor = eyes;
				anchored = true;
				return;
			}
			if (!freeStartSet)
			{
				Transform view = RenderCamera != null ? RenderCamera.transform : null;
				freeStart = view != null ? view.position : Vector3.zero;
				freeStartYaw = ViewYaw();
				freeStartSet = true;
			}
			PlaceHead(freeStart, freeStartYaw);
			anchored = false;
		}

		private float ViewYaw() => RenderCamera != null ? RenderCamera.transform.eulerAngles.y : 0f;

		protected override void LateUpdate()
		{
			// Set again below while the left stick is held (first person).
			MSKeys.StickMove = Vector2.zero;
			base.LateUpdate();
		}

		protected override void AfterInput(float dt)
		{
			FieldCamera field = Field();
			if (field == null) return;
			// The game had the view for a while (a talk, a cut scene) and is walking again: take it back.
			if (field.CurrentState == CameraStateType.Normal && Walking) EnterPlace();
			if (place == MSVRPlace.FirstPerson) FollowCharacter();
		}

		/// <summary>The head rides with the character's eyes; it may lean a little away, further pulls the world along.</summary>
		private void FollowCharacter()
		{
			if (!Anchor(out Vector3 eyes)) return;
			// Carried elsewhere at once (another site, a warp): start again at the eyes.
			if (!anchored || (eyes - lastAnchor).sqrMagnitude > 4f) PlaceHead(eyes, HeadRotation.eulerAngles.y);
			else ShiftBody(eyes - lastAnchor);
			lastAnchor = eyes;
			anchored = true;
			Vector3 lean = HeadPosition - eyes;
			lean.y = 0f;
			float distance = lean.magnitude;
			float leash = LeashMetres * WorldScale;
			if (distance > leash) ShiftBody(-lean * ((distance - leash) / distance));
		}

		protected override void PlaceCamera(Vector3 head, Quaternion turn)
		{
			base.PlaceCamera(head, turn);
			// Close things (a table edge in first person) must not be cut off: 8 cm in the wearer's measure.
			Camera camera = RenderCamera;
			if (camera != null) camera.nearClipPlane = Mathf.Max(0.03f, 0.08f * WorldScale);
		}

		protected override bool KeysMoveBody => place == MSVRPlace.Free;

		protected override void StickMove(Vector2 walk, float rise, float dt)
		{
			if (place == MSVRPlace.FirstPerson)
			{
				// The game walks the character along the view, as with the keys.
				MSKeys.StickMove = walk;
				return;
			}
			base.StickMove(walk, rise, dt);
		}

		protected override bool InputLocked => MSKeys.Typing;

		protected override bool PointerOverUi(Vector2 screenPosition) => MSPanel.PointerOver;

		protected override void BeginEyes(Camera camera)
		{
			// The game's UI cameras are stacked on the view camera: not in the eyes.
			UniversalAdditionalCameraData data = camera.GetUniversalAdditionalCameraData();
			savedStack.Clear();
			if (data.cameraStack != null)
			{
				savedStack.AddRange(data.cameraStack);
				data.cameraStack.Clear();
			}
			MysekaiRenderSettings.TargetSizeOverride = EyeSize;
			flat?.Begin();
		}

		protected override void EndEyes(Camera camera)
		{
			MysekaiRenderSettings.TargetSizeOverride = Vector2Int.zero;
			UniversalAdditionalCameraData data = camera.GetUniversalAdditionalCameraData();
			if (data.cameraStack != null)
			{
				data.cameraStack.Clear();
				data.cameraStack.AddRange(savedStack);
			}
			savedStack.Clear();
			flat?.End();
		}

		// ------------------------------------------------------------------ the window

		protected override void ShowMirror(Texture eyes)
		{
			shownMirror = eyes;
		}

		/// <summary>The view camera renders nothing to the window meanwhile: both eyes fill it (under SekaiMS's panel).</summary>
		private void OnGUI()
		{
			GUI.depth = 1000;
			if (shownMirror == null || Event.current.type != EventType.Repaint) return;
			GUI.matrix = Matrix4x4.identity;
			var screen = new Rect(0f, 0f, Screen.width, Screen.height);
			GUI.DrawTexture(screen, Texture2D.blackTexture, ScaleMode.StretchToFill, false);
			GUI.DrawTexture(screen, shownMirror, ScaleMode.ScaleToFit, false);
		}

		// ------------------------------------------------------------------ remote control

		/// <summary>The vr tool's reply: the shared fields, then MySEKAI's.</summary>
		public Newtonsoft.Json.Linq.JObject RemoteStatus()
		{
			Newtonsoft.Json.Linq.JObject o = StatusJson();
			o["place"] = place == MSVRPlace.Free ? "free" : "first_person";
			o["size"] = SizeIndex;
			o["world_scale"] = System.Math.Round(WorldScale, 4);
			o["eye_height"] = System.Math.Round(eyeHeight, 3);
			o["head_bone"] = float.IsNaN(headBone) ? null : (Newtonsoft.Json.Linq.JToken)System.Math.Round(headBone, 3);
			o["top_of_head"] = float.IsNaN(topOfHead) ? null : (Newtonsoft.Json.Linq.JToken)System.Math.Round(topOfHead, 3);
			FieldCamera field = Field();
			o["camera_state"] = field != null ? field.CurrentState.ToString() : null;
			if (Anchor(out Vector3 eyes)) o["character_eyes"] = new Newtonsoft.Json.Linq.JArray(System.Math.Round(eyes.x, 3), System.Math.Round(eyes.y, 3), System.Math.Round(eyes.z, 3));
			return o;
		}
	}
}
