using System;
using System.Linq;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Service;
using Sekai.Mysekai.Site;
using Sekai.Service;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class MysekaiPhotoShotUtility
	{
		public static readonly global::UnityEngine.Vector2 PhotoShotRectSize = new global::UnityEngine.Vector2
		{
			x = 1032f,
			y = 834f
		};

		public static readonly int MinPhotoSeq = 1;

		public static readonly float MinDepthOfFieldIntensity = 0f;

		public static readonly float MaxDepthOfFieldIntensity = 1f;

		public static readonly float CameraNearClipPlane = 0.01f;

		public static bool IsAllowedToPhotoShot()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiPhotoDecorations.IsNullOrEmpty())
			{
				return false;
			}
			return GetMysekaiPhotoFilmCount() > 0;
		}

		public static bool IsAllowedToPhotoShotInCurrentSite()
		{
			return (uint)global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType < 4u;
		}

		public static global::Sekai.ApiData.UserMysekaiPhotoDecoration[] GetMysekaiPhotoDecorationsInPossession()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiPhotoDecorations?.OrderBy((global::Sekai.ApiData.UserMysekaiPhotoDecoration x) => x.mysekaiPhotoDecorationId).ToArray();
		}

		public static int GetMysekaiPhotoFilmCount()
		{
			MysekaiItemModel filmModel = new MysekaiItemModel(global::Sekai.MysekaiItemType.mysekai_photo_film);
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiItems.FirstOrDefault((global::Sekai.ApiData.UserMysekaiItem x) =>
			{
				MysekaiItemModel mysekaiItemModel = filmModel;
				return x.mysekaiItemId == mysekaiItemModel.MysekaiItemId;
			})?.quantity ?? 0;
		}

		public static void ShowMysekaiPhotoFilmEmptyDialog()
		{
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("MSG_MYSEKAI_NOT_ENOUGH_PHOTO_FILM"));
		}

		public static global::Sekai.UIPartsPhotoFrameThumbnail.ViewData[] CreatePhotoFrameThumbnailViewDataList(global::Sekai.ApiData.UserMysekaiPhotoDecoration[] userMysekaiPhotoDecorations, int selectedPhotoFrameId, global::System.Action<int> onSelected)
		{
			if (!userMysekaiPhotoDecorations.IsNullOrEmpty())
			{
				return userMysekaiPhotoDecorations.Select((global::Sekai.ApiData.UserMysekaiPhotoDecoration x) => CreatePhotoFrameThumbnailViewData(x, selectedPhotoFrameId, onSelected)).ToArray();
			}
			throw new global::System.ArgumentNullException("userMysekaiPhotoFilms is null or empty.");
		}

		public static global::Sekai.UIPartsPhotoFrameThumbnail.ViewData CreatePhotoFrameThumbnailViewData(global::Sekai.ApiData.UserMysekaiPhotoDecoration userMysekaiPhotoDecorations, int selectedPhotoFrameId, global::System.Action<int> onSelected)
		{
			string paramName;
			if (userMysekaiPhotoDecorations != null)
			{
				global::Sekai.ApiData.MasterMysekaiPhotoDecoration masterMysekaiPhotoFilm = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiPhotoFilm(userMysekaiPhotoDecorations.mysekaiPhotoDecorationId);
				if (masterMysekaiPhotoFilm != null)
				{
					string mysekaiPhotoFrameThumbnail = global::Sekai.AssetBundleNames.GetMysekaiPhotoFrameThumbnail(masterMysekaiPhotoFilm.assetbundleName);
					if (!mysekaiPhotoFrameThumbnail.IsNullOrEmpty())
					{
						int id = masterMysekaiPhotoFilm.id;
						return new global::Sekai.UIPartsPhotoFrameThumbnail.ViewData(id, mysekaiPhotoFrameThumbnail, masterMysekaiPhotoFilm.assetbundleName, 1, id == selectedPhotoFrameId, onSelected);
					}
					paramName = "photoFrameAssetBundleName is null or empty.";
				}
				else
				{
					paramName = "masterMysekaiPhotoFilm is null.";
				}
			}
			else
			{
				paramName = "userMysekaiPhotoFilm is null.";
			}
			throw new global::System.ArgumentNullException(paramName);
		}

		public static string EncodePhotoTexture(global::UnityEngine.Texture2D texture)
		{
			return global::CP.Base64Utility.Encode(texture.EncodeToJPG());
		}

		public static global::UnityEngine.Texture2D DecodePhotoTexture(string base64RawData)
		{
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(1, 1);
			bool flag = texture2D.LoadImage(global::CP.Base64Utility.Decode(base64RawData));
			return texture2D;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> ExecuteMysekaiPhotoAPIAsync(int photoFilmId, string encodePhotoTexture)
		{
			bool result;
			try
			{
				await new global::Sekai.Mysekai.Service.MysekaiPhotoAPIService().ExecuteAsync(photoFilmId, GetPhotoAPIRequestSeq(), encodePhotoTexture);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::CP.LogUtility.LogException(ex);
					result = false;
					return result;
				}
				throw ex;
			}
			result = true;
			return result;
		}

		public static int GetPhotoAPIRequestSeq()
		{
			global::Sekai.ApiData.UserMysekaiPhoto[] userMysekaiPhotos = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiPhotos;
			if (userMysekaiPhotos.IsNullOrEmpty())
			{
				return MinPhotoSeq;
			}
			return global::System.Math.Max(MinPhotoSeq, userMysekaiPhotos.Max((global::Sekai.ApiData.UserMysekaiPhoto x) => x.seq) + 1);
		}

		public static void ResetCameraCapture()
		{
			ResetCameraCaptureFilter();
			ResetCameraCaptureDof();
		}

		public static void ResetCameraCaptureFilter()
		{
			global::Sekai.ApiData.MasterMysekaiPhotoEffect masterMysekaiPhotoEffect = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiPhotoEffectAll.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiPhotoEffect x) => x.PhotoEffectType == global::Sekai.MysekaiPhotoEffectType.none);
			if (masterMysekaiPhotoEffect != null)
			{
				PublishSetCameraCaptureFilter(masterMysekaiPhotoEffect.id);
			}
		}

		public static void PublishSetCameraCaptureFilter(int photoEffectId)
		{
			try
			{
				SetCameraCaptureFilterEventData eventData = new SetCameraCaptureFilterEventData(photoEffectId);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.SetCameraCaptureFilter, eventData);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public static void ResetCameraCaptureDof()
		{
			PublishSetCameraCaptureDof(MinDepthOfFieldIntensity);
		}

		public static void PublishSetCameraCaptureDof(float value)
		{
			SetCameraCaptureDepthOfFieldEventData eventData = new SetCameraCaptureDepthOfFieldEventData(value);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.SetCameraCaptureDepthOfField, eventData);
		}

		private static void ToConvert()
		{
			MysekaiConvertUtility.MoveScreenLayerMysekaiConvert();
		}

		private static void ToCrystalShop()
		{
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CrystalShop);
		}

		private static void OnButtonClose()
		{
		}

		public static bool NeedsResetGameState()
		{
			if (global::Sekai.ScreenManager.Instance.GetPrevUIScreenType() == global::Sekai.MenuScreenType.MysekaiPhotoShot)
			{
				return global::Sekai.ScreenManager.Instance.GetNextUIScreenType() != global::Sekai.MenuScreenType.MysekaiPhotoAlbum;
			}
			return true;
		}

		public static void ResetGameStateIfNeeded()
		{
			if (NeedsResetGameState())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
			}
		}

		public static bool IsValidToTripodMode()
		{
			return MysekaiPhotoShotTripodModeModel.IsValidToChangeMode();
		}

		public static global::UnityEngine.Vector3 GetStartPosInTripodMode(FieldCamera fieldCamera)
		{
			return MysekaiPhotoShotTripodModeModel.GetStartPlayerPos(fieldCamera);
		}

		public static global::UnityEngine.Vector3 GetTargetPosInTripodMode(FieldCamera fieldCamera, global::UnityEngine.Vector3 startPos)
		{
			return MysekaiPhotoShotTripodModeModel.GetTargetPlayerPos(fieldCamera, startPos);
		}

		public static void ShowInvalidToTripodModeDialog()
		{
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("MSG_MYSEKAI_INVALID_TO_TRIPOD_MODE"));
		}

		public static global::Sekai.ApiData.UserMysekaiPhoto[] GetUserMysekaiPhoto()
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiPhotos;
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.MysekaiOtherPlayerRoomEntryModel.UserMysekaiPhotos;
		}
	}
}
