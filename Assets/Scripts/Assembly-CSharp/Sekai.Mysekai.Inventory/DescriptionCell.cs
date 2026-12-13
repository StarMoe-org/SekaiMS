using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.Inventory
{
	public class DescriptionCell : global::Sekai.UI.PageChangerCell
	{
		public class SlideData
		{
			public bool IsDescription;

			public string Description;

			public global::Sekai.UI.UIPartsHashTagViewModel[] HashTagViewModels;

			public global::System.Collections.Generic.List<int> MysekaiSiteIds;

			public string ResourceType;

			public int ResourceId;
		}

		[global::UnityEngine.SerializeField]
		private HashTagListView _hashTagListView;

		[global::UnityEngine.SerializeField]
		private DescriptionTextView _descriptionTextView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.SiteNameGroupView _siteNameGroupView;

		public void Setup(SlideData data)
		{
			global::UnityEngine.GameObject gameObject;
			bool active;
			if (data.IsDescription)
			{
				_descriptionTextView.Setup(data.Description);
				_descriptionTextView.gameObject.SetActive(value: true);
				_hashTagListView.gameObject.SetActive(value: false);
				gameObject = _siteNameGroupView.gameObject;
				active = false;
			}
			else
			{
				global::System.Collections.Generic.List<int> mysekaiSiteIds = data.MysekaiSiteIds;
				if (mysekaiSiteIds != null)
				{
					_siteNameGroupView.Setup(data.ResourceId, data.ResourceType, mysekaiSiteIds, OnChangeSite);
					_descriptionTextView.gameObject.SetActive(value: false);
					_hashTagListView.gameObject.SetActive(value: false);
					gameObject = _siteNameGroupView.gameObject;
					active = true;
				}
				else
				{
					_hashTagListView.Setup(data.HashTagViewModels).Forget();
					_descriptionTextView.gameObject.SetActive(value: false);
					_hashTagListView.gameObject.SetActive(value: true);
					gameObject = _siteNameGroupView.gameObject;
					active = false;
				}
			}
			gameObject.SetActive(active);
			base.gameObject.SetActive(value: true);
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnChangeSite()
		{
			bool isWait = true;
			global::Sekai.ScreenManager.Instance.CloseDialogs();
			global::Sekai.ScreenManager.Instance.HideBackground((global::Sekai.CrossFader.FinishedStatus _) =>
			{
				isWait = false;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !isWait);
		}
	}
}
