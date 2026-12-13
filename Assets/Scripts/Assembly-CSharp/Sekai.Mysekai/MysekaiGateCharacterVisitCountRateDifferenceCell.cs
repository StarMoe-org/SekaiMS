using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateCharacterVisitCountRateDifferenceCell : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private int _characterVisitCount;

		[global::UnityEngine.SerializeField]
		private UIPartsMysekaiGateCharacterVisitCountIcon _characterVisitCountIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _beforeCharacterVisitCountRateText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _afterCharacterVisitCountRateText;

		public int CharacterVisitCount => _characterVisitCount;

		public void Setup(float beforeCharacterVisitCountRate, float afterCharacterVisitCountRate)
		{
			_characterVisitCountIcon.Setup(_characterVisitCount);
			_beforeCharacterVisitCountRateText.SetText(string.Format(global::Sekai.WordingManager.Get("WORD_PERCENT_VALUE"), beforeCharacterVisitCountRate));
			_afterCharacterVisitCountRateText.SetText(string.Format(global::Sekai.WordingManager.Get("WORD_PERCENT_VALUE"), afterCharacterVisitCountRate));
			global::Sekai.UI.CustomTextMesh afterCharacterVisitCountRateText = _afterCharacterVisitCountRateText;
			global::UnityEngine.Color fONT_COLOR_BLACK = global::Sekai.ColorUtility.FONT_COLOR_BLACK;
			int current;
			if (beforeCharacterVisitCountRate == float.PositiveInfinity)
			{
				current = int.MinValue;
			}
			else
			{
				current = ((beforeCharacterVisitCountRate == beforeCharacterVisitCountRate) ? ((!(beforeCharacterVisitCountRate < 2.1474836E+09f)) ? int.MaxValue : ((beforeCharacterVisitCountRate > -2.1474836E+09f) ? ((int)beforeCharacterVisitCountRate) : int.MinValue)) : 0);
			}
			int changed;
			if (afterCharacterVisitCountRate == float.PositiveInfinity)
			{
				changed = int.MinValue;
			}
			else
			{
				changed = ((afterCharacterVisitCountRate == afterCharacterVisitCountRate) ? ((!(afterCharacterVisitCountRate < 2.1474836E+09f)) ? int.MaxValue : ((afterCharacterVisitCountRate > -2.1474836E+09f) ? ((int)afterCharacterVisitCountRate) : int.MinValue)) : 0);
			}
			afterCharacterVisitCountRateText.color = global::Sekai.ColorUtility.GetChangedValueTextColor(current, changed, fONT_COLOR_BLACK);
		}

		public void Dispose()
		{
			_characterVisitCountIcon.Dispose();
		}
	}
}
