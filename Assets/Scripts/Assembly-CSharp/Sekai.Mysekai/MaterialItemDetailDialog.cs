using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MaterialItemDetailDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsIcon _icon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _descriptionText;

		[global::UnityEngine.SerializeField]
		private SiteNameGroupView _getPlaceList;

		private bool _isWaitingForSiteChangeDialogClose;

		public void Setup(global::Sekai.UserResource resource, string description, global::System.Collections.Generic.List<int> mysekaiSiteIds)
		{
			_icon.Setup(resource, global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource), global::Sekai.UIPartsIcon.IconSetting.ItemDetail);
			_descriptionText.SetText(description);
			_getPlaceList.Setup(resource.resourceId, resource.resourceType, mysekaiSiteIds, OnChangeSite);
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnChangeSite()
		{
			_isWaitingForSiteChangeDialogClose = true;
			Close();
			global::Sekai.ScreenManager.Instance.CloseDialogs();
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !_isWaitingForSiteChangeDialogClose);
			_isWaitingForSiteChangeDialogClose = true;
			global::Sekai.ScreenManager.Instance.HideBackground((global::Sekai.CrossFader.FinishedStatus _) =>
			{
				_isWaitingForSiteChangeDialogClose = false;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !_isWaitingForSiteChangeDialogClose);
		}

		protected override void OnFinishCloseAnimationCallback()
		{
			base.OnFinishCloseAnimationCallback();
			_isWaitingForSiteChangeDialogClose = false;
		}
	}
}
