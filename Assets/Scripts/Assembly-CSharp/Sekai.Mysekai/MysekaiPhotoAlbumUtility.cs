using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai.Mysekai
{
	public static class MysekaiPhotoAlbumUtility
	{
		public static readonly int MinPhotoAlbumPageCount = 1;

		public static readonly int PhotoCountToDisplayPerPage = 8;

		private static string PhotoImageCacheDirectoryPath => global::UnityEngine.Application.temporaryCachePath + "/mysekai_photo_album";

		public static bool TryShowPhotoAlbumScreen()
		{
			bool flag = global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MysekaiPhotoAlbum);
			if (!flag)
			{
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiPhotoAlbum);
			}
			return !flag;
		}

		public static global::Sekai.AssetBundleLoader LoadPhotoAlbumAssetBundle()
		{
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui/mysekai_photo_album");
			if (assetBundleLoader != null)
			{
				return assetBundleLoader;
			}
			throw new global::System.ArgumentNullException("AssetBundle:mysekai/ui/mysekai_photo_albumのロードに失敗しました。");
		}

		public static void ShowPhotoAlbumPreviewScreen(int photoSeq)
		{
			global::Sekai.ScreenLayerMysekaiPhotoAlbumPreview.BootArg bootArg = new global::Sekai.ScreenLayerMysekaiPhotoAlbumPreview.BootArg(photoSeq);
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiPhotoAlbumPreview, bootArg);
		}

		public static bool HasUserMysekaiPhoto()
		{
			return !global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiPhotos.IsNullOrEmpty();
		}

		public static int GetDefaultSelectedPhotoSeq()
		{
			global::Sekai.ApiData.UserMysekaiPhoto[] userMysekaiPhotos = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiPhotos;
			if (userMysekaiPhotos == null)
			{
				return 0;
			}
			global::Sekai.ApiData.UserMysekaiPhoto userMysekaiPhoto = userMysekaiPhotos.FirstOrDefault();
			if (userMysekaiPhoto == null)
			{
				return 0;
			}
			int seq = userMysekaiPhoto.seq;
			int? num = null;
			return new int?(seq).GetValueOrDefault();
		}

		public static global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.IEnumerable<global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData>> SortChunkedPhotoAlbumThumbnailViewDataList(global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.IEnumerable<global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData>> list, global::Sekai.SortOrderBy sort)
		{
			global::System.Collections.Generic.List<global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData> list2 = new global::System.Collections.Generic.List<global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData>();
			foreach (global::System.Collections.Generic.IEnumerable<global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData> item in list)
			{
				list2.AddRange(item);
			}
			return ((sort == global::Sekai.SortOrderBy.Asc) ? list2.OrderBy((global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData x) => x.PhotoSeq) : list2.OrderByDescending((global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData x) => x.PhotoSeq)).ToArray().Chunk(PhotoCountToDisplayPerPage);
		}

		public static global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.IEnumerable<global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData>> CreateChunkedPhotoAlbumThumbnailViewDataList(int chunkCount, global::Sekai.SortOrderBy sortOrder, global::System.Action<int> onSelected)
		{
			global::Sekai.ApiData.UserMysekaiPhoto[] userMysekaiPhotos = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiPhotos;
			if (!userMysekaiPhotos.IsNullOrEmpty())
			{
				try
				{
					if (sortOrder != global::Sekai.SortOrderBy.Asc)
					{
						return userMysekaiPhotos.Select((global::Sekai.ApiData.UserMysekaiPhoto x) => CreatePhotoAlbumThumbnailViewData(x, onSelected)).ToList().Chunk(chunkCount);
					}
					return (from x in userMysekaiPhotos
						select CreatePhotoAlbumThumbnailViewData(x, onSelected) into x
						orderby x.PhotoSeq descending
						select x).ToList().Chunk(chunkCount);
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
			}
			return (global::System.Collections.Generic.IEnumerable<global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData>[])global::System.Linq.Enumerable.Empty<global::System.Collections.Generic.IEnumerable<global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData>>();
		}

		private static global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData CreatePhotoAlbumThumbnailViewData(global::Sekai.ApiData.UserMysekaiPhoto userMysekaiPhoto, global::System.Action<int> onSelected)
		{
			if (userMysekaiPhoto != null)
			{
				int mysekaiPhotoDecorationId = userMysekaiPhoto.mysekaiPhotoDecorationId;
				global::Sekai.ApiData.MasterMysekaiPhotoDecoration masterMysekaiPhotoFilm = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiPhotoFilm(mysekaiPhotoDecorationId);
				string paramName;
				if (masterMysekaiPhotoFilm != null)
				{
					string assetbundleName = masterMysekaiPhotoFilm.assetbundleName;
					string mysekaiPhotoFramePreview = global::Sekai.AssetBundleNames.GetMysekaiPhotoFramePreview(assetbundleName);
					if (!mysekaiPhotoFramePreview.IsNullOrEmpty())
					{
						return new global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData(userMysekaiPhoto.seq, userMysekaiPhoto.imagePath, mysekaiPhotoFramePreview, assetbundleName, onSelected);
					}
					paramName = "photoFrameAssetBundleName is null or empty. assetBundleName: " + assetbundleName;
				}
				else
				{
					paramName = $"MasterMysekaiPhotoFilm is null. photoFilmId: {mysekaiPhotoDecorationId}";
				}
				throw new global::System.ArgumentNullException(paramName);
			}
			throw new global::System.ArgumentNullException("userMysekaiPhoto is null.");
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> GetCacheOrDownloadPhotoThumbnailTexture(string imagePath, int width, int height, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			global::UnityEngine.Texture2D texture2D = await GetCacheOrDownloadPhotoThumbnailTexture(imagePath, token);
			return (texture2D == null) ? null : new global::Sekai.TextureScaler().Execute(texture2D, width, height);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> GetCacheOrDownloadPhotoThumbnailTexture(string imagePath, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			string filePath = PhotoImageCacheDirectoryPath + "/" + imagePath;
			string path = filePath;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
			string directoryName = global::System.IO.Path.GetDirectoryName(path);
			global::UnityEngine.Texture2D texture2D;
			if (!directoryName.IsNullOrEmpty())
			{
				if (!global::System.IO.Directory.Exists(directoryName))
				{
					global::System.IO.Directory.CreateDirectory(directoryName);
				}
				texture2D = await GetCachePhotoThumbnailTextureAsync(filePath, token);
				if (!(texture2D != null))
				{
					global::UnityEngine.Texture2D texture2D2 = await DownloadPhotoThumbnailTextureAsync(imagePath, token);
					if (texture2D2 == null)
					{
						global::CP.LogUtility.LogError("texture is null");
						texture2D = null;
					}
					else
					{
						texture2D = await CachePhotoThumbnailToStorageAsync(texture2D2, filePath, token);
					}
				}
			}
			else
			{
				texture2D = null;
			}
			return texture2D;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> GetCachePhotoThumbnailTextureAsync(string filePath, global::System.Threading.CancellationToken token)
		{
			global::UnityEngine.Texture2D result;
			if (global::System.IO.File.Exists(filePath))
			{
				using global::UnityEngine.Networking.UnityWebRequest request = global::UnityEngine.Networking.UnityWebRequestTexture.GetTexture("file://" + filePath);
				await request.SendWebRequest().WithCancellation(token);
				result = global::UnityEngine.Networking.DownloadHandlerTexture.GetContent(request);
			}
			else
			{
				result = null;
			}
			return result;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> DownloadPhotoThumbnailTextureAsync(string imagePath, global::System.Threading.CancellationToken token)
		{
			string text = BuildPhotoThumbnailAccessUrl(imagePath);
			global::UnityEngine.Texture2D result;
			if (!string.IsNullOrEmpty(text))
			{
				global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
				dictionary.Add("Cookie", global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.SignedCookieSignature);
				global::CP.UnityWebRequestClient client = new global::CP.UnityWebRequestClient();
				global::CP.UnityWebRequestClient unityWebRequestClient = client;
				try
				{
					unityWebRequestClient.SetUpRequest(text, "GET", null, new global::UnityEngine.Networking.DownloadHandlerTexture(), dictionary);
					client.SendRequest();
					await client.WaitForResponse().ToUniTask(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
					global::CP.UnityWebRequestClient unityWebRequestClient2 = client;
					global::CP.HttpResult resultInfo = unityWebRequestClient2.ResultInfo;
					if (resultInfo.HttpStatus == global::CP.HttpResult.Status.Success)
					{
						result = unityWebRequestClient2.ResponseTexture;
					}
					else
					{
						global::CP.LogUtility.LogError($"Download image failed because of [{resultInfo.StatusCode}]: {client.ResultInfo.ErrorMessage}");
						result = null;
					}
				}
				finally
				{
					((global::System.IDisposable)client)?.Dispose();
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		private static string BuildPhotoThumbnailAccessUrl(string imagePath)
		{
			string masterConfigToString = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToString("mysekai_photo_image_path_prefix");
			if (masterConfigToString.IsNullOrEmpty())
			{
				return null;
			}
			return global::System.IO.Path.Combine(global::Sekai.EnvironmentConfig.SekaiGameAPIDomain, masterConfigToString, imagePath);
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> CachePhotoThumbnailToStorageAsync(global::UnityEngine.Texture2D texture, string filePath, global::System.Threading.CancellationToken token)
		{
			global::UnityEngine.Texture2D saveBuffer = new global::UnityEngine.Texture2D(texture.width, texture.height);
			saveBuffer.SetPixels32(texture.GetPixels32());
			saveBuffer.Apply();
			await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.LastPostLateUpdate, token);
			await global::System.IO.File.WriteAllBytesAsync(filePath, saveBuffer.EncodeToPNG(), token);
			await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.LastPostLateUpdate);
			UnityEngine.Object.DestroyImmediate(texture);
			await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.LastPostLateUpdate, token);
			return saveBuffer;
		}
	}
}
