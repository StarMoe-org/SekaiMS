using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class BGMVocalCharacterContent : global::UnityEngine.MonoBehaviour
	{
		private const float CHARA_BOX_ONLY_LINE_POS_X = 4f;

		private const float CHARA_BOX_ONLY_BOX_ROOT_POS_X = 12f;

		[global::UnityEngine.SerializeField]
		private bool _isGameCharacterUnit;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform[] buttonsRoots;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UIPartsCharacterIconAndCheckBox> characterCheckBoxDict;

		private global::System.Collections.Generic.Dictionary<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox> unitCheckBoxDict;

		private int[] _fixedCharacterIds;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCheckBox allCheckBox;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCheckBox _otherCheckBox;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCheckBox[] unitCheckBoxes;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform[] lines;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] logos;

		private bool _isExistOther => _otherCheckBox != null;

		public void ApplySerializeFieldSettings()
		{
			buttonsRoots.SelectMany((global::UnityEngine.RectTransform buttonRoot) => buttonRoot.GetComponentsInChildren<global::Sekai.UIPartsCharacterIconAndCheckBox>()).ForEach((global::Sekai.UIPartsCharacterIconAndCheckBox checkBox) =>
			{
				checkBox.ApplySerializeFieldSetting();
			});
		}

		public void Setup(int[] enableCharacterIds, int[] fixedCharacterIds = null, bool isOtherChecked = true)
		{
			characterCheckBoxDict = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UIPartsCharacterIconAndCheckBox>();
			unitCheckBoxDict = new global::System.Collections.Generic.Dictionary<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox>();
			global::Sekai.UIPartsCheckBox[] array = unitCheckBoxes;
			long num = 4L;
			int num2 = 4;
			while (num + -4L < array.Length)
			{
				global::Sekai.UnitType unitType = global::Sekai.CharacterUtility.FilterTypeToUnitType((global::Sekai.CardList.FilterUnit)(num2 + -3));
				int index = num2 + -4;
				global::Sekai.UnitType unitType2 = unitType;
				unitCheckBoxes[(nint)(num + -4L)].OnPointerClickAction = null;
				global::Sekai.UIPartsCharacterIconAndCheckBox[] componentsInChildren = buttonsRoots[(nint)(num + -4L)].GetComponentsInChildren<global::Sekai.UIPartsCharacterIconAndCheckBox>();
				global::Sekai.UIPartsCheckBox[] array2 = unitCheckBoxes;
				if ((uint)(num + -4L) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)(num + -4L)].Check = componentsInChildren.Any((global::Sekai.UIPartsCharacterIconAndCheckBox child) => enableCharacterIds.Any((int enableCharacterId) => child.CharacterId == enableCharacterId));
				global::Sekai.UIPartsCheckBox[] array3 = unitCheckBoxes;
				if ((uint)(num + -4L) >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Dictionary<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox> dictionary = unitCheckBoxDict;
				if (dictionary == null)
				{
					throw new global::System.NullReferenceException();
				}
				dictionary.Add((global::Sekai.CardList.FilterUnit)(num2 + -3), array3[(nint)(num + -4L)]);
				unitCheckBoxes[(nint)(num + -4L)].OnPointerClickAction = () =>
				{
					BGMVocalCharacterContent bGMVocalCharacterContent = this;
					bGMVocalCharacterContent.ChangeCheckSelectedUnit(bGMVocalCharacterContent.unitCheckBoxes[index].Check, unitType2);
				};
				array = unitCheckBoxes;
				num++;
				num2++;
			}
			_fixedCharacterIds = fixedCharacterIds;
			SetupCharacterCheckBox(enableCharacterIds);
			SetOtherCheckBox(isOtherChecked);
			allCheckBox.Check = IsAllCheck();
			allCheckBox.OnPointerClickAction = () =>
			{
				BGMVocalCharacterContent bGMVocalCharacterContent = this;
				bGMVocalCharacterContent.ChangeCheckSelectedAll(bGMVocalCharacterContent.allCheckBox.Check);
			};
			if (!_isExistOther)
			{
				return;
			}
			_otherCheckBox.OnPointerClickAction = () =>
			{
				BGMVocalCharacterContent bGMVocalCharacterContent = this;
				bGMVocalCharacterContent.allCheckBox.Check = bGMVocalCharacterContent.IsAllCheck();
				global::Sekai.UIPartsCheckBox[] array4 = unitCheckBoxes;
				global::Sekai.CardList.FilterUnit filterUnit = global::Sekai.CharacterUtility.UnitTypeToFilterType(global::Sekai.UnitType.piapro);
				if ((uint)(filterUnit + -1) >= (uint)array4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				BGMVocalCharacterContent bGMVocalCharacterContent2 = this;
				if (bGMVocalCharacterContent2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				array4[(int)(filterUnit + -1)].Check = bGMVocalCharacterContent2.GetOtherChecked();
			};
		}

		public void UpdateByFilterUnit(global::Sekai.CardList.FilterUnit filterUnit)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.CardList.FilterUnit, global::Sekai.UIPartsCheckBox> item in unitCheckBoxDict)
			{
				if (filterUnit != global::Sekai.CardList.FilterUnit.All && item.Key != filterUnit && item.Key != global::Sekai.CardList.FilterUnit.Unit6)
				{
					item.Value.transform.parent.gameObject.SetActive(value: false);
				}
				else
				{
					if (item.Value.transform.parent.gameObject.activeSelf)
					{
						continue;
					}
					item.Value.transform.parent.gameObject.SetActive(value: true);
					global::Sekai.UnitType unitType = global::Sekai.CharacterUtility.FilterTypeToUnitType(item.Key);
					foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> item2 in characterCheckBoxDict)
					{
						if (GetUnitType(item2.Key) == unitType)
						{
							item2.Value.Check = true;
						}
					}
					item.Value.Check = true;
				}
			}
			allCheckBox.Check = characterCheckBoxDict.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.gameObject.activeInHierarchy).All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check);
		}

		private void SetupCharacterCheckBox(int[] enableCharacterIds)
		{
			global::UnityEngine.RectTransform[] array = buttonsRoots;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				global::Sekai.UIPartsCharacterIconAndCheckBox[] componentsInChildren = array[(nint)num2].GetComponentsInChildren<global::Sekai.UIPartsCharacterIconAndCheckBox>();
				if (componentsInChildren.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						global::Sekai.UIPartsCharacterIconAndCheckBox uIPartsCharacterIconAndCheckBox = componentsInChildren[(nint)num3];
						uIPartsCharacterIconAndCheckBox.OnPointerClickAction = null;
						characterCheckBoxDict[uIPartsCharacterIconAndCheckBox.CharacterId] = uIPartsCharacterIconAndCheckBox;
						uIPartsCharacterIconAndCheckBox.ApplySerializeFieldSetting();
						uIPartsCharacterIconAndCheckBox.SetEnableCheckBox(!IsFixedCharacter(uIPartsCharacterIconAndCheckBox.CharacterId));
						if (enableCharacterIds.Length >= 1)
						{
							long num5 = 0L;
							int num6 = 0;
							while (true)
							{
								int num7 = enableCharacterIds[(nint)num5];
								if (uIPartsCharacterIconAndCheckBox.CharacterId != num7)
								{
									uIPartsCharacterIconAndCheckBox.Check = false;
									if (num6 + 1 >= enableCharacterIds.Length)
									{
										break;
									}
									num5 = (uint)(num6 + 1);
									num6++;
									continue;
								}
								uIPartsCharacterIconAndCheckBox.Check = true;
								break;
							}
						}
						global::Sekai.CardList.FilterUnit filterUnit = (global::Sekai.CardList.FilterUnit)(num + 1);
						uIPartsCharacterIconAndCheckBox.OnPointerClickAction = () =>
						{
							ChangeCheckSelectedCharacter(filterUnit);
						};
						if (num4 + 1 >= componentsInChildren.Length)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
					}
				}
				array = buttonsRoots;
				num2 = (uint)(num + 1);
				num++;
			}
		}

		private bool IsFixedCharacter(int characterId)
		{
			if (_fixedCharacterIds.IsNullOrEmpty())
			{
				return false;
			}
			return _fixedCharacterIds.Contains(characterId);
		}

		private void ChangeCheckSelectedAll(bool check)
		{
			allCheckBox.Check = check;
			SetOtherCheckBox(check);
			global::Sekai.UIPartsCheckBox[] array = unitCheckBoxes;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UIPartsCharacterIconAndCheckBox>.Enumerator enumerator;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].Check = check;
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				enumerator = characterCheckBoxDict.GetEnumerator();
			}
			else
			{
				enumerator = characterCheckBoxDict.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					ChangeCheckSelectedCharacter(enumerator.Current, check);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void ChangeCheckSelectedUnit(bool check, global::Sekai.UnitType unit)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> item in characterCheckBoxDict)
			{
				if (GetUnitType(item.Key) == unit)
				{
					ChangeCheckSelectedCharacter(item, check);
				}
			}
			if (unit == global::Sekai.UnitType.piapro)
			{
				SetOtherCheckBox(check);
			}
			allCheckBox.Check = IsAllCheck();
		}

		private void ChangeCheckSelectedCharacter(global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> characterIconPair, bool check)
		{
			bool flag = IsFixedCharacter(characterIconPair.Key);
			if (characterIconPair.Value is null)
			{
				throw new global::System.NullReferenceException();
			}
			characterIconPair.Value.Check = flag || check;
		}

		private void ChangeCheckSelectedCharacter(global::Sekai.CardList.FilterUnit filterUnit)
		{
			global::Sekai.UnitType unitType = global::Sekai.CharacterUtility.FilterTypeToUnitType(filterUnit);
			unitCheckBoxDict[filterUnit].Check = characterCheckBoxDict.Any((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check && GetUnitType(v.Key) == unitType);
			allCheckBox.Check = IsAllCheck();
		}

		public void HideUnit()
		{
			global::Sekai.UIPartsCheckBox[] array = unitCheckBoxes;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].gameObject.SetActive(value: false);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::UnityEngine.GameObject[] array2 = logos;
			if (array2.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					array2[(nint)num3].SetActive(value: false);
					if (num4 + 1 >= array2.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			global::UnityEngine.RectTransform[] array3 = lines;
			if (array3.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					global::UnityEngine.RectTransform rectTransform = array3[(nint)num5];
					global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
					rectTransform.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = 4f,
						y = anchoredPosition.y
					};
					if (num6 + 1 >= array3.Length)
					{
						break;
					}
					num5 = (uint)(num6 + 1);
					num6++;
				}
			}
			global::UnityEngine.RectTransform[] array4 = buttonsRoots;
			if (array4.Length < 1)
			{
				return;
			}
			long num7 = 0L;
			int num8 = 0;
			while (true)
			{
				global::UnityEngine.RectTransform rectTransform2 = array4[(nint)num7];
				global::UnityEngine.Vector2 anchoredPosition2 = rectTransform2.anchoredPosition;
				rectTransform2.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = 12f,
					y = anchoredPosition2.y
				};
				if (num8 + 1 >= array4.Length)
				{
					break;
				}
				num7 = (uint)(num8 + 1);
				num8++;
			}
		}

		public int[] GetUnCheckedIds()
		{
			return (from uiparts in characterCheckBoxDict.Values
				where !uiparts.Check
				select uiparts.CharacterId).ToArray();
		}

		public bool GetOtherChecked()
		{
			if (_isExistOther)
			{
				return _otherCheckBox.Check;
			}
			return true;
		}

		private void SetOtherCheckBox(bool check)
		{
			if (_isExistOther)
			{
				_otherCheckBox.Check = check;
			}
		}

		private bool IsAllCheck()
		{
			if (GetOtherChecked())
			{
				return characterCheckBoxDict.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.gameObject.activeInHierarchy).All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check);
			}
			return false;
		}

		private global::Sekai.UnitType GetUnitType(int characterId)
		{
			bool isGameCharacterUnit = _isGameCharacterUnit;
			global::Sekai.MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			if (isGameCharacterUnit)
			{
				return instance.GetMasterGameCharacterUnit(characterId).UnitType;
			}
			return instance.GetMasterGameCharacter(characterId).UnitType;
		}

		public void SetCheckValueByToggleEnabled()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> item in characterCheckBoxDict)
			{
				item.Value.SetCheckValueByToggleEnabled();
			}
			allCheckBox.Check = GetOtherChecked() && characterCheckBoxDict.All((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UIPartsCharacterIconAndCheckBox> v) => v.Value.Check);
		}
	}
}
