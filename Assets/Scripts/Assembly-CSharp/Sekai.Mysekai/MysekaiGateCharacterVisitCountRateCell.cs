using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateCharacterVisitCountRateCell : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private int _characterVisitCount;

		[global::UnityEngine.SerializeField]
		private UIPartsMysekaiGateCharacterVisitCountIcon _characterVisitCountIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _characterVisitCountRateText;

		public int CharacterVisitCount => _characterVisitCount;

		public void Setup(float characterVisitCountRate)
		{
			_characterVisitCountIcon.Setup(_characterVisitCount);
			_characterVisitCountRateText.SetText(string.Format(global::Sekai.WordingManager.Get("WORD_PERCENT_VALUE"), characterVisitCountRate));
		}

		public void SetupEmpty()
		{
			_characterVisitCountIcon.Setup(_characterVisitCount);
			_characterVisitCountRateText.SetText(string.Empty);
		}

		public void Dispose()
		{
			_characterVisitCountIcon.Dispose();
		}
	}
}
