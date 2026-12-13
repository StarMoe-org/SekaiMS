using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class SlideNoticeContoller<T, V> : ISlideNoticeController, global::System.IDisposable where T : ISlideNoticeCell where V : NoticeViewDataBase
	{
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.SlideNoticeDriver<T, V>> drivers;

		private global::UnityEngine.RectTransform resourceRoot;

		private int driverIndex;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		public int EnqueueViewDataCount => drivers?.Sum((SlideNoticeDriver<T, V> d) => d.DataQueueCount) ?? 0;

		public void Initialize(int parallelCount, int maxQueueCount, global::UnityEngine.GameObject cellPrefab, global::UnityEngine.Transform objectRoot, SlideNoticeDefine.ActionType actionType)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			if (objectRoot is not null)
			{
				resourceRoot = objectRoot as global::UnityEngine.RectTransform;
				global::UnityEngine.RectTransform rectTransform = objectRoot as global::UnityEngine.RectTransform;
			}
			else
			{
				resourceRoot = null;
			}
			drivers = new global::System.Collections.Generic.List<global::Sekai.Mysekai.SlideNoticeDriver<T, V>>(parallelCount);
			if (parallelCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(cellPrefab, resourceRoot, cellPrefab.name + num);
				T component = gameObject.GetComponent<T>();
				if (component != null)
				{
					component.Sleep();
					global::UnityEngine.Transform transform = gameObject.transform;
					global::UnityEngine.Rect rect = (transform as global::UnityEngine.RectTransform).rect;
					global::UnityEngine.Rect rect2 = ((global::UnityEngine.RectTransform)transform).rect;
					global::UnityEngine.Vector2 anchoredPosition = ((global::UnityEngine.RectTransform)transform).anchoredPosition;
					((global::UnityEngine.RectTransform)transform).anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition.x,
						y = -(rect2.height + 0f) * (float)num
					};
					drivers.Add(new SlideNoticeDriver<T, V>(num, maxQueueCount, component, (global::UnityEngine.RectTransform)transform, actionType));
				}
				else
				{
					global::CP.LogUtility.LogError("NoticeContoller cell is null");
				}
				if (num + 1 >= parallelCount)
				{
					break;
				}
				num++;
			}
		}

		public void RefreshDriver(int index, V viewData)
		{
			drivers[driverIndex].Setup(viewData);
		}

		public void Enqueue(V viewData, global::System.Action onEnd = null)
		{
			if (!IsPlaying())
			{
				driverIndex = 0;
			}
			drivers[driverIndex].Enqueue(viewData, onEnd, _cancellationTokenSource.Token);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.SlideNoticeDriver<T, V>> list = drivers;
			int num = driverIndex;
			int count = list.Count;
			int num2 = num + 1;
			int num3 = num + 1;
			int num4 = count;
			int num5 = num3;
			driverIndex = num2 - num4 switch
			{
				0 => 0, 
				-1 => -num5, 
				_ => num5 / num4, 
			} * count;
		}

		public bool IsPlaying()
		{
			bool flag;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.SlideNoticeDriver<T, V>>.Enumerator enumerator = drivers.GetEnumerator())
			{
				do
				{
					flag = enumerator.MoveNext();
				}
				while (flag && !enumerator.Current.IsPlaying);
			}
			return flag;
		}

		public void Dispose()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
			foreach (SlideNoticeDriver<T, V> driver in drivers)
			{
				driver.Dispose();
			}
		}
	}
}
