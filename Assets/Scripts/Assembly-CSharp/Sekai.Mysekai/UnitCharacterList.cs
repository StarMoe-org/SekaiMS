using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public class UnitCharacterList : global::UnityEngine.MonoBehaviour
	{
		private const float CHARACTER_PADDING_WIDTH = 4f;

		private const float CHARACTER_PADDING_HEIGHT = 4f;

		private const float CHARACTER_WIDTH = 80f;

		private const float CHARACTER_HEIGHT = 80f;

		private const float CHARACTER_MARGIN_WIDTH = 8f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UnitLogoLoader _unitLogoLoader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.GridLayoutGroup _gridLayoutGroup;

		public void Setup(global::Sekai.UnitType unitType, int charaCount)
		{
			global::UnityEngine.Vector2 sizeDelta = _unitLogoLoader.TargetImage.rectTransform.sizeDelta;
			_unitLogoLoader.Load(unitType);
			_unitLogoLoader.TargetImage.rectTransform.sizeDelta = sizeDelta;
			global::UnityEngine.UI.GridLayoutGroup gridLayoutGroup = _gridLayoutGroup;
			global::UnityEngine.UI.GridLayoutGroup gridLayoutGroup2;
			float x;
			float y;
			if (charaCount == 1)
			{
				gridLayoutGroup.cellSize = new global::UnityEngine.Vector2
				{
					x = 80f,
					y = 80f
				};
				gridLayoutGroup2 = _gridLayoutGroup;
				x = 8f;
				y = 8f;
			}
			else
			{
				gridLayoutGroup.cellSize = new global::UnityEngine.Vector2
				{
					x = (float)charaCount * 80f + 8f + (float)(charaCount + -1) * 8f,
					y = 88f
				};
				gridLayoutGroup2 = _gridLayoutGroup;
				x = 16f;
				y = 16f;
			}
			gridLayoutGroup2.spacing = new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}

		private void OnDestroy()
		{
		}
	}
}
