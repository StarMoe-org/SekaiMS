using System.Collections.Generic;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.Inventory
{
	public class DescriptionView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.PageChanger pageChanger;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton leftButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton rightButton;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.DescriptionCell.SlideData> slideDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.DescriptionCell.SlideData>();

		public void Setup(string flavorText)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.DescriptionCell.SlideData> list = slideDataList;
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list = slideDataList;
			}
			DescriptionCell.SlideData slideData = new DescriptionCell.SlideData();
			slideData.Description = flavorText;
			slideData.IsDescription = true;
			list.Add(slideData);
			Init();
		}

		public void Setup(int resourceId, string resourceType, string flavorText, global::System.Collections.Generic.List<int> siteIds)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.DescriptionCell.SlideData> list = slideDataList;
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list = slideDataList;
			}
			DescriptionCell.SlideData slideData = new DescriptionCell.SlideData();
			slideData.Description = flavorText;
			slideData.IsDescription = true;
			list.Add(slideData);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.DescriptionCell.SlideData> list2 = slideDataList;
			DescriptionCell.SlideData slideData2 = new DescriptionCell.SlideData();
			slideData2.IsDescription = false;
			slideData2.MysekaiSiteIds = siteIds;
			slideData2.ResourceType = resourceType;
			slideData2.ResourceId = resourceId;
			list2.Add(slideData2);
			Init();
		}

		public void Setup(string flavorText, global::Sekai.UI.UIPartsHashTagViewModel[] hashTagViewModels)
		{
			SetSlideData(flavorText, hashTagViewModels);
			Init();
		}

		public void Setup(global::Sekai.UI.UIPartsHashTagViewModel[] hashTagViewModels)
		{
			SetSlideData(hashTagViewModels);
			Init();
		}

		private void SetSlideData(global::Sekai.UI.UIPartsHashTagViewModel[] hashTagViewModels)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.DescriptionCell.SlideData> list = slideDataList;
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list = slideDataList;
			}
			DescriptionCell.SlideData slideData = new DescriptionCell.SlideData();
			slideData.HashTagViewModels = hashTagViewModels;
			slideData.IsDescription = false;
			list.Add(slideData);
		}

		private void SetSlideData(string flavorText, global::Sekai.UI.UIPartsHashTagViewModel[] hashTagViewModels)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.DescriptionCell.SlideData> list = slideDataList;
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list = slideDataList;
			}
			DescriptionCell.SlideData slideData = new DescriptionCell.SlideData();
			slideData.Description = flavorText;
			slideData.IsDescription = true;
			list.Add(slideData);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.DescriptionCell.SlideData> list2 = slideDataList;
			DescriptionCell.SlideData slideData2 = new DescriptionCell.SlideData();
			slideData2.HashTagViewModels = hashTagViewModels;
			slideData2.IsDescription = false;
			list2.Add(slideData2);
		}

		public void Refresh(global::Sekai.UI.UIPartsHashTagViewModel[] hashTagViewModels)
		{
			SetSlideData(hashTagViewModels);
			pageChanger.Refresh();
		}

		public void Refresh(string flavorText, global::Sekai.UI.UIPartsHashTagViewModel[] hashTagViewModels)
		{
			SetSlideData(flavorText, hashTagViewModels);
			pageChanger.Refresh();
		}

		private void Init()
		{
			pageChanger.OnCreateCell = OnCreateCell;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.DescriptionCell.SlideData> list = slideDataList;
			pageChanger.Setup(list.Count);
			pageChanger.SetPage(0);
			pageChanger.enabled = false;
			global::Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener(leftButton, pageChanger.Prev);
			rightButton.RemoveAllAndAddListener(pageChanger.Next);
			leftButton.gameObject.SetActive(slideDataList.Count > 1);
			rightButton.gameObject.SetActive(slideDataList.Count > 1);
		}

		private void OnCreateCell(global::Sekai.UI.PageChangerCell pageChangerCell, int index)
		{
			(pageChangerCell as DescriptionCell).Setup(slideDataList[index]);
		}
	}
}
