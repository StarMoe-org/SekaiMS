using FancyScrollView;
using Sekai.FancyScrollView.ScrollRect;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.Inventory
{
	public class ColorSelectorCell : global::FancyScrollView.FancyCell<global::Sekai.Mysekai.FixtureColorData, global::Sekai.FancyScrollView.ScrollRect.Context>
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator animator;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomImage colorImage;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomImage _coverImage;

		private float currentPosition;

		private int animatorHashScroll = global::UnityEngine.Animator.StringToHash("scroll");

		private void Start()
		{
			button.onClick.AddListener(() =>
			{
				Context.OnCellClicked?.Invoke(Index);
			});
		}

		public override void UpdateContent(global::Sekai.Mysekai.FixtureColorData itemData)
		{
			colorImage.color = itemData.IconColor;
			_coverImage.gameObject.SetActive(itemData.IsSetDisableCover);
		}

		public override void UpdatePosition(float position)
		{
			global::UnityEngine.Animator animator = this.animator;
			currentPosition = position;
			if (animator.isActiveAndEnabled)
			{
				this.animator.Play(animatorHashScroll, -1, position);
			}
			this.animator.speed = 0f;
		}

		private void OnEnable()
		{
			UpdatePosition(currentPosition);
		}
	}
}
