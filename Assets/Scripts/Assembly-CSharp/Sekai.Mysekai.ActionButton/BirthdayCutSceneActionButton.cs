using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ActionButton
{
	public class BirthdayCutSceneActionButton : MysekaiActionButtonBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonBalloon _beforeTermBalloon;

		private global::System.Action _onClickAction;

		public override void Setup(global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid)> onShowButtonStack, global::System.Action onAction, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			base.Setup(onShowButtonStack, onAction, cancellationToken);
			_onClickAction = onAction;
			RemoveAllAndAddListener(OnClickButton);
		}

		protected override bool GetButtonEnable()
		{
			if (base.GetButtonEnable())
			{
				return !global::Sekai.Mysekai.MysekaiGateUtility.IsVisitingCharacterFromGate();
			}
			return false;
		}

		public override void ShowObject(bool flag)
		{
			base.ShowObject(flag);
			_beforeTermBalloon.Hide();
		}

		private void OnClickButton()
		{
			global::Sekai.ApiData.MasterBirthdayParty targetBirthdayParty = GetTargetBirthdayParty();
			if (targetBirthdayParty != null)
			{
				if (global::Sekai.TimeUtility.IsPassedCurrentTime(targetBirthdayParty.birthdayStartAt))
				{
					_onClickAction();
					_beforeTermBalloon.Hide();
				}
				else
				{
					SetBeforeTermBalloonText(targetBirthdayParty);
					_beforeTermBalloon.Show();
				}
			}
			else
			{
				global::CP.LogUtility.LogError("誕生日パーティーのマスターデータが存在しません");
			}
		}

		private global::Sekai.ApiData.MasterBirthdayParty GetTargetBirthdayParty()
		{
			global::System.Collections.Generic.List<(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID)> onShowButtonStack = _onShowButtonStack;
			if (onShowButtonStack.Count != 0)
			{
				(global::Sekai.Mysekai.PlayerActionButtonType, global::Sekai.Mysekai.MysekaiUniqueID) tuple = onShowButtonStack[0];
				global::Sekai.Mysekai.FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(tuple.Item2);
				if (!global::Sekai.Mysekai.MysekaiFixtureUtility.IsBirthDayCutSceneFixture(fixture.FixtureId))
				{
					return null;
				}
				global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixtureByFixtureId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixtureByFixtureId(fixture.FixtureId);
				if (masterSystemFixtureByFixtureId == null)
				{
					return null;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayParty(masterSystemFixtureByFixtureId.externalId);
			}
			return null;
		}

		private void SetBeforeTermBalloonText(global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty)
		{
			bool flag = global::Sekai.Mysekai.MysekaiBirthdayPartyUtility.IsVirtualSingerAnniversary(masterBirthdayParty);
			_beforeTermBalloon.Setup(global::Sekai.WordingManager.Get((!flag) ? "MSG_MYSEKAI_BIRTHDAY_PARTY_BEFORE_TERM" : "MSG_MYSEKAI_ANNIVERSARY_PARTY_BEFORE_TERM"));
		}
	}
}
