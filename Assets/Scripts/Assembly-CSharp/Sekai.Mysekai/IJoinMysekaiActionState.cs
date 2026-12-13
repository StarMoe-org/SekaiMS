using System.Threading;
using Cysharp.Threading.Tasks;

namespace Sekai.Mysekai
{
	public interface IJoinMysekaiActionState
	{
		global::Cysharp.Threading.Tasks.UniTask OnJoinMysekaiPreAction(global::System.Threading.CancellationToken token);

		global::Cysharp.Threading.Tasks.UniTask OnJoinMysekaiActionCore(global::System.Threading.CancellationToken token);

		global::Cysharp.Threading.Tasks.UniTask JoinMysekaiEndAction(global::System.Threading.CancellationToken token);
	}
}
