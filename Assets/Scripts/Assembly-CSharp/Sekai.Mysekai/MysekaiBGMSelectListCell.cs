using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectListCell : MysekaiBGMSelectListCellBase<MysekaiBGMSelectListCellData>
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSpectrumAnalyzer _spectrumAnalyzer;

		public override void Setup(MysekaiBGMSelectListCellData cellData)
		{
			base.Setup(cellData);
			SetupSpectrumAnalyzer();
		}

		protected override void SetupTitleText()
		{
			MysekaiBGMSelectListCellCommonData commonData = _cellData.CommonData;
			_titleText.SetText(commonData.Title);
			MysekaiBGMSelectListCellCommonData commonData2 = _cellData.CommonData;
			global::Sekai.UI.CustomTextMesh titleText = _titleText;
			if (commonData2.IsSelected)
			{
				titleText.SetDefaultFontEB();
				_titleText.FontSize = 36f;
				_titleText.color = global::Sekai.ColorUtility.FONT_COLOR_BLACK;
			}
			else
			{
				titleText.SetDefaultFontDB();
				_titleText.FontSize = 32f;
				_titleText.color = global::Sekai.ColorUtility.FONT_COLOR_WHITE;
			}
		}

		private void SetupSpectrumAnalyzer()
		{
			MysekaiBGMSelectListCellCommonData commonData = _cellData.CommonData;
			bool isPlaying = commonData.IsPlaying;
			global::Sekai.UIPartsSpectrumAnalyzer spectrumAnalyzer = _spectrumAnalyzer;
			if (isPlaying)
			{
				if (!commonData.IsSelected)
				{
					spectrumAnalyzer.Hide();
				}
				else
				{
					spectrumAnalyzer.Show();
				}
			}
			else
			{
				spectrumAnalyzer.Hide();
			}
		}
	}
}
