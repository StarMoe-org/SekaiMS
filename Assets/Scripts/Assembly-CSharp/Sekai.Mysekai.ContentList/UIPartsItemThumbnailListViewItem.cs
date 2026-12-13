using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public class UIPartsItemThumbnailListViewItem : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsItemThumbnail thumbnail;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selected;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiEventAction> _eventDispatcherActions = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiEventAction>();

		public global::System.Action OnClick { get; private set; }

		public int Index { get; private set; }

		public void Setup(int index, global::Sekai.UserResource userResource, global::System.Action<global::Sekai.UserResource> onClick, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			global::Sekai.UIPartsItemThumbnail uIPartsItemThumbnail = thumbnail;
			Index = index;
			uIPartsItemThumbnail.Setup(userResource, onSuccess, onError, onClick);
			OnClick = () =>
			{
				onClick(userResource);
			};
		}

		public void Setup(global::Sekai.Mysekai.MysekaiMusicRecordModel recordModel, global::System.Action<global::Sekai.UserResource> onClick, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			bool isMusicAssetVariant = recordModel.IsMusicAssetVariant;
			global::Sekai.UserResource userResource = new global::Sekai.UserResource();
			string resourceType;
			if (isMusicAssetVariant)
			{
				userResource.resourceId = recordModel.MusicAssetVariantId.Value;
				resourceType = "music_variant";
			}
			else
			{
				userResource.resourceId = recordModel.MusicId;
				resourceType = "music";
			}
			userResource.resourceType = resourceType;
			userResource.resourceLevel = 1;
			userResource.quantity = 1;
			global::Sekai.UserResource userResource2 = userResource;
			thumbnail.Setup(userResource2, onSuccess, onError, onClick);
			OnClick = () =>
			{
				onClick(userResource2);
			};
		}

		public void SetupCustomProfileCollectionResource(int index, global::Sekai.UserResource userResource, global::System.Action<global::Sekai.UserResource> onClick, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			Setup(index, userResource, onClick, onSuccess, onError);
			thumbnail.SetQuantity(userResource.quantity);
			thumbnail.VisibleInnerText = true;
		}

		public void SetSelected(bool isSelected)
		{
			selected.SetActive(isSelected);
		}

		public void SetClickSe(string seName)
		{
			thumbnail.SetSeName(seName);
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

		public void Unload()
		{
			thumbnail.Unload();
		}

		private void OnDestroy()
		{
			RemoveAllEventDispatcher();
			OnClick = null;
			thumbnail.Unload();
		}
	}
}
