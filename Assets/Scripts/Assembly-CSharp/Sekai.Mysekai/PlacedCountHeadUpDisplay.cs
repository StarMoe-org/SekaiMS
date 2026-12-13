using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai.Mysekai
{
	public class PlacedCountHeadUpDisplay : HeadUpDisplayBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _text;

		public void Initialize()
		{
			Setup();
			Hide();
		}

		public void UpdateView(int remain)
		{
			global::Sekai.UI.CustomTextMesh text = _text;
			if (remain > 0)
			{
				text.text = global::Sekai.WordingManager.GetFormat("MSG_MYSEKAI_LAYOUT_EDIT_PLANNING_COUNT", remain);
				_text.color = global::Sekai.PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_dbl);
			}
			else
			{
				text.text = ((int)remain).ToString();
				_text.color = global::Sekai.PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.text_rd);
			}
		}
	}
}
