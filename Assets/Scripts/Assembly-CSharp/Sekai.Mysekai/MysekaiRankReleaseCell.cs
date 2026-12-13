using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiRankReleaseCell : global::UnityEngine.MonoBehaviour
	{
		public struct CellData
		{
			public string AssetBundleName;

			public string Description;

			public CellData(string assetBundleName, string description)
			{
				this.AssetBundleName = assetBundleName;
				this.Description = description;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _thumbnailLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _descriptionText;

		public void Setup(CellData cellData)
		{
			_thumbnailLoader.Load(global::Sekai.AssetBundleNames.GetMysekaiPlayerStatusThumbnail(cellData.AssetBundleName), cellData.AssetBundleName);
			_descriptionText.SetText(cellData.Description);
		}
	}
}
