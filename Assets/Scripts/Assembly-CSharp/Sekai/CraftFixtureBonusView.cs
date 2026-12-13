using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class CraftFixtureBonusView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsCharacterIcon _fixtureBonusTargetCharacterIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _emptyCharacterIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _fixtureBonusRateText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _fixtureBonusNotUpText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _notCreatedIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _createdIcon;

		public void Setup(GameCharacterIconConfiguration iconConfiguration, float bonusRate, bool isCreated)
		{
			_emptyCharacterIcon.SetActive(active: false);
			_fixtureBonusTargetCharacterIcon.Setup(iconConfiguration);
			_fixtureBonusTargetCharacterIcon.gameObject.SetActive(value: true);
			_fixtureBonusRateText.text = global::CP.TextUtility.FormatText(WordingManager.Get("FORMAT_ADD_PARAM"), bonusRate.TruncatedToDecimalPlaces(2).ToString());
			global::Sekai.UI.CustomTextMesh fixtureBonusRateText = _fixtureBonusRateText;
			float r;
			float g;
			float b;
			float a;
			if (isCreated)
			{
				r = ColorUtility.WHITE_ALPHA_1.r;
				g = ColorUtility.WHITE_ALPHA_1.g;
				b = ColorUtility.WHITE_ALPHA_1.b;
				a = ColorUtility.WHITE_ALPHA_1.a;
			}
			else
			{
				global::UnityEngine.Color color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.text_pk);
				float r2 = color.r;
				float g2 = color.g;
				float b2 = color.b;
				a = color.a;
				b = b2;
				g = g2;
				r = r2;
			}
			fixtureBonusRateText.color = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
			_fixtureBonusRateText.SetActive(value: true);
			_fixtureBonusNotUpText.SetActive(value: false);
			_notCreatedIcon.SetActive(!isCreated);
			_createdIcon.SetActive(isCreated);
		}

		public void SetupEmpty()
		{
			_emptyCharacterIcon.SetActive(active: true);
			_fixtureBonusTargetCharacterIcon.gameObject.SetActive(value: false);
			_fixtureBonusRateText.SetActive(value: false);
			_fixtureBonusNotUpText.SetActive(value: true);
			_notCreatedIcon.SetActive(active: false);
			_createdIcon.SetActive(active: false);
		}

		public void SetActive(bool enable)
		{
			gameObject.SetActive(enable);
		}
	}
}
