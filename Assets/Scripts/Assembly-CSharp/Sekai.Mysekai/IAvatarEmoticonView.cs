using System.Threading;
using Cysharp.Threading.Tasks;

namespace Sekai.Mysekai
{
	public interface IAvatarEmoticonView
	{
		AvatarEmoticonViewType AvatarEmoticonViewType { get; }

		string Name { get; }

		global::Cysharp.Threading.Tasks.UniTask DisposeAsync(global::System.Threading.CancellationToken ct);

		void DisposeImmediate();
	}
}
