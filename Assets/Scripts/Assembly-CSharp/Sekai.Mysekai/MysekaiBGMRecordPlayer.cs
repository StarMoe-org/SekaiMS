using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Animator))]
	public sealed class MysekaiBGMRecordPlayer : global::UnityEngine.MonoBehaviour
	{
		private enum StateNameType
		{
			None,
			SlideIn,
			SlideOut,
			PlayRecord,
			StopRecord,
			LoopRecord
		}

		private global::UnityEngine.Animator _animator;

		private global::Sekai.AnimationClipEvent _animatorClipEvent;

		private const float CROSS_FADE_IN_FIXED_TIME = 0.5f;

		private global::System.Threading.CancellationTokenSource _cts;

		private global::System.Action _onPlayBGM;

		private global::System.Action _onStopBGM;

		public void Setup(global::System.Action onPlayBgm, global::System.Action onStopBgm)
		{
			_onPlayBGM = onPlayBgm;
			_onStopBGM = onStopBgm;
			_animator = GetComponent<global::UnityEngine.Animator>();
			_animatorClipEvent = GetComponent<global::Sekai.AnimationClipEvent>();
			_animatorClipEvent.Callback = OnCallback;
		}

		public async global::Cysharp.Threading.Tasks.UniTask SlideInAsync()
		{
			ResetCancellationTokenSource();
			await _animator.CrossFadeInFixedTimeAsync(StateNameType.SlideIn.ToString(), 0.5f, _cts.Token);
		}

		public void SetPlaying()
		{
			ResetCancellationTokenSource();
			_animator.Play(StateNameType.SlideIn.ToString(), 0, 1f);
			_animator.Play(StateNameType.LoopRecord.ToString(), 0, 0f);
		}

		public async global::Cysharp.Threading.Tasks.UniTask SlideOutAsync(global::System.Threading.CancellationToken token)
		{
			ResetCancellationTokenSource();
			global::System.Threading.CancellationTokenSource result = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(token, _cts.Token);
			global::UnityEngine.Animator animator = _animator;
			try
			{
				await animator.CrossFadeInFixedTimeAsync(StateNameType.SlideOut.ToString(), 0.5f, result.Token);
			}
			finally
			{
				((global::System.IDisposable)result)?.Dispose();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayRecordAsync(global::System.Threading.CancellationToken token)
		{
			ResetCancellationTokenSource();
			global::System.Threading.CancellationTokenSource result = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(token, _cts.Token);
			global::UnityEngine.Animator animator = _animator;
			try
			{
				await animator.CrossFadeInFixedTimeAsync(StateNameType.PlayRecord.ToString(), 0.5f, result.Token);
			}
			finally
			{
				((global::System.IDisposable)result)?.Dispose();
			}
		}

		public void LoopRecord()
		{
			ResetCancellationTokenSource();
			_animator.CrossFadeInFixedTimeAsync(StateNameType.LoopRecord.ToString(), 0.5f, _cts.Token).Forget();
		}

		public async global::Cysharp.Threading.Tasks.UniTask StopRecordAsync(global::System.Threading.CancellationToken token)
		{
			ResetCancellationTokenSource();
			global::System.Threading.CancellationTokenSource result = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(token, _cts.Token);
			global::UnityEngine.Animator animator = _animator;
			try
			{
				await animator.CrossFadeInFixedTimeAsync(StateNameType.StopRecord.ToString(), 0.5f, result.Token);
			}
			finally
			{
				((global::System.IDisposable)result)?.Dispose();
			}
		}

		private void ResetCancellationTokenSource()
		{
			global::System.Threading.CancellationTokenSource cts = _cts;
			if (cts != null)
			{
				cts.Cancel();
				global::System.Threading.CancellationTokenSource cts2 = _cts;
				if (cts2 == null)
				{
					_cts = new global::System.Threading.CancellationTokenSource();
					return;
				}
				cts2.Dispose();
			}
			_cts = new global::System.Threading.CancellationTokenSource();
		}

		private void OnCallback(string str)
		{
			global::System.Action action;
			if (str == "PlayBGM")
			{
				action = _onPlayBGM;
				if (action == null)
				{
					return;
				}
			}
			else
			{
				if (!(str == "StopBGM"))
				{
					return;
				}
				action = _onStopBGM;
				if (action == null)
				{
					return;
				}
			}
			action();
		}

		public void Dispose()
		{
			_animator = null;
			global::System.Threading.CancellationTokenSource cts = _cts;
			if (cts != null)
			{
				cts.Cancel();
				global::System.Threading.CancellationTokenSource cts2 = _cts;
				if (cts2 == null)
				{
					_cts = null;
					_onPlayBGM = null;
					_onStopBGM = null;
					return;
				}
				cts2.Dispose();
			}
			_cts = null;
			_onPlayBGM = null;
			_onStopBGM = null;
		}
	}
}
