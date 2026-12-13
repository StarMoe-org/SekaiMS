using System;
using Sekai.ApiData;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai.UI
{
	public class SiteEnvironmentSelectCell : ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail _thumbnail;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _selected;

		public void Setup(global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail.ThumbnailData thumbnailData, global::System.Action onClick, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			_thumbnail.Setup(thumbnailData, onClick, onSuccess, onError);
		}

		public void SetSelected(bool isSelected)
		{
			_selected.SetActive(isSelected);
		}

		public void SetSelected(int phenomenaId)
		{
			global::Sekai.Mysekai.UIPartsSiteEnvironmentThumbnail thumbnail = _thumbnail;
			global::UnityEngine.GameObject selected = _selected;
			int num;
			if (thumbnail is not null)
			{
				global::Sekai.ApiData.MasterMysekaiPhenomena masterPhenomena = thumbnail.MasterPhenomena;
				if (masterPhenomena == null)
				{
					num = 0;
				}
				else
				{
					int id = masterPhenomena.id;
					int? num2 = null;
					num = new int?(id).GetValueOrDefault();
				}
			}
			else
			{
				num = 0;
			}
			selected.SetActive(num == phenomenaId);
		}
	}
}
