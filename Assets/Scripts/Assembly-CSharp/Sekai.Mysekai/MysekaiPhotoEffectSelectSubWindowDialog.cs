using System;
using System.Linq;
using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiPhotoEffectSelectSubWindowDialog : global::Sekai.SubWindowDialog, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller _photoEffectSelectScroller;

		private global::Sekai.UIPartsPhotoEffectThumbnail.ViewData[] _photoEffectThumbnailViewDataList;

		private int _selectedEffectId;

		private global::System.Action<int> _onSelectedEffect;

		public void Setup(int selectedEffectId, global::System.Action<int> onSelectedEffect)
		{
			_selectedEffectId = selectedEffectId;
			_onSelectedEffect = onSelectedEffect;
			try
			{
				SetupData();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				Close();
				return;
			}
			SetupScroller();
			RefreshScroller();
		}

		private void SetupData()
		{
			_photoEffectThumbnailViewDataList = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiPhotoEffectAll.Select(CreateThumbnailViewData).ToArray();
		}

		private global::Sekai.UIPartsPhotoEffectThumbnail.ViewData CreateThumbnailViewData(global::Sekai.ApiData.MasterMysekaiPhotoEffect masterMysekaiPhotoEffect)
		{
			if (masterMysekaiPhotoEffect != null)
			{
				int id = masterMysekaiPhotoEffect.id;
				return new global::Sekai.UIPartsPhotoEffectThumbnail.ViewData(id, id == _selectedEffectId, OnSelectedThumbnail);
			}
			throw new global::System.ArgumentNullException("masterMysekaiPhotoEffect is null");
		}

		private void OnSelectedThumbnail(int photoEffectId)
		{
			global::System.Action<int> onSelectedEffect = _onSelectedEffect;
			_selectedEffectId = photoEffectId;
			onSelectedEffect?.Invoke(photoEffectId);
			global::Sekai.UIPartsPhotoEffectThumbnail.ViewData[] photoEffectThumbnailViewDataList = _photoEffectThumbnailViewDataList;
			if (photoEffectThumbnailViewDataList.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.UIPartsPhotoEffectThumbnail.ViewData viewData = photoEffectThumbnailViewDataList[(nint)num];
					viewData.UpdateSelected(viewData.PhotoEffectId == _selectedEffectId);
					if (num2 + 1 >= photoEffectThumbnailViewDataList.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				RefreshScroller();
			}
			else
			{
				RefreshScroller();
			}
		}

		private void SetupScroller()
		{
			_photoEffectSelectScroller.onUpdateItem.RemoveAllListeners();
			_photoEffectSelectScroller.onUpdateItem.AddListener(OnUpdateItem);
		}

		private void RefreshScroller()
		{
			global::Sekai.UIPartsPhotoEffectThumbnail.ViewData[] photoEffectThumbnailViewDataList = _photoEffectThumbnailViewDataList;
			_photoEffectSelectScroller.Refresh(photoEffectThumbnailViewDataList.Length, resetContentPosition: false);
		}

		private void OnUpdateItem(int dataIndex, int itemIndex, global::UnityEngine.GameObject instance)
		{
			global::Sekai.UIPartsPhotoEffectThumbnail component = instance.GetComponent<global::Sekai.UIPartsPhotoEffectThumbnail>();
			if (component != null)
			{
				global::Sekai.UIPartsPhotoEffectThumbnail.ViewData[] photoEffectThumbnailViewDataList = _photoEffectThumbnailViewDataList;
				int num = photoEffectThumbnailViewDataList.Length;
				component.Setup(photoEffectThumbnailViewDataList[dataIndex]);
			}
		}

		public override void Close()
		{
			_onSelectedEffect = null;
			base.Close();
		}

		public void Dispose()
		{
			_onSelectedEffect = null;
		}
	}
}
