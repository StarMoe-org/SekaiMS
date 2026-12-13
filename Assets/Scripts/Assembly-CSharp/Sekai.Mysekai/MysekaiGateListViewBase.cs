using System;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.CanvasGroup))]
	public abstract class MysekaiGateListViewBase<T, U> : global::UnityEngine.MonoBehaviour, IMysekaiGateListView where T : IMysekaiGateListCellData where U : IMysekaiGateListCell<T>
	{
		private const int CELL_FADE_DELAY_TIME = 50;

		private const float CELL_FADE_TIME = 0.2f;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.FixedSizeReuseScroller _scroller;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _emptyCanvasGroup;

		protected T[] _listCellDataArray;

		public void Show()
		{
			_canvasGroup.alpha = 1f;
			_canvasGroup.interactable = true;
			_canvasGroup.blocksRaycasts = true;
			PlayListViewAnimation();
		}

		public void Hide()
		{
			_canvasGroup.alpha = 0f;
			_canvasGroup.interactable = false;
			_canvasGroup.blocksRaycasts = false;
		}

		public void Setup(T[] listCellDataArray)
		{
			_listCellDataArray = listCellDataArray;
			bool flag = _listCellDataArray.IsNullOrEmpty();
			if (!flag)
			{
				SetupListView();
			}
			SetupEmpty(flag);
		}

		private void SetupListView()
		{
			_scroller.onUpdateItem.AddListener(SetupCell);
			T[] listCellDataArray = _listCellDataArray;
			_scroller.Refresh(listCellDataArray.Length);
		}

		private void SetupCell(int dataIndex, int itemIndex, global::UnityEngine.GameObject obj)
		{
			U component = obj.GetComponent<U>();
			T[] listCellDataArray = _listCellDataArray;
			if ((uint)dataIndex >= (uint)listCellDataArray.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (component == null)
			{
				throw new global::System.NullReferenceException();
			}
			T viewData = listCellDataArray[dataIndex];
			component.Setup(dataIndex, viewData);
		}

		private void PlayListViewAnimation()
		{
			global::System.Threading.CancellationToken cancellationToken = this.GetCancellationTokenOnDestroy();
			global::UnityEngine.CanvasGroup[] array = (from x in (global::UnityEngine.RectTransform[])_scroller.GetPoolItemAll()
				select x.GetComponent<global::UnityEngine.CanvasGroup>() into x
				where !global::CP.GameObjectUtility.IsNull(x)
				select x).ToArray();
			if (array.Length < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int index = num;
				global::UnityEngine.CanvasGroup cellCanvasGroup = array[(nint)num2];
				cellCanvasGroup.alpha = 0f;
				global::Cysharp.Threading.Tasks.UniTask.Void(async () =>
				{
					await global::Cysharp.Threading.Tasks.UniTask.Delay(cancellationToken: cancellationToken, millisecondsDelay: index * 50);
					cellCanvasGroup.DOFade(1f, 0.2f).ToAwaiter().ToUniTask(cancellationToken)
						.Forget();
				});
				if (num2 + 1L >= array.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void SetupEmpty(bool isEmpty)
		{
			if (!global::CP.GameObjectUtility.IsNull(_emptyCanvasGroup))
			{
				_emptyCanvasGroup.alpha = ((!isEmpty) ? 0f : 1f);
			}
		}
	}
}
