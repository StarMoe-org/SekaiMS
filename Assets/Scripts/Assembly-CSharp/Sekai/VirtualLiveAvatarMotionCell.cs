using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class VirtualLiveAvatarMotionCell : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader loader;

		[global::UnityEngine.SerializeField]
		private new global::Sekai.UI.CustomTextMesh name;

		private MasterAvatarMotion master;

		public global::System.Action<global::Sekai.MasterAvatarMotion> OnClick;

		public int MasterId => master.id;

		public void Setup(MasterAvatarMotion master)
		{
			this.master = master;
			loader.Load(AssetBundleNames.GetAvatarMotionTrimThumbnailName(), master.assetbundleName);
			if (name != null)
			{
				name.text = master.name;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickCell()
		{
			global::CP.SystemUtility.SafeCallback(OnClick, master);
		}
	}
}
