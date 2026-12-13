namespace Sekai.Mysekai
{
	public enum CameraStateType
	{
		None,
		Normal,
		FloorEdit,
		WallEdit,
		Talk,
		LookAtPlayer,
		SiteMoveAction,
		PreSiteMoveAction,
		HouseEntry,
		CutScene,
		SiteEnvironmentEdit,
		SomeCharacterTalk,
		ZoomPlayer,
		PhotoShot,
		HarvestTone,
		TripodCamera,
		FPS,
		LearnSiteEnvironment,
		ScreenshotCapture,
		ScreenshotCaptureFPS,
		DeliveryHonorReward,
		BulkHarvest,
		// SekaiMS: the free camera (Sekai.MSPlayer.MSFreeCameraState).
		Free,
		// SekaiMS: VR seen through the player's own eyes (Sekai.MSPlayer.MSVRCameraState).
		VR
	}
}
