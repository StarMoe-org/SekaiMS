using System.Collections.Generic;
using System.Linq;
using CP;
using CP.Constraint;
using Cysharp.Threading.Tasks;
using Sekai.Core.VirtualLive;
using UnityEngine;

namespace Sekai.Avatar
{
	public class RenderAudienceAvatar : AvatarBase
	{
		private global::UnityEngine.Renderer decorationRenderer;

		private global::UnityEngine.MaterialPropertyBlock block;

		private float distance = 1f;

		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> boneTransformDict = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform>();

		public new void Setup(global::UnityEngine.Transform parent)
		{
			base.Setup(parent);
			if (IsDisposed())
			{
				block = new global::UnityEngine.MaterialPropertyBlock();
				modelRenderer.GetPropertyBlock(block);
				SetupAnimation();
				SetupPenlight();
				PlayIdle();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask UpdateAvatarAsync(AvatarData data, int layer)
		{
			if (!IsDisposed())
			{
				return;
			}
			global::Sekai.MasterAvatarCoordinate masterAvatarCoordinate = data.MasterAvatarCoordinate;
			string bundleName;
			if (masterAvatarCoordinate != null)
			{
				bundleName = masterAvatarCoordinate.costumeAssetbundleName;
			}
			else
			{
				global::Sekai.MasterAvatarCostume masterAvatarCostume = data.MasterAvatarCostume;
				bundleName = ((masterAvatarCostume != null) ? masterAvatarCostume.assetbundleName : "default");
			}
			string skinBundleName = global::Sekai.AssetBundleNames.GetVirtualLiveAvatarSkinBundleName(bundleName);
			global::UnityEngine.Texture2D skinTexture = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.Texture2D>(skinBundleName, "costume_tex");
			global::UnityEngine.Texture2D value = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.Texture2D>(skinBundleName, "skin_tex");
			if (!IsDisposed())
			{
				return;
			}
			modelRenderer.GetPropertyBlock(block);
			block.SetTexture(global::UnityEngine.Shader.PropertyToID("_MainTex"), skinTexture);
			block.SetTexture(global::UnityEngine.Shader.PropertyToID("_ColorTex"), value);
			global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = block;
			int nameID = global::UnityEngine.Shader.PropertyToID("_SkinColor");
			global::Sekai.MasterAvatarCoordinate masterAvatarCoordinate2 = data.MasterAvatarCoordinate;
			float b;
			float g;
			float r;
			float a;
			if (masterAvatarCoordinate2 != null)
			{
				global::UnityEngine.Color skinColor = masterAvatarCoordinate2.SkinColor;
				b = skinColor.b;
				g = skinColor.g;
				r = skinColor.r;
				a = skinColor.a;
			}
			else
			{
				global::Sekai.MasterAvatarSkinColor masterAvatarSkinColor = data.MasterAvatarSkinColor;
				if (masterAvatarSkinColor != null)
				{
					global::UnityEngine.Color color = masterAvatarSkinColor.Color;
					b = color.b;
					g = color.g;
					r = color.r;
					a = color.a;
				}
				else
				{
					r = 1f;
					g = 1f;
					b = 1f;
					a = 1f;
				}
			}
			materialPropertyBlock.SetColor(nameID, new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			});
			modelRenderer.SetPropertyBlock(block);
			global::Sekai.MasterAvatarCoordinate masterAvatarCoordinate3 = data.MasterAvatarCoordinate;
			string text;
			if (masterAvatarCoordinate3 != null)
			{
				text = masterAvatarCoordinate3.accessoryAssetbundleName;
			}
			else
			{
				global::Sekai.MasterAvatarAccessory masterAvatarAccessory = data.MasterAvatarAccessory;
				if (masterAvatarAccessory == null)
				{
					DestoryDecoration();
					goto IL_08b4;
				}
				text = masterAvatarAccessory.assetbundleName;
			}
			global::UnityEngine.GameObject original = await global::Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarDecorationBundleName(text), text);
			if (!IsDisposed())
			{
				return;
			}
			DestoryDecoration();
			global::UnityEngine.GameObject gameObject = global::UnityEngine.Object.Instantiate(original, AccessoryRoot);
			global::CP.GameObjectUtility.ChangeLayer(gameObject, layer, includeChildren: true);
			decorationRenderer = gameObject.GetComponentInChildren<global::UnityEngine.Renderer>();
			global::CP.Constraint.RotationConstraint[] componentsInChildren = gameObject.GetComponentsInChildren<global::CP.Constraint.RotationConstraint>();
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::CP.Constraint.RotationConstraint rotationConstraint = componentsInChildren[(nint)num];
					string[] array = rotationConstraint.name.Split('_');
					int num3 = array.Length;
					if (num3 >= 2)
					{
						string targetNode = array[num3 + -2];
						rotationConstraint.sources = transformArray.ToList().FindAll((global::UnityEngine.Transform x) => x.name == targetNode);
						rotationConstraint.isActive = true;
					}
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			IL_08b4:
			global::Sekai.MasterPenlight masterPenlight = data.MasterPenlight;
			if (masterPenlight != null)
			{
				string assetbundleName = masterPenlight.assetbundleName;
				global::UnityEngine.GameObject penlightModelPrefab = await global::Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old(global::Sekai.AssetBundleNames.GetVirtualLivePenlightBundleName(assetbundleName), assetbundleName);
				if (!IsDisposed())
				{
					return;
				}
				DestoryPenlight();
				RightPenlight.Setup(penlightModelPrefab);
				LeftPenlight.Setup(penlightModelPrefab);
				global::Sekai.Core.VirtualLive.PenlightColorData colorData = new global::Sekai.Core.VirtualLive.PenlightColorData(new global::Sekai.MasterPenlightColorModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlightColor(data.MasterPenlight.defaultPenlightColorId)), null);
				RightPenlight.ChangeColor(colorData);
				LeftPenlight.ChangeColor(colorData);
				RightPenlight.SetDitherTexture(ditherTexture);
				LeftPenlight.SetDitherTexture(ditherTexture);
			}
			SetDistance(distance);
			modelRenderer?.sharedMaterial.SetTexture("_DitherTex", ditherTexture);
			decorationRenderer?.sharedMaterial.SetTexture("_DitherTex", ditherTexture);
			if (IsDisposed())
			{
				global::CP.GameObjectUtility.ChangeLayer(this.gameObject, layer, includeChildren: true);
			}
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public global::UnityEngine.Transform GetBoneTransform(string boneName)
		{
			if (boneTransformDict.ContainsKey(boneName))
			{
				return boneTransformDict[boneName];
			}
			global::UnityEngine.Transform transform = (from x in GetComponentsInChildren<global::UnityEngine.Transform>()
				where x.name == boneName
				select x).First();
			if (transform == null)
			{
				global::CP.LogUtility.LogError("無効なBoneを取得しようとしています．");
				transform = null;
			}
			else
			{
				boneTransformDict[boneName] = transform;
			}
			return transform;
		}

		private void DestoryDecoration()
		{
			if (!(AccessoryRoot != null))
			{
				return;
			}
			foreach (global::UnityEngine.Transform item in AccessoryRoot)
			{
				global::UnityEngine.Object.Destroy(item.gameObject);
			}
			decorationRenderer = null;
		}

		private void DestoryPenlight()
		{
			if (RightPenlight != null)
			{
				foreach (global::UnityEngine.Transform item in RightPenlight.transform)
				{
					global::UnityEngine.Object.Destroy(item.gameObject);
				}
			}
			if (!(LeftPenlight != null))
			{
				return;
			}
			foreach (global::UnityEngine.Transform item2 in LeftPenlight.transform)
			{
				global::UnityEngine.Object.Destroy(item2.gameObject);
			}
		}

		protected override void SetupAnimation()
		{
			Animator = gameObject.GetComponentInChildren<global::UnityEngine.Animator>();
			playableAnimator = gameObject.AddComponent<global::CP.PlayableAnimator>();
			playableAnimator.Initialize("AvatarGraph", 2, global::CP.PlayableAnimator.InputPlayableUseType.Recycle, 8);
			motionLoader = new AvatarMotionLoader();
			global::Sekai.AssetBundleLoader assetBundleLoader = motionLoader.LoadMotionAssetBundle(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarMotionBundleName());
			PlayIdle();
			playableAnimator.FinalizeSetup(Animator);
			playableAnimator.RegisterAnimationFinishCallBack(0, OnFinishMotion);
			playableAnimator.SetLayerWeight(0, 1f);
			playableAnimator.SetLayerWeight(1, 0f);
			global::UnityEngine.AvatarMask avatarMask = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.AvatarMask>(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarMotionBundleName(), "motion_mask_swing");
			playableAnimator.SetLayerMask(1, avatarMask);
		}

		public override void PlayIdle(float fadeTime = 0f)
		{
			ChangeMotion(AvatarConfig.IdleMotion, fadeTime);
		}

		public new void SetAvatarAlpha(float alpha)
		{
			modelRenderer?.GetPropertyBlock(block);
			block.SetFloat("_Alpha", alpha);
			modelRenderer?.SetPropertyBlock(block);
			decorationRenderer?.GetPropertyBlock(block);
			block.SetFloat("_Alpha", alpha);
			decorationRenderer?.SetPropertyBlock(block);
			RightPenlight?.ChangeAlpha(alpha);
			LeftPenlight?.ChangeAlpha(alpha);
		}

		public global::UnityEngine.Transform SetupCameraPenlight(global::UnityEngine.Transform cameraRoot)
		{
			if (!(RightPenlight == null))
			{
				if (LeftPenlight == null)
				{
					global::CP.LogUtility.LogError("Reference penlights are not initialized.");
					return null;
				}
				if (!(cameraRotationPivot != null))
				{
					cameraRotationPivot = new global::UnityEngine.GameObject("RotationPivot").transform;
					cameraRotationPivot.SetParent(cameraRoot);
					cameraRotationPivot.localPosition = global::UnityEngine.Vector3.zero;
					cameraRotationPivot.localRotation = global::UnityEngine.Quaternion.identity;
					global::UnityEngine.Transform transform = new global::UnityEngine.GameObject("CameraPenlightRoot").transform;
					transform.SetParent(cameraRotationPivot);
					transform.position = base.transform.position;
					transform.rotation = base.transform.rotation;
					RightPenlight.transform.SetParent(transform);
					LeftPenlight.transform.SetParent(transform);
				}
				return cameraRotationPivot;
			}
			global::CP.LogUtility.LogError("Reference penlights are not initialized.");
			return null;
		}

		public void UpdateCameraPenlight(global::UnityEngine.Quaternion rotation)
		{
			if (!(cameraRotationPivot == null))
			{
				global::UnityEngine.Transform transform = LeftPenlightRoot.parent;
				LeftPenlightRoot.SetParent(base.transform);
				LeftPenlight.transform.localPosition = LeftPenlightRoot.localPosition;
				LeftPenlight.transform.localRotation = LeftPenlightRoot.localRotation;
				LeftPenlightRoot.SetParent(transform);
				global::UnityEngine.Transform transform2 = RightPenlightRoot.parent;
				RightPenlightRoot.SetParent(base.transform);
				RightPenlight.transform.localPosition = RightPenlightRoot.localPosition;
				RightPenlight.transform.localRotation = RightPenlightRoot.localRotation;
				RightPenlightRoot.SetParent(transform2);
				cameraRotationPivot.rotation = rotation;
			}
		}

		public void DestroyCameraPenlight()
		{
			if (!(cameraRotationPivot == null))
			{
				RightPenlight.transform.SetParent(RightPenlightRoot);
				RightPenlight.transform.localPosition = global::UnityEngine.Vector3.zero;
				RightPenlight.transform.localRotation = global::UnityEngine.Quaternion.identity;
				LeftPenlight.transform.SetParent(LeftPenlightRoot);
				LeftPenlight.transform.localPosition = global::UnityEngine.Vector3.zero;
				LeftPenlight.transform.localRotation = global::UnityEngine.Quaternion.identity;
				global::UnityEngine.Object.Destroy(cameraRotationPivot.gameObject);
			}
		}

		public void SetDistance(float value)
		{
			global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = modelRenderer;
			distance = value;
			skinnedMeshRenderer?.GetPropertyBlock(block);
			block.SetFloat(global::UnityEngine.Shader.PropertyToID("_Distance"), value);
			modelRenderer?.SetPropertyBlock(block);
			decorationRenderer?.GetPropertyBlock(block);
			block.SetFloat(global::UnityEngine.Shader.PropertyToID("_Distance"), value);
			decorationRenderer?.SetPropertyBlock(block);
		}
	}
}
