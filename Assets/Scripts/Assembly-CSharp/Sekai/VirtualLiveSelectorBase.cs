using System;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public abstract class VirtualLiveSelectorBase : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton bgCoverButton;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.ListView listView;

		private global::DG.Tweening.Tweener tween;

		public global::System.Action OnClose;

		public bool IsOpen { get; protected set; }

		public virtual void Setup()
		{
			ChangeStateParam(isOpen: false);
			bgCoverButton.gameObject.SetActive(value: false);
			bgCoverButton.RemoveAllAndAddListener(OnClickCover);
			listView.OnCreateCell = OnSetupCell;
			listView.OnInstantiate = OnInstantiateCell;
			RefreshList();
			gameObject.SetActive(value: false);
		}

		protected virtual void RefreshList()
		{
			CreateCellList();
			listView.CreateViewItem(GetCellNum());
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}

		protected abstract void CreateCellList();

		protected abstract int GetCellNum();

		public void OnClickCover()
		{
			global::DG.Tweening.Tweener tweener = tween;
			if (tweener != null)
			{
				if (!tweener.IsPlaying())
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

		protected virtual void Show(global::System.Action onCompleted = null)
		{
			onCompleted?.Invoke();
		}

		protected virtual void Hide(global::System.Action onCompleted = null)
		{
			onCompleted?.Invoke();
		}

		private void OnCompleteOpenTween()
		{
			ChangeStateParam(isOpen: true);
		}

		private void OnCompleteCloseTween()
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
	}
}
