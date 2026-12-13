using System;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class UIPartsSiteEnvironmentThumbnail : global::Sekai.UIPartsThumbnail
	{
		public class ThumbnailData
		{
			public readonly bool IsDefault;

			public readonly global::Sekai.ApiData.MasterMysekaiPhenomena MasterData;

			public readonly global::Sekai.ApiData.UserMysekaiPhenomena UserData;

			public readonly int Seq;

			public ThumbnailData(global::Sekai.ApiData.MasterMysekaiPhenomena masterPhenomena, bool isDefault = false)
			{
				MasterData = masterPhenomena;
				IsDefault = isDefault;
				Seq = ((!isDefault) ? MasterData.id : 0);
			}

			public ThumbnailData(global::Sekai.ApiData.MasterMysekaiPhenomena masterPhenomena, global::Sekai.ApiData.UserMysekaiPhenomena userPhenomena, bool isDefault = false)
			{
				MasterData = masterPhenomena;
				UserData = userPhenomena;
				IsDefault = isDefault;
				Seq = ((!isDefault) ? MasterData.id : 0);
			}
		}

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		protected global::CP.ClickDetector clickDetector;

		private ThumbnailData _thumbnailData;

		private readonly string _defaultThumbnailName = "env_default";

		public global::Sekai.ApiData.MasterMysekaiPhenomena MasterPhenomena => _thumbnailData.MasterData;

		public bool Interactable
		{
			get
			{
				return button.interactable;
			}
			set
			{
				button.interactable = value;
				clickDetector.enabled = value;
			}
		}

		public void Setup(ThumbnailData thumbnailData, global::System.Action onClick, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			_thumbnailData = thumbnailData;
			Interactable = true;
			if (_thumbnailData.IsDefault)
			{
				Load(global::Sekai.AssetBundleNames.GetMysekaiPhenomenaThumbnail(_defaultThumbnailName), _defaultThumbnailName, onSuccess, onError);
			}
			else
			{
				Load(global::Sekai.AssetBundleNames.GetMysekaiPhenomenaThumbnail(thumbnailData.MasterData.iconAssetbundleName), thumbnailData.MasterData.iconAssetbundleName, onSuccess, onError);
			}
			button.RemoveAllAndAddListener(onClick);
		}
	}
}
