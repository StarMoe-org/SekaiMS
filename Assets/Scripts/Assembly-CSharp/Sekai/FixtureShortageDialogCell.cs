using CP;
using Sekai.ApiData;
using Sekai.Mysekai;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class FixtureShortageDialogCell : global::Sekai.UI.ListViewItem
	{
		public class FixtureShortageDialogCellData
		{
			public int MysekaiFixtureId;

			public int TextureId;

			public int Quantity;

			public FixtureShortageDialogCellData(global::Sekai.ApiData.UserMysekaiFixtureLayout layout, int quantity)
			{
				int mysekaiFixtureId = layout.mysekaiFixtureId;
				int textureId = layout.textureId;
				Quantity = quantity;
				MysekaiFixtureId = mysekaiFixtureId;
				TextureId = textureId;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.UIPartsFixtureThumbnail _thumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _shortageText;

		public void Setup(FixtureShortageDialogCellData data)
		{
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = new global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData(data.MysekaiFixtureId, data.TextureId, 0);
			_thumbnail.Setup(fixtureThumbnailData, global::Sekai.UI.SeType.None);
			_thumbnail.VisibleInnerText = false;
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(data.MysekaiFixtureId);
			_nameText.SetText(masterFixture?.name);
			_shortageText.SetText(data.Quantity.ToString());
		}
	}
}
