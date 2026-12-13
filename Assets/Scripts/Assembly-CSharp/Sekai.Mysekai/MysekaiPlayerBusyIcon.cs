using System;
using CP.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiPlayerBusyIcon : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _iconLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType _type;

		public global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType Type => _type;

		public void Setup()
		{
			(bool, string) playerHUDIconName = MysekaiUtility.GetPlayerHUDIconName(_type);
			if (!playerHUDIconName.Item2.IsNullOrEmpty())
			{
				_iconLoader.Load(global::Sekai.AssetBundleNames.GetMysekaiActionIconName(playerHUDIconName.Item2), playerHUDIconName.Item2);
			}
		}

		public void Dispose()
		{
			if (!(_iconLoader == null))
			{
				_iconLoader.Unload();
			}
		}

		private void OnDestroy()
		{
			Dispose();
		}
	}
}
