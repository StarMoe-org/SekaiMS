using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public class MysekaiNewHarvestSiteOpenDialog : global::Sekai.SubWindowDialog
	{
		public struct ViewData
		{
			public string ImageAssetBundleName { get; private set; }

			public string ImageResourceName { get; private set; }

			public string Description { get; private set; }

			public ViewData(string imageAssetBundleName, string imageResourceName, string description)
			{
				this.ImageAssetBundleName = imageAssetBundleName;
				this.ImageResourceName = imageResourceName;
				this.Description = description;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _thumbnailLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _description;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.VerticalLayoutGroup _contentLayoutGroup;

		public void Setup(ViewData viewData)
		{
			_thumbnailLoader.Load(viewData.ImageAssetBundleName, viewData.ImageResourceName);
			_description.text = viewData.Description;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_get_blueprint");
			base.Open();
		}
	}
}
