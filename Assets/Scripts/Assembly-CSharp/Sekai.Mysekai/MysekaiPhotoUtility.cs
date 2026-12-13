using System;
using CP;
using CP.Extensions;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public static class MysekaiPhotoUtility
	{
		public static global::Sekai.UIPartsPhotoThumbnail.ViewData CreatePhotoThumbnailViewData(int seq, string imagePath, int photoFilmId)
		{
			global::Sekai.ApiData.MasterMysekaiPhotoDecoration masterMysekaiPhotoFilm = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiPhotoFilm(photoFilmId);
			string paramName;
			if (masterMysekaiPhotoFilm != null)
			{
				string assetbundleName = masterMysekaiPhotoFilm.assetbundleName;
				string mysekaiPhotoFramePreview = global::Sekai.AssetBundleNames.GetMysekaiPhotoFramePreview(assetbundleName);
				if (!mysekaiPhotoFramePreview.IsNullOrEmpty())
				{
					return new global::Sekai.UIPartsPhotoThumbnail.ViewData(seq, imagePath, mysekaiPhotoFramePreview, assetbundleName);
				}
				paramName = "photoFrameAssetBundleName is null or empty. assetBundleName: " + assetbundleName;
			}
			else
			{
				paramName = $"MasterMysekaiPhotoFilm is null. photoFilmId: {photoFilmId}";
			}
			throw new global::System.ArgumentNullException(paramName);
		}
	}
}
