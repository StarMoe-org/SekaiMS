using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiHeadUpDisplay : HeadUpDisplayBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton selectButton;

		public void Initialize(MysekaiUniqueID id, global::System.Action action)
		{
			UId = id;
			selectButton.RemoveAllAndAddListener(action);
			Setup();
		}

		public override void Clear()
		{
			base.Clear();
			selectButton.onClick.RemoveAllListeners();
		}
	}
}
