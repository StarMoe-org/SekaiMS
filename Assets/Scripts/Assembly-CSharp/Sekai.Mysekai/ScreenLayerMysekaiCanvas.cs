using System;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai.ContentList;
using Sekai.Mysekai.Inventory;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiCanvas : global::Sekai.ScreenLayer
	{
		public class BootArg : global::Sekai.ScreenLayer.BootArgBase
		{
			public global::Sekai.ApiData.MasterMysekaiBlueprint blueprint { get; private set; }

			public int craftCount { get; private set; }

			public BootArg(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, int craftCount)
			{
				this.blueprint = blueprint;
				this.craftCount = craftCount;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ContentList.MemberContentListSelector _contentListSelector;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.Inventory.CanvasPreview _inventoryPreview;

		private BootArg bootArg;

		private global::Sekai.Mysekai.ContentList.ContentListType selectedContent;

		private int selectedCellIndex;

		private static global::Sekai.Mysekai.ContentList.ContentListType[] ContentListTypes => new global::Sekai.Mysekai.ContentList.ContentListType[1] { global::Sekai.Mysekai.ContentList.ContentListType.Member };

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			if (bootArg != null)
			{
				if (!(bootArg is BootArg))
				{
					ExecuteHarvestLogData().Forget();
					return;
				}
				this.bootArg = bootArg as BootArg;
			}
			ExecuteHarvestLogData().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecuteHarvestLogData()
		{
			if (HarvestUserDataManager.Instance != null)
			{
				await HarvestUserDataManager.Instance.WaitHarvestSync();
			}
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			SetupContentList();
			BootArg bootArg = this.bootArg;
			_inventoryPreview.Initialize(bootArg.blueprint, bootArg.craftCount, Crafted);
			_inventoryPreview.ShowNoneObj();
			_contentListSelector.SelectList.OnExcuteAllCell((global::Sekai.UI.ListViewItem cell, int i) =>
			{
				if (cell is not null && cell is global::Sekai.UI.CardListCell)
				{
					(cell as global::Sekai.UI.CardListCell).SetCheck(flag: false);
				}
			});
			_contentListSelector.SelectList.SetOnCreateCell((int index) =>
			{
				_contentListSelector.SelectList.OnExcutePickCell(index, (global::Sekai.UI.ListViewItem listViewItem, int _) =>
				{
					UpdateSelectContent(listViewItem, selectedCellIndex);
				});
			});
		}

		private void SetupContentList()
		{
			_contentListSelector.Setup(ContentListTypes, SelectContent, isCalcColumnCount: false);
			_contentListSelector.OnSelectContentType = (int _) =>
			{
				if (selectedContent != ContentListTypes[_])
				{
					global::Sekai.Mysekai.ContentList.ContentListType contentListType = ContentListTypes[_];
					global::Sekai.Mysekai.ContentList.MemberContentListSelector contentListSelector = _contentListSelector;
					selectedContent = contentListType;
					contentListSelector.SelectFirstItem();
				}
			};
			selectedContent = _contentListSelector.SelectList.contentListType;
		}

		private void SetupInventoryContent(object obj)
		{
			_inventoryPreview.UpdateView(obj, selectedContent).Forget();
			global::Sekai.Mysekai.ContentList.ContentListBase selectList = _contentListSelector.SelectList;
			if (selectList is not null && selectList is global::Sekai.Mysekai.ContentList.MemberContentList)
			{
				(selectList as global::Sekai.Mysekai.ContentList.MemberContentList).SetOnCanvasTabSelected(SelectedCanvasTab);
			}
		}

		private void Crafted()
		{
			global::Sekai.ScreenManager.Instance.BackUIScreen();
		}

		private void SelectedCanvasTab(bool isSelect)
		{
			_inventoryPreview.OnCanvasTabSelected(isSelect);
		}

		private void SelectContent(global::Sekai.Mysekai.ContentList.ContentListBase contentListBase, object obj, int selectIndex)
		{
			if (contentListBase != _contentListSelector.SelectList)
			{
				return;
			}
			selectedCellIndex = selectIndex;
			SetupInventoryContent(obj);
			_contentListSelector.SelectList.OnExcuteAllCell((global::Sekai.UI.ListViewItem listViewItem, int _) =>
			{
				this.UpdateSelectContent(listViewItem, selectIndex);
			});
		}

		private void UpdateSelectContent(global::Sekai.UI.ListViewItem cell, int selectIndex)
		{
			if (cell is not null && cell is global::Sekai.UI.CardListCell)
			{
				global::Sekai.UI.CardListCell cardListCell = cell as global::Sekai.UI.CardListCell;
				cardListCell.SetCheck(cardListCell.CurrentIndex == selectIndex);
			}
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			_inventoryPreview.Release();
		}

		protected override void OnExitScene()
		{
		}
	}
}
