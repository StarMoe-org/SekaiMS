using System;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public abstract class VirtualLiveDialSelectorBase : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton bgCoverButton;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.DialListView listView;

		protected global::DG.Tweening.Sequence tween;

		public global::System.Action OnClose;

		public bool IsOpen { get; protected set; }

		public virtual void Setup()
		{
			ChangeStateParam(isOpen: false);
			bgCoverButton.gameObject.SetActive(value: false);
			listView.OnCreateCell = OnSetupCell;
			listView.OnInstantiate = OnInstantiateCell;
			RefreshList();
			gameObject.SetActive(value: false);
		}

		protected virtual void RefreshList()
		{
			CreateCellList();
			listView.CreateViewItem(GetCellNum());
		}

		protected abstract void CreateCellList();

		protected abstract int GetCellNum();

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickCover()
		{
			global::DG.Tweening.Sequence sequence = tween;
			if (sequence != null)
			{
				if (!sequence.IsPlaying())
				{
					Close();
				}
			}
			else
			{
				Close();
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void Open()
		{
			IsOpen = true;
			gameObject.SetActive(value: true);
			Show(OnCompleteOpenTween);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void Close()
		{
			IsOpen = false;
			Hide(OnCompleteCloseTween);
			bgCoverButton.gameObject.SetActive(value: false);
			global::CP.SystemUtility.SafeCallback(OnClose);
		}

		public virtual void Show(global::System.Action onCompleted = null)
		{
			tween?.Kill();
			tween = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = tween.Append(global::DG.Tweening.DOTween.To(() => 0f, (float rate) =>
			{
				listView.SetItemPositionAll(rate);
			}, 1f, 0.2f).SetEase(global::DG.Tweening.Ease.OutBack));
			global::DG.Tweening.Sequence sequence2 = tween.OnComplete(() =>
			{
				onCompleted?.Invoke();
			});
			tween.Play();
		}

		public virtual void Hide(global::System.Action onCompleted = null)
		{
			tween?.Kill();
			tween = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = tween.Append(global::DG.Tweening.DOTween.To(() => 1f, (float rate) =>
			{
				listView.SetItemPositionAll(rate);
			}, 0f, 0.2f).SetEase(global::DG.Tweening.Ease.OutBack));
			global::DG.Tweening.Sequence sequence2 = tween.OnComplete(() =>
			{
				onCompleted?.Invoke();
			});
			tween.Play();
		}

		private void OnCompleteOpenTween()
		{
			ChangeStateParam(isOpen: true);
		}

		protected void OnCompleteCloseTween()
		{
			gameObject.SetActive(value: false);
			ChangeStateParam(isOpen: false);
		}

		private void ChangeStateParam(bool isOpen)
		{
			bgCoverButton.enabled = isOpen;
			bgCoverButton.gameObject.SetActive(isOpen);
			tween = null;
		}

		protected abstract void OnSetupCell(global::Sekai.UI.ListViewItem item, int index);

		protected abstract void OnInstantiateCell(global::Sekai.UI.ListViewItem item);

		public virtual void Pickup(int index, float offsetRadius = 50f)
		{
			int index2 = index;
			global::UnityEngine.Transform transform = listView.Items[index].transform;
			global::UnityEngine.RectTransform listViewItemRect;
			if (transform is not null)
			{
				listViewItemRect = transform as global::UnityEngine.RectTransform;
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
			}
			else
			{
				listViewItemRect = null;
			}
			float num = listView.CalcAngle(index2);
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(0f, 0f, num);
			float x = global::UnityEngine.Vector2.up.x;
			float y = global::UnityEngine.Vector2.up.y;
			global::UnityEngine.Vector3 vector = quaternion * new global::UnityEngine.Vector3
			{
				x = x,
				y = y
			};
			float radius = listView.Radius;
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = sequence.Append(global::DG.Tweening.DOTween.To(() => listViewItemRect.anchoredPosition, (global::UnityEngine.Vector2 pos) =>
			{
				listView.SetItemPositionForced(index2, pos);
			}, new global::UnityEngine.Vector2
			{
				x = vector.x * (radius + offsetRadius),
				y = vector.y * (radius + offsetRadius)
			}, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack));
			sequence.Play();
		}

		public virtual void Drop(int index)
		{
			int index2 = index;
			global::UnityEngine.Transform transform = listView.Items[index].transform;
			global::UnityEngine.RectTransform listViewItemRect;
			if (transform is not null)
			{
				listViewItemRect = transform as global::UnityEngine.RectTransform;
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
			}
			else
			{
				listViewItemRect = null;
			}
			float num = listView.CalcAngle(index2);
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(0f, 0f, num);
			float x = global::UnityEngine.Vector2.up.x;
			float y = global::UnityEngine.Vector2.up.y;
			global::UnityEngine.Vector3 vector = quaternion * new global::UnityEngine.Vector3
			{
				x = x,
				y = y
			};
			float radius = listView.Radius;
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = sequence.Append(global::DG.Tweening.DOTween.To(() => listViewItemRect.anchoredPosition, (global::UnityEngine.Vector2 pos) =>
			{
				listView.SetItemPositionForced(index2, pos);
			}, new global::UnityEngine.Vector2
			{
				x = vector.x * radius,
				y = vector.y * radius
			}, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack));
			sequence.Play();
		}
	}
}
