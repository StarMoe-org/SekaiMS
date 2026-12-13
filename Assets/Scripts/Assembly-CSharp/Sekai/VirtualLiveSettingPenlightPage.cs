using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class VirtualLiveSettingPenlightPage : VirtualLiveSettingPageBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView listView;

		[global::UnityEngine.SerializeField]
		private TweenRotation newBadgeMaster;

		private global::System.Collections.Generic.List<global::Sekai.AvatarPenlightCell.ViewData> datas = new global::System.Collections.Generic.List<global::Sekai.AvatarPenlightCell.ViewData>();

		private AvatarPenlightCell.ViewData currentData;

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
			global::System.Collections.Generic.List<global::Sekai.AvatarPenlightCell.ViewData> list = datas;
			int count = list.Count;
			list.Clear();
			UserPenlight[] penlights = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.penlights;
			if (penlights.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserPenlight userPenlight = penlights[(nint)num];
					AvatarPenlightCell.ViewData viewData = new AvatarPenlightCell.ViewData(userPenlight);
					viewData.IsSelected = (viewData.IsSettingUp = userPenlight.favoriteFlg);
					datas.Add(viewData);
					if (num2 + 1 >= penlights.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			datas = datas.OrderBy((AvatarPenlightCell.ViewData x) => x.MasterPenlight.seq).ToList();
			currentData = datas.FirstOrDefault((AvatarPenlightCell.ViewData x) => x.IsSelected);
		}

		private void InitializeList()
		{
			listView.OnInstantiate = OnInstantiateCell;
			listView.OnCreateCell = OnSetupCell;
			global::System.Collections.Generic.List<global::Sekai.AvatarPenlightCell.ViewData> list = datas;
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
			(item as AvatarPenlightCell).OnClick = OnClickCell;
		}

		private void OnSetupCell(global::Sekai.UI.ListViewItem item, int index)
		{
			AvatarPenlightCell avatarPenlightCell = item as AvatarPenlightCell;
			avatarPenlightCell.Setup(datas[avatarPenlightCell.CurrentIndex], newBadgeMaster);
		}

		private void OnClickCell(AvatarPenlightCell cell)
		{
			AvatarPenlightCell.ViewData viewData = datas[cell.CurrentIndex];
			AvatarPenlightCell.ViewData viewData2 = currentData;
			if (viewData.PenlightId != viewData2.PenlightId)
			{
				viewData2.IsSelected = false;
				currentData = datas[cell.CurrentIndex];
				currentData.IsSelected = true;
				listView.OnExcuteAllCell((global::Sekai.UI.ListViewItem item, int index) =>
				{
					(item as AvatarPenlightCell).IsSelected = false;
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
			UserPenlightRequest userPenlightRequest = new UserPenlightRequest();
			userPenlightRequest.userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId;
			userPenlightRequest.penlightId = currentData.PenlightId;
			userPenlightRequest.favoriteFlg = true;
			PatchUserPenlight caller = new PatchUserPenlight(userPenlightRequest);
			APICoreParam aPICoreParam = APIExecutor.Instance.Execute(caller, OnFinishAPI, null, APICoreParam.AfterErrorDetectionType.RetryCancel, APICoreParam.AfterInterruptionType.Stay);
		}

		private void OnFinishAPI(APICore<UserPenlightRequest, UserPenlightResponse> param)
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
			return currentData.MasterPenlight.name;
		}

		public AvatarPenlightCell.ViewData GetCurrentData()
		{
			return currentData;
		}
	}
}
