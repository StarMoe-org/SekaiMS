using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai.Mysekai
{
	public class HarvestCollectItemNoticeCell : global::UnityEngine.MonoBehaviour, ISlideNoticeCell
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _itemNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _itemGetCountText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _newObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _rareEffect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _itemLimitText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _iconLoader;

		public void Refresh(HarvestCollectItemNoticeViewData viewData)
		{
			_itemNameText.text = viewData.ItemName;
			SetCount(viewData.GetCount);
			LoadItemImage(viewData).Forget();
		}

		public void Setup(NoticeViewDataBase harvestCollectItemNoticeViewData)
		{
			if (harvestCollectItemNoticeViewData != null && harvestCollectItemNoticeViewData is HarvestCollectItemNoticeViewData && harvestCollectItemNoticeViewData is HarvestCollectItemNoticeViewData harvestCollectItemNoticeViewData2)
			{
				_itemNameText.text = harvestCollectItemNoticeViewData2.ItemName;
				_newObject.SetActive(harvestCollectItemNoticeViewData2.IsNew);
				SetCount(harvestCollectItemNoticeViewData2.GetCount);
				SetupLimit(harvestCollectItemNoticeViewData2.IsLimit);
				SetupEffect(harvestCollectItemNoticeViewData2.IsRare);
				LoadItemImage(harvestCollectItemNoticeViewData2).Forget();
			}
		}

		private void SetupEffect(bool isRare)
		{
			_rareEffect.SetActive(value: false);
			if (isRare)
			{
				global::CP.SystemUtility.DelayCall(global::CP.SingletonMonoBehaviour<global::CP.SingletonManager>.Instance, () =>
				{
					_rareEffect.SetActive(value: true);
				}, 0.15f);
			}
		}

		private void SetCount(int current)
		{
			_itemGetCountText.text = "×" + (int)current;
		}

		private void SetupLimit(bool isLimit)
		{
			_itemLimitText.gameObject.SetActive(isLimit);
			_itemNameText.gameObject.SetActive(!isLimit);
			_itemGetCountText.color = global::Sekai.PaletteUtility.GetColor(isLimit ? global::uPalette.Generated.ColorEntry.text_rd : global::uPalette.Generated.ColorEntry.text_pk);
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoadItemImage(HarvestCollectItemNoticeViewData viewData)
		{
			string imageAssetBundleName = viewData.ImageAssetBundleName;
			if (imageAssetBundleName != null)
			{
				string imageResourceName = viewData.ImageResourceName;
				if (imageResourceName != null)
				{
					await _iconLoader.LoadAsync(imageAssetBundleName, imageResourceName);
					return;
				}
			}
			_iconLoader.gameObject.SetActive(value: false);
		}

		public void Open()
		{
		}

		public void Close()
		{
		}

		public void Sleep()
		{
			gameObject.SetActive(value: false);
		}

		public void Wakeup()
		{
			gameObject.SetActive(value: true);
		}

		private void SetupIconObject()
		{
		}
	}
}
