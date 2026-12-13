using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public abstract class SiteMapIconBase : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		protected MysekaiCustomButton _mysekaiCustomButton;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.UI.Image _iconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.MysekaiSiteType _mysekaiSiteType;

		public global::Sekai.MysekaiSiteType MysekaiSiteType => _mysekaiSiteType;

		public abstract void SiteIconIn(global::Sekai.MysekaiSiteType currentSiteType, global::Sekai.ApiData.MasterMysekaiRankRelease[] currentRankRelease, bool isSiteReleaseTopic, global::UnityEngine.Vector3 movePosition);

		public abstract void ResetIconState();

		public abstract global::Cysharp.Threading.Tasks.UniTask OpenSiteAsync(global::System.Threading.CancellationToken ct);

		public abstract void Setup(global::System.Action<global::Sekai.MysekaiSiteType> onMoveSiteMap);

		public abstract global::Cysharp.Threading.Tasks.UniTask PlayButtonAnimationAsync();

		protected virtual void OnDestroy()
		{
			Dispose();
		}

		public abstract void Dispose();
	}
}
