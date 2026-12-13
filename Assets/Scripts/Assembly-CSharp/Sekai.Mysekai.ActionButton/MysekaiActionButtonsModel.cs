using System;
using System.Collections.Generic;

namespace Sekai.Mysekai.ActionButton
{
	public class MysekaiActionButtonsModel
	{
		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerActionButtonType> _addButtonTypes;

		private global::Sekai.Mysekai.MysekaiUniqueID _prevSelectingUID;

		public global::System.Action OnResetFollowTarget;

		public bool HideChangeButton;

		public bool BlockStackChange;

		public global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid)> OnShowButtonStack { get; } = new global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID)>();

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerActionButtonType> AddButtonTypes => _addButtonTypes;

		public global::Sekai.Mysekai.MysekaiUniqueID PrevSelectingUID => _prevSelectingUID;

		public MysekaiActionButtonsModel()
		{
			_addButtonTypes = new global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerActionButtonType>();
		}

		public void UpdateSelectingUID(global::Sekai.Mysekai.MysekaiUniqueID uid)
		{
			_prevSelectingUID = uid;
		}
	}
}
