using System;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HarvestButtonInteraction : global::Sekai.UI.GraphicButtonTapEffect
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _harvestButtonActiveCoverCg;

		private global::DG.Tweening.Tweener _coverTweener;

		public bool IsPress { get; set; }

		public global::System.Action OnPressButton { get; set; }

		public override void OnPressed()
		{
			base.OnPressed();
			ActiveCover(active: true);
			global::System.Action action = OnPressButton;
			IsPress = true;
			action?.Invoke();
		}

		public override void OnReleased()
		{
			base.OnReleased();
			ActiveCover(active: false);
			IsPress = false;
		}

		private void ActiveCover(bool active)
		{
			float duration;
			float endValue;
			if (active)
			{
				duration = base.FadeInTime;
				endValue = 1f;
			}
			else
			{
				duration = base.FadeOutTime;
				endValue = 0f;
			}
			_coverTweener?.Kill();
			_coverTweener = _harvestButtonActiveCoverCg.DOFade(endValue, duration);
		}
	}
}
