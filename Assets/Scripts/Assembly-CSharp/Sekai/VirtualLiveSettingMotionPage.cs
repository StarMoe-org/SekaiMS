using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class VirtualLiveSettingMotionPage : VirtualLiveSettingPageBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView listView;

		[global::UnityEngine.SerializeField]
		private TweenRotation newBadgeMaster;

		[global::UnityEngine.SerializeField]
		private AvatarMotionCell[] settingCells;

		private global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData> listDatas = new global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData>();

		private global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData> settingDatas = new global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData>();

		private global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData> cacheSettingDatas = new global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData>();

		private AvatarMotionCell.ViewData currentListData;

		private AvatarMotionCell.ViewData currentSettingData;

		private int currentSettingIndex;

		public override void Show()
		{
			gameObject.SetActive(value: true);
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
			global::CP.SystemUtility.SafeCallback(OnShowed, CheckChangedData(), this);
		}

		public override void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public override void Setup()
		{
			currentSettingIndex = -1;
			InitializeData();
			InitializeSetting();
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
			global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData> list = settingDatas;
			int count = list.Count;
			list.Clear();
			global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
			list2.AddRange(global::System.Linq.Enumerable.Range(0, settingCells.Length).ToArray());
			foreach (UserAvatarMotionFavorite item in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatarMotionFavorites.OrderBy((UserAvatarMotionFavorite x) => x.num))
			{
				AvatarMotionCell.ViewData viewData = new AvatarMotionCell.ViewData(item);
				viewData.IsSelected = false;
				viewData.IsSettingUp = false;
				settingDatas.Add(viewData);
				int settingNum = viewData.SettingNum;
				int num = list2.Min();
				int num2 = list2.Max();
				viewData.SettingNum = ((settingNum >= num) ? ((settingNum <= num2) ? settingNum : num2) : num);
				bool flag = list2.Remove((settingNum >= num) ? ((settingNum <= num2) ? settingNum : num2) : num);
			}
			AvatarMotionCell[] array = settingCells;
			global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData> list3 = settingDatas;
			if (list3.Count > array.Length)
			{
				object[] array2 = new object[1];
				string text = settingDatas.Select((AvatarMotionCell.ViewData x) => x.AvatarMotionId).ToArray().ToString();
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (text != null)
				{
					array2[0] = text;
					global::CP.LogUtility.LogError("表示できるセルよりも多くのセルが設定されています 設定ID.{0}", array2);
				}
				else
				{
					array2[0] = text;
					global::CP.LogUtility.LogError("表示できるセルよりも多くのセルが設定されています 設定ID.{0}", array2);
				}
				return;
			}
			settingDatas = list3.OrderBy((AvatarMotionCell.ViewData x) => x.SettingNum).ToList();
			int num3 = currentSettingIndex;
			currentSettingData = (((uint)num3 >> 31 << 31 != 0) ? null : settingDatas[num3]);
			AvatarMotionCell.ViewData viewData2 = currentSettingData;
			if (viewData2 != null)
			{
				viewData2.IsSelected = true;
			}
			ResetCacheSettingData();
			global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData> list4 = listDatas;
			int count2 = list4.Count;
			list4.Clear();
			UserAvatarMotion[] avatarMotions = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatarMotions;
			if (avatarMotions.Length >= 1)
			{
				long num4 = 0L;
				while (true)
				{
					UserAvatarMotion user = avatarMotions[(nint)num4];
					AvatarMotionCell.ViewData data = new AvatarMotionCell.ViewData(user);
					bool isSettingUp = settingDatas.Exists((AvatarMotionCell.ViewData x) =>
					{
						AvatarMotionCell.ViewData viewData4 = data;
						return x.AvatarMotionId == viewData4.AvatarMotionId;
					});
					AvatarMotionCell.ViewData viewData3 = data;
					viewData3.IsSettingUp = isSettingUp;
					viewData3.IsSelected = false;
					listDatas.Add(viewData3);
					if (num4 + 1L >= avatarMotions.Length)
					{
						break;
					}
					num4++;
				}
			}
			listDatas = listDatas.OrderBy((AvatarMotionCell.ViewData x) => x.MasterAvatarMotion.seq).ToList();
			currentListData = ((currentSettingData == null) ? null : listDatas.FirstOrDefault((AvatarMotionCell.ViewData x) =>
			{
				AvatarMotionCell.ViewData viewData4 = currentSettingData;
				return x.AvatarMotionId == viewData4.AvatarMotionId;
			}));
		}

		private void InitializeList()
		{
			listView.OnInstantiate = OnInstantiateListCell;
			listView.OnCreateCell = OnSetupListCell;
			global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData> list = listDatas;
			listView.CreateViewItem(list.Count);
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
			UpdateListCell();
		}

		private void UpdateListCell()
		{
			listView.OnExcuteAllCell((global::Sekai.UI.ListViewItem item, int index) =>
			{
				AvatarMotionCell avatarMotionCell = item as AvatarMotionCell;
				AvatarMotionCell.ViewData cellData = listDatas[avatarMotionCell.CurrentIndex];
				bool isSettingUp = (avatarMotionCell.IsSettingUp = settingDatas.Exists((AvatarMotionCell.ViewData x) =>
				{
					AvatarMotionCell.ViewData viewData2 = cellData;
					return x.AvatarMotionId == viewData2.AvatarMotionId;
				}));
				avatarMotionCell.IsSelected = false;
				AvatarMotionCell.ViewData viewData = cellData;
				viewData.IsSettingUp = isSettingUp;
				viewData.IsSelected = false;
			});
			if (currentSettingData != null)
			{
				currentListData = listDatas.FirstOrDefault((AvatarMotionCell.ViewData x) =>
				{
					AvatarMotionCell.ViewData viewData = currentSettingData;
					return x.AvatarMotionId == viewData.AvatarMotionId;
				});
			}
			else if (currentListData != null)
			{
				listView.OnExcuteAllCell((global::Sekai.UI.ListViewItem item, int index) =>
				{
					AvatarMotionCell avatarMotionCell = item as AvatarMotionCell;
					AvatarMotionCell.ViewData viewData = listDatas[avatarMotionCell.CurrentIndex];
					AvatarMotionCell.ViewData viewData2 = currentListData;
					global::UnityEngine.GameObject selectedObject = avatarMotionCell.selectedObject;
					int avatarMotionId = viewData.AvatarMotionId;
					int avatarMotionId2 = viewData2.AvatarMotionId;
					selectedObject.SetActive(avatarMotionId == avatarMotionId2);
					viewData.IsSelected = avatarMotionId == avatarMotionId2;
				});
			}
		}

		private void ResetCacheSettingData()
		{
			global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData> list = cacheSettingDatas;
			int count = list.Count;
			list.Clear();
			foreach (AvatarMotionCell.ViewData settingData in settingDatas)
			{
				AvatarMotionCell.ViewData viewData = new AvatarMotionCell.ViewData(settingData.UserAvatarMotion);
				viewData.SettingNum = settingData.SettingNum;
				cacheSettingDatas.Add(viewData);
			}
		}

		private bool CheckChangedData()
		{
			global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData> list = settingDatas;
			global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData> list2 = cacheSettingDatas;
			if (list.Count == list2.Count)
			{
				global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData>.Enumerator enumerator = list.GetEnumerator();
				bool flag = false;
				int num;
				while (true)
				{
					bool flag3;
					try
					{
						if (enumerator.MoveNext())
						{
							global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData>.Enumerator enumerator2 = cacheSettingDatas.GetEnumerator();
							bool flag2 = false;
							try
							{
								while (true)
								{
									flag3 = flag2;
									if (!enumerator2.MoveNext())
									{
										num = 8;
										flag3 = flag2;
										break;
									}
									AvatarMotionCell.ViewData current = enumerator2.Current;
									flag3 = false;
									if (enumerator.Current == null)
									{
										throw new global::System.NullReferenceException();
									}
									flag3 = flag2;
									if (current == null)
									{
										throw new global::System.NullReferenceException();
									}
									if (enumerator.Current.SettingNum == current.SettingNum)
									{
										if (enumerator.Current.AvatarMotionId != current.AvatarMotionId)
										{
											num = 7;
											flag3 = true;
											flag = true;
											break;
										}
										flag2 = true;
									}
								}
							}
							finally
							{
								enumerator2.Dispose();
							}
							goto IL_0238;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							num = 0;
							break;
						}
						throw;
					}
					num = 9;
					IL_029c:
					enumerator.Dispose();
					break;
					IL_0238:
					if ((num | 8) == 8)
					{
						if (flag3)
						{
							continue;
						}
						flag = true;
						num = 7;
					}
					goto IL_029c;
				}
				return flag && num == 7;
			}
			return true;
		}

		private void InitializeSetting()
		{
			AvatarMotionCell[] array = settingCells;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				AvatarMotionCell avatarMotionCell = array[(nint)num];
				avatarMotionCell.OnClick = OnClickSettingCell;
				avatarMotionCell.SetData(num2);
				avatarMotionCell.Setup(settingDatas[avatarMotionCell.CurrentIndex], newBadgeMaster);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void UpdateSettingCell()
		{
			AvatarMotionCell[] array = settingCells;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				AvatarMotionCell avatarMotionCell = array[(nint)num];
				avatarMotionCell.Setup(settingDatas[avatarMotionCell.CurrentIndex], newBadgeMaster);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void RefreshList()
		{
			InitializeData();
			InitializeSetting();
			InitializeList();
		}

		private void OnInstantiateListCell(global::Sekai.UI.ListViewItem item)
		{
			(item as AvatarMotionCell).OnClick = OnClickListCell;
		}

		private void OnSetupListCell(global::Sekai.UI.ListViewItem item, int index)
		{
			AvatarMotionCell avatarMotionCell = item as AvatarMotionCell;
			avatarMotionCell.Setup(listDatas[avatarMotionCell.CurrentIndex], newBadgeMaster);
		}

		private void OnClickListCell(AvatarMotionCell cell)
		{
			AvatarMotionCell.ViewData viewData = currentListData;
			global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData> list = listDatas;
			if (viewData != null)
			{
				AvatarMotionCell.ViewData viewData2 = list[cell.CurrentIndex];
				AvatarMotionCell.ViewData viewData3 = currentListData;
				if (viewData2.AvatarMotionId == viewData3.AvatarMotionId)
				{
					return;
				}
				list = listDatas;
			}
			currentListData = list[cell.CurrentIndex];
			AvatarMotionCell.ViewData viewData4 = currentSettingData;
			if (viewData4 != null && currentListData.AvatarMotionId != viewData4.AvatarMotionId)
			{
				bool flag = settingDatas.Exists((AvatarMotionCell.ViewData x) =>
				{
					AvatarMotionCell.ViewData viewData7 = currentListData;
					return x.AvatarMotionId == viewData7.AvatarMotionId;
				});
				global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData> list2 = settingDatas;
				int index;
				AvatarMotionCell.ViewData value;
				if (flag)
				{
					int num = list2.FindIndex((AvatarMotionCell.ViewData x) =>
					{
						AvatarMotionCell.ViewData viewData7 = currentListData;
						return x.AvatarMotionId == viewData7.AvatarMotionId;
					});
					AvatarMotionCell.ViewData viewData5 = currentSettingData;
					settingDatas[num] = new AvatarMotionCell.ViewData(viewData5.UserAvatarMotion);
					settingDatas[num].IsSelected = false;
					settingDatas[num].SettingNum = num;
					AvatarMotionCell.ViewData viewData6 = currentListData;
					list2 = settingDatas;
					index = currentSettingIndex;
					value = new AvatarMotionCell.ViewData(viewData6.UserAvatarMotion);
				}
				else
				{
					UserAvatarMotion userAvatarMotion = currentListData.UserAvatarMotion;
					index = currentSettingIndex;
					value = new AvatarMotionCell.ViewData(userAvatarMotion);
				}
				list2[index] = value;
				settingDatas[currentSettingIndex].IsSelected = true;
				int index2 = (settingDatas[currentSettingIndex].SettingNum = currentSettingIndex);
				currentSettingData = settingDatas[index2];
			}
			UpdateListCell();
			UpdateSettingCell();
			global::CP.SystemUtility.SafeCallback(OnChanged, CheckChangedData(), this);
		}

		private void OnClickSettingCell(AvatarMotionCell cell)
		{
			global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData> list;
			if (currentSettingData != null)
			{
				AvatarMotionCell.ViewData viewData = settingDatas[cell.CurrentIndex];
				AvatarMotionCell.ViewData viewData2 = currentSettingData;
				if (viewData.AvatarMotionId == viewData2.AvatarMotionId)
				{
					return;
				}
				viewData2.IsSelected = false;
				list = settingDatas;
			}
			else
			{
				AvatarMotionCell.ViewData viewData3 = currentListData;
				list = settingDatas;
				if (viewData3 != null)
				{
					AvatarMotionCell.ViewData viewData4 = list[cell.CurrentIndex];
					if (currentListData.AvatarMotionId == viewData4.AvatarMotionId)
					{
						list = settingDatas;
					}
					else
					{
						bool flag = settingDatas.Exists((AvatarMotionCell.ViewData x) =>
						{
							AvatarMotionCell.ViewData viewData7 = currentListData;
							return x.AvatarMotionId == viewData7.AvatarMotionId;
						});
						global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData> list2 = settingDatas;
						int currentIndex;
						AvatarMotionCell.ViewData value;
						if (flag)
						{
							int num = list2.FindIndex((AvatarMotionCell.ViewData x) =>
							{
								AvatarMotionCell.ViewData viewData7 = currentListData;
								return x.AvatarMotionId == viewData7.AvatarMotionId;
							});
							settingDatas[num] = new AvatarMotionCell.ViewData(viewData4.UserAvatarMotion);
							settingDatas[num].IsSelected = false;
							settingDatas[num].SettingNum = num;
							AvatarMotionCell.ViewData viewData5 = currentListData;
							list2 = settingDatas;
							currentIndex = cell.CurrentIndex;
							value = new AvatarMotionCell.ViewData(viewData5.UserAvatarMotion);
						}
						else
						{
							UserAvatarMotion userAvatarMotion = currentListData.UserAvatarMotion;
							currentIndex = cell.CurrentIndex;
							value = new AvatarMotionCell.ViewData(userAvatarMotion);
						}
						list2[currentIndex] = value;
						settingDatas[cell.CurrentIndex].IsSelected = true;
						settingDatas[cell.CurrentIndex].SettingNum = cell.CurrentIndex;
						list = settingDatas;
					}
				}
			}
			currentSettingData = list[cell.CurrentIndex];
			int currentIndex2 = cell.CurrentIndex;
			AvatarMotionCell.ViewData viewData6 = currentSettingData;
			currentSettingIndex = currentIndex2;
			viewData6.IsSelected = true;
			UpdateListCell();
			UpdateSettingCell();
			global::CP.SystemUtility.SafeCallback(OnChanged, CheckChangedData(), this);
		}

		public override void Decide()
		{
			ExecuteAPI();
		}

		private void ExecuteAPI()
		{
			UserAvatarMotionFavoriteRequest userAvatarMotionFavoriteRequest = new UserAvatarMotionFavoriteRequest();
			global::System.Collections.Generic.List<global::Sekai.UserAvatarMotionFavorite> list = new global::System.Collections.Generic.List<global::Sekai.UserAvatarMotionFavorite>();
			global::System.Collections.Generic.List<global::Sekai.AvatarMotionCell.ViewData> list2 = settingDatas;
			for (int num = 0; num < list2.Count; num++)
			{
				AvatarMotionCell.ViewData viewData = list2[num];
				UserAvatarMotionFavorite userAvatarMotionFavorite = new UserAvatarMotionFavorite();
				userAvatarMotionFavorite.avatarMotionId = viewData.AvatarMotionId;
				userAvatarMotionFavorite.num = num;
				list.Add(userAvatarMotionFavorite);
				list2 = settingDatas;
			}
			userAvatarMotionFavoriteRequest.userAvatarMotionFavorites = list.ToArray();
			PatchUserAvatorMotionFavoriteAPI caller = new PatchUserAvatorMotionFavoriteAPI(userAvatarMotionFavoriteRequest);
			APICoreParam aPICoreParam = APIExecutor.Instance.Execute(caller, OnFinishAPI, null, APICoreParam.AfterErrorDetectionType.RetryCancel, APICoreParam.AfterInterruptionType.Stay);
		}

		private void OnFinishAPI(APICore<UserAvatarMotionFavoriteRequest, UserAvatarMotionFavoriteResponse> param)
		{
			if (param.CurrentState == APIState.SuccessComplete)
			{
				InitializeData();
				InitializeSetting();
				InitializeList();
				global::CP.SystemUtility.SafeCallback(OnSetting);
			}
		}

		public override string GetName()
		{
			AvatarMotionCell.ViewData viewData = currentListData;
			if (viewData != null)
			{
				return viewData.MasterAvatarMotion.name;
			}
			return GetEmptyName();
		}

		public AvatarMotionCell.ViewData GetCurrentData()
		{
			return currentListData;
		}
	}
}
