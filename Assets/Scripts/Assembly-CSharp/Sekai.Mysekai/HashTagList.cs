using System;
using System.Collections.Generic;
using System.Linq;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public sealed class HashTagList : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller _scroller;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsHashTagGroup _hashTagGroupTemplate;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsHashTag _hashTagTemplate;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _noneText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ScrollRect _scrollRect;

		private global::Sekai.UI.UIPartsHashTagViewModel[][] _hashTagViewModelGroupList;

		public void SetupData(global::Sekai.ApiData.MasterMysekaiFixtureTag[] hashTags, int[] selectedTagIds, global::System.Action<global::Sekai.UI.UIPartsHashTagViewModel> onSelectTag)
		{
			_hashTagViewModelGroupList = CreateHashTagGroupList(hashTags)?.Select((global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureTag> x) => MysekaiFixtureTagUtility.CreateHashTagViewModels(x, selectedTagIds, onSelectTag)).ToArray();
		}

		private global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureTag>> CreateHashTagGroupList(global::Sekai.ApiData.MasterMysekaiFixtureTag[] hashTags)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureTag>> list;
			if (hashTags.IsNullOrEmpty())
			{
				list = null;
			}
			else
			{
				_hashTagGroupTemplate.gameObject.SetActive(value: true);
				_hashTagTemplate.gameObject.SetActive(value: true);
				list = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureTag>>();
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureTag> list2 = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureTag>();
				if (hashTags.Length >= 1)
				{
					long num = 0L;
					float num2 = 0f;
					int num3 = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterMysekaiFixtureTag masterMysekaiFixtureTag = hashTags[(nint)num];
						float num4 = CalculateHashTagWidth(masterMysekaiFixtureTag.name);
						if (num2 + num4 > _hashTagGroupTemplate.GetWidth())
						{
							list.Add(list2);
							list2 = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureTag>();
							num2 = 0f;
						}
						list2.Add(masterMysekaiFixtureTag);
						if (num3 + 1 >= hashTags.Length)
						{
							break;
						}
						num = (uint)(num3 + 1);
						num2 = num4 + num2;
						num3++;
					}
				}
				list.Add(list2);
				_hashTagGroupTemplate.gameObject.SetActive(value: false);
				_hashTagTemplate.gameObject.SetActive(value: false);
			}
			return list;
		}

		private float CalculateHashTagWidth(string hashTag)
		{
			_hashTagTemplate.SetTagText(hashTag);
			_hashTagTemplate.ApplyLayout();
			return _hashTagTemplate.GetWidth() + _hashTagGroupTemplate.GetLayoutSpacing();
		}

		private bool NeedsAddGroup(float sumWidth, float hashTagWidth)
		{
			return sumWidth + hashTagWidth > _hashTagGroupTemplate.GetWidth();
		}

		public void RefreshListView(bool resetScrollPosition = false)
		{
			bool flag = _hashTagViewModelGroupList.IsNullOrEmpty();
			global::Sekai.FixedSizeReuseScroller scroller = _scroller;
			if (flag)
			{
				scroller.Refresh(0);
				_noneText.Show();
			}
			else
			{
				scroller.onUpdateItem.RemoveAllListeners();
				_scroller.onUpdateItem.AddListener(OnUpdateItem);
				global::Sekai.UI.UIPartsHashTagViewModel[][] hashTagViewModelGroupList = _hashTagViewModelGroupList;
				_scroller.Refresh(hashTagViewModelGroupList.Length, resetScrollPosition);
				_noneText.Hide();
			}
			UpdateEnabledScroll();
		}

		private void UpdateEnabledScroll()
		{
			global::Sekai.UIUtility.UpdateEnalbeScroll(_scrollRect);
		}

		private void OnUpdateItem(int dataIndex, int itemIndex, global::UnityEngine.GameObject instance)
		{
			global::Sekai.UI.UIPartsHashTagGroup component = instance.GetComponent<global::Sekai.UI.UIPartsHashTagGroup>();
			if (component != null)
			{
				component.Setup(_hashTagViewModelGroupList[dataIndex].ToArray());
			}
		}
	}
}
