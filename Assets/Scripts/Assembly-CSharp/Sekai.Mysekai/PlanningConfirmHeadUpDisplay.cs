using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlanningConfirmHeadUpDisplay : HeadUpDisplayBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonButton _okButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonButton _cancelButton;

		public void Initialize()
		{
			Setup();
			Hide();
		}

		public void Show(global::System.Action onClickOk, global::System.Action onClickCansel)
		{
			Show();
			_okButton.CustomButton.RemoveAllAndAddListener(onClickOk);
			_cancelButton.CustomButton.RemoveAllAndAddListener(onClickCansel);
		}
	}
}
