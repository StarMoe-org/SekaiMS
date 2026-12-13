using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SlideNoticeDriver<T, V> : global::System.IDisposable where T : ISlideNoticeCell where V : NoticeViewDataBase
	{
		private int index;

		private SlideNoticeDefine.ActionType actionType;

		private T cell;

		private global::UnityEngine.RectTransform rectTransform;

		private global::System.Collections.Generic.Queue<V> dataQueue;

		private global::Cysharp.Threading.Tasks.UniTask queueTask;

		private global::UnityEngine.Vector2 startPos = global::UnityEngine.Vector2.zero;

		public bool IsPlaying => queueTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending;

		public int DataQueueCount => dataQueue?.Count ?? 0;

		public global::System.Collections.Generic.Queue<V> Datas => dataQueue;

		public SlideNoticeDriver(int index, int maxQueueCount, T cell, global::UnityEngine.RectTransform rectTransform, SlideNoticeDefine.ActionType actionType)
		{
			queueTask = default;
			this.rectTransform = rectTransform;
			this.cell = cell;
			this.index = index;
			this.actionType = actionType;
			switch (actionType)
			{
			case SlideNoticeDefine.ActionType.SlideInLeft:
			{
				float num = -600f;
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				global::UnityEngine.Vector2 anchoredPosition2 = rectTransform.anchoredPosition;
				startPos = new global::UnityEngine.Vector2
				{
					x = anchoredPosition.x + num,
					y = anchoredPosition2.y
				};
				break;
			}
			case SlideNoticeDefine.ActionType.SlideInRight:
			{
				float num = 600f;
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				global::UnityEngine.Vector2 anchoredPosition2 = rectTransform.anchoredPosition;
				startPos = new global::UnityEngine.Vector2
				{
					x = anchoredPosition.x + num,
					y = anchoredPosition2.y
				};
				break;
			}
			}
			dataQueue = new global::System.Collections.Generic.Queue<V>(maxQueueCount);
		}

		public void Enqueue(V viewData, global::System.Action onEnd = null, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			dataQueue.Enqueue(viewData);
			if (queueTask.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				queueTask = PlayQueue(onEnd, ct);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayQueue(global::System.Action onEnd = null, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			while (dataQueue.Count > 0)
			{
				V viewData = dataQueue.Peek();
				Setup(viewData);
				await Play(viewData, ct);
				dataQueue.Dequeue();
				onEnd?.Invoke();
			}
		}

		public void Setup(V viewData)
		{
			((T)cell/*cast due to constrained. prefix*/).Setup(viewData);
		}

		private async global::Cysharp.Threading.Tasks.UniTask Play(V viewData, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			((T)cell/*cast due to constrained. prefix*/).Wakeup();
			((T)cell/*cast due to constrained. prefix*/).Open();
			rectTransform.anchoredPosition = startPos;
			rectTransform.DOAnchorPosX(0f, 0.2f).SetEase(global::DG.Tweening.Ease.OutCubic);
			V val = viewData;
			val.IsPlaying = true;
			float num = 0f;
			while (num < val.NoticeDuration)
			{
				float time = num + global::UnityEngine.Time.deltaTime;
				await global::Cysharp.Threading.Tasks.UniTask.Yield(ct);
				num = time;
				val = viewData;
			}
			val.IsPlaying = false;
			((T)cell/*cast due to constrained. prefix*/).Close();
			await rectTransform.DOAnchorPosX(startPos.x, 0.2f).SetEase(global::DG.Tweening.Ease.OutCubic).ToAwaiter(ct);
			((T)cell/*cast due to constrained. prefix*/).Sleep();
		}

		public void Dispose()
		{
			dataQueue.Clear();
			queueTask = default;
		}
	}
}
