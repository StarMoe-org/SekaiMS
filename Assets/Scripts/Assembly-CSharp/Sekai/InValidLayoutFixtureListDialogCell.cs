using CP;
using Sekai.ApiData;
using Sekai.Mysekai;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class InValidLayoutFixtureListDialogCell : global::Sekai.UI.ListViewItem
	{
		public class InValidFixtureListDialogCellData
		{
			public int MysekaiFixtureId;

			public int TextureId;

			public int Quantity;

			public InValidFixtureListDialogCellData(int mysekaiFixtureId, int textureId)
			{
				MysekaiFixtureId = mysekaiFixtureId;
				TextureId = textureId;
				Quantity = 0;
			}

			public void AddQuantity(int quantity)
			{
				Quantity += quantity;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.UIPartsFixtureThumbnail _thumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _quantityText;

		public void Setup(InValidFixtureListDialogCellData data)
		{
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = new global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData(data.MysekaiFixtureId, data.TextureId, 0);
			_thumbnail.Setup(fixtureThumbnailData, global::Sekai.UI.SeType.None);
			_thumbnail.VisibleInnerText = false;
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(data.MysekaiFixtureId);
			_nameText.SetText(masterFixture?.name);
			_quantityText.SetText(data.Quantity.ToString());
		}
	}
}
