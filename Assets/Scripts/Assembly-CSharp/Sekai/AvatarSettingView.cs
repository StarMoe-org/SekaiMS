using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class AvatarSettingView : global::UnityEngine.MonoBehaviour
	{
		internal class TabCellData
		{
			public PageType PageType { get; }

			public global::Sekai.UI.UIPartsLeftTabListTextCell.TextViewData TextViewData { get; }

			public TabCellData(PageType pageType, string text)
			{
				PageType = pageType;
				TextViewData = new global::Sekai.UI.UIPartsLeftTabListTextCell.TextViewData(text);
			}
		}

		internal enum PageType
		{
			SkinColor,
			Skin,
			Penlight,
			Motion
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsLeftTabList _tabList;

		[global::UnityEngine.SerializeField]
		private UIParts3DAvatarViewer _avatarViewer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _extentionColliderParent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _decideButton;

		[global::UnityEngine.SerializeField]
		private VirtualLiveSettingSkinColorPage _skinColorPage;

		[global::UnityEngine.SerializeField]
		private VirtualLiveSettingSkinPage _skinPage;

		[global::UnityEngine.SerializeField]
		private VirtualLiveSettingPenlightPage _penlightPage;

		[global::UnityEngine.SerializeField]
		private VirtualLiveSettingMotionPage _motionPage;

		private TabCellData[] _tabs;

		private TabCellData _currentTabData;

		private PageType _currentPage;

		private global::System.Collections.Generic.Dictionary<global::Sekai.AvatarSettingView.PageType, global::Sekai.VirtualLiveSettingPageBase> _pages;

		private bool _playingIdle;

		private bool _initializing;

		private global::System.Action _onChangeUserAvatar;

		public void Initialize(Model3DViewerType viewerType, global::System.Action onChangeUserAvatar)
		{
			_initializing = true;
			_onChangeUserAvatar = onChangeUserAvatar;
			_decideButton.RemoveAllAndAddListener(OnDecide);
			UIParts3DAvatarViewer avatarViewer = _avatarViewer;
			_currentPage = PageType.SkinColor;
			avatarViewer.Initialize(viewerType);
			UIParts3DAvatarViewer avatarViewer2 = _avatarViewer;
			_playingIdle = true;
			avatarViewer2.SetupExtentionColliderParent(_extentionColliderParent);
			CreateTab();
			_initializing = false;
		}

		public void SetCameraCullingMask(global::UnityEngine.LayerMask layer)
		{
			_avatarViewer.SetCameraCullingMask(layer);
		}

		public void SetAvatarModelLayer(int layer)
		{
			_avatarViewer.SetAvatarModelLayer(layer);
		}

		public void SetupAvatar()
		{
			if (!_initializing)
			{
				UserAvatar avatar = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatar;
				UserPenlight userPenlight = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.penlights.FirstOrDefault((UserPenlight x) => x.favoriteFlg);
				_avatarViewer.SetupCurrentAvatar(avatar, userPenlight.penlightId);
				if (!_playingIdle)
				{
					_avatarViewer.PlayIdle();
					_playingIdle = true;
				}
			}
		}

		private void CreateTab()
		{
			global::Sekai.UI.UIPartsLeftTabList tabList;
			TabCellData[] tabs;
			global::System.Func<global::Sekai.AvatarSettingView.TabCellData, global::Sekai.UI.UIPartsLeftTabListTextCell.TextViewData> selector;
			if (_currentTabData != null)
			{
				_currentTabData = _tabs[(int)_currentPage];
				tabList = _tabList;
				tabs = _tabs;
				selector = (TabCellData x) => x.TextViewData;
			}
			else
			{
				_pages = new global::System.Collections.Generic.Dictionary<global::Sekai.AvatarSettingView.PageType, global::Sekai.VirtualLiveSettingPageBase>();
				_pages.Add(PageType.SkinColor, _skinColorPage);
				_pages.Add(PageType.Skin, _skinPage);
				_pages.Add(PageType.Penlight, _penlightPage);
				_pages.Add(PageType.Motion, _motionPage);
				foreach (VirtualLiveSettingPageBase value in _pages.Values)
				{
					value.OnShowed = OnShowed;
					value.OnChanged = OnChanged;
					value.OnSetting = OnSetting;
				}
				_tabs = new TabCellData[4]
				{
					new TabCellData(PageType.SkinColor, WordingManager.Get("WORD_SKIN_COLOR")),
					new TabCellData(PageType.Skin, WordingManager.Get("WORD_AVATAR_COSTUME_ACCESSORY_NL")),
					new TabCellData(PageType.Penlight, WordingManager.Get("WORD_PENLIGHT")),
					new TabCellData(PageType.Motion, WordingManager.Get("WORD_ACTION"))
				};
				_currentTabData = _tabs[0];
				PageType pageType = _currentTabData.PageType;
				global::Sekai.UI.UIPartsLeftTabList tabList2 = _tabList;
				_currentPage = pageType;
				tabList2.OnSelectCell = (global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData data) =>
				{
					OnSelectedTab(_tabs.FirstOrDefault((TabCellData x) => x.TextViewData == data));
				};
				tabList = _tabList;
				tabs = _tabs;
				selector = (TabCellData x) => x.TextViewData;
			}
			tabList.Initialize(tabs.Select(selector).ToArray(), _currentTabData.TextViewData);
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.AvatarSettingView.PageType, global::Sekai.VirtualLiveSettingPageBase> page in _pages)
			{
				page.Value.EnableChangedData = true;
				page.Value.InitializeData();
				page.Value.EnableChangedData = false;
			}
			OnSelectedTab(_currentTabData);
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.AvatarSettingView.PageType, global::Sekai.VirtualLiveSettingPageBase> page2 in _pages)
			{
				if (page2.Value is null)
				{
					throw new global::System.NullReferenceException();
				}
				page2.Value.EnableChangedData = true;
			}
		}

		private void OnSelectedTab(TabCellData tab)
		{
			_currentTabData = tab;
			_currentPage = tab.PageType;
			SetupAvatar();
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.AvatarSettingView.PageType, global::Sekai.VirtualLiveSettingPageBase> page in _pages)
			{
				if (_currentPage == page.Key)
				{
					page.Value.Setup();
					page.Value.Show();
				}
				else
				{
					page.Value.Hide();
				}
			}
		}

		private void OnShowed(bool enable, VirtualLiveSettingPageBase page)
		{
			SetCommonDisplay(enable, page);
		}

		private void OnChanged(bool enable, VirtualLiveSettingPageBase page)
		{
			SetCommonDisplay(enable, page);
			ChangeModel(page);
		}

		private void OnSetting()
		{
			_decideButton.enabled = false;
			_onChangeUserAvatar?.Invoke();
			ScreenManager.Instance.ShowSubWindowDialog<SubWindowDialog>(WordingManager.Get("WORD_VIRTUAL_LIVE_AVATAR_CHANGED_DIALOG_MESSAGE"));
		}

		private void SetCommonDisplay(bool enable, VirtualLiveSettingPageBase page)
		{
			_decideButton.enabled = enable;
			_nameText.SetText(page.GetName());
		}

		private void ChangeModel(VirtualLiveSettingPageBase page)
		{
			PageType currentPage = _currentPage;
			if ((uint)currentPage <= 3u)
			{
				switch (currentPage)
				{
				case PageType.Motion:
				{
					AvatarMotionCell.ViewData currentData4 = (page as VirtualLiveSettingMotionPage).GetCurrentData();
					if (currentData4 != null)
					{
						_avatarViewer.PlayMotion(currentData4.MasterAvatarMotion, 0f, global::CP.PlayableAnimatorLoopType.Loop);
						_playingIdle = false;
					}
					else if (!_playingIdle)
					{
						_avatarViewer.PlayIdle();
						_playingIdle = true;
					}
					break;
				}
				case PageType.Penlight:
				{
					AvatarPenlightCell.ViewData currentData3 = (page as VirtualLiveSettingPenlightPage).GetCurrentData();
					_avatarViewer.ChangePenlight(currentData3.MasterPenlight);
					break;
				}
				case PageType.Skin:
				{
					VirtualLiveSettingSkinPage virtualLiveSettingSkinPage = page as VirtualLiveSettingSkinPage;
					AvatarSkinCell.ViewData currentData2 = virtualLiveSettingSkinPage.GetCurrentData();
					if (currentData2 != null && !virtualLiveSettingSkinPage.IsOnlyDefault())
					{
						switch (virtualLiveSettingSkinPage.GetSkinType())
						{
						case VirtualLiveSettingSkinPage.SkinType.Costume:
							_avatarViewer.ChangeCoordinate(null);
							_avatarViewer.ChangeConstume((currentData2 as AvatarSkinCell.CostumeViewData).MasterAvatarCostume);
							break;
						case VirtualLiveSettingSkinPage.SkinType.Accessory:
							_avatarViewer.ChangeCoordinate(null);
							_avatarViewer.ChangeAccessory((currentData2 as AvatarSkinCell.AccessoryViewData).MasterAvatarAccessory);
							break;
						case VirtualLiveSettingSkinPage.SkinType.Coordinate:
							_avatarViewer.ChangeCoordinate((currentData2 as AvatarSkinCell.CoordinateViewData).MasterAvatarCoordinate);
							break;
						}
					}
					break;
				}
				default:
				{
					AvatarSkinColorCell.ViewData currentData = (page as VirtualLiveSettingSkinColorPage).GetCurrentData();
					_avatarViewer.ChangeSkinColor(currentData.MasterAvatarSkinColor);
					break;
				}
				}
			}
			else
			{
				object[] array = new object[1];
				object obj = _currentPage;
				if (obj != null)
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("このページの実装はされていない. _currentPage.{0}", array);
				}
				else
				{
					array[0] = obj;
					global::CP.LogUtility.LogError("このページの実装はされていない. _currentPage.{0}", array);
				}
			}
		}

		private void OnDecide()
		{
			_pages[_currentPage].Decide();
		}

		public async global::Cysharp.Threading.Tasks.UniTask DestroyAvatarViewer()
		{
			await _avatarViewer.Destroy();
		}
	}
}
