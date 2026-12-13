using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using CP;
using Sekai.Avatar;
using UnityEngine;

namespace Sekai
{
	public class UIParts3DAvatarViewer : UIParts3DViewerBase
	{
		private const string RENDER_STUIDO_PREFAB_PATH = "Live/Prefabs/AvatarModelRenderStudio";

		private global::Sekai.Avatar.AvatarData buildData;

		private global::System.Collections.Generic.List<global::Sekai.Avatar.AvatarData> reserveModelBuildDatas;

		public global::System.Action<global::Sekai.AudienceRenderStudio> OnChangeModel;

		private bool finishModelCreation;

		private global::System.Threading.CancellationTokenSource modelTaskCancellationTokenSource;

		private int _avatarModelLayer;

		protected override bool InitializeStudio()
		{
			buildData = null;
			global::UnityEngine.GameObject gameObject = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Live/Prefabs/AvatarModelRenderStudio");
			if (!(gameObject == null))
			{
				studio = global::CP.GameObjectUtility.Instantiate<AudienceRenderStudio>(gameObject, null, "ModelRenderStudio");
				if (studio == null)
				{
					global::CP.LogUtility.LogError("ModelRenderStudio Instantiate Error");
					return false;
				}
				ModelRenderStudioBase modelRenderStudioBase = studio;
				finishModelCreation = false;
				modelRenderStudioBase.Initialize(CameraSettingData);
				_avatarModelLayer = global::UnityEngine.LayerMask.NameToLayer("Default");
				modelTaskCancellationTokenSource = new global::System.Threading.CancellationTokenSource();
				return true;
			}
			global::CP.LogUtility.LogError("{0} が見つかりませんLive/Prefabs/AvatarModelRenderStudio");
			return false;
		}

		public void SetAvatarModelLayer(int layer)
		{
			_avatarModelLayer = layer;
		}

		public void SetupCurrentAvatar(int avatarCostumeId, int avatarAccessoryId, int avatarSkinColorId, int avatarCoordinateId, int penlightId)
		{
			SetupCurrentAvatar(new global::Sekai.Avatar.AvatarData(avatarCostumeId, avatarAccessoryId, avatarSkinColorId, avatarCoordinateId, penlightId));
		}

		public void SetupCurrentAvatar(UserAvatar userAvatar, int penlightId)
		{
			SetupCurrentAvatar(new global::Sekai.Avatar.AvatarData(userAvatar, penlightId));
		}

		private void SetupCurrentAvatar(global::Sekai.Avatar.AvatarData data)
		{
			global::Sekai.Avatar.AvatarData avatarData = buildData;
			if (avatarData == null || !avatarData.CheckSameData(data))
			{
				buildData = data;
				if (reserveModelBuildDatas == null)
				{
					reserveModelBuildDatas = new global::System.Collections.Generic.List<global::Sekai.Avatar.AvatarData>();
				}
				Status status = base.status;
				if (status != Status.Loading && status != Status.Downloading)
				{
					StartDownload();
				}
				else if (!reserveModelBuildDatas.Contains(buildData))
				{
					reserveModelBuildDatas.Add(buildData);
				}
			}
		}

		protected override void OnSuccessDownload(AssetManager.BundleElement element)
		{
			global::System.Collections.Generic.List<global::Sekai.Avatar.AvatarData> list = reserveModelBuildDatas;
			if (list.Count >= 1)
			{
				buildData = list[0];
				reserveModelBuildDatas.RemoveAt(0);
				StartDownload();
				return;
			}
			status = Status.Loading;
			bool flag = finishModelCreation;
			bool flag2 = studio != null;
			if (flag)
			{
				if (flag2)
				{
					(studio as AudienceRenderStudio).ChangeModel(buildData, _avatarModelLayer, OnChangeModelFinished, modelTaskCancellationTokenSource.Token);
				}
			}
			else if (flag2)
			{
				(studio as AudienceRenderStudio).CreateModel(buildData, _avatarModelLayer, OnChangeModelFinished, modelTaskCancellationTokenSource.Token);
				finishModelCreation = true;
			}
		}

		protected override void OnFailureDownload(AssetManager.BundleElement element)
		{
			global::System.Collections.Generic.List<global::Sekai.Avatar.AvatarData> list = reserveModelBuildDatas;
			if (list.Count >= 1)
			{
				buildData = list[0];
				reserveModelBuildDatas.RemoveAt(0);
			}
			StartDownload();
		}

		protected override global::System.Collections.Generic.List<string> GetDownloadBundles()
		{
			return buildData.GetAssetBundleNames();
		}

		public void ChangeAccessory(MasterAvatarAccessory accessory)
		{
			global::Sekai.Avatar.AvatarData avatarData = buildData;
			MasterAvatarAccessory masterAvatarAccessory = avatarData.MasterAvatarAccessory;
			if (accessory != null)
			{
				if (masterAvatarAccessory != null)
				{
					if (masterAvatarAccessory.id == accessory.id)
					{
						return;
					}
					avatarData.MasterAvatarAccessory = accessory;
				}
				else
				{
					avatarData.MasterAvatarAccessory = accessory;
				}
			}
			else
			{
				if (masterAvatarAccessory == null)
				{
					return;
				}
				avatarData.MasterAvatarAccessory = null;
			}
			CheckLoading();
		}

		public void ChangeConstume(MasterAvatarCostume costume)
		{
			global::Sekai.Avatar.AvatarData avatarData = buildData;
			MasterAvatarCostume masterAvatarCostume = avatarData.MasterAvatarCostume;
			if (costume != null)
			{
				if (masterAvatarCostume != null)
				{
					if (masterAvatarCostume.id == costume.id)
					{
						return;
					}
					avatarData.MasterAvatarCostume = costume;
				}
				else
				{
					avatarData.MasterAvatarCostume = costume;
				}
			}
			else
			{
				if (masterAvatarCostume == null)
				{
					return;
				}
				avatarData.MasterAvatarCostume = null;
			}
			CheckLoading();
		}

		public void ChangeCoordinate(MasterAvatarCoordinate coordinate)
		{
			global::Sekai.Avatar.AvatarData avatarData = buildData;
			MasterAvatarCoordinate masterAvatarCoordinate = avatarData.MasterAvatarCoordinate;
			if (coordinate != null)
			{
				if (masterAvatarCoordinate != null)
				{
					if (masterAvatarCoordinate.id == coordinate.id)
					{
						return;
					}
					avatarData.MasterAvatarCoordinate = coordinate;
				}
				else
				{
					avatarData.MasterAvatarCoordinate = coordinate;
				}
			}
			else
			{
				if (masterAvatarCoordinate == null)
				{
					return;
				}
				avatarData.MasterAvatarCoordinate = null;
			}
			CheckLoading();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CHANGE_COSTUME");
		}

		public void ChangeSkinColor(MasterAvatarSkinColor skinColor)
		{
			if (skinColor == null)
			{
				return;
			}
			global::Sekai.Avatar.AvatarData avatarData = buildData;
			MasterAvatarSkinColor masterAvatarSkinColor = avatarData.MasterAvatarSkinColor;
			if (masterAvatarSkinColor != null)
			{
				if (masterAvatarSkinColor.id != skinColor.id)
				{
					avatarData.MasterAvatarSkinColor = skinColor;
					CheckLoading();
				}
			}
			else
			{
				avatarData.MasterAvatarSkinColor = skinColor;
				CheckLoading();
			}
		}

		public void ChangePenlight(MasterPenlight penlight)
		{
			if (penlight == null)
			{
				return;
			}
			global::Sekai.Avatar.AvatarData avatarData = buildData;
			MasterPenlight masterPenlight = avatarData.MasterPenlight;
			if (masterPenlight != null)
			{
				if (masterPenlight.id != penlight.id)
				{
					avatarData.MasterPenlight = penlight;
					CheckLoading();
				}
			}
			else
			{
				avatarData.MasterPenlight = penlight;
				CheckLoading();
			}
		}

		private void CheckLoading()
		{
			Status status = base.status;
			if ((uint)(status + -5) >= 2u)
			{
				if (status == Status.Downloading || status == Status.Loading)
				{
					if (reserveModelBuildDatas.Contains(buildData))
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CHANGE_COSTUME");
						return;
					}
					reserveModelBuildDatas.Add(buildData);
				}
			}
			else
			{
				base.status = Status.Loading;
				StartDownload();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CHANGE_COSTUME");
		}

		private void OnChangeModelFinished()
		{
			global::System.Collections.Generic.List<global::Sekai.Avatar.AvatarData> list = reserveModelBuildDatas;
			if (list.Count >= 1)
			{
				buildData = list[0];
				reserveModelBuildDatas.RemoveAt(0);
				StartDownload();
				return;
			}
			loadingObj.SetActive(value: false);
			contentRoot.alpha = 1f;
			status = Status.Show;
			if (studio != null)
			{
				ModelRenderStudioBase modelRenderStudioBase = studio;
				global::CP.SystemUtility.SafeCallback(OnChangeModel, (modelRenderStudioBase is null) ? null : (modelRenderStudioBase as AudienceRenderStudio));
			}
		}

		public void PlayMotion(MasterAvatarMotion motion, float fadeTime = 0f, global::CP.PlayableAnimatorLoopType loopType = global::CP.PlayableAnimatorLoopType.FollowAnimationClip)
		{
			if (studio != null)
			{
				(studio as AudienceRenderStudio).PlayMotion(motion, fadeTime, loopType);
			}
		}

		public void PlayIdle()
		{
			if (studio != null)
			{
				(studio as AudienceRenderStudio).PlayIdle();
			}
		}

		public override global::System.Collections.IEnumerator Destroy()
		{
			modelTaskCancellationTokenSource?.Cancel();
			// SekaiMS: the decompiler wrote the base call as ((UIParts3DViewerBase)this).Destroy(), a virtual call back into
			// this override: closing the avatar screen recursed until the stack overflowed and the app quit.
			yield return base.Destroy();
		}
	}
}
