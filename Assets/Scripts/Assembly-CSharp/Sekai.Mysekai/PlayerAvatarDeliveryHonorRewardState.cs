using CP;
using DG.Tweening;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlayerAvatarDeliveryHonorRewardState : PlayerAvatarStateBase
	{
		private const string EFFECT_OBJECT_NAME = "tl_site_prop_common_petal1";

		private string _assetBundleName;

		public override PlayerActionState CurrentActionState => PlayerActionState.DeliveryHonorReward;

		public PlayerAvatarDeliveryHonorRewardState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			nextStatus = PlayerActionState.None;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(CameraStateType.DeliveryHonorReward);
			global::UnityEngine.Vector3 forward = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.Forward;
			global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.DoLookAt(new global::UnityEngine.Vector3
			{
				x = position.x - forward.x,
				y = position.y + 0f,
				z = position.z - forward.z
			}, 1.5f, global::DG.Tweening.Ease.OutCubic);
			_assetBundleName = "mysekai/site/field/" + global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(global::Sekai.MysekaiSiteType.festival_garden).assetbundleName;
			StartAnimation();
		}

		public override void UpdateState()
		{
		}

		public override void Dispose()
		{
			EndAnimation();
		}

		private void StartAnimation()
		{
			PlayerAvatarView playerAvatarView = playerAvatarPresenter.PlayerAvatarView;
			playerAvatarView.UpdateStepItemObject(_assetBundleName, "tl_site_prop_common_petal1");
			PlayerAvatarItemTimelineView component = playerAvatarView.StepItemObject.GetComponent<PlayerAvatarItemTimelineView>();
			component.Setup(playerAvatarView);
			component.Play();
		}

		private void EndAnimation()
		{
			playerAvatarPresenter.PlayerAvatarView.StepItemObject.GetComponent<PlayerAvatarItemTimelineView>().Stop();
			playerAvatarPresenter.PlayerAvatarView.ClearStepItemObject();
			CameraStateType prevState = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.PrevState;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ChangeState(prevState);
		}
	}
}
