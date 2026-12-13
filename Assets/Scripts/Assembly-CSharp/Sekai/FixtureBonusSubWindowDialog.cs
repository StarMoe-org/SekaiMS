using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class FixtureBonusSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private UIPartsCharacterIcon _icon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _beforeBonusText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _afterBonusText;

		public void Setup(GameCharacterIconConfiguration iconConfiguration, string beforeBonus, string afterBonus)
		{
			_icon.Setup(iconConfiguration);
			_beforeBonusText.text = global::CP.TextUtility.FormatText(WordingManager.Get("FORMAT_ADD_PARAM"), beforeBonus);
			global::Sekai.UI.CustomTextMesh afterBonusText = _afterBonusText;
			string text = WordingManager.Get("FORMAT_ADD_PARAM");
			object[] array = new object[1];
			if (afterBonus != null)
			{
				array[0] = afterBonus;
				afterBonusText.text = global::CP.TextUtility.FormatText(text, array);
			}
			else
			{
				array[0] = afterBonus;
				afterBonusText.text = global::CP.TextUtility.FormatText(text, array);
			}
		}
	}
}
