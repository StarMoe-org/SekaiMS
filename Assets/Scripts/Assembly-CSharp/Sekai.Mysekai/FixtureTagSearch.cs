using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class FixtureTagSearch : global::UnityEngine.MonoBehaviour
	{
		private const int MAX_TAG_DISPLAY_COUNT = 50;

		private const int MAX_TAG_SETTING_COUNT = 5;

		[global::UnityEngine.SerializeField]
		private global::Sekai.FreeWordFilterContent _freeWordFilter;

		[global::UnityEngine.SerializeField]
		private MysekaiFixtureSearchSelectedTag _selectedTag;

		[global::UnityEngine.SerializeField]
		private HashTagList _hashTagList;

		[global::UnityEngine.SerializeField]
		private HashTagList _seriesHashTagList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSortOrder _seriesSortOrder;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _notCreatedFilterObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCheckBox _notCreatedFilterCheckBox;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _freeWordText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _freeWordPlaceholder;

		internal MysekaiFixtureFilteredData _filteredData;

		public void Setup(MysekaiFixtureFilteredData filteredData, bool isShowNotCreatedFilter)
		{
			_filteredData = filteredData;
			SetupFreeWordFilter();
			MysekaiFixtureFilteredData filteredData2 = _filteredData;
			_seriesSortOrder.Setup(filteredData2.SeriesSortOrderBy, OnChangeSeriesSortOrderBy);
			_selectedTag.Init();
			_freeWordFilter.IsInputFieldTextEmptyHide = true;
			SetupNotCreatedFilterCheckBox(isShowNotCreatedFilter);
			Refresh();
		}

		private void SetupFreeWordFilter()
		{
			MysekaiFixtureFilteredData filteredData = _filteredData;
			_freeWordFilter.SetText(filteredData.Word);
			_freeWordFilter.OnFiltered = OnFiltered;
		}

		private void SetupNotCreatedFilterCheckBox(bool isShowNotCreatedFilter)
		{
			_notCreatedFilterObj.SetActive(isShowNotCreatedFilter);
			global::Sekai.UIPartsCheckBox notCreatedFilterCheckBox = _notCreatedFilterCheckBox;
			MysekaiFixtureFilteredData filteredData = _filteredData;
			notCreatedFilterCheckBox.Toggle.isOn = filteredData.IsNotCreatedFilter;
			_notCreatedFilterCheckBox.OnCheckValueChanged = OnChangeNotCreatedFilter;
		}

		private void RefreshHashTagData()
		{
			HashTagList hashTagList;
			int[] tagIds;
			global::Sekai.ApiData.MasterMysekaiFixtureTag[] hashTags;
			global::System.Action<global::Sekai.UI.UIPartsHashTagViewModel> onSelectTag;
			if (_filteredData.Word.IsNullOrEmpty())
			{
				hashTagList = _hashTagList;
				tagIds = _filteredData.TagIds;
				hashTags = global::System.Array.Empty<global::Sekai.ApiData.MasterMysekaiFixtureTag>();
				onSelectTag = OnSelectTag;
			}
			else
			{
				hashTags = MysekaiFixtureTagUtility.GetMasterMysekaiFixtureTags(_filteredData.Word).Take(50).ToArray();
				tagIds = _filteredData.TagIds;
				hashTagList = _hashTagList;
				onSelectTag = OnSelectTag;
			}
			hashTagList.SetupData(hashTags, tagIds, onSelectTag);
		}

		private void RefreshSeriesHashTagData()
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiFixtureTag> source = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTags.Where((global::Sekai.ApiData.MasterMysekaiFixtureTag x) => x.IsSeries);
			if (_filteredData.SeriesSortOrderBy != global::Sekai.SortOrderBy.Asc)
			{
				source = source.Reverse();
			}
			_seriesHashTagList.SetupData(source.ToArray(), _filteredData.TagIds, OnSelectSeriesTag);
		}

		public void RefreshView(bool resetScrollPosition = false)
		{
			RefreshFilterView();
			RefreshTagListView(resetScrollPosition);
		}

		internal void RefreshFilterView()
		{
			global::Sekai.UI.UIPartsHashTagViewModel[] viewModels = MysekaiFixtureTagUtility.CreateHashTagViewModel(_filteredData.TagIds, isHighlighted: true, OnSelectedTag);
			_selectedTag.UpdateTags(viewModels);
		}

		internal void RefreshTagListView(bool resetScrollPosition)
		{
			_hashTagList.RefreshListView(resetScrollPosition);
			_seriesHashTagList.RefreshListView();
		}

		private void Refresh(bool resetScrollPosition = false)
		{
			RefreshHashTagData();
			RefreshSeriesHashTagData();
			RefreshFilterView();
			RefreshTagListView(resetScrollPosition);
			MysekaiFixtureFilteredData filteredData = _filteredData;
			_freeWordFilter.SetText(filteredData.Word);
			int[] tagIds = _filteredData.TagIds;
			global::Sekai.FreeWordFilterContent freeWordFilter;
			if (tagIds != null)
			{
				int num = tagIds.Length;
				freeWordFilter = _freeWordFilter;
				if (num >= 5)
				{
					freeWordFilter.SetText(string.Empty);
					_freeWordFilter.SetEnable(enable: false);
					_freeWordPlaceholder.SetActive(value: false);
					return;
				}
			}
			else
			{
				freeWordFilter = _freeWordFilter;
			}
			freeWordFilter.SetEnable(enable: true);
			_freeWordPlaceholder.SetActive(value: true);
			_freeWordText.transform.SetAsLastSibling();
			_freeWordPlaceholder.transform.SetAsLastSibling();
		}

		public void OnFinishOpenAnimation()
		{
			RefreshFilterView();
			RefreshTagListView(resetScrollPosition: false);
		}

		private void OnFiltered(string freeWord)
		{
			_filteredData.Word = freeWord;
			Refresh(resetScrollPosition: true);
		}

		private void OnSelectedTag(global::Sekai.UI.UIPartsHashTagViewModel model)
		{
			_filteredData.RemoveTag(model.TagId);
			Refresh();
		}

		private void OnSelectTag(global::Sekai.UI.UIPartsHashTagViewModel viewModel)
		{
			SwitchRegisterTag(viewModel.TagId);
			_filteredData.Word = "";
			Refresh(resetScrollPosition: true);
		}

		private void OnSelectSeriesTag(global::Sekai.UI.UIPartsHashTagViewModel viewModel)
		{
			SwitchRegisterTag(viewModel.TagId);
			Refresh();
		}

		private void SwitchRegisterTag(int tagId)
		{
			bool flag = _filteredData.Contains(tagId);
			MysekaiFixtureFilteredData filteredData = _filteredData;
			if (flag)
			{
				filteredData.RemoveTag(tagId);
			}
			else if (filteredData.TagIds.Length <= 4)
			{
				filteredData.AddTag(tagId);
			}
		}

		private void OnChangeNotCreatedFilter(bool isOn)
		{
			_freeWordFilter.SetText("");
			_filteredData.IsNotCreatedFilter = isOn;
		}

		private void OnChangeSeriesSortOrderBy(global::Sekai.SortOrderBy sortOrder)
		{
			_filteredData.SeriesSortOrderBy = sortOrder;
			Refresh();
		}

		public void Close()
		{
			Dispose();
		}

		public void Dispose()
		{
			_freeWordFilter.OnFiltered = null;
		}

		public int[] GetTagIds()
		{
			return _filteredData.TagIds;
		}

		public bool GetIsNotCreatedFilter()
		{
			return _filteredData.IsNotCreatedFilter;
		}
	}
}
