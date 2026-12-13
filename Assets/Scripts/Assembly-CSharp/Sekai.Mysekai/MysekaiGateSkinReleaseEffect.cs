using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateSkinReleaseEffect : global::UnityEngine.MonoBehaviour
	{
		private const string STATE_NAME = "Release";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		public async global::Cysharp.Threading.Tasks.UniTask PlayAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			await _animator.PlayAsync("Release", cancellationToken);
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
