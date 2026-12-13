using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class VirtualLiveSettingSkinColorPage : VirtualLiveSettingPageBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView listView;

		private global::System.Collections.Generic.List<global::Sekai.AvatarSkinColorCell.ViewData> datas = new global::System.Collections.Generic.List<global::Sekai.AvatarSkinColorCell.ViewData>();

		private AvatarSkinColorCell.ViewData currentData;

		public override void Show()
		{
			gameObject.SetActive(value: true);
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
			global::CP.SystemUtility.SafeCallback(action: OnShowed, param1: !currentData.IsSettingUp, param2: this);
		}

		public override void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public override void Setup()
		{
			InitializeData();
			InitializeList();
		}

		public override void InitializeData()
		{
			if (EnableChangedData)
			{
				CreateData();
			}
		}

		private void CreateData()
		{
			global::System.Collections.Generic.List<global::Sekai.AvatarSkinColorCell.ViewData> list = datas;
			int count = list.Count;
			list.Clear();
			UserAvatar avatar = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatar;
			UserAvatarSkinColor[] avatarSkinColors = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatarSkinColors;
			if (avatarSkinColors.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					AvatarSkinColorCell.ViewData viewData = new AvatarSkinColorCell.ViewData(avatarSkinColors[(nint)num]);
					bool hasValue = ((int?)avatar.avatarSkinColorId).HasValue;
					int valueOrDefault = ((int?)avatar.avatarSkinColorId).GetValueOrDefault();
					int avatarSkinColorId = viewData.AvatarSkinColorId;
					viewData.IsSettingUp = hasValue && avatarSkinColorId == valueOrDefault;
					viewData.IsSelected = hasValue && avatarSkinColorId == valueOrDefault;
					datas.Add(viewData);
					if (num + 1L >= avatarSkinColors.Length)
					{
						break;
					}
					num++;
				}
			}
			datas = datas.OrderBy((AvatarSkinColorCell.ViewData x) => x.MasterAvatarSkinColor.seq).ToList();
			currentData = datas.FirstOrDefault((AvatarSkinColorCell.ViewData x) => x.IsSelected);
		}

		private void InitializeList()
		{
			listView.OnInstantiate = OnInstantiateCell;
			listView.OnCreateCell = OnSetupCell;
			global::System.Collections.Generic.List<global::Sekai.AvatarSkinColorCell.ViewData> list = datas;
			listView.CreateViewItem(list.Count);
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}

		private void RefreshList()
		{
			InitializeData();
			InitializeList();
		}

		private void OnInstantiateCell(global::Sekai.UI.ListViewItem item)
		{
			(item as AvatarSkinColorCell).OnClick = OnClickCell;
		}

		private void OnSetupCell(global::Sekai.UI.ListViewItem item, int index)
		{
			AvatarSkinColorCell avatarSkinColorCell = item as AvatarSkinColorCell;
			avatarSkinColorCell.Setup(datas[avatarSkinColorCell.CurrentIndex]);
		}

		private void OnClickCell(AvatarSkinColorCell cell)
		{
			AvatarSkinColorCell.ViewData viewData = datas[cell.CurrentIndex];
			AvatarSkinColorCell.ViewData viewData2 = currentData;
			if (viewData.AvatarSkinColorId != viewData2.AvatarSkinColorId)
			{
				viewData2.IsSelected = false;
				currentData = datas[cell.CurrentIndex];
				currentData.IsSelected = true;
				listView.OnExcuteAllCell((global::Sekai.UI.ListViewItem item, int index) =>
				{
					(item as AvatarSkinColorCell).IsSelected = false;
				});
				cell.IsSelected = true;
				global::CP.SystemUtility.SafeCallback(action: OnChanged, param1: !currentData.IsSettingUp, param2: this);
			}
		}

		public override void Decide()
		{
			ExecuteAPI();
		}

		private void ExecuteAPI()
		{
			UserAvatarRequest userAvatarRequest = new UserAvatarRequest();
			UserAvatar avatar = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatar;
			userAvatarRequest.userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId;
			userAvatarRequest.avatarAccessoryId = avatar.avatarAccessoryId;
			userAvatarRequest.avatarCostumeId = avatar.avatarCostumeId;
			int avatarSkinColorId = currentData.AvatarSkinColorId;
			int? num = null;
			userAvatarRequest.avatarSkinColorId = avatarSkinColorId;
			userAvatarRequest.avatarCoordinateId = avatar.avatarCoordinateId;
			PutUserAvatarAPI caller = new PutUserAvatarAPI(userAvatarRequest);
			APICoreParam aPICoreParam = APIExecutor.Instance.Execute(caller, OnFinishAPI, null, APICoreParam.AfterErrorDetectionType.RetryCancel, APICoreParam.AfterInterruptionType.Stay);
		}

		private void OnFinishAPI(APICore<UserAvatarRequest, UserAvatarResponse> param)
		{
			if (param.CurrentState == APIState.SuccessComplete)
			{
				InitializeData();
				InitializeList();
				global::CP.SystemUtility.SafeCallback(OnSetting);
			}
		}

		public override string GetName()
		{
			return currentData.MasterAvatarSkinColor.name;
		}

		public AvatarSkinColorCell.ViewData GetCurrentData()
		{
			return currentData;
		}
	}
}
