using System;
using System.Collections.Generic;
using CP;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai.UI
{
	public class FixtureSelectCell : ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.UIPartsFixtureThumbnail thumbnail;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selected;

		[global::UnityEngine.SerializeField]
		private UIPartsIconInfoView _inPlacedLabel;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _missionLabel;

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiEventAction> eventDispatcherActions { get; } = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiEventAction>();

		public global::System.Action OnClick { get; private set; }

		public int FixtureId => thumbnail.MasterFixture.id;

		public int Index { get; private set; }

		public void Setup(int index, global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData, global::System.Action onClick, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			OnClick = onClick;
			Index = index;
			thumbnail.Setup(fixtureThumbnailData, onClick, onSuccess, onError);
			global::Sekai.Mysekai.UIPartsFixtureThumbnail uIPartsFixtureThumbnail = thumbnail;
			global::Sekai.Mysekai.UIPartsFixtureThumbnail uIPartsFixtureThumbnail2;
			float a;
			float b;
			float g;
			float r;
			if (fixtureThumbnailData.quantity > 0)
			{
				uIPartsFixtureThumbnail.Enabled = true;
				uIPartsFixtureThumbnail2 = thumbnail;
				a = global::Sekai.ColorUtility.FONT_COLOR_BLACK.a;
				b = global::Sekai.ColorUtility.FONT_COLOR_BLACK.b;
				g = global::Sekai.ColorUtility.FONT_COLOR_BLACK.g;
				r = global::Sekai.ColorUtility.FONT_COLOR_BLACK.r;
			}
			else
			{
				uIPartsFixtureThumbnail.Enabled = false;
				uIPartsFixtureThumbnail2 = thumbnail;
				a = global::Sekai.ColorUtility.FONT_COLOR_PINK2.a;
				b = global::Sekai.ColorUtility.FONT_COLOR_PINK2.b;
				g = global::Sekai.ColorUtility.FONT_COLOR_PINK2.g;
				r = global::Sekai.ColorUtility.FONT_COLOR_PINK2.r;
			}
			uIPartsFixtureThumbnail2.SetInnerTextColor(new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			});
			UIPartsIconInfoView inPlacedLabel = _inPlacedLabel;
			if (fixtureThumbnailData.ShowsInPlacedLabel)
			{
				inPlacedLabel.Show();
			}
			else
			{
				inPlacedLabel.Hide();
			}
			_missionLabel.SetActive(fixtureThumbnailData.IsMission);
		}

		public void SetupHideInerText(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData, global::System.Action onClick, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			OnClick = onClick;
			thumbnail.Setup(fixtureThumbnailData, onClick, onSuccess, onError);
			thumbnail.Enabled = true;
			thumbnail.VisibleInnerText = false;
			UIPartsIconInfoView inPlacedLabel = _inPlacedLabel;
			if (fixtureThumbnailData.ShowsInPlacedLabel)
			{
				inPlacedLabel.Show();
			}
			else
			{
				inPlacedLabel.Hide();
			}
			_missionLabel.SetActive(fixtureThumbnailData.IsMission);
		}

		public void SetSelected(bool isSelected)
		{
			selected.SetActive(isSelected);
		}

		public void SetSelected(int fixtureId, int textureId)
		{
			selected.SetActive(FixtureId == fixtureId && thumbnail.TextureId == textureId);
		}

		public void RemoveAllAndSetupEventDispatcher(global::Sekai.Mysekai.MysekaiEventAction action)
		{
			RemoveAllEventDispatcher();
			SetupEventDispatcher(action);
		}

		public void SetupEventDispatcher(global::Sekai.Mysekai.MysekaiEventAction action)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(action);
			eventDispatcherActions.Add(action);
		}

		public void RemoveAllEventDispatcher()
		{
			foreach (global::Sekai.Mysekai.MysekaiEventAction item in eventDispatcherActions)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(item);
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiEventAction> list = eventDispatcherActions;
			int count = list.Count;
			list.Clear();
		}

		private void OnDestroy()
		{
			RemoveAllEventDispatcher();
			OnClick = null;
		}
	}
}
