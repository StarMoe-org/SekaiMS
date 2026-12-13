using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public interface IScreenLayerMysekaiCutScene
	{
		global::UnityEngine.GameObject GameObject { get; }

		void ShowLabel(string label);

		void ShowText(string text, int showCount);

		void ResetText();

		void SetTalkWindowAlpha(float value);

		global::Cysharp.Threading.Tasks.UniTask FadeIn(global::System.Threading.CancellationToken cancellationToken, bool forceFadeFrom0Value = false, float duration = 0.5f, global::UnityEngine.Color color = default(global::UnityEngine.Color));

		global::Cysharp.Threading.Tasks.UniTask FadeOut(global::System.Threading.CancellationToken cancellationToken, bool forceFadeFrom1Value = false, float duration = 0.5f, global::UnityEngine.Color color = default(global::UnityEngine.Color));

		void SetAlpha(float value, global::UnityEngine.Color color = default(global::UnityEngine.Color));

		bool GetIsShowAllText();

		void SetIsShowAllText(bool show);
	}
}
