using System;
using System.Runtime.CompilerServices;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public abstract class MysekaiBGMSelectListCellBase<T> : global::UnityEngine.MonoBehaviour, global::System.IDisposable where T : IMysekaiBGMSelectListCellData
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh _titleText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _jacketThumbnailImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _playingObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _selectedObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectedButton;

		protected T _cellData;

		private global::Sekai.LruAssetCacheHandle<global::UnityEngine.Object> _jacketCacheHandle;

		public virtual void Setup(T cellData)
		{
			//IL_00b7: Expected Obj, but got VT
			_cellData = cellData;
			SetupTitleText();
			SetupJacket();
			_playingObject.SetActive(cellData.CommonData.ShowsInSetting);
			_selectedObject.SetActive(cellData.CommonData.IsSelected);
			_selectedButton.enabled = true;
			global::Sekai.UI.CustomButton selectedButton = _selectedButton;
			T val = cellData;
			selectedButton.RemoveAllAndAddListener(((IMysekaiBGMSelectListCellData)val).InvokeOnSelected);
		}

		protected abstract void SetupTitleText();

		private void SetupJacket()
		{
			if (((T)_cellData).CommonData.ShouldShowJacket)
			{
				MysekaiBGMSelectListCellCommonData commonData = ((T)_cellData).CommonData;
				T cellData = _cellData;
				global::Sekai.MysekaiMusicTrackType musicTrackType = commonData.MusicTrackType;
				MysekaiBGMSelectListCellCommonData commonData2 = cellData.CommonData;
				T cellData2 = _cellData;
				LoadJacket(musicTrackType, commonData2.ThumbnailAssetBundleName, cellData2.CommonData.ThumbnailFileName).Forget();
			}
			else
			{
				_jacketThumbnailImage.texture = null;
				_jacketThumbnailImage.enabled = false;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoadJacket(global::Sekai.MysekaiMusicTrackType musicTrackType, string assetBundleName, string fileName)
		{
			switch (musicTrackType)
			{
			case global::Sekai.MysekaiMusicTrackType.music:
				await LoadMusicJacket(assetBundleName, fileName);
				break;
			case global::Sekai.MysekaiMusicTrackType.music_sound_track:
				await LoadMusicSoundTrackJacket(assetBundleName, fileName);
				break;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoadMusicJacket(string assetBundleName, string fileName)
		{
			_jacketThumbnailImage.texture = null;
			_jacketThumbnailImage.enabled = false;
			_jacketCacheHandle.Dispose();
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
			_jacketCacheHandle = global::Sekai.LruAssetCache.MusicJacket.GetHandle((assetBundleName, fileName));
			global::Sekai.LruAssetCacheHandle<global::UnityEngine.Object>.Result result = await _jacketCacheHandle.GetResultAsync();
			if (!result.isError)
			{
				UnityEngine.Object loadedObjectWhenSucceeded = result.loadedObjectWhenSucceeded;
				_jacketThumbnailImage.enabled = true;
				_jacketThumbnailImage.texture = ((loadedObjectWhenSucceeded is null) ? null : (loadedObjectWhenSucceeded as global::UnityEngine.Texture2D));
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoadMusicSoundTrackJacket(string assetBundleName, string fileName)
		{
			_jacketThumbnailImage.texture = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.Texture2D>(assetBundleName, fileName);
			_jacketThumbnailImage.enabled = true;
		}

		public virtual void SetupEmpty()
		{
			_jacketThumbnailImage.texture = null;
			_jacketThumbnailImage.enabled = false;
			_playingObject.SetActive(value: false);
			_selectedObject.SetActive(value: false);
			_selectedButton.enabled = false;
		}

		private void OnDisable()
		{
			Dispose();
		}

		private void OnDestroy()
		{
			Dispose();
		}

		public void Dispose()
		{
			_jacketCacheHandle.Dispose();
		}
	}
}
