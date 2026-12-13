using CP;
using Cysharp.Threading.Tasks;
using Sekai.Avatar;
using Sekai.Core.VirtualLive;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlayerAvatar : global::Sekai.Avatar.AvatarBase
	{
		private global::Sekai.Avatar.AvatarData data;

		private global::UnityEngine.Color rightPenlightColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		private global::UnityEngine.Color leftPenlightColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		private global::UnityEngine.Transform[] defaultBones;

		public global::UnityEngine.Transform HeadRoot { get; private set; }

		public new global::UnityEngine.Animator Animator => base.Animator;

		public void Setup(global::UnityEngine.Transform parent, global::Sekai.Avatar.AvatarData data, string userId)
		{
			base.Setup(parent);
			this.data = data;
			transform.SetParent(parent, worldPositionStays: false);
			if (IsDisposed())
			{
				HeadRoot = transformArray.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "Head");
				defaultBones = modelRenderer.bones;
				visible = modelRenderer.enabled;
				gameObject.AddComponent<MysekaiAnimationCommand>().Setup(userId);
				SetupAnimation();
			}
		}

		private void OnEnable()
		{
		}

		public async global::Cysharp.Threading.Tasks.UniTask UpdateAvatarAsync(global::Sekai.Avatar.AvatarData data)
		{
			DestroyAsset(modelRenderer);
			while (AccessoryRoot.childCount > 0)
			{
				global::UnityEngine.Object.Destroy(AccessoryRoot.GetChild(0).gameObject);
			}
			modelRenderer.enabled = false;
			(global::UnityEngine.Mesh, global::UnityEngine.Material, global::UnityEngine.Transform[]) tuple = await global::Sekai.Utility.AvatarUtility.CreateMysekaiAssetAsync(defaultBones, AccessoryRoot, data);
			global::UnityEngine.Material item = tuple.Item2;
			global::UnityEngine.Mesh item2 = tuple.Item1;
			global::UnityEngine.Transform[] item3 = tuple.Item3;
			global::UnityEngine.Mesh sharedMesh = item2;
			global::UnityEngine.Material sharedMaterial = item;
			this.data = data;
			modelRenderer.sharedMaterial = sharedMaterial;
			modelRenderer.sharedMesh = sharedMesh;
			modelRenderer.bones = item3;
			modelRenderer.enabled = true;
		}

		private void DestroyAsset(global::UnityEngine.SkinnedMeshRenderer meshRenderer)
		{
			global::UnityEngine.Object.Destroy(meshRenderer.sharedMesh);
			global::UnityEngine.Object.Destroy(meshRenderer.sharedMaterial);
		}

		protected override void SetupAnimation()
		{
			base.Animator = gameObject.GetComponentInChildren<global::UnityEngine.Animator>();
			playableAnimator = gameObject.AddComponent<global::CP.PlayableAnimator>();
			global::CP.PlayableAnimator.UpdateInfo updateInfo = new global::CP.PlayableAnimator.UpdateInfo();
			updateInfo.UpdateMode = global::CP.PlayableUpdateMode.Manual;
			updateInfo.AnimationSkipTimeTable = global::Sekai.Avatar.AvatarConfig.AnimationSkipTimeTable;
			updateInfo.ManualUpdateJitter = 1f / 15f;
			playableAnimator.Initialize("AvatarGraph", 2, global::CP.PlayableAnimator.InputPlayableUseType.Recycle, 8, updateInfo);
			motionLoader = new global::Sekai.Avatar.AvatarMotionLoader();
			global::Sekai.AssetBundleLoader assetBundleLoader = motionLoader.LoadMotionAssetBundle(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarMotionBundleName());
			global::Sekai.AssetBundleLoader assetBundleLoader2 = motionLoader.LoadMotionAssetBundle(global::Sekai.AssetBundleNames.GetMysekaiPlayerMotionName("unique"));
			PlayIdle(0f);
			playableAnimator.ForceUpdate();
			playableAnimator.FinalizeSetup(base.Animator);
			playableAnimator.RegisterAnimationFinishCallBack(0, OnFinishMotion);
			playableAnimator.SetLayerWeight(0, 1f);
			playableAnimator.SetLayerWeight(1, 0f);
			global::UnityEngine.AvatarMask avatarMask = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.AvatarMask>(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarMotionBundleName(), "motion_mask_swing");
			playableAnimator.SetLayerMask(1, avatarMask);
		}

		public override void PlayIdle(float fadeTime)
		{
			ChangeMotion(global::Sekai.Avatar.AvatarConfig.MysekaiIdleMotion, fadeTime);
		}

		public void ChangeLeftPenlightColor(global::Sekai.Core.VirtualLive.PenlightColorData colorData)
		{
			leftPenlightColor = colorData.MasterPenlightColor.Color;
			SetLeftPenlightColor(colorData);
		}

		public void ChangeRightPenlightColor(global::Sekai.Core.VirtualLive.PenlightColorData colorData)
		{
			rightPenlightColor = colorData.MasterPenlightColor.Color;
			SetRightPenlightColor(colorData);
		}

		public void UpdateDitherValue(float value)
		{
			if (!(modelRenderer == null) && !(modelRenderer.sharedMaterial == null))
			{
				modelRenderer.sharedMaterial.SetDitherAlpha(value);
			}
		}

		public float GetDitherValue()
		{
			if (!(modelRenderer == null))
			{
				if (modelRenderer.sharedMaterial == null)
				{
					return 0f;
				}
				return modelRenderer.sharedMaterial.GetDitherAlpha();
			}
			return 0f;
		}

		public void Dispose()
		{
			if (playableAnimator != null)
			{
				playableAnimator.enabled = false;
				global::UnityEngine.Object.Destroy(playableAnimator);
				playableAnimator = null;
			}
		}
	}
}
