using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai.ContentList
{
	public class UIPartsPhotoThumbnailListViewItem : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("thumbnail")]
		private global::Sekai.UIPartsPhotoThumbnail _thumbnail;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("selected")]
		private global::UnityEngine.GameObject _selected;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiEventAction> _eventDispatcherActions = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiEventAction>();

		public global::System.Action OnClick { get; private set; }

		public void Setup(global::Sekai.UIPartsPhotoThumbnail.ViewData viewData, global::System.Action<global::Sekai.UIPartsPhotoThumbnail.ViewData> onClick, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			_thumbnail.SetupAsync(viewData, onClick).Forget();
			OnClick = () =>
			{
				onClick(viewData);
			};
		}

		public void SetupPhoto(global::Sekai.ApiData.UserMysekaiPhoto userMysekaiPhoto, global::System.Action<global::Sekai.UIPartsPhotoThumbnail.ViewData> onClick, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			Setup(global::Sekai.Mysekai.MysekaiPhotoUtility.CreatePhotoThumbnailViewData(userMysekaiPhoto.seq, userMysekaiPhoto.imagePath, userMysekaiPhoto.mysekaiPhotoDecorationId), onClick, onSuccess, onError);
		}

		public void SetSelected(bool isSelected)
		{
			_selected.SetActive(isSelected);
		}

		public void SetClickSe(string seName)
		{
			_thumbnail.SetSeName(seName);
		}

		public void RemoveAllAndSetupEventDispatcher(global::Sekai.Mysekai.MysekaiEventAction action)
		{
			RemoveAllEventDispatcher();
			SetupEventDispatcher(action);
		}

		private void SetupEventDispatcher(global::Sekai.Mysekai.MysekaiEventAction action)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(action);
			_eventDispatcherActions.Add(action);
		}

		private void RemoveAllEventDispatcher()
		{
			foreach (global::Sekai.Mysekai.MysekaiEventAction eventDispatcherAction in _eventDispatcherActions)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(eventDispatcherAction);
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiEventAction> eventDispatcherActions = _eventDispatcherActions;
			int count = eventDispatcherActions.Count;
			eventDispatcherActions.Clear();
		}

		private void OnEnable()
		{
			_thumbnail.ReloadPhotoAsync().Forget();
		}

		private void OnDisable()
		{
			_thumbnail.ReleasePhotoTextureIfNeeded();
		}

		private void OnDestroy()
		{
			RemoveAllEventDispatcher();
			OnClick = null;
		}
	}
}
