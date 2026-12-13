using System;

namespace Sekai.Mysekai.ActionButton
{
	public class SelectFixtureHeadUpDisplayPresenter
	{
		private global::Sekai.Mysekai.SelectFixtureHeadUpDisplayView _selectFixtureHeadUpDisplayView;

		private global::Sekai.Mysekai.PlayerActionButtonType _prevActionButtonType;

		public global::Sekai.Mysekai.PlayerActionButtonType PrevActionButtonType => _prevActionButtonType;

		public SelectFixtureHeadUpDisplayPresenter(global::Sekai.Mysekai.SelectFixtureHeadUpDisplayView viewSelectFixtureHeadUpDisplayView)
		{
			_selectFixtureHeadUpDisplayView = viewSelectFixtureHeadUpDisplayView;
		}

		public void SetupSelectFixtureHeadUpDisplay()
		{
			_selectFixtureHeadUpDisplayView.Setup();
		}

		public void Update()
		{
			_selectFixtureHeadUpDisplayView.UpdateFollowTargetPos();
		}

		public void ChangeSelectFixture(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid, global::Sekai.Mysekai.MysekaiUniqueID prevUID, bool isSwitch, global::System.Action onClickHUD)
		{
			if ((uint)actionButtonType > 23u)
			{
				_selectFixtureHeadUpDisplayView.ResetFollowTarget();
			}
			else
			{
				if ((((((uint)(1 << (int)actionButtonType) >> 2) & 3) << 2) | ((((uint)(1 << (int)actionButtonType) >> 5) & 0xFF) << 5) | ((((uint)(1 << (int)actionButtonType) >> 14) & 3) << 14) | ((((uint)(1 << (int)actionButtonType) >> 17) & 3) << 17) | ((((uint)(1 << (int)actionButtonType) >> 22) & 3) << 22)) != 0)
				{
					_selectFixtureHeadUpDisplayView.ChangeSelectFixture(uid, isSwitch, onClickHUD);
				}
				else if (actionButtonType != global::Sekai.Mysekai.PlayerActionButtonType.None)
				{
					if (actionButtonType != global::Sekai.Mysekai.PlayerActionButtonType.Talk)
					{
						_selectFixtureHeadUpDisplayView.ResetFollowTarget();
						goto IL_0219;
					}
					_selectFixtureHeadUpDisplayView.ChangeSelectNPC(uid, prevUID, isSwitch, onClickHUD);
				}
			}
			IL_0219:
			_prevActionButtonType = actionButtonType;
		}

		public void ChangeSelectSketchFixture(global::Sekai.Mysekai.FixtureController target, bool isSwitch, global::System.Action onClickHUD = null)
		{
			_selectFixtureHeadUpDisplayView.ChangeSelectSketchFixture(target, isSwitch, onClickHUD);
		}

		private void ChangeSelectCharacter(global::Sekai.Mysekai.MysekaiUniqueID uid, global::Sekai.Mysekai.MysekaiUniqueID prevUID, bool isSwitch, global::System.Action onClickHUD)
		{
			_selectFixtureHeadUpDisplayView.ChangeSelectNPC(uid, prevUID, isSwitch, onClickHUD);
		}

		private void ChangeSelectFixture(global::Sekai.Mysekai.MysekaiUniqueID uid, bool isSwitch, global::System.Action onClickHUD)
		{
			_selectFixtureHeadUpDisplayView.ChangeSelectFixture(uid, isSwitch, onClickHUD);
		}

		public void ResetFollowTarget()
		{
			_selectFixtureHeadUpDisplayView.ResetFollowTarget();
		}

		public void Dispose()
		{
			_selectFixtureHeadUpDisplayView.Dispose();
		}
	}
}
