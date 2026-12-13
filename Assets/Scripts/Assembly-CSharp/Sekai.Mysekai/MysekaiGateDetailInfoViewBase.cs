using UnityEngine;

namespace Sekai.Mysekai
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.CanvasGroup))]
	public abstract class MysekaiGateDetailInfoViewBase<T> : global::UnityEngine.MonoBehaviour, IMysekaiGateDetailInfoView where T : IMysekaiGateDetailInfoViewDataModel
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		protected T _viewDataModel;

		public virtual void Setup(T viewDataModel)
		{
			_viewDataModel = viewDataModel;
		}

		public void Show()
		{
			_canvasGroup.alpha = 1f;
			_canvasGroup.interactable = true;
			_canvasGroup.blocksRaycasts = true;
		}

		public void Hide()
		{
			_canvasGroup.alpha = 0f;
			_canvasGroup.interactable = false;
			_canvasGroup.blocksRaycasts = false;
		}

		public abstract void Release();
	}
}
