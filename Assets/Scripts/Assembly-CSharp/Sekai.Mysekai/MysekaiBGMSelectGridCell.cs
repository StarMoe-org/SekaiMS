using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBGMSelectGridCell : MysekaiBGMSelectListCellBase<MysekaiBGMSelectGridCellData>
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _emptyJacketImage;

		public override void Setup(MysekaiBGMSelectGridCellData cellData)
		{
			if (cellData != null)
			{
				if (cellData.CommonData == null)
				{
					SetupEmpty();
					return;
				}
				_emptyJacketImage.enabled = false;
				base.Setup(cellData);
			}
			else
			{
				SetupEmpty();
			}
		}

		protected override void SetupTitleText()
		{
			MysekaiBGMSelectGridCellData cellData = _cellData;
			global::Sekai.UI.CustomTextMesh titleText = _titleText;
			if (cellData.ShouldShowJacketTitle)
			{
				titleText.enabled = true;
				MysekaiBGMSelectListCellCommonData commonData = _cellData.CommonData;
				_titleText.SetText(commonData.Title);
			}
			else
			{
				titleText.enabled = false;
			}
		}

		public override void SetupEmpty()
		{
			_emptyJacketImage.enabled = true;
			base.SetupEmpty();
		}
	}
}
