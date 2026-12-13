using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Event;

namespace Sekai.Mysekai
{
	public interface ISiteMoveActionState
	{
		global::Cysharp.Threading.Tasks.UniTask OnSiteMovePreAction(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token);

		global::Cysharp.Threading.Tasks.UniTask OnMoveActionCore(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token);

		global::Cysharp.Threading.Tasks.UniTask OnSiteMoveEndAction(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData, global::System.Threading.CancellationToken token);
	}
}
