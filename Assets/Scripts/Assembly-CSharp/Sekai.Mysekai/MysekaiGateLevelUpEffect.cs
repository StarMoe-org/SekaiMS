using System.Threading;
using Coffee.UIExtensions;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateLevelUpEffect : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Coffee.UIExtensions.UIParticle _uiParticle;

		public void Setup()
		{
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			await _uiParticle.PlayAsync(cancellationToken);
		}

		public void Stop()
		{
			_uiParticle.Stop();
		}
	}
}
