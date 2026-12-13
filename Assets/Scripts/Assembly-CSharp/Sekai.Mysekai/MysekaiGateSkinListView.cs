using System.Threading;
using Cysharp.Threading.Tasks;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateSkinListView : MysekaiGateListViewBase<MysekaiGateSkinListCell.ViewData, MysekaiGateSkinListCell>
	{
		public async global::Cysharp.Threading.Tasks.UniTask PlaySkinReleaseEffectAsync(int mysekaiGateSkinId, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			MysekaiGateSkinListCell.ViewData viewData = _listCellDataArray.FirstOrDefault((MysekaiGateSkinListCell.ViewData x) => x.MysekaiGateSkinId == mysekaiGateSkinId);
			if (viewData != null)
			{
				await viewData.InvokeOnReleasedAsync(cancellationToken);
			}
		}
	}
}
