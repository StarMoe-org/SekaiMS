using System;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public class FieldCameraStateMachine : global::Sekai.FSM.StateMachine<global::Sekai.Mysekai.CameraStateType>
	{
		public CameraStateType PrevKey;

		public FieldCameraStateMachine(FieldCamera camera)
			: base(global::System.Enum.GetValues(typeof(CameraStateType)).Length)
		{
			SetUp(camera);
		}

		private void SetUp(FieldCamera camera)
		{
			Add(CameraStateType.None, new NoneCameraState(camera));
			Add(CameraStateType.Normal, new NormalCameraState(camera));
			Add(CameraStateType.FloorEdit, new FloorEditCameraState(camera));
			Add(CameraStateType.WallEdit, new WallEditCameraState(camera));
			Add(CameraStateType.Talk, new TalkCameraState(camera));
			Add(CameraStateType.SomeCharacterTalk, new SomeCharacterTalkCameraState(camera));
			Add(CameraStateType.LookAtPlayer, new LockAtPlayerCameraState(camera));
			Add(CameraStateType.SiteMoveAction, new SiteMoveActionCameraState(camera));
			Add(CameraStateType.HouseEntry, new HouseEntryCameraState(camera));
			Add(CameraStateType.CutScene, new CutSceneCameraState(camera));
			Add(CameraStateType.SiteEnvironmentEdit, new SiteEnvironmentEditCameraState(camera));
			Add(CameraStateType.PhotoShot, new PhotoShotCameraState(camera));
			Add(CameraStateType.ZoomPlayer, new ZoomPlayerCameraState(camera));
			Add(CameraStateType.HarvestTone, new HarvestToneCameraState(camera));
			Add(CameraStateType.TripodCamera, new TripodCameraState(camera));
			Add(CameraStateType.FPS, new FPSCameraState(camera));
			Add(CameraStateType.LearnSiteEnvironment, new LearnSiteEnvironmentCameraState(camera));
			Add(CameraStateType.PreSiteMoveAction, new PreSiteMoveActionCameraState(camera));
			Add(CameraStateType.ScreenshotCapture, new ScreenshotCaptureCameraState(camera));
			Add(CameraStateType.ScreenshotCaptureFPS, new ScreenshotCaptureFPSCameraState(camera));
			Add(CameraStateType.DeliveryHonorReward, new DeliveryHonorRewardCameraState(camera));
			Add(CameraStateType.BulkHarvest, new BulkHarvestCameraState(camera));
			Add(CameraStateType.Free, new global::Sekai.MSPlayer.MSFreeCameraState(camera));
			Add(CameraStateType.VR, new global::Sekai.MSPlayer.MSVRCameraState(camera));
		}
	}
}
