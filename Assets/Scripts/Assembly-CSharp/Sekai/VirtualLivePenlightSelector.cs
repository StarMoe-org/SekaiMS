using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Core.VirtualLive;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.U2D;

namespace Sekai
{
	public class VirtualLivePenlightSelector : VirtualLiveDialSelectorBase
	{
		public enum SubGameCharacterCellType
		{
			parent,
			child
		}

		public enum DisplayType
		{
			Normal,
			SubGameCharacter
		}

		[global::UnityEngine.SerializeField]
		private float minDragDistance = 90f;

		[global::UnityEngine.SerializeField]
		private float maxDragDistance = 300f;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage buttonIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage penlightIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton centerButton;

		[global::UnityEngine.SerializeField]
		private UnitIconFancyScroll unitSelector;

		[global::UnityEngine.SerializeField]
		private UnitIconFancyScroll subGameCharacterUnitSelector;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton unitListButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage unitListButtonColor;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage unitListButtonIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton offButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage offButtonIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite offButtonSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite onButtonSprite;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton multiModeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage multiModeButtonIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite multiModeIconOn;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite multiModeIconOff;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton bgLayer;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.DialListView subCharacterListView;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UIPartsTabGroup _tabGroup;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomRawImage _normalTabIcon;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomRawImage _subGameCharacterTabIcon;

		private global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.PenlightColorData> normalCharacterCellDataList;

		private global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.PenlightColorData> subGameCharacterDataList;

		public global::System.Action<global::Sekai.Core.VirtualLive.PenlightColorData> OnClickColor;

		public global::System.Func<bool> IsMultiColorMode;

		private VirtualLivePenlightSelector oppositeSelector;

		private global::UnityEngine.Vector2 unitButtonBasePosition;

		private global::UnityEngine.Vector2 offButtonBasePosition;

		private global::Sekai.Core.VirtualLive.PenlightColorData currentNormalCharacterColorData;

		private global::Sekai.Core.VirtualLive.PenlightColorData currentSubGameCharacterColorData;

		private global::Sekai.Core.VirtualLive.PenlightColorData hideColorData;

		private DisplayType currentDisplayType;

		private bool isInitialized;

		private int subGameCharacterPenlightColorGroupId;

		public int SelectedIndex { get; private set; } = -1;

		private UnitType selectedUnitType = UnitType.piapro;

		private int selectedSubUnitTypeId = 1;

		public global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> ListViewItems => ((currentDisplayType == DisplayType.Normal) ? listView : subCharacterListView).Items;

		public float ListViewInterval => ((currentDisplayType == DisplayType.Normal) ? listView : subCharacterListView).Interval;

		private global::Sekai.UI.DialListView currentListView => (currentDisplayType != DisplayType.Normal) ? subCharacterListView : listView;

		private global::Sekai.UI.DialListView notUsedListView => (currentDisplayType != DisplayType.Normal) ? listView : subCharacterListView;

		public global::Sekai.UI.CustomButton UnitListButton => unitListButton;

		public UnitIconFancyScroll CurrentUnitSelector => (currentDisplayType != DisplayType.Normal) ? subGameCharacterUnitSelector : unitSelector;

		public global::Sekai.UI.CustomButton CenterButton => centerButton;

		public global::Sekai.UI.CustomButton OffButton => offButton;

		public global::Sekai.UI.CustomButton MultiModeButton => multiModeButton;

		public global::Sekai.UI.CustomButton BgLayer => bgLayer;

		public global::Sekai.Core.VirtualLive.PenlightColorData CurrentCharacterColorData
		{
			get
			{
				DisplayType displayType = currentDisplayType;
				global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData = currentNormalCharacterColorData;
				global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData2 = currentSubGameCharacterColorData;
				return (displayType != DisplayType.Normal) ? penlightColorData2 : penlightColorData;
			}
		}

		public DisplayType CurrentDisplayType => currentDisplayType;

		private void Awake()
		{
			currentNormalCharacterColorData = global::Sekai.Core.VirtualLive.PenlightColorData.Piapro;
			currentSubGameCharacterColorData = global::Sekai.Core.VirtualLive.PenlightColorData.Piapro;
			hideColorData = global::Sekai.Core.VirtualLive.PenlightColorData.Piapro;
			global::UnityEngine.Vector3 localPosition = unitListButton.transform.localPosition;
			global::Sekai.UI.CustomButton customButton = offButton;
			unitButtonBasePosition = new global::UnityEngine.Vector2
			{
				x = localPosition.x,
				y = localPosition.y
			};
			global::UnityEngine.Vector3 localPosition2 = customButton.transform.localPosition;
			offButtonBasePosition = new global::UnityEngine.Vector2
			{
				x = localPosition2.x,
				y = localPosition2.y
			};
			Setup();
		}

		public override void Open()
		{
			_tabGroup.gameObject.SetActive(subGameCharacterPenlightColorGroupId != 0 && !((currentDisplayType != DisplayType.Normal) ? ((global::Sekai.Core.VirtualLive.PenlightColorData)currentSubGameCharacterColorData).IsOff : ((global::Sekai.Core.VirtualLive.PenlightColorData)currentNormalCharacterColorData).IsOff));
			centerButton.SetActive(isActive: true);
			SetTabIconImage();
			base.Open();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
			global::System.Func<bool> isMultiColorMode = IsMultiColorMode;
			if (isMultiColorMode != null && !isMultiColorMode())
			{
				oppositeSelector.Close(shouldCloseCanvas: false);
			}
		}

		public override void Setup()
		{
			base.Setup();
			
			listView.OnCreateCell = OnSetupCell;
			listView.OnInstantiate = OnInstantiateCell;
			subCharacterListView.OnCreateCell = OnSetupCell;
			subCharacterListView.OnInstantiate = OnInstantiateCell;
			
			unitSelector.Close();
			subGameCharacterUnitSelector.Close();
			
			
			unitListButton.onClick.AddListener(() =>
			{
				OpenUnitSelector(isClickedUnitButton: true);
			});
			global::UnityEngine.Transform transform = unitListButton.transform;
			float x = global::UnityEngine.Vector2.zero.x;
			float y = global::UnityEngine.Vector2.zero.y;
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = x,
				y = y
			};
			SetDisplayType((int)currentDisplayType);
			Hide();
			isInitialized = true;
		}

		public void SetupSubGameCharacterSelector(int subGameCharacterPenlightColorGroupId)
		{
			global::Sekai.UI.UIPartsTabGroup tabGroup = _tabGroup;
			this.subGameCharacterPenlightColorGroupId = subGameCharacterPenlightColorGroupId;
			tabGroup.gameObject.SetActive(subGameCharacterPenlightColorGroupId != 0);
			if (subGameCharacterPenlightColorGroupId == 0)
			{
				return;
			}
			
			
			
			
			global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData = default;
			
			_tabGroup.OnSelectCell = (int i) =>
			{
				SetDisplayType(i);
				Show();
				global::System.Func<bool> isMultiColorMode = IsMultiColorMode;
				if (isMultiColorMode != null)
				{
					if (isMultiColorMode())
					{
						SetTabIconImage();
						return;
					}
					oppositeSelector.SetDisplayType(i, shouldPlayShowAnimation: false);
					oppositeSelector.Hide(null, shouldCloseCanvas: false);
				}
				SetTabIconImage();
			};
			_tabGroup.Setup((int)currentDisplayType);
			SetTabIconImage();
		}

		private void SetTabIconImage()
		{
			if (subGameCharacterPenlightColorGroupId != 0)
			{
				DisplayType displayType = currentDisplayType;
				global::Sekai.UI.CustomRawImage subGameCharacterTabIcon;
				object arg;
				string format;
				switch (displayType)
				{
				case DisplayType.Normal:
					_normalTabIcon.texture = AssetBundleUtility.LoadAsset<global::UnityEngine.Texture>("virtual_live/penlight_toggle_icon", "icon_default");
					_normalTabIcon.SetNativeSize();
					subGameCharacterTabIcon = _subGameCharacterTabIcon;
					arg = subGameCharacterPenlightColorGroupId;
					format = "icon_{0}_off";
					break;
				default:
					global::CP.LogUtility.LogError($"想定外のDisplayType: {displayType}");
					return;
				case DisplayType.SubGameCharacter:
					_normalTabIcon.texture = AssetBundleUtility.LoadAsset<global::UnityEngine.Texture>("virtual_live/penlight_toggle_icon", "icon_default_off");
					_normalTabIcon.SetNativeSize();
					subGameCharacterTabIcon = _subGameCharacterTabIcon;
					arg = subGameCharacterPenlightColorGroupId;
					format = "icon_{0}";
					break;
				}
				subGameCharacterTabIcon.texture = AssetBundleUtility.LoadAsset<global::UnityEngine.Texture>("virtual_live/penlight_toggle_icon", string.Format(format, arg));
				_subGameCharacterTabIcon.SetNativeSize();
			}
		}

		public void SetOppositeSelector(VirtualLivePenlightSelector oppositeSelector)
		{
			this.oppositeSelector = oppositeSelector;
		}

		public override void Pickup(int index, float offsetRadius = 50f)
		{
			int index2 = index;
			global::UnityEngine.Transform transform = ((currentDisplayType != DisplayType.Normal) ? subCharacterListView : listView).Items[index].transform;
			global::UnityEngine.RectTransform listViewItemRect;
			if (transform is not null)
			{
				listViewItemRect = transform as global::UnityEngine.RectTransform;
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
			}
			else
			{
				listViewItemRect = null;
			}
			float num = ((currentDisplayType != DisplayType.Normal) ? subCharacterListView : listView).CalcAngle(index2);
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(0f, 0f, num);
			float x = global::UnityEngine.Vector2.up.x;
			float y = global::UnityEngine.Vector2.up.y;
			global::UnityEngine.Vector3 vector = quaternion * new global::UnityEngine.Vector3
			{
				x = x,
				y = y
			};
			float radius = ((currentDisplayType != DisplayType.Normal) ? subCharacterListView : listView).Radius;
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = sequence.Append(global::DG.Tweening.DOTween.To(() => listViewItemRect.anchoredPosition, (global::UnityEngine.Vector2 pos) =>
			{
				VirtualLivePenlightSelector virtualLivePenlightSelector = this;
				((virtualLivePenlightSelector.currentDisplayType != DisplayType.Normal) ? virtualLivePenlightSelector.subCharacterListView : virtualLivePenlightSelector.listView).SetItemPositionForced(index2, pos);
			}, new global::UnityEngine.Vector2
			{
				x = vector.x * (radius + offsetRadius),
				y = vector.y * (radius + offsetRadius)
			}, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack));
			sequence.Play();
		}

		public override void Drop(int index)
		{
			int index2 = index;
			global::UnityEngine.Transform transform = ((currentDisplayType != DisplayType.Normal) ? subCharacterListView : listView).Items[index].transform;
			global::UnityEngine.RectTransform listViewItemRect;
			if (transform is not null)
			{
				listViewItemRect = transform as global::UnityEngine.RectTransform;
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
			}
			else
			{
				listViewItemRect = null;
			}
			float num = ((currentDisplayType != DisplayType.Normal) ? subCharacterListView : listView).CalcAngle(index2);
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(0f, 0f, num);
			float x = global::UnityEngine.Vector2.up.x;
			float y = global::UnityEngine.Vector2.up.y;
			global::UnityEngine.Vector3 vector = quaternion * new global::UnityEngine.Vector3
			{
				x = x,
				y = y
			};
			float radius = ((currentDisplayType != DisplayType.Normal) ? subCharacterListView : listView).Radius;
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = sequence.Append(global::DG.Tweening.DOTween.To(() => listViewItemRect.anchoredPosition, (global::UnityEngine.Vector2 pos) =>
			{
				VirtualLivePenlightSelector virtualLivePenlightSelector = this;
				((virtualLivePenlightSelector.currentDisplayType != DisplayType.Normal) ? virtualLivePenlightSelector.subCharacterListView : virtualLivePenlightSelector.listView).SetItemPositionForced(index2, pos);
			}, new global::UnityEngine.Vector2
			{
				x = vector.x * radius,
				y = vector.y * radius
			}, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack));
			sequence.Play();
		}

		private void SetDisplayType(int index, bool shouldPlayShowAnimation = true)
		{
			global::Sekai.UI.CustomButton customButton = unitListButton;
			currentDisplayType = (DisplayType)index;
			customButton.SetActive(isActive: false);
			RefreshList();
			switch (index)
			{
			case 0:
				SetupNormalGameCharacterView(shouldPlayShowAnimation);
				break;
			case 1:
				SetupSubGameCharacterView(shouldPlayShowAnimation);
				break;
			}
		}

		private void SetupNormalGameCharacterView(bool shouldPlayShowAnimation)
		{
			
			
			UnitIconFancyScroll unitIconFancyScroll = unitSelector;
			if (shouldPlayShowAnimation)
			{
				unitIconFancyScroll.Open();
			}
			else
			{
				unitIconFancyScroll.Close();
				unitListButton.SetActive(isActive: true);
			}
			subGameCharacterUnitSelector.Close();
			if (oppositeSelector != null)
			{
				VirtualLivePenlightSelector virtualLivePenlightSelector = oppositeSelector;
				if (!virtualLivePenlightSelector.isInitialized)
				{
					virtualLivePenlightSelector.currentDisplayType = DisplayType.Normal;
					virtualLivePenlightSelector.Setup();
				}
			}
			int index = unitSelector.FindIndex(GetCurrentSelectedNormalUnitId());
			
			
			
		}

		private void SetupSubGameCharacterView(bool shouldPlayShowAnimation)
		{
			
			
			UnitIconFancyScroll unitIconFancyScroll = subGameCharacterUnitSelector;
			if (shouldPlayShowAnimation)
			{
				unitIconFancyScroll.Open();
			}
			else
			{
				unitIconFancyScroll.Close();
				unitListButton.SetActive(isActive: true);
			}
			unitSelector.Close();
			if (oppositeSelector != null)
			{
				VirtualLivePenlightSelector virtualLivePenlightSelector = oppositeSelector;
				if (!virtualLivePenlightSelector.isInitialized)
				{
					virtualLivePenlightSelector.currentDisplayType = DisplayType.SubGameCharacter;
					virtualLivePenlightSelector.Setup();
				}
			}
			int index = subGameCharacterUnitSelector.FindIndex(GetCurrentSelectedSubGameUnitId());
			
			
			
		}

		private global::System.Collections.Generic.List<global::Sekai.VirtualLivePenlightSelectorUnitIconConfiguration> CreateUnitCellList(DisplayType displayType)
		{
			global::System.Collections.Generic.List<global::Sekai.VirtualLivePenlightSelectorUnitIconConfiguration> list = new global::System.Collections.Generic.List<global::Sekai.VirtualLivePenlightSelectorUnitIconConfiguration>();
			switch (displayType)
			{
			case DisplayType.Normal:
				list.AddRange(CreateNormalUnitCellList());
				break;
			default:
				global::CP.LogUtility.LogError($"想定外のDisplayType: {displayType}");
				break;
			case DisplayType.SubGameCharacter:
				list.AddRange(CreateSubGameCharacterUnitCellList());
				break;
			}
			return list;
		}

		private global::System.Collections.Generic.List<global::Sekai.VirtualLivePenlightSelectorUnitIconConfiguration> CreateNormalUnitCellList()
		{
			global::System.Collections.Generic.List<global::Sekai.VirtualLivePenlightSelectorUnitIconConfiguration> list = new global::System.Collections.Generic.List<global::Sekai.VirtualLivePenlightSelectorUnitIconConfiguration>();
			list.Add(new VirtualLivePenlightSelectorUnitIconConfiguration(global::Sekai.Core.VirtualLive.PenlightColorData.Piapro));
			list.AddRange((from data in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlightColorMap().Values
				orderby data.seq
				where data.characterId == 0 && !string.IsNullOrEmpty(data.unit)
				select data).Select((MasterPenlightColor masterPenlightColor) =>
			{
				MasterPenlightColorModel masterPenlightColor2 = new MasterPenlightColorModel(masterPenlightColor);
				global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData = default;
				return new VirtualLivePenlightSelectorUnitIconConfiguration(new global::Sekai.Core.VirtualLive.PenlightColorData(masterPenlightColor2, null));
			}));
			return list;
		}

		private global::System.Collections.Generic.List<global::Sekai.VirtualLivePenlightSelectorUnitIconConfiguration> CreateSubGameCharacterUnitCellList()
		{
			global::System.Collections.Generic.List<global::Sekai.VirtualLivePenlightSelectorUnitIconConfiguration> list = new global::System.Collections.Generic.List<global::Sekai.VirtualLivePenlightSelectorUnitIconConfiguration>();
			global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[] masterSubGameCharacterPenlightColors = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSubGameCharacterPenlightColors();
			if (masterSubGameCharacterPenlightColors != null)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterSubGameCharacterPenlightColor> list2 = masterSubGameCharacterPenlightColors.Where((global::Sekai.ApiData.MasterSubGameCharacterPenlightColor subGameCharacterColor) => subGameCharacterColor.groupId == subGameCharacterPenlightColorGroupId).ToList();
				if (list2 == null)
				{
					return list;
				}
				if (!list2.Any())
				{
					return list;
				}
				list.AddRange((from subGameCharacterPenlightColor in list2
					orderby subGameCharacterPenlightColor.seq
					select new MasterSubGameCharacterPenlightColorModel(subGameCharacterPenlightColor) into subGameCharacterPenlightColor
					where subGameCharacterPenlightColor.CellType == SubGameCharacterCellType.parent
					select subGameCharacterPenlightColor).Select((MasterSubGameCharacterPenlightColorModel subGameCharacterPenlightColor) =>
				{
					global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData = default;
					return new VirtualLivePenlightSelectorUnitIconConfiguration(new global::Sekai.Core.VirtualLive.PenlightColorData(null, subGameCharacterPenlightColor));
				}));
			}
			return list;
		}

		protected override void CreateCellList()
		{
			CreateNormalCharacterDialCellList();
			CreateSubGameCharacterDialCellList();
		}

		private void CreateNormalCharacterDialCellList()
		{
			normalCharacterCellDataList = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.PenlightColorData>();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor> masterPenlightColorMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlightColorMap();
			normalCharacterCellDataList.AddRange((from data in masterPenlightColorMap.Values
				orderby data.seq
				where !data.unit.IsNullOrEmpty() && data.UnitType == selectedUnitType && data.characterId != 0
				select data).Select((MasterPenlightColor masterPenlightColor) =>
			{
				MasterPenlightColorModel masterPenlightColor2 = new MasterPenlightColorModel(masterPenlightColor);
				global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData = default;
				return new global::Sekai.Core.VirtualLive.PenlightColorData(masterPenlightColor2, null);
			}));
		}

		private void CreateSubGameCharacterDialCellList()
		{
			subGameCharacterDataList = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.PenlightColorData>();
			if (subGameCharacterPenlightColorGroupId != 0)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterSubGameCharacterPenlightColor> list = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSubGameCharacterPenlightColors()?.OrderBy((global::Sekai.ApiData.MasterSubGameCharacterPenlightColor x) => x?.seq ?? 0).ToList();
				if (list == null)
				{
					list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterSubGameCharacterPenlightColor>();
				}
				global::System.Collections.Generic.IEnumerable<global::Sekai.Core.VirtualLive.PenlightColorData> collection = (from subGameCharacterPenlightColor in list
					select new MasterSubGameCharacterPenlightColorModel(subGameCharacterPenlightColor) into subGameCharacterPenlightColor
					where subGameCharacterPenlightColorGroupId == subGameCharacterPenlightColor.GroupId && selectedSubUnitTypeId == subGameCharacterPenlightColor.PenlightColorDisplayPositionTypeId && subGameCharacterPenlightColor.CellType == SubGameCharacterCellType.child
					select subGameCharacterPenlightColor).Select((MasterSubGameCharacterPenlightColorModel subGameCharacterPenlightColor) =>
				{
					global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData = default;
					return new global::Sekai.Core.VirtualLive.PenlightColorData(null, subGameCharacterPenlightColor);
				});
				subGameCharacterDataList.AddRange(collection);
			}
		}

		protected override int GetCellNum()
		{
			DisplayType displayType = currentDisplayType;
			switch (displayType)
			{
			case DisplayType.Normal:
				return normalCharacterCellDataList.Count;
			default:
				global::CP.LogUtility.LogError($"想定外のDisplayType: {displayType}");
				return 0;
			case DisplayType.SubGameCharacter:
				return subGameCharacterDataList.Count;
			}
		}

		public void Close(bool shouldCloseCanvas = true)
		{
			Hide((!shouldCloseCanvas) ? null : new global::System.Action(OnCompleteCloseTween), shouldCloseCanvas);
			global::CP.SystemUtility.SafeCallback(OnClose);
			global::Sekai.UI.UIPartsTabGroup tabGroup = _tabGroup;
			IsOpen = false;
			tabGroup.gameObject.SetActive(value: false);
			CloseUnitSelector();
			SelectedIndex = -1;
			if (shouldCloseCanvas)
			{
				global::System.Func<bool> isMultiColorMode = IsMultiColorMode;
				if (isMultiColorMode != null && !isMultiColorMode())
				{
					global::CP.SystemUtility.SafeCallback(oppositeSelector.OnClose);
				}
			}
		}

		public override void Close()
		{
			Close();
		}

		public void OpenUnitSelector(bool isClickedUnitButton = false)
		{
			DisplayType displayType = currentDisplayType;
			switch (displayType)
			{
			case DisplayType.Normal:
			{
				int num2 = GetCurrentSelectedNormalUnitId();
				if (isClickedUnitButton)
				{
					if (((global::Sekai.Core.VirtualLive.PenlightColorData)currentNormalCharacterColorData).IsOff)
					{
						num2 = GetUnitIdByColor(((global::Sekai.Core.VirtualLive.PenlightColorData)hideColorData).MasterPenlightColor);
					}
					MasterPenlightColorModel masterPenlightColor = new MasterPenlightColorModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlightColor(num2));
					global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData2 = default;
					currentNormalCharacterColorData = new global::Sekai.Core.VirtualLive.PenlightColorData(masterPenlightColor, null);
					unitSelector.Open();
					unitListButton.SetActive(isActive: false);
				}
				if (!((global::Sekai.Core.VirtualLive.PenlightColorData)currentNormalCharacterColorData).IsOff)
				{
					int index2 = unitSelector.FindIndex(num2);
					unitSelector.ScrollImmediate(index2);
					SetColor(currentNormalCharacterColorData);
				}
				break;
			}
			default:
				global::CP.LogUtility.LogError($"想定外のDisplayType: {displayType}");
				break;
			case DisplayType.SubGameCharacter:
			{
				int num = GetCurrentSelectedSubGameUnitId();
				if (isClickedUnitButton)
				{
					if (((global::Sekai.Core.VirtualLive.PenlightColorData)currentSubGameCharacterColorData).IsOff)
					{
						num = GetSubGameUnitIdByColor(((global::Sekai.Core.VirtualLive.PenlightColorData)hideColorData).SubGameCharacterPenlightColor);
					}
					MasterSubGameCharacterPenlightColorModel subGameCharacterPenlightColor = new MasterSubGameCharacterPenlightColorModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetSubGameCharacterPenlightColor(num));
					global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData = default;
					currentSubGameCharacterColorData = new global::Sekai.Core.VirtualLive.PenlightColorData(null, subGameCharacterPenlightColor);
					subGameCharacterUnitSelector.Open();
					unitListButton.SetActive(isActive: false);
				}
				if (!((global::Sekai.Core.VirtualLive.PenlightColorData)currentSubGameCharacterColorData).IsOff)
				{
					int index = subGameCharacterUnitSelector.FindIndex(num);
					
					SetColor(currentSubGameCharacterColorData);
				}
				break;
			}
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
		}

		private int GetCurrentSelectedNormalUnitId()
		{
			if (currentNormalCharacterColorData.ExistMasterPenlightColor)
			{
				return GetUnitIdByColor(((global::Sekai.Core.VirtualLive.PenlightColorData)currentNormalCharacterColorData).MasterPenlightColor);
			}
			return 0;
		}

		private int GetUnitIdByColor(MasterPenlightColorModel penlightColor)
		{
			if (penlightColor.CharacterId != 0)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterPenlightColor> masterPenlightColorMap = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlightColorMap();
				if (penlightColor.UnitType == UnitType.piapro)
				{
					return 1;
				}
				return masterPenlightColorMap.Values.FirstOrDefault((MasterPenlightColor color) => color.characterId == 0 && color.UnitType == ((global::Sekai.Core.VirtualLive.PenlightColorData)currentNormalCharacterColorData).MasterPenlightColor.UnitType)?.id ?? 0;
			}
			return penlightColor.Id;
		}

		private int GetSubGameUnitIdByColor(MasterSubGameCharacterPenlightColorModel penlightColor)
		{
			if (penlightColor.CellType != SubGameCharacterCellType.parent)
			{
				int typeId = penlightColor.PenlightColorDisplayPositionTypeId;
				int groupId = penlightColor.GroupId;
				global::Sekai.ApiData.MasterSubGameCharacterPenlightColor[] subGameCharacterPenlightColors = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetSubGameCharacterPenlightColors();
				if (subGameCharacterPenlightColors != null)
				{
					global::Sekai.ApiData.MasterSubGameCharacterPenlightColor masterSubGameCharacterPenlightColor = subGameCharacterPenlightColors.FirstOrDefault((global::Sekai.ApiData.MasterSubGameCharacterPenlightColor color) => color.groupId == groupId && color.penlightColorDisplayPositionTypeId == typeId && color.penlightColorDisplayPositionType == SubGameCharacterCellType.parent.ToString());
					if (masterSubGameCharacterPenlightColor == null)
					{
						return penlightColor.Id;
					}
					int id = masterSubGameCharacterPenlightColor.id;
					int? num = null;
					num = id;
					if (!num.HasValue)
					{
						return penlightColor.Id;
					}
					return num.GetValueOrDefault();
				}
				return penlightColor.Id;
			}
			return penlightColor.Id;
		}

		private int GetCurrentSelectedSubGameUnitId()
		{
			if (currentSubGameCharacterColorData.ExistSubGameCharacterPenlightColor)
			{
				return GetSubGameUnitIdByColor(((global::Sekai.Core.VirtualLive.PenlightColorData)currentSubGameCharacterColorData).SubGameCharacterPenlightColor);
			}
			return 0;
		}

		public void CloseUnitSelector()
		{
			DisplayType displayType = currentDisplayType;
			switch (displayType)
			{
			case DisplayType.Normal:
				unitSelector.Close();
				break;
			default:
				global::CP.LogUtility.LogError($"想定外のDisplayType: {displayType}");
				break;
			case DisplayType.SubGameCharacter:
				subGameCharacterUnitSelector.Close();
				break;
			}
			unitListButton.SetActive(isActive: true);
		}

		public override void Show(global::System.Action onCompleted = null)
		{
			Show(shouldShowUnitListButton: true, onCompleted);
		}

		private void Show(bool shouldShowUnitListButton, global::System.Action onCompleted = null)
		{
			tween?.Kill();
			tween = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.TweenSettingsExtensions.Append(tween, canvasGroup.DOFade(1f, 0.2f));
			global::DG.Tweening.Sequence sequence2 = tween.Join(global::DG.Tweening.DOTween.To(() => 0f, (float rate) =>
			{
				VirtualLivePenlightSelector virtualLivePenlightSelector = this;
				((virtualLivePenlightSelector.currentDisplayType != DisplayType.Normal) ? virtualLivePenlightSelector.subCharacterListView : virtualLivePenlightSelector.listView).SetItemPositionAll(rate);
			}, 1f, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack));
			if (shouldShowUnitListButton)
			{
				global::Sekai.UI.CustomButton customButton = unitListButton;
				global::DG.Tweening.Sequence s = tween;
				global::UnityEngine.Transform target = customButton.transform;
				float x = unitButtonBasePosition.x;
				float y = unitButtonBasePosition.y;
				global::DG.Tweening.Sequence sequence3 = s.Join(target.DOLocalMove(new global::UnityEngine.Vector3
				{
					x = x,
					y = y
				}, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack));
				global::DG.Tweening.Sequence sequence4 = global::DG.Tweening.TweenSettingsExtensions.Join(tween, unitListButton.transform.DOScale(1f, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack));
			}
			global::Sekai.UI.CustomButton customButton2 = offButton;
			global::DG.Tweening.Sequence s2 = tween;
			global::UnityEngine.Transform target2 = customButton2.transform;
			float x2 = offButtonBasePosition.x;
			float y2 = offButtonBasePosition.y;
			global::DG.Tweening.Sequence sequence5 = s2.Join(target2.DOLocalMove(new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2
			}, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack));
			global::DG.Tweening.Sequence sequence6 = global::DG.Tweening.TweenSettingsExtensions.Join(tween, offButton.transform.DOScale(1f, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack));
			global::DG.Tweening.Sequence sequence7 = tween.OnComplete(() =>
			{
				onCompleted?.Invoke();
				bgLayer.image.raycastTarget = true;
				centerButton.image.raycastTarget = true;
			});
			tween.Play();
		}

		public override void Hide(global::System.Action onCompleted = null)
		{
			Hide(onCompleted);
		}

		private void Hide(global::System.Action onCompleted = null, bool shouldCloseCanvas = true)
		{
			bgLayer.image.raycastTarget = false;
			tween?.Kill();
			tween = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = tween.Append(global::DG.Tweening.DOTween.To(() => 1f, (float rate) =>
			{
				VirtualLivePenlightSelector virtualLivePenlightSelector = this;
				((virtualLivePenlightSelector.currentDisplayType != DisplayType.Normal) ? virtualLivePenlightSelector.subCharacterListView : virtualLivePenlightSelector.listView).SetItemPositionAll(rate);
			}, 0f, 0.25f).SetEase(global::DG.Tweening.Ease.OutQuint));
			global::DG.Tweening.Sequence sequence2 = global::DG.Tweening.TweenSettingsExtensions.Join(tween, unitListButton.transform.DOLocalMove(global::UnityEngine.Vector3.zero, 0.25f).SetEase(global::DG.Tweening.Ease.OutQuint));
			global::DG.Tweening.Sequence sequence3 = global::DG.Tweening.TweenSettingsExtensions.Join(tween, unitListButton.transform.DOScale(0f, 0.25f).SetEase(global::DG.Tweening.Ease.OutQuint));
			global::DG.Tweening.Sequence sequence4 = global::DG.Tweening.TweenSettingsExtensions.Join(tween, offButton.transform.DOLocalMove(global::UnityEngine.Vector3.zero, 0.25f).SetEase(global::DG.Tweening.Ease.OutQuint));
			global::DG.Tweening.Sequence sequence5 = global::DG.Tweening.TweenSettingsExtensions.Join(tween, offButton.transform.DOScale(0f, 0.25f).SetEase(global::DG.Tweening.Ease.OutQuint));
			if (shouldCloseCanvas)
			{
				global::DG.Tweening.Sequence sequence6 = global::DG.Tweening.TweenSettingsExtensions.Join(tween, canvasGroup.DOFade(0f, 0.25f));
			}
			centerButton.image.raycastTarget = false;
			global::DG.Tweening.Sequence sequence7 = tween.OnComplete(() =>
			{
				onCompleted?.Invoke();
			});
			global::DG.Tweening.Sequence sequence8 = tween.Play();
			if (!IsOpen)
			{
				tween.Complete();
			}
		}

		protected override void OnSetupCell(global::Sekai.UI.ListViewItem item, int index)
		{
			DisplayType displayType = currentDisplayType;
			
		}

		protected override void OnInstantiateCell(global::Sekai.UI.ListViewItem item)
		{
			
			
			
			unitListButton.transform.SetAsLastSibling();
		}

		private void OnClickColorItem(int index)
		{
			SetColor(index);
		}

		public void SetColor(int index)
		{
			DisplayType displayType = currentDisplayType;
			SelectedIndex = index;
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.PenlightColorData> list = ((displayType != DisplayType.Normal) ? subGameCharacterDataList : normalCharacterCellDataList);
			SetColor((list.Count <= index) ? global::Sekai.Core.VirtualLive.PenlightColorData.OffMode : list[index]);
		}

		public void SetColor(global::Sekai.Core.VirtualLive.PenlightColorData colorData, bool shouldIgnoreOpposite = false)
		{
			offButtonIcon.sprite = (colorData.IsOff ? onButtonSprite : offButtonSprite);
			offButtonIcon.SetNativeSize();
			DisplayType displayType = currentDisplayType;
			global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData;
			switch (displayType)
			{
			case DisplayType.Normal:
			{
				MasterPenlightColorModel masterPenlightColorModel;
				if (!colorData.IsOff)
				{
					MasterPenlightColorModel masterPenlightColor2 = colorData.MasterPenlightColor;
					penlightColorData = colorData;
					masterPenlightColorModel = masterPenlightColor2;
				}
				else if (((global::Sekai.Core.VirtualLive.PenlightColorData)currentNormalCharacterColorData).IsOff)
				{
					offButtonIcon.sprite = offButtonSprite;
					penlightColorData = hideColorData;
					masterPenlightColorModel = ((global::Sekai.Core.VirtualLive.PenlightColorData)hideColorData).MasterPenlightColor;
					MasterSubGameCharacterPenlightColorModel subGameCharacterPenlightColor3 = ((global::Sekai.Core.VirtualLive.PenlightColorData)hideColorData).SubGameCharacterPenlightColor;
				}
				else
				{
					hideColorData = currentNormalCharacterColorData;
					MasterPenlightColorModel masterPenlightColor3 = colorData.MasterPenlightColor;
					penlightColorData = colorData;
					masterPenlightColorModel = masterPenlightColor3;
				}
				currentNormalCharacterColorData = penlightColorData;
				buttonIcon.color = masterPenlightColorModel.Color;
				break;
			}
			default:
				global::CP.LogUtility.LogError($"想定外のDisplayType: {displayType}");
				penlightColorData = colorData;
				break;
			case DisplayType.SubGameCharacter:
			{
				MasterSubGameCharacterPenlightColorModel masterSubGameCharacterPenlightColorModel;
				if (!colorData.IsOff)
				{
					MasterSubGameCharacterPenlightColorModel subGameCharacterPenlightColor = colorData.SubGameCharacterPenlightColor;
					penlightColorData = colorData;
					masterSubGameCharacterPenlightColorModel = subGameCharacterPenlightColor;
				}
				else if (((global::Sekai.Core.VirtualLive.PenlightColorData)currentSubGameCharacterColorData).IsOff)
				{
					offButtonIcon.sprite = offButtonSprite;
					penlightColorData = hideColorData;
					MasterPenlightColorModel masterPenlightColor = ((global::Sekai.Core.VirtualLive.PenlightColorData)hideColorData).MasterPenlightColor;
					masterSubGameCharacterPenlightColorModel = ((global::Sekai.Core.VirtualLive.PenlightColorData)hideColorData).SubGameCharacterPenlightColor;
				}
				else
				{
					hideColorData = currentSubGameCharacterColorData;
					MasterSubGameCharacterPenlightColorModel subGameCharacterPenlightColor2 = colorData.SubGameCharacterPenlightColor;
					penlightColorData = colorData;
					masterSubGameCharacterPenlightColorModel = subGameCharacterPenlightColor2;
				}
				currentSubGameCharacterColorData = penlightColorData;
				buttonIcon.color = masterSubGameCharacterPenlightColorModel.UIColor;
				break;
			}
			}
			offButtonIcon.SetNativeSize();
			OnClickColor?.Invoke(penlightColorData);
			SetPenlightIcon(penlightColorData, isOpposite: false);
			global::UnityEngine.GameObject gameObject = _tabGroup.gameObject;
			bool isOpen = IsOpen;
			bool active;
			if (isOpen)
			{
				if (!(canvasGroup.alpha > 0f))
				{
					active = false;
				}
				else if (subGameCharacterPenlightColorGroupId != 0)
				{
					bool flag = ((currentDisplayType != DisplayType.Normal) ? ((global::Sekai.Core.VirtualLive.PenlightColorData)currentSubGameCharacterColorData).IsOff : ((global::Sekai.Core.VirtualLive.PenlightColorData)currentNormalCharacterColorData).IsOff);
					if (gameObject is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.GameObject obj = (isOpen ? gameObject : null);
					active = !flag;
					gameObject = obj;
				}
				else
				{
					if (gameObject is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.GameObject obj2 = (isOpen ? gameObject : null);
					active = false;
					gameObject = obj2;
				}
			}
			else
			{
				active = false;
			}
			gameObject.SetActive(active);
			if (!shouldIgnoreOpposite)
			{
				global::System.Func<bool> isMultiColorMode = IsMultiColorMode;
				if (isMultiColorMode != null && !isMultiColorMode())
				{
					VirtualLivePenlightSelector virtualLivePenlightSelector = oppositeSelector;
					virtualLivePenlightSelector.currentDisplayType = currentDisplayType;
					virtualLivePenlightSelector.SetColor(penlightColorData, shouldIgnoreOpposite: true);
				}
			}
		}

		public void SetOppositeUnitType()
		{
			DisplayType displayType = currentDisplayType;
			MasterPenlightColorModel penlightColor;
			MasterSubGameCharacterPenlightColorModel subGameCharacterPenlightColor;
			switch (displayType)
			{
			case DisplayType.Normal:
				penlightColor = ((global::Sekai.Core.VirtualLive.PenlightColorData)oppositeSelector.currentNormalCharacterColorData).MasterPenlightColor;
				subGameCharacterPenlightColor = null;
				break;
			default:
				global::CP.LogUtility.LogError($"想定外のDisplayType: {displayType}");
				return;
			case DisplayType.SubGameCharacter:
				subGameCharacterPenlightColor = ((global::Sekai.Core.VirtualLive.PenlightColorData)oppositeSelector.currentSubGameCharacterColorData).SubGameCharacterPenlightColor;
				penlightColor = null;
				break;
			}
			SetUnitType(penlightColor, subGameCharacterPenlightColor, shouldPlayShowAnimation: false);
		}

		private void SetPenlightIcon(global::Sekai.Core.VirtualLive.PenlightColorData colorData, bool isOpposite)
		{
			bool flag = string.IsNullOrEmpty(colorData.PenlightIconImageName);
			global::UnityEngine.GameObject gameObject = penlightIcon.gameObject;
			if (gameObject is null)
			{
				throw new global::System.NullReferenceException();
			}
			if (flag)
			{
				gameObject.SetActive(value: false);
				return;
			}
			gameObject.SetActive(!isOpposite);
			penlightIcon.Atlas = colorData.PenlightIconAtlas;
			penlightIcon.SpriteName = colorData.PenlightIconImageName;
		}

		public float CalcCellAngle(int index)
		{
			return ((currentDisplayType != DisplayType.Normal) ? subCharacterListView : listView).CalcAngle(index);
		}

		public bool IsInDragArea(float dragDistance)
		{
			if (!(minDragDistance <= dragDistance))
			{
				return false;
			}
			return maxDragDistance >= dragDistance;
		}

		public bool IsInDragAreaUnitListButton(global::UnityEngine.Vector2 pointerPos)
		{
			return IsInDragAreaButton(pointerPos, unitListButton);
		}

		public bool IsInDragAreaOffButton(global::UnityEngine.Vector2 pointerPos)
		{
			return IsInDragAreaButton(pointerPos, offButton);
		}

		public void SyncColorData()
		{
			currentNormalCharacterColorData = oppositeSelector.currentNormalCharacterColorData;
			currentSubGameCharacterColorData = oppositeSelector.currentSubGameCharacterColorData;
			VirtualLivePenlightSelector virtualLivePenlightSelector = oppositeSelector;
			DisplayType displayType = virtualLivePenlightSelector.currentDisplayType;
			SetUnitType(subGameCharacterPenlightColor: (displayType != DisplayType.Normal) ? ((global::Sekai.Core.VirtualLive.PenlightColorData)virtualLivePenlightSelector.currentSubGameCharacterColorData).SubGameCharacterPenlightColor : ((global::Sekai.Core.VirtualLive.PenlightColorData)virtualLivePenlightSelector.currentNormalCharacterColorData).SubGameCharacterPenlightColor, penlightColor: (displayType != DisplayType.Normal) ? ((global::Sekai.Core.VirtualLive.PenlightColorData)virtualLivePenlightSelector.currentSubGameCharacterColorData).MasterPenlightColor : ((global::Sekai.Core.VirtualLive.PenlightColorData)virtualLivePenlightSelector.currentNormalCharacterColorData).MasterPenlightColor, shouldPlayShowAnimation: false, isForce: true);
		}

		private bool IsInDragAreaButton(global::UnityEngine.Vector2 pointerPos, global::Sekai.UI.CustomButton button)
		{
			if (!(canvasGroup.alpha < 1f))
			{
				if (button.transform.localScale.x < 1f)
				{
					return false;
				}
				global::UnityEngine.Canvas belongedCanvas = UIUtility.GetBelongedCanvas(buttonIcon);
				global::UnityEngine.Transform transform = belongedCanvas.transform;
				bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(cam: belongedCanvas.worldCamera, rect: (transform is not null) ? (transform as global::UnityEngine.RectTransform) : null, screenPoint: pointerPos, localPoint: out var localPoint);
				global::UnityEngine.Vector3 vector = belongedCanvas.transform.InverseTransformPoint(button.transform.position);
				global::UnityEngine.Vector2 sizeDelta = (button.transform as global::UnityEngine.RectTransform).sizeDelta;
				return (float)global::System.Math.Sqrt((localPoint.x - vector.x) * (localPoint.x - vector.x) + (localPoint.y - vector.y) * (localPoint.y - vector.y)) <= sizeDelta.x * 0.5f;
			}
			return false;
		}

		public void SetUnitType(MasterPenlightColorModel penlightColor, MasterSubGameCharacterPenlightColorModel subGameCharacterPenlightColor, bool shouldPlayShowAnimation = true, bool isForce = false)
		{
			int index;
			if (penlightColor != null && penlightColor.IsExist)
			{
				if (penlightColor.IsOff)
				{
					global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData = default;
					SetColor(new global::Sekai.Core.VirtualLive.PenlightColorData(penlightColor, null));
					return;
				}
				global::Sekai.UI.UIPartsTabGroup tabGroup = _tabGroup;
				if (tabGroup.CurrentSelectedIndex == 0)
				{
					SetUnitTypeNormalGameCharacter(penlightColor, shouldPlayShowAnimation, isForce);
					return;
				}
				tabGroup.SetSelectedIndex(0);
				index = 0;
			}
			else
			{
				if (subGameCharacterPenlightColor == null || !subGameCharacterPenlightColor.IsExist)
				{
					return;
				}
				global::Sekai.UI.UIPartsTabGroup tabGroup2 = _tabGroup;
				if (tabGroup2.CurrentSelectedIndex == 1)
				{
					SetUnitTypeSubGameCharacter(subGameCharacterPenlightColor, shouldPlayShowAnimation, isForce);
					return;
				}
				tabGroup2.SetSelectedIndex(1);
				index = 1;
			}
			SetDisplayType(index, shouldPlayShowAnimation);
		}

		private void SetUnitTypeNormalGameCharacter(MasterPenlightColorModel color, bool shouldPlayShowAnimation = true, bool isForce = false)
		{
			UnitType unitType = selectedUnitType;
			UnitType unitType2 = color.UnitType;
			if (unitType == unitType2 && !isForce)
			{
				return;
			}
			selectedUnitType = unitType2;
			RefreshList();
			if (shouldPlayShowAnimation)
			{
				Show(shouldShowUnitListButton: false);
			}
			MasterPenlightColorModel masterPenlightColorModel;
			global::UnityEngine.U2D.SpriteAtlas atlas;
			string spriteName;
			global::Sekai.Core.VirtualLive.PenlightColorData colorData;
			if (isForce)
			{
				colorData = currentNormalCharacterColorData;
				masterPenlightColorModel = ((global::Sekai.Core.VirtualLive.PenlightColorData)currentNormalCharacterColorData).MasterPenlightColor;
				atlas = currentNormalCharacterColorData.SpriteAtlas;
				spriteName = ((global::Sekai.Core.VirtualLive.PenlightColorData)currentNormalCharacterColorData).IconImageName;
			}
			else
			{
				colorData = default;
				colorData = new global::Sekai.Core.VirtualLive.PenlightColorData(color, null);
				MasterPenlightColorModel masterPenlightColor = colorData.MasterPenlightColor;
				global::UnityEngine.U2D.SpriteAtlas spriteAtlas = colorData.SpriteAtlas;
				spriteName = colorData.IconImageName;
				atlas = spriteAtlas;
				masterPenlightColorModel = masterPenlightColor;
			}
			SetColor(colorData);
			MasterPenlightColorModel masterPenlightColorModel2;
			if (!isForce)
			{
				masterPenlightColorModel2 = masterPenlightColorModel;
			}
			else
			{
				global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData = default;
				penlightColorData = new global::Sekai.Core.VirtualLive.PenlightColorData(color, null);
				global::UnityEngine.U2D.SpriteAtlas spriteAtlas2 = penlightColorData.SpriteAtlas;
				string iconImageName = penlightColorData.IconImageName;
				masterPenlightColorModel2 = penlightColorData.MasterPenlightColor;
				spriteName = iconImageName;
				atlas = spriteAtlas2;
			}
			unitListButtonIcon.Atlas = atlas;
			unitListButtonIcon.SpriteName = spriteName;
			unitListButtonColor.color = masterPenlightColorModel2.Color;
			global::System.Func<bool> isMultiColorMode = IsMultiColorMode;
			if (isMultiColorMode != null && !isMultiColorMode())
			{
				oppositeSelector.currentNormalCharacterColorData = colorData;
				oppositeSelector.SetUnitType(masterPenlightColorModel, null, shouldPlayShowAnimation: false);
				oppositeSelector.SetColor(colorData);
				if (shouldPlayShowAnimation)
				{
					oppositeSelector.Hide(null, shouldCloseCanvas: false);
				}
			}
		}

		private void SetUnitTypeSubGameCharacter(MasterSubGameCharacterPenlightColorModel color, bool shouldPlayShowAnimation = true, bool isForce = false)
		{
			if ((color.CellType != SubGameCharacterCellType.parent && !isForce) || (selectedSubUnitTypeId == color.PenlightColorDisplayPositionTypeId && !isForce))
			{
				return;
			}
			selectedSubUnitTypeId = color.PenlightColorDisplayPositionTypeId;
			RefreshList();
			if (shouldPlayShowAnimation)
			{
				Show(shouldShowUnitListButton: false);
			}
			MasterSubGameCharacterPenlightColorModel masterSubGameCharacterPenlightColorModel;
			global::UnityEngine.U2D.SpriteAtlas atlas;
			string spriteName;
			global::Sekai.Core.VirtualLive.PenlightColorData colorData;
			if (isForce)
			{
				colorData = currentSubGameCharacterColorData;
				masterSubGameCharacterPenlightColorModel = ((global::Sekai.Core.VirtualLive.PenlightColorData)currentSubGameCharacterColorData).SubGameCharacterPenlightColor;
				atlas = currentSubGameCharacterColorData.SpriteAtlas;
				spriteName = ((global::Sekai.Core.VirtualLive.PenlightColorData)currentSubGameCharacterColorData).IconImageName;
			}
			else
			{
				colorData = default;
				colorData = new global::Sekai.Core.VirtualLive.PenlightColorData(null, color);
				MasterSubGameCharacterPenlightColorModel subGameCharacterPenlightColor = colorData.SubGameCharacterPenlightColor;
				global::UnityEngine.U2D.SpriteAtlas spriteAtlas = colorData.SpriteAtlas;
				spriteName = colorData.IconImageName;
				atlas = spriteAtlas;
				masterSubGameCharacterPenlightColorModel = subGameCharacterPenlightColor;
			}
			SetColor(colorData);
			MasterSubGameCharacterPenlightColorModel masterSubGameCharacterPenlightColorModel2;
			if (!isForce)
			{
				masterSubGameCharacterPenlightColorModel2 = masterSubGameCharacterPenlightColorModel;
			}
			else
			{
				global::Sekai.Core.VirtualLive.PenlightColorData penlightColorData = default;
				penlightColorData = new global::Sekai.Core.VirtualLive.PenlightColorData(null, color);
				global::UnityEngine.U2D.SpriteAtlas spriteAtlas2 = penlightColorData.SpriteAtlas;
				string iconImageName = penlightColorData.IconImageName;
				masterSubGameCharacterPenlightColorModel2 = penlightColorData.SubGameCharacterPenlightColor;
				spriteName = iconImageName;
				atlas = spriteAtlas2;
			}
			unitListButtonIcon.Atlas = atlas;
			unitListButtonIcon.SpriteName = spriteName;
			unitListButtonColor.color = masterSubGameCharacterPenlightColorModel2.UIColor;
			global::System.Func<bool> isMultiColorMode = IsMultiColorMode;
			if (isMultiColorMode != null && !isMultiColorMode())
			{
				oppositeSelector.currentSubGameCharacterColorData = colorData;
				oppositeSelector.SetUnitType(null, masterSubGameCharacterPenlightColorModel, shouldPlayShowAnimation: false);
				oppositeSelector.SetColor(colorData);
				if (shouldPlayShowAnimation)
				{
					oppositeSelector.Hide(null, shouldCloseCanvas: false);
				}
			}
		}

		protected override void RefreshList()
		{
			base.RefreshList();
			((currentDisplayType != DisplayType.Normal) ? subCharacterListView : listView).CreateViewItem(GetCellNum());
			((currentDisplayType != DisplayType.Normal) ? listView : subCharacterListView).CreateViewItem(0);
		}

		public void ResetSelectedIndex()
		{
			SelectedIndex = -1;
		}

		public void SetVisible(bool isVisible)
		{
			if (isVisible)
			{
				gameObject.SetActive(value: true);
				global::DG.Tweening.Tweener tweener = canvasGroup.DOFade(1f, 0.2f);
				global::UnityEngine.Transform transform = unitListButton.transform;
				float x = global::UnityEngine.Vector2.zero.x;
				float y = global::UnityEngine.Vector2.zero.y;
				transform.localScale = new global::UnityEngine.Vector3
				{
					x = x,
					y = y
				};
				global::UnityEngine.Transform transform2 = offButton.transform;
				float x2 = global::UnityEngine.Vector2.zero.x;
				float y2 = global::UnityEngine.Vector2.zero.y;
				transform2.localScale = new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2
				};
				global::UnityEngine.Transform transform3 = multiModeButton.transform;
				float x3 = global::UnityEngine.Vector2.one.x;
				float y3 = global::UnityEngine.Vector2.one.y;
				transform3.localScale = new global::UnityEngine.Vector3
				{
					x = x3,
					y = y3
				};
				centerButton.image.raycastTarget = true;
			}
			else
			{
				global::DG.Tweening.Tweener tweener2 = canvasGroup.DOFade(0f, 0.2f).OnComplete(() =>
				{
					gameObject.SetActive(value: false);
				});
				centerButton.image.raycastTarget = false;
			}
		}

		public void SetMultiMode(bool isMulti)
		{
			multiModeButtonIcon.sprite = ((!isMulti) ? multiModeIconOff : multiModeIconOn);
		}
	}
}
