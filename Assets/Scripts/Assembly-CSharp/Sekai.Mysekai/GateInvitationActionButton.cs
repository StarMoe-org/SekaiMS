using System;
using System.Collections.Generic;
using System.Threading;
using Sekai.Mysekai.ActionButton;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class GateInvitationActionButton : global::Sekai.Mysekai.ActionButton.MysekaiActionButtonBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _reserveableAttentionImage;

		public override void Setup(global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid)> onShowButtonStack, global::System.Action onAction, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			base.Setup(onShowButtonStack, onAction, cancellationToken);
			_reserveableAttentionImage.SetActive(GetButtonEnable() && MysekaiGateUtility.IsAllowedToReserve());
		}

		public override void ChangeEnableView(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.PlayerActionButtonType> disableActionButtonTypes = null)
		{
			base.ChangeEnableView(disableActionButtonTypes);
			_reserveableAttentionImage.SetActive(GetButtonEnable() && MysekaiGateUtility.IsAllowedToReserve());
		}
	}
}
