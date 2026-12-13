using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiPhotoAlbumView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private static readonly string FrameTitleTextureName = "txt_photo_board_line";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _frameTitleRawImage;

		[global::UnityEngine.SerializeField]
		private MysekaiPhotoAlbumPageView _photoAlbumPageView;

		[global::UnityEngine.SerializeField]
		private MysekaiPhotoAlbumFlipAnimation _photoAlbumFlipAnimation;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSortOrder _sortOrder;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _pageChangerCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsSelectCost _pageChanger;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _pageCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _prevPageButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _nextPageButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.EventSystemGestureListener _gestureLayer;

		private bool _showsPageChanger;

		private global::Sekai.AssetBundleLoader _assetBundleLoader;

		private global::System.Collections.Generic.IEnumerable<global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData>[] _chunkedPhotoAlbumThumbnailViewDataList;

		private int _currentPageIndex;

		private global::System.Action<int> _onSelectedPhoto;

		private int CurrentPage => _currentPageIndex + 1;

		private int TotalPageCount => _chunkedPhotoAlbumThumbnailViewDataList.Length;

		private bool HasMultiPage
		{
			get
			{
				int num = _chunkedPhotoAlbumThumbnailViewDataList.Length;
				return MysekaiPhotoAlbumUtility.MinPhotoAlbumPageCount < num;
			}
		}

		private bool IsValidPageIndex
		{
			get
			{
				int currentPageIndex = _currentPageIndex;
				if ((uint)currentPageIndex >> 31 << 31 == 0)
				{
					return currentPageIndex < _chunkedPhotoAlbumThumbnailViewDataList.Length;
				}
				return false;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(global::System.Action<int> onSelectedPhoto, global::System.Threading.CancellationToken ct)
		{
			_onSelectedPhoto = onSelectedPhoto;
			try
			{
				_chunkedPhotoAlbumThumbnailViewDataList = MysekaiPhotoAlbumUtility.CreateChunkedPhotoAlbumThumbnailViewDataList(sortOrder: _sortOrder.SortOrderBy, chunkCount: MysekaiPhotoAlbumUtility.PhotoCountToDisplayPerPage, onSelected: OnSelectedPhotoAlbumThumbnail).ToArray();
				_assetBundleLoader = MysekaiPhotoAlbumUtility.LoadPhotoAlbumAssetBundle();
				await SetupFrameTitleAsync(ct);
				await _photoAlbumPageView.SetupAsync(_assetBundleLoader, ct);
				_photoAlbumPageView.Show();
				await _photoAlbumFlipAnimation.SetupAsync(_assetBundleLoader, ct);
				global::Sekai.UIPartsSortOrder sortOrder = _sortOrder;
				sortOrder.Setup(sortOrder.SortOrderBy, OnSortOrderChanged);
				SetupPageButton();
				SetupPageChanger();
				Refresh();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				_photoAlbumPageView.Hide();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAnimationAsync(global::System.Threading.CancellationToken ct)
		{
			await _photoAlbumPageView.PlayAnimationAsync(ct);
		}

		public void RefreshSettingPhoto(int photoSeq)
		{
			foreach (global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData item in _chunkedPhotoAlbumThumbnailViewDataList.SelectMany((global::System.Collections.Generic.IEnumerable<global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData> x) => x))
			{
				item.SetSetting(item.PhotoSeq == photoSeq);
			}
			_photoAlbumPageView.RefreshSettingPhoto();
		}

		public void RefreshSelectedPhoto(int photoSeq)
		{
			foreach (global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData item in _chunkedPhotoAlbumThumbnailViewDataList.SelectMany((global::System.Collections.Generic.IEnumerable<global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData> x) => x))
			{
				item.SetSelected(item.PhotoSeq == photoSeq);
			}
			_photoAlbumPageView.RefreshSelectedPhoto();
		}

		public void OnSwitchPageChanger()
		{
			_showsPageChanger = (byte)(sbyte)((_showsPageChanger ? 1u : 0u) ^ 1u) != 0;
			RefreshShowsPageChanger();
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupFrameTitleAsync(global::System.Threading.CancellationToken ct)
		{
			global::Sekai.AssetBundleLoader assetBundleLoader = _assetBundleLoader;
			if (assetBundleLoader == null)
			{
				throw new global::System.ArgumentNullException("AssetBundleLoader is null.");
			}
			global::UnityEngine.Texture2D texture2D = await assetBundleLoader.LoadResourceAsync<global::UnityEngine.Texture2D>(FrameTitleTextureName, ct);
			if (!(texture2D == null))
			{
				_frameTitleRawImage.texture = texture2D;
				return;
			}
			throw new global::System.ArgumentNullException("Texture2D:" + FrameTitleTextureName + "のロードに失敗しました。");
		}

		private void OnFlick(global::Sekai.PointerGestureData gestureData)
		{
			int page;
			if (gestureData.IsFlickLeft)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_SWIPE");
				page = _currentPageIndex + 2;
			}
			else
			{
				if (!gestureData.IsFlickRight)
				{
					return;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_SWIPE");
				page = _currentPageIndex;
			}
			ChangePage(page);
		}

		private void OnPrevPage()
		{
			ChangePage(_currentPageIndex);
		}

		private void OnNextPage()
		{
			ChangePage(_currentPageIndex + 2);
		}

		private void ChangePage(int page)
		{
			int currentPageIndex = _currentPageIndex;
			if (currentPageIndex + 1 != page)
			{
				UpdateCurrentPageIndex(page + -1);
				Refresh();
				MysekaiPhotoAlbumFlipAnimation photoAlbumFlipAnimation = _photoAlbumFlipAnimation;
				((currentPageIndex + 1 >= page) ? photoAlbumFlipAnimation.PlayPrevAnimationAsync() : photoAlbumFlipAnimation.PlayNextAnimationAsync()).Forget();
			}
		}

		private void UpdateCurrentPageIndex(int index)
		{
			int num = _chunkedPhotoAlbumThumbnailViewDataList.Length;
			int currentPageIndex;
			if ((((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num < 0f) ? 0f : ((!((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num > (float)num)) ? ((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num) : ((float)num))) == float.PositiveInfinity)
			{
				currentPageIndex = int.MinValue;
			}
			else
			{
				float num2 = (((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num < 0f) ? 0f : ((!((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num > (float)num)) ? ((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num) : ((float)num)));
				currentPageIndex = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			_currentPageIndex = currentPageIndex;
		}

		private void OnSortOrderChanged(global::Sekai.SortOrderBy sortOrder)
		{
			Refresh();
		}

		private void Refresh()
		{
			RefreshPhotoAlbumView();
			RefreshPageChangeButton();
			RefreshPageChanger();
		}

		private void RefreshPhotoAlbumView()
		{
			_photoAlbumPageView.Refresh(GetCurrentPagePhotoAlbumThumbnailViewDataList());
		}

		private global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData[] GetCurrentPagePhotoAlbumThumbnailViewDataList()
		{
			int currentPageIndex = _currentPageIndex;
			if ((uint)currentPageIndex >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.IEnumerable<global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData>[] chunkedPhotoAlbumThumbnailViewDataList = _chunkedPhotoAlbumThumbnailViewDataList;
				if (currentPageIndex >= chunkedPhotoAlbumThumbnailViewDataList.Length)
				{
					return global::System.Array.Empty<global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData>();
				}
				_chunkedPhotoAlbumThumbnailViewDataList = MysekaiPhotoAlbumUtility.SortChunkedPhotoAlbumThumbnailViewDataList(chunkedPhotoAlbumThumbnailViewDataList, _sortOrder.SortOrderBy).ToArray();
				return _chunkedPhotoAlbumThumbnailViewDataList[_currentPageIndex].ToArray();
			}
			return global::System.Array.Empty<global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData>();
		}

		private void OnSelectedPhotoAlbumThumbnail(int photoSeq)
		{
			_onSelectedPhoto?.Invoke(photoSeq);
		}

		private void SetupPageButton()
		{
			_gestureLayer.OnFlick.RemoveAllListeners();
			_gestureLayer.OnFlick.AddListener(OnFlick);
			_prevPageButton.RemoveAllAndAddListener(OnPrevPage);
			_nextPageButton.RemoveAllAndAddListener(OnNextPage);
			RefreshPageChangeButton();
		}

		private void RefreshPageChangeButton()
		{
			_gestureLayer.gameObject.SetActive(HasMultiPage);
			global::Sekai.UI.CustomButton prevPageButton = _prevPageButton;
			int currentPageIndex = _currentPageIndex;
			prevPageButton.SetActive(MysekaiPhotoAlbumUtility.MinPhotoAlbumPageCount < currentPageIndex + 1);
			global::System.Collections.Generic.IEnumerable<global::Sekai.UIPartsPhotoAlbumThumbnail.ViewData>[] chunkedPhotoAlbumThumbnailViewDataList = _chunkedPhotoAlbumThumbnailViewDataList;
			_nextPageButton.SetActive(_currentPageIndex + 1 < chunkedPhotoAlbumThumbnailViewDataList.Length);
		}

		private void RefreshShowsPageChanger()
		{
			if (_showsPageChanger)
			{
				ShowPageChanger();
			}
			else
			{
				HidePageChanger();
			}
		}

		public void ShowPageChanger()
		{
			_pageChangerCanvasGroup.alpha = 1f;
			_pageChangerCanvasGroup.interactable = true;
			_pageChangerCanvasGroup.blocksRaycasts = true;
		}

		public void HidePageChanger()
		{
			_pageChangerCanvasGroup.alpha = 0f;
			_pageChangerCanvasGroup.interactable = false;
			_pageChangerCanvasGroup.blocksRaycasts = false;
		}

		private void SetupPageChanger()
		{
			int currentPageIndex = _currentPageIndex;
			global::Sekai.UI.UIPartsSelectCost.ViewData data = new global::Sekai.UI.UIPartsSelectCost.ViewData(maxNum: _chunkedPhotoAlbumThumbnailViewDataList.Length, selectedNum: currentPageIndex + 1, minNum: MysekaiPhotoAlbumUtility.MinPhotoAlbumPageCount, onChangeSelectedItem: ChangePage);
			_pageChanger.Setup(data);
			RefreshPageChanger();
		}

		private void RefreshPageChanger()
		{
			_pageChanger.Refresh(_currentPageIndex + 1);
			global::Sekai.UI.CustomTextMesh pageCountText = _pageCountText;
			object[] array = new object[2]
			{
				_currentPageIndex + 1,
				null
			};
			object obj = _chunkedPhotoAlbumThumbnailViewDataList.Length;
			if (obj != null)
			{
				array[1] = obj;
				pageCountText.SetWordingText("FORMAT_MYSEKAI_PHOTO_ALBUM_PAGE_COUNT", array);
			}
			else
			{
				array[1] = obj;
				pageCountText.SetWordingText("FORMAT_MYSEKAI_PHOTO_ALBUM_PAGE_COUNT", array);
			}
		}

		public void Dispose()
		{
			_onSelectedPhoto = null;
			if (_photoAlbumPageView is null)
			{
				throw new global::System.NullReferenceException();
			}
			DisposeAssetBundle();
		}

		private void DisposeAssetBundle()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("mysekai/ui/mysekai_photo_album");
		}
	}
}
