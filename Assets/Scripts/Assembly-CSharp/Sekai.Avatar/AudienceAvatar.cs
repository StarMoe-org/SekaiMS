using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using ReSekai.Decompiler;
using Sekai.Core.VirtualLive;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Avatar
{
	public class AudienceAvatar : AvatarBase
	{
		private AvatarData data;

		private global::UnityEngine.Transform cachedTransform;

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

		private int playableUpdateCheckSkipCount;

		private global::UnityEngine.Transform[] defaultBones;

		public global::UnityEngine.Transform HeadRoot { get; private set; }

		public void Setup(global::UnityEngine.Transform parent, AvatarData data)
		{
			base.Setup(parent);
			this.data = data;
			transform.SetParent(parent, worldPositionStays: false);
			cachedTransform = transform;
			if (IsDisposed())
			{
				HeadRoot = transformArray.FirstOrDefault((global::UnityEngine.Transform x) => x.name == "Head");
				defaultBones = modelRenderer.bones;
				visible = modelRenderer.enabled;
				SetupAnimation();
			}
		}

		private void OnEnable()
		{
			if (playableAnimator != null)
			{
				UnityEngine.Object.Destroy(playableAnimator);
				SetupAnimation();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask UpdateAvatarAsync(AvatarData data)
		{
			DestroyAsset(modelRenderer);
			while (AccessoryRoot.childCount > 0)
			{
				UnityEngine.Object.Destroy(AccessoryRoot.GetChild(0).gameObject);
			}
			modelRenderer.enabled = false;
			(global::UnityEngine.Mesh, global::UnityEngine.Material, global::UnityEngine.Transform[]) tuple = await global::Sekai.Utility.AvatarUtility.CreateAssetAsync(defaultBones, AccessoryRoot, data);
			global::UnityEngine.Material item = tuple.Item2;
			global::UnityEngine.Mesh item2 = tuple.Item1;
			global::UnityEngine.Transform[] item3 = tuple.Item3;
			global::UnityEngine.Mesh sharedMesh = item2;
			global::UnityEngine.Material sharedMaterial = item;
			this.data = data;
			modelRenderer.sharedMaterial = sharedMaterial;
			modelRenderer.sharedMesh = sharedMesh;
			modelRenderer.bones = item3;
			global::Sekai.Core.VirtualLive.PenlightColorData colorData = new global::Sekai.Core.VirtualLive.PenlightColorData(new global::Sekai.MasterPenlightColorModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlightColor(data.MasterPenlight.defaultPenlightColorId)), null);
			ChangeRightPenlightColor(colorData);
			ChangeLeftPenlightColor(colorData);
			modelRenderer.enabled = true;
			modelRenderer.sharedMaterial.SetFloat(global::Sekai.ShaderPropertyID.ALPHA_ID, alpha);
			modelRenderer.sharedMaterial.SetTexture(global::Sekai.ShaderPropertyID.DITHER_TEX_ID, ditherTexture);
			modelRenderer.sharedMaterial.SetColor(global::Sekai.ShaderPropertyID.RIGHT_PENLIGHT_COLOR_ID, rightPenlightColor);
			modelRenderer.sharedMaterial.SetColor(global::Sekai.ShaderPropertyID.LEFT_PENLIGHT_COLOR_ID, leftPenlightColor);
		}

		public global::UnityEngine.GameObject GetCloneAvatar(global::UnityEngine.Transform root)
		{
			global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(base.gameObject, root);
			DestroyComponents<global::CP.PlayableAnimator>(gameObject);
			DestroyComponents<AudienceAvatar>(gameObject);
			return gameObject;
		}

		private void DestroyAsset(global::UnityEngine.SkinnedMeshRenderer meshRenderer)
		{
			UnityEngine.Object.Destroy(meshRenderer.sharedMesh);
			UnityEngine.Object.Destroy(meshRenderer.sharedMaterial);
		}

		private void DestroyComponents<T>(global::UnityEngine.GameObject obj) where T : UnityEngine.Object
		{
			T[] components = obj.GetComponents<T>();
			if (components.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				UnityEngine.Object.Destroy(components[(nint)num]);
				if (num + 1L >= components.Length)
				{
					break;
				}
				num++;
			}
		}

		protected override void SetupAnimation()
		{
			Animator = gameObject.GetComponentInChildren<global::UnityEngine.Animator>();
			playableAnimator = gameObject.AddComponent<global::CP.PlayableAnimator>();
			global::CP.PlayableAnimator.UpdateInfo updateInfo = new global::CP.PlayableAnimator.UpdateInfo();
			updateInfo.UpdateMode = global::CP.PlayableUpdateMode.Manual;
			updateInfo.AnimationSkipTimeTable = AvatarConfig.AnimationSkipTimeTable;
			updateInfo.ManualUpdateJitter = 1f / 15f;
			playableAnimator.Initialize("AvatarGraph", 2, global::CP.PlayableAnimator.InputPlayableUseType.Recycle, 8, updateInfo);
			motionLoader = new AvatarMotionLoader();
			global::Sekai.AssetBundleLoader assetBundleLoader = motionLoader.LoadMotionAssetBundle(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarMotionBundleName());
			PlayIdle(0f);
			playableAnimator.ForceUpdate();
			playableAnimator.FinalizeSetup(Animator);
			playableAnimator.RegisterAnimationFinishCallBack(0, OnFinishMotion);
			playableAnimator.SetLayerWeight(0, 1f);
			playableAnimator.SetLayerWeight(1, 0f);
			global::UnityEngine.AvatarMask avatarMask = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.AvatarMask>(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarMotionBundleName(), "motion_mask_swing");
			playableAnimator.SetLayerMask(1, avatarMask);
		}

		public override void PlayIdle(float fadeTime)
		{
			ChangeMotion(AvatarConfig.IdleMotion, fadeTime);
		}

		public void ChangeLeftPenlightColor(global::Sekai.Core.VirtualLive.PenlightColorData colorData)
		{
			global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData = colorData;
			float r;
			float g;
			float b;
			float a;
			if (!penlightColorData.ExistMasterPenlightColor)
			{
				r = penlightColorData.SubGameCharacterPenlightColor.PenlightColor.r;
				g = penlightColorData.SubGameCharacterPenlightColor.PenlightColor.g;
				b = penlightColorData.SubGameCharacterPenlightColor.PenlightColor.b;
				a = penlightColorData.SubGameCharacterPenlightColor.PenlightColor.a;
			}
			else
			{
				r = penlightColorData.MasterPenlightColor.Color.r;
				g = penlightColorData.MasterPenlightColor.Color.g;
				b = penlightColorData.MasterPenlightColor.Color.b;
				a = penlightColorData.MasterPenlightColor.Color.a;
			}
			leftPenlightColor = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
			SetLeftPenlightColor(penlightColorData);
		}

		public void ChangeRightPenlightColor(global::Sekai.Core.VirtualLive.PenlightColorData colorData)
		{
			global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData = colorData;
			float r;
			float g;
			float b;
			float a;
			if (!penlightColorData.ExistMasterPenlightColor)
			{
				r = penlightColorData.SubGameCharacterPenlightColor.PenlightColor.r;
				g = penlightColorData.SubGameCharacterPenlightColor.PenlightColor.g;
				b = penlightColorData.SubGameCharacterPenlightColor.PenlightColor.b;
				a = penlightColorData.SubGameCharacterPenlightColor.PenlightColor.a;
			}
			else
			{
				r = penlightColorData.MasterPenlightColor.Color.r;
				g = penlightColorData.MasterPenlightColor.Color.g;
				b = penlightColorData.MasterPenlightColor.Color.b;
				a = penlightColorData.MasterPenlightColor.Color.a;
			}
			rightPenlightColor = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
			SetRightPenlightColor(penlightColorData);
		}

		public void UpdatePlayableAnimatorLevel(global::UnityEngine.Vector3 basePosition)
		{
			if (base.playableAnimator.UpdateMode == global::CP.PlayableUpdateMode.Auto)
			{
				return;
			}
			int num = playableUpdateCheckSkipCount;
			if (num > 1)
			{
				bool flag = visible;
				playableUpdateCheckSkipCount = 0;
				global::CP.PlayableAnimator playableAnimator;
				int manualUpdateLevel;
				if (flag)
				{
					global::UnityEngine.Vector3 position = cachedTransform.position;
					if (basePosition.z > position.z)
					{
						playableAnimator = base.playableAnimator;
						manualUpdateLevel = 0;
					}
					else
					{
						global::UnityEngine.Vector3 position2 = cachedTransform.position;
						global::System.Collections.Generic.Dictionary<int, float>.Enumerator enumerator = AvatarConfig.PLAYABLE_UPDATE_LEVEL_TABLE.GetEnumerator();
						manualUpdateLevel = 0;
						try
						{
							while (enumerator.MoveNext())
							{
								global::System.Collections.Generic.KeyValuePair<int, float> current = enumerator.Current;
								if ((position2.z - basePosition.z) * (position2.z - basePosition.z) + ((position2.x - basePosition.x) * (position2.x - basePosition.x) + (position2.y - basePosition.y) * (position2.y - basePosition.y)) < current.Value)
								{
									manualUpdateLevel = current.Key;
									break;
								}
								manualUpdateLevel = current.Key;
							}
						}
						finally
						{
							enumerator.Dispose();
						}
						playableAnimator = base.playableAnimator;
					}
				}
				else
				{
					playableAnimator = base.playableAnimator;
					manualUpdateLevel = 3;
				}
				playableAnimator.SetManualUpdateLevel((global::CP.PlayableManualUpdateLevel)manualUpdateLevel);
			}
			else
			{
				playableUpdateCheckSkipCount = num + 1;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Transform> SetupFirstPersonMode(global::UnityEngine.Transform cameraRoot, global::UnityEngine.Vector3 cameraPositionOffset)
		{
			if (RightPenlight == null || LeftPenlight == null)
			{
				SetupPenlight();
				string assetbundleName = data.MasterPenlight.assetbundleName;
				global::UnityEngine.GameObject penlightModelPrefab = await global::Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old(global::Sekai.AssetBundleNames.GetVirtualLivePenlightBundleName(assetbundleName), assetbundleName);
				RightPenlight.Setup(penlightModelPrefab);
				LeftPenlight.Setup(penlightModelPrefab);
				RightPenlight.SetDitherTexture(ditherTexture);
				LeftPenlight.SetDitherTexture(ditherTexture);
				global::Sekai.Core.VirtualLive.PenlightColorData colorData = new global::Sekai.Core.VirtualLive.PenlightColorData(new global::Sekai.MasterPenlightColorModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlightColor(data.MasterPenlight.defaultPenlightColorId)), null);
				RightPenlight.ChangeColor(colorData);
				LeftPenlight.ChangeColor(colorData);
				global::CP.GameObjectUtility.ChangeLayer(RightPenlight.gameObject, global::UnityEngine.LayerMask.NameToLayer("LiveMV"), includeChildren: true);
				global::CP.GameObjectUtility.ChangeLayer(LeftPenlight.gameObject, global::UnityEngine.LayerMask.NameToLayer("LiveMV"), includeChildren: true);
			}
			if (!(cameraRotationPivot != null))
			{
				cameraRotationPivot = new global::UnityEngine.GameObject("RotationPivot").transform;
				cameraRotationPivot.SetParent(cameraRoot);
				cameraRotationPivot.localPosition = global::UnityEngine.Vector3.zero;
				cameraRotationPivot.localRotation = global::UnityEngine.Quaternion.identity;
				global::UnityEngine.Transform transform = new global::UnityEngine.GameObject("CameraPenlightRoot").transform;
				transform.SetParent(cameraRotationPivot);
				global::UnityEngine.Vector3 position = this.transform.position;
				float x = cameraPositionOffset.x;
				float y = cameraPositionOffset.y;
				float z = cameraPositionOffset.z;
				transform.position = new global::UnityEngine.Vector3
				{
					x = position.x + x,
					y = position.y + y,
					z = position.z + z
				};
				transform.rotation = this.transform.rotation;
				RightPenlight.transform.SetParent(transform);
				LeftPenlight.transform.SetParent(transform);
			}
			return cameraRotationPivot;
		}

		public void UpdateFirstPersonMode(global::UnityEngine.Quaternion rotation)
		{
			if (!(cameraRotationPivot == null))
			{
				global::UnityEngine.Matrix4x4 worldToLocalMatrix = base.transform.worldToLocalMatrix;
				LeftPenlight.transform.localPosition = worldToLocalMatrix.MultiplyPoint(LeftPenlightRoot.position);
				global::UnityEngine.Transform transform = LeftPenlight.transform;
				global::UnityEngine.Quaternion rotation2 = worldToLocalMatrix.rotation;
				global::UnityEngine.Quaternion rotation3 = LeftPenlightRoot.rotation;
				transform.localRotation = new global::UnityEngine.Quaternion
				{
					x = rotation2.y * rotation3.z + (rotation2.w * rotation3.x + rotation2.x * rotation3.w) - rotation2.z * rotation3.y,
					y = rotation2.z * rotation3.x + (rotation2.w * rotation3.y + rotation2.y * rotation3.w) - rotation2.x * rotation3.z,
					z = rotation2.x * rotation3.y + (rotation2.w * rotation3.z + rotation2.z * rotation3.w) - rotation2.y * rotation3.x,
					w = rotation2.w * rotation3.w - rotation2.x * rotation3.x - rotation2.y * rotation3.y - rotation2.z * rotation3.z
				};
				RightPenlight.transform.localPosition = worldToLocalMatrix.MultiplyPoint(RightPenlightRoot.position);
				global::UnityEngine.Transform transform2 = RightPenlight.transform;
				global::UnityEngine.Quaternion rotation4 = worldToLocalMatrix.rotation;
				global::UnityEngine.Quaternion rotation5 = RightPenlightRoot.rotation;
				transform2.localRotation = new global::UnityEngine.Quaternion
				{
					x = rotation4.y * rotation5.z + (rotation4.w * rotation5.x + rotation4.x * rotation5.w) - rotation4.z * rotation5.y,
					y = rotation4.z * rotation5.x + (rotation4.w * rotation5.y + rotation4.y * rotation5.w) - rotation4.x * rotation5.z,
					z = rotation4.x * rotation5.y + (rotation4.w * rotation5.z + rotation4.z * rotation5.w) - rotation4.y * rotation5.x,
					w = rotation4.w * rotation5.w - rotation4.x * rotation5.x - rotation4.y * rotation5.y - rotation4.z * rotation5.z
				};
				cameraRotationPivot.rotation = rotation;
			}
		}

		public void DestroyFirstPersonMode()
		{
			if (!(cameraRotationPivot == null))
			{
				UnityEngine.Object.Destroy(cameraRotationPivot.gameObject);
				LeftPenlight = null;
				RightPenlight = null;
			}
		}

		public void SetPenlightReflection(bool enableReflection)
		{
			modelRenderer.sharedMaterial.SetFloat(global::Sekai.ShaderPropertyID.ENABLE_PENLIGHT_LIGHTING_ID, (!enableReflection) ? 0f : 1f);
		}

		public void UpdatePenlightReflectionParam()
		{
			if (!(modelRenderer == null) && !(modelRenderer.sharedMaterial == null) && !(LeftPenlightRoot == null) && !(RightPenlightRoot == null))
			{
				global::UnityEngine.Vector3 position = LeftPenlightRoot.position;
				global::UnityEngine.Vector3 position2 = RightPenlightRoot.position;
				global::UnityEngine.Vector3 lossyScale = LeftPenlightRoot.lossyScale;
				global::UnityEngine.Vector3 lossyScale2 = RightPenlightRoot.lossyScale;
				modelRenderer.sharedMaterial.SetVector(global::Sekai.ShaderPropertyID.LEFT_PENLIGHT_POS_ID, new global::UnityEngine.Vector4
				{
					x = position.x,
					y = position.y,
					z = position.z,
					w = lossyScale.x
				});
				modelRenderer.sharedMaterial.SetVector(global::Sekai.ShaderPropertyID.RIGHT_PENLIGHT_POS_ID, new global::UnityEngine.Vector4
				{
					x = position2.x,
					y = position2.y,
					z = position2.z,
					w = lossyScale2.x
				});
			}
		}

		public void StartAdjustRhythm()
		{
			AdjustRhythm = true;
		}

		public void EndAdjustRhythm()
		{
			AdjustRhythm = false;
		}

	}
}
