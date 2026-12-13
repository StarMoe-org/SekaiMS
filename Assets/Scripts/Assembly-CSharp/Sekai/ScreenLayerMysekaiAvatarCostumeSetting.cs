using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMysekaiAvatarCostumeSetting : ScreenLayer
	{
		private const string AVATAR_MODEL_LAYER_NAME = "CameraProp";

		[global::UnityEngine.SerializeField]
		private AvatarSettingView _avatarSettingView;

		protected override void OnBoot(BootArgBase bootArg)
		{
			global::Sekai.Mysekai.MysekaiUtility.HideMysekaiMultiplayUI();
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			SetupAvatarSettingView();
		}

		private void SetupAvatarSettingView()
		{
			_avatarSettingView.Initialize(Model3DViewerType.MysekaiAvatarSetting, OnChangeUserAvatar);
			int num = global::UnityEngine.LayerMask.NameToLayer("CameraProp");
			global::UnityEngine.LayerMask cameraCullingMask = 1 << num;
			_avatarSettingView.SetCameraCullingMask(cameraCullingMask);
			_avatarSettingView.SetAvatarModelLayer(num);
		}

		protected override void OnScreenStart()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_enter_closet");
		}

		protected override void OnFinishStartAnimation()
		{
			_avatarSettingView.SetupAvatar();
		}

		public override void OnWillExit()
		{
			ScreenLayerMysekaiMultiplayUI layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiMultiplayUI>(MenuScreenType.MysekaiMultiplayUI);
			if (layerComponent != null)
			{
				layerComponent.SetupAvatarMotionSelector();
				layerComponent.Show();
			}
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			_avatarSettingView.DestroyAvatarViewer().Forget();
		}

		protected override void OnExitScene()
		{
		}

		private void OnChangeUserAvatar()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerAvatarUpdated();
		}
	}
}
