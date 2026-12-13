using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Sekai.Mysekai.ActionButton;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CharacterTalkButton : global::Sekai.Mysekai.ActionButton.MysekaiActionButtonBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _cantTalkBalloon;

		private global::System.Action _onClickAction;

		private string _onClickSE = "se_mysekai_ui_decision";

		public override void Setup(global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid)> onShowButtonStack, global::System.Action onAction, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			_type = PlayerActionButtonType.Talk;
			base.Setup(onShowButtonStack, onAction, cancellationToken);
			_onClickAction = onAction;
		}

		public override void ShowObject(bool flag)
		{
			base.ShowObject(flag);
			ChangeStateCantTalkBalloon(state: false);
			RemoveAllAndAddListener(() =>
			{
				bool state;
				if (CanTalk(out var avoidancePos))
				{
					if (!(avoidancePos.z * avoidancePos.z + (avoidancePos.x * avoidancePos.x + avoidancePos.y * avoidancePos.y) < 9.9999994E-11f))
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.ForceSetPosition(avoidancePos);
					}
					_onClickAction();
					state = false;
				}
				else
				{
					state = true;
				}
				ChangeStateCantTalkBalloon(state);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(_onClickSE);
			});
		}

		public void ChangeStateCantTalkBalloon(bool state)
		{
			_cantTalkBalloon.gameObject.SetActive(state);
			_onClickSE = ((!state) ? "se_mysekai_ui_decision" : "se_mysekai_ui_select");
		}

		private bool CanTalk(out global::UnityEngine.Vector3 avoidancePos)
		{
			global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID)> onShowButtonStack = _onShowButtonStack;
			if (onShowButtonStack.Count != 0)
			{
				(PlayerActionButtonType, MysekaiUniqueID) tuple = onShowButtonStack[0];
				NPCAvatarPresenter npc = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(tuple.Item2);
				return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.CanTalkToNPC(npc, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId, out avoidancePos);
			}
			avoidancePos = default;
			return false;
		}
	}
}
