using System;
using System.Collections.Generic;
using CP;
using JetBrains.Annotations;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class PlayerAvatarStateMachine : global::System.IDisposable
	{
		private PlayerAvatarPresenter _presenter;

		private PlayerAvatarView _view;

		private PlayerStateActionData _actionData;

		protected PlayerActionState currentStatus = PlayerActionState.None;

		private global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.PlayerActionState, global::Sekai.Mysekai.PlayerAvatarStateBase> stateBehaviours;

		private global::UnityEngine.AI.NavMeshPath navMeshPath;

		private bool _isMine;

		public PlayerActionState CurrentState => currentStatus;

		public PlayerActionState CurrentSubStatus { get; private set; }

		public void Setup(PlayerAvatarPresenter presenter, PlayerAvatarView view, PlayerStateActionData data, bool isMine)
		{
			_presenter = presenter;
			_view = view;
			_actionData = data;
			_isMine = isMine;
			navMeshPath = new global::UnityEngine.AI.NavMeshPath();
			global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.PlayerActionState, global::Sekai.Mysekai.PlayerAvatarStateBase> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.PlayerActionState, global::Sekai.Mysekai.PlayerAvatarStateBase>();
			dictionary[PlayerActionState.Idle] = new PlayerAvatarIdleState(_presenter, _actionData);
			dictionary[PlayerActionState.Move] = new PlayerAvatarMoveState(_presenter, _actionData);
			dictionary[PlayerActionState.AutoMove] = new PlayerAvatarAutoMoveState(_presenter, _actionData);
			dictionary[PlayerActionState.Swing] = new PlayerAvatarSwingState(_presenter, _actionData);
			dictionary[PlayerActionState.LockOn] = new PlayerAvatarLockOnState(_presenter, _actionData);
			dictionary[PlayerActionState.Talk] = new PlayerAvatarTalkState(_presenter, _actionData);
			dictionary[PlayerActionState.Harvest] = new PlayerAvatarHarvestState(_presenter, _actionData);
			dictionary[PlayerActionState.Delivery] = new PlayerAvatarDeliveryState(_presenter, _actionData);
			dictionary[PlayerActionState.DeliveryHonorReward] = new PlayerAvatarDeliveryHonorRewardState(_presenter, _actionData);
			dictionary[PlayerActionState.SwitchGimmick] = new PlayerAvatarSwitchGimmickState(_presenter, _actionData);
			dictionary[PlayerActionState.ExitMoveHouse] = new PlayerAvatarExitMoveHouseState(_presenter, _actionData);
			dictionary[PlayerActionState.EnterMoveHouse] = new PlayerAvatarEnterMoveHouseState(_presenter, _actionData);
			dictionary[PlayerActionState.EnterMoveMyRoom] = new PlayerAvatarEnterMoveMyRoomState(_presenter, _actionData);
			dictionary[PlayerActionState.ExitMoveMyRoom] = new PlayerAvatarExitMoveMyRoomState(_presenter, _actionData);
			dictionary[PlayerActionState.Refresh] = new PlayerAvatarRefreshState(_presenter, _actionData);
			dictionary[PlayerActionState.Emote] = new PlayerAvatarEmoteState(_presenter, _actionData);
			dictionary[PlayerActionState.VisitOtherMysekai] = new PlayerAvatarVisitOtherMysekaiState(_presenter, _actionData);
			dictionary[PlayerActionState.JoinOtherMysekai] = new PlayerAvatarJoinOtherMysekaiState(_presenter, _actionData);
			dictionary[PlayerActionState.PreMoveHouse] = new PlayerAvatarPreHouseMoveState(_presenter, _actionData);
			dictionary[PlayerActionState.PreJoinOtherMysekai] = new PlayerAvatarPreJoinOtherMysekaiState(_presenter, _actionData);
			dictionary[PlayerActionState.Dash] = new PlayerAvatarDashState(_presenter, _actionData);
			dictionary[PlayerActionState.Craft] = new PlayerAvatarCraftMotionState(_presenter, _actionData);
			dictionary[PlayerActionState.Draw] = new PlayerAvatarDrawMotionState(_presenter, _actionData);
			dictionary[PlayerActionState.Sketch] = new PlayerAvatarSketchMotionState(_presenter, _actionData);
			dictionary[PlayerActionState.SelectSketchItem] = new PlayerAvatarSelectSketchItemState(_presenter, _actionData);
			dictionary[PlayerActionState.UseTimelineFixture] = new PlayerAvatarUseTimelineFixtureState(_presenter, _actionData);
			dictionary[PlayerActionState.Edit] = new PlayerAvatarEditState(_presenter, _actionData);
			dictionary[PlayerActionState.ExitHarvestSite] = new PlayerAvatarExitHarvestSiteState(_presenter, _actionData);
			dictionary[PlayerActionState.EnterHarvestSite] = new PlayerAvatarEnterHarvestSiteState(_presenter, _actionData);
			dictionary[PlayerActionState.ExitDeliverySite] = new PlayerAvatarExitDeliverySiteState(_presenter, _actionData);
			dictionary[PlayerActionState.EnterDeliverySite] = new PlayerAvatarEnterDeliverySiteState(_presenter, _actionData);
			stateBehaviours = dictionary;
			InitializeStatus();
		}

		public void OnUpdate()
		{
			if (currentStatus != PlayerActionState.None && !stateBehaviours.IsNullOrEmpty() && stateBehaviours.ContainsKey(currentStatus))
			{
				PlayerAvatarStateBase playerAvatarStateBase = stateBehaviours[currentStatus];
				playerAvatarStateBase.UpdateState();
				PlayerActionState nextStatus = playerAvatarStateBase.nextStatus;
				if (nextStatus != PlayerActionState.None)
				{
					ChangeStatus(nextStatus);
				}
			}
		}

		private void InitializeStatus()
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.PlayerActionState, global::Sekai.Mysekai.PlayerAvatarStateBase> dictionary = stateBehaviours;
			currentStatus = PlayerActionState.Idle;
			dictionary[PlayerActionState.Idle].Initialize();
			CurrentSubStatus = PlayerActionState.None;
		}

		public void MoveTo(global::UnityEngine.Vector3 moveForward)
		{
			_actionData.SetInputVec(moveForward);
			ChangeStatus((!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.IsDashMode) ? PlayerActionState.Move : PlayerActionState.Dash);
		}

		public void OnMoveFinish()
		{
			ChangeStatus(PlayerActionState.Idle);
		}

		public void ChangeStatus(PlayerActionState status)
		{
			PlayerActionState playerActionState = currentStatus;
			if (playerActionState == status || (!_actionData.CanIntercept && _isMine))
			{
				return;
			}
			if ((uint)(status + -1) >= 2u && playerActionState == PlayerActionState.Move && _view.NavMeshAgent.isActiveAndEnabled)
			{
				global::UnityEngine.Vector3 position = _view.transform.position;
				_actionData.SetTargetPos(position);
				if (_view.NavMeshAgent != null)
				{
					bool flag = _view.NavMeshAgent.SetDestination(position);
				}
			}
			stateBehaviours[currentStatus]?.Dispose();
			global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.PlayerActionState, global::Sekai.Mysekai.PlayerAvatarStateBase> dictionary = stateBehaviours;
			currentStatus = status;
			dictionary[status].Initialize();
			if (_isMine && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerActionState((status != PlayerActionState.Move) ? status : PlayerActionState.AutoMove);
			}
		}

		public void ChangeSubStatus(PlayerActionState status)
		{
			if (CurrentSubStatus != status)
			{
				bool isMine = _isMine;
				CurrentSubStatus = status;
				if (isMine && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room != null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerActionSubState(status);
				}
			}
		}

		public void Dispose()
		{
			stateBehaviours[currentStatus]?.Dispose();
			_view = null;
			navMeshPath = null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public PlayerAvatarStateBase GetStateBehaviour(PlayerActionState state)
		{
			if (stateBehaviours.ContainsKey(state))
			{
				return stateBehaviours[state];
			}
			return null;
		}
	}
}
