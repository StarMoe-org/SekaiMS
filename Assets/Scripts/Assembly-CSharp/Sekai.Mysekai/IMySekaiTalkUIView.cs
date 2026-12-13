using System;
using Cysharp.Threading.Tasks;

namespace Sekai.Mysekai
{
	public interface IMySekaiTalkUIView
	{
		global::System.Action SkipEvent { get; set; }

		bool IsPlayingTextAnimation { get; }

		bool IsAutoMode { get; }

		global::Cysharp.Threading.Tasks.UniTask ShowTextAsync(string text, global::System.Action onEnd = null);

		void Label(string label);

		global::Cysharp.Threading.Tasks.UniTask WaitClicked();

		void OnClick();

		void HideTalkWindow();

		void ShowTalkWindow();

		void SetIsPlayingVoice(bool flag);
	}
}
