using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using Sekai.UI.Interface;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public class CanvasMemberListFilterDialog : global::Sekai.Common2ButtonDialog, global::Sekai.UI.Interface.ICanvasMemberListFilterSort
	{
		public enum FilterCanvasFinishType
		{
			All,
			CanvasFinish,
			CanvasNoFinish
		}

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("filterCanvasFinshGroup")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _filterCanvasFinshGroup;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("memberListGroup")]
		private global::UnityEngine.UI.VerticalLayoutGroup _memberListGroup;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("rarityTypeCheckBoxies")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCheckBox[] _rarityTypeCheckBoxies;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("scrollRectFilter")]
		private global::Sekai.UI.CustomScrollRect _scrollRectFilter;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("buttonsRoots")]
		private global::UnityEngine.RectTransform[] _buttonsRoots;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("characterFilterContent")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.CharacterFilterContent _characterFilterContent;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("allCheckBox")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCheckBox _allCheckBox;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("unitCheckBoxes")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCheckBox[] _unitCheckBoxes;

		private global::Sekai.UI.CardListFilterSortSettingData _data = new global::Sekai.UI.CardListFilterSortSettingData();

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UIPartsCharacterIconAndCheckBox> _characterCheckBoxDict;

		private global::System.Collections.Generic.Dictionary<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox> _unitCheckBoxDict;

		public global::Sekai.UI.CardListFilterSortSettingData SettingResult => _data;

		public FilterCanvasFinishType CanvasFinishType { get; set; }

		protected override void Awake()
		{
			base.Awake();
			_filterCanvasFinshGroup.OnSelectedIndexChanged = OnCanvasFinshSelectedIndexChanged;
		}

		public async void Setup(global::Sekai.CardList.FilterUnit filterUnit, global::Sekai.CardList.SortKey sortKey, int[] unCheckedCharacterIds, global::Sekai.CardRarityFilterType[] filterRarity, FilterCanvasFinishType filterCanvasFinishType)
		{
			global::Sekai.UI.CardListFilterSortSettingData data = _data;
			data.FilterUnit = filterUnit;
			data.SortKey = sortKey;
			data.UnCheckedCharacterIds = unCheckedCharacterIds;
			_data.UnCheckedFilterRarityTypes = filterRarity;
			CanvasFinishType = filterCanvasFinishType;
			InitializeComponent();
			_characterFilterContent.ApplySerializeFieldSettings();
		}

		private void SetupCharacterList()
		{
			_characterCheckBoxDict = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UIPartsCharacterIconAndCheckBox>();
			_unitCheckBoxDict = new global::System.Collections.Generic.Dictionary<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox>();
			_allCheckBox.OnPointerClickAction = null;
			global::Sekai.UIPartsCheckBox[] unitCheckBoxes = _unitCheckBoxes;
			long num = 4L;
			int num2 = 4;
			while (num + -4L < unitCheckBoxes.Length)
			{
				global::Sekai.UnitType unitType = global::Sekai.CharacterUtility.FilterTypeToUnitType((global::Sekai.CardList.FilterUnit)(num2 + -3));
				int index = num2 + -4;
				global::Sekai.UnitType unitType2 = unitType;
				_unitCheckBoxes[(nint)(num + -4L)].OnPointerClickAction = null;
				global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter> unitCharacters = global::Sekai.CharacterUtility.GetUnitCharacters(unitType2);
				_unitCheckBoxes[(nint)(num + -4L)].Check = unitCharacters.Any((global::Sekai.MasterGameCharacter character) => !_data.UnCheckedCharacterIds.Contains(character.id));
				global::Sekai.UIPartsCheckBox[] unitCheckBoxes2 = _unitCheckBoxes;
				if ((uint)(num + -4L) >= (uint)unitCheckBoxes2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Dictionary<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox> unitCheckBoxDict = _unitCheckBoxDict;
				if (unitCheckBoxDict == null)
				{
					throw new global::System.NullReferenceException();
				}
				unitCheckBoxDict.Add((global::Sekai.CardList.FilterUnit)(num2 + -3), unitCheckBoxes2[(nint)(num + -4L)]);
				_unitCheckBoxes[(nint)(num + -4L)].OnPointerClickAction = () =>
				{
					CanvasMemberListFilterDialog canvasMemberListFilterDialog = this;
					canvasMemberListFilterDialog.ChangeCheckSelectedUnit(canvasMemberListFilterDialog._unitCheckBoxes[index].Check, unitType2);
				};
				unitCheckBoxes = _unitCheckBoxes;
				num++;
				num2++;
			}
			global::UnityEngine.RectTransform[] buttonsRoots = _buttonsRoots;
			int num3 = 0;
			long num4 = 0L;
			while (num3 < buttonsRoots.Length)
			{
				global::Sekai.UIPartsCharacterIconAndCheckBox[] componentsInChildren = buttonsRoots[(nint)num4].GetComponentsInChildren<global::Sekai.UIPartsCharacterIconAndCheckBox>();
				if (componentsInChildren.Length >= 1)
				{
					long num5 = 0L;
					while (true)
					{
						global::Sekai.UIPartsCharacterIconAndCheckBox child = componentsInChildren[(nint)num5];
						child.OnPointerClickAction = null;
						global::Sekai.UIPartsCharacterIconAndCheckBox uIPartsCharacterIconAndCheckBox = child;
						_characterCheckBoxDict[uIPartsCharacterIconAndCheckBox.CharacterId] = uIPartsCharacterIconAndCheckBox;
						int[] unCheckedCharacterIds = _data.UnCheckedCharacterIds;
						child.Check = unCheckedCharacterIds.All((int characterId) => child.CharacterId != characterId);
						global::Sekai.CardList.FilterUnit filterUnit = (global::Sekai.CardList.FilterUnit)(num3 + 1);
						child.OnPointerClickAction = () =>
						{
							ChangeCheckSelectedCharacter(filterUnit);
						};
						if (num5 + 1L >= componentsInChildren.Length)
						{
							break;
						}
						num5++;
					}
				}
				buttonsRoots = _buttonsRoots;
				num4 = (uint)(num3 + 1);
				num3++;
			}
			_allCheckBox.OnPointerClickAction = null;
			_allCheckBox.Check = _characterCheckBoxDict.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.gameObject.activeInHierarchy).All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check);
			_allCheckBox.OnPointerClickAction = () =>
			{
				ChangeCheckSelectedAll(_allCheckBox.Check);
			};
		}

		private void InitializeComponent()
		{
			SetupCharacterList();
			SetupUnits();
			SetRarityFilterType();
			_filterCanvasFinshGroup.SetSelectedIndexWithoutNotify((int)CanvasFinishType);
			_scrollRectFilter.content.anchoredPosition = global::UnityEngine.Vector2.zero;
		}

		protected override void OnClickOK()
		{
			_data.UnCheckedFilterRarityTypes = GetUnCheckedFilterRarityTypes();
			_data.UnCheckedCharacterIds = GetUnCheckedCharacterIds();
			base.OnClickOK();
		}

		private void SetupUnits()
		{
			global::Sekai.CardList.FilterUnit filterUnit = _data.FilterUnit;
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox> item in _unitCheckBoxDict)
			{
				if (filterUnit switch
				{
					global::Sekai.CardList.FilterUnit.Unit1 => 4, 
					global::Sekai.CardList.FilterUnit.Unit4 => 1, 
					_ => (int)filterUnit, 
				} != (int)item.Key)
				{
					int num;
					if (filterUnit == global::Sekai.CardList.FilterUnit.Unit1)
					{
						num = 4;
					}
					else
					{
						if (filterUnit == global::Sekai.CardList.FilterUnit.Unit4)
						{
							goto IL_011e;
						}
						num = (int)filterUnit;
					}
					if (num != 0)
					{
						goto IL_011e;
					}
				}
				goto IL_017f;
				IL_011e:
				if (item.Key != global::Sekai.CardList.FilterUnit.Unit6)
				{
					item.Value.transform.parent.gameObject.SetActive(value: false);
					continue;
				}
				IL_017f:
				if (item.Value.transform.parent.gameObject.activeSelf)
				{
					continue;
				}
				item.Value.transform.parent.gameObject.SetActive(value: true);
				global::Sekai.UnitType unitType = global::Sekai.CharacterUtility.FilterTypeToUnitType(item.Key);
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> item2 in _characterCheckBoxDict)
				{
					if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(item2.Key).UnitType == unitType)
					{
						item2.Value.Check = true;
					}
				}
				item.Value.Check = true;
			}
			_allCheckBox.Check = _characterCheckBoxDict.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.gameObject.activeInHierarchy).All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check);
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(_memberListGroup.GetComponent<global::UnityEngine.RectTransform>());
		}

		private void SetRarityFilterType()
		{
			int i = 0;
			global::Sekai.UIPartsCheckBox[] rarityTypeCheckBoxies = _rarityTypeCheckBoxies;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int num3 = rarityTypeCheckBoxies.Length;
				if (num >= num3)
				{
					return;
				}
				if ((uint)num >= (uint)num3)
				{
					break;
				}
				global::Sekai.CardRarityFilterType[] unCheckedFilterRarityTypes = _data.UnCheckedFilterRarityTypes;
				rarityTypeCheckBoxies[(nint)num2].Check = unCheckedFilterRarityTypes.All((global::Sekai.CardRarityFilterType type) => i != (int)type);
				int num4 = i;
				i = num4 + 1;
				rarityTypeCheckBoxies = _rarityTypeCheckBoxies;
				num = num4 + 1;
				num2 = (uint)(num4 + 1);
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void OnCanvasFinshSelectedIndexChanged(int index)
		{
			FilterCanvasFinishType filterCanvasFinishType;
			switch (_filterCanvasFinshGroup.SelectedToggle.name)
			{
			case "All":
				CanvasFinishType = FilterCanvasFinishType.All;
				return;
			case "CanvasFinish":
				filterCanvasFinishType = FilterCanvasFinishType.CanvasFinish;
				goto IL_00d1;
			case "CanvasNoFinish":
				{
					filterCanvasFinishType = FilterCanvasFinishType.CanvasNoFinish;
					goto IL_00d1;
				}
				IL_00d1:
				CanvasFinishType = filterCanvasFinishType;
				return;
			}
			object[] array = new object[1];
			string text = _filterCanvasFinshGroup.SelectedToggle.name;
			if (text != null)
			{
				array[0] = text;
				global::CP.LogUtility.LogError("不明なフィルター（属性） name.{0}", array);
			}
			else
			{
				array[0] = text;
				global::CP.LogUtility.LogError("不明なフィルター（属性） name.{0}", array);
			}
		}

		private void ChangeCheckSelectedAll(bool check)
		{
			_allCheckBox.Check = check;
			global::Sekai.UIPartsCheckBox[] unitCheckBoxes = _unitCheckBoxes;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UIPartsCharacterIconAndCheckBox>.Enumerator enumerator;
			if (unitCheckBoxes.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					unitCheckBoxes[(nint)num].Check = check;
					if (num2 + 1 >= unitCheckBoxes.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				enumerator = _characterCheckBoxDict.GetEnumerator();
			}
			else
			{
				enumerator = _characterCheckBoxDict.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.Value.Check = check;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void ChangeCheckSelectedUnit(bool check, global::Sekai.UnitType unit)
		{
			foreach (global::Sekai.UIPartsCharacterIconAndCheckBox value in _characterCheckBoxDict.Values)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(value.CharacterId).UnitType == unit)
				{
					value.Check = check;
				}
			}
			_allCheckBox.Check = _characterCheckBoxDict.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.gameObject.activeInHierarchy).All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check);
		}

		private void ChangeCheckSelectedCharacter(global::Sekai.CardList.FilterUnit filterUnit)
		{
			global::Sekai.UnitType unitType = global::Sekai.CharacterUtility.FilterTypeToUnitType(filterUnit);
			_unitCheckBoxDict[filterUnit].Check = _characterCheckBoxDict.Any((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check && global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(v.Key).UnitType == unitType);
			_allCheckBox.Check = _characterCheckBoxDict.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.gameObject.activeInHierarchy).All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check);
		}

		private int[] GetUnCheckedCharacterIds()
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (global::Sekai.UIPartsCharacterIconAndCheckBox value in _characterCheckBoxDict.Values)
			{
				if (!value.Check)
				{
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					list.Add(value.CharacterId);
				}
			}
			return list.ToArray();
		}

		private global::Sekai.CardRarityFilterType[] GetUnCheckedFilterRarityTypes()
		{
			global::System.Collections.Generic.List<global::Sekai.CardRarityFilterType> list = new global::System.Collections.Generic.List<global::Sekai.CardRarityFilterType>();
			global::Sekai.UIPartsCheckBox[] rarityTypeCheckBoxies = _rarityTypeCheckBoxies;
			int num = 0;
			long num2 = 0L;
			while (num < rarityTypeCheckBoxies.Length)
			{
				if (!rarityTypeCheckBoxies[(nint)num2].Check)
				{
					list.Add((global::Sekai.CardRarityFilterType)num);
					rarityTypeCheckBoxies = _rarityTypeCheckBoxies;
				}
				num++;
				num2++;
			}
			return list.ToArray();
		}
	}
}
