using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class UIPartsBlueprintThumbnail : global::Sekai.UIPartsItemThumbnail
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBlueprintIcon _blueprintIcon;

		public new void Setup(global::Sekai.UserResource userResource, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			Setup(userResource.resourceId, onSuccess, onError);
		}

		public void Setup(int blueprintId, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			SetupMysekaiBlueprintThumbnail(blueprintId, onSuccess, onError);
			_blueprintIcon.Setup();
		}
	}
}
