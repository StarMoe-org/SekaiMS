using System.Threading;
using Cysharp.Threading.Tasks;

namespace Sekai.Mysekai
{
	public interface ISiteController
	{
		MysekaiSiteView SiteView { get; }

		MysekaiSiteModel SiteModel { get; }

		FootSEController FootSeController { get; }

		global::Cysharp.Threading.Tasks.UniTask Initialize(global::Sekai.MysekaiSiteType mysekaiSiteType);

		global::Cysharp.Threading.Tasks.UniTask UpdateSite();

		global::Cysharp.Threading.Tasks.UniTask OnEnterSite();

		global::Cysharp.Threading.Tasks.UniTask OnExitSite();

		global::Cysharp.Threading.Tasks.UniTask CleanupCurrentSite(global::System.Threading.CancellationToken token);

		global::Cysharp.Threading.Tasks.UniTask PrepareForNextSite(global::System.Threading.CancellationToken token);

		global::Cysharp.Threading.Tasks.UniTask OnFinishEnterAsync();

		GridData[] GetGridDataAll();

		void ShowSite();

		void HideSite();

		bool IsInWater();

		void RebuildNavMeshSurface();

		int GetCurrentTotalPutCost();

		void SetupLockAtCameraBounds();

		global::Cysharp.Threading.Tasks.UniTask OnPreRemoveSite(global::System.Threading.CancellationToken token);

		void DestroyObject();
	}
}
