using System;
using Sekai.Avatar;
using Sekai.Mysekai.Site;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class PlayerAvatarAutoMoveState : PlayerAvatarStateBase
	{
		private const float THRESHOLD_DISTANCE_POSITION_CHANGE = 0.1f;

		private const float THRESHOLD_NO_POSITION_CHANGE_OVER_PERIOD = 0.5f;

		private global::UnityEngine.Vector3 _lastPosition;

		private float _timePositionUnchanged;

		public override PlayerActionState CurrentActionState => PlayerActionState.AutoMove;

		public PlayerAvatarAutoMoveState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			PlayerAvatarPresenter playerAvatarPresenter = base.playerAvatarPresenter;
			nextStatus = PlayerActionState.None;
			_timePositionUnchanged = 0f;
			if (playerAvatarPresenter.PlayerAvatarView.NavMeshAgent != null)
			{
				base.playerAvatarPresenter.PlayerAvatarView.SetNavMeshAgentActive(isActive: true);
				PlayerAvatarView playerAvatarView = base.playerAvatarPresenter.PlayerAvatarView;
				PlayerStateActionData actionData = ActionData;
				bool flag = playerAvatarView.NavMeshAgent.SetDestination(actionData.TargetPosition);
			}
			base.playerAvatarPresenter.ChangeAnimation(global::Sekai.Avatar.AvatarConfig.RunMotion);
		}

		public override void UpdateState()
		{
			if (base.playerAvatarPresenter.PlayerAvatarView.NavMeshAgent == null || !base.playerAvatarPresenter.PlayerAvatarView.NavMeshAgent.isOnNavMesh)
			{
				return;
			}
			global::UnityEngine.AI.NavMeshAgent navMeshAgent = base.playerAvatarPresenter.PlayerAvatarView.NavMeshAgent;
			global::UnityEngine.Vector3 steeringTarget = navMeshAgent.steeringTarget;
			global::UnityEngine.Vector3 position = base.playerAvatarPresenter.PlayerAvatarView.transform.position;
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt((steeringTarget.z - position.z) * (steeringTarget.z - position.z) + ((steeringTarget.x - position.x) * (steeringTarget.x - position.x) + (steeringTarget.y - position.y) * (steeringTarget.y - position.y))) > 1E-05f)
			{
				float num = (steeringTarget.x - position.x) / (float)global::System.Math.Sqrt((steeringTarget.z - position.z) * (steeringTarget.z - position.z) + ((steeringTarget.x - position.x) * (steeringTarget.x - position.x) + (steeringTarget.y - position.y) * (steeringTarget.y - position.y)));
				float num2 = (steeringTarget.y - position.y) / (float)global::System.Math.Sqrt((steeringTarget.z - position.z) * (steeringTarget.z - position.z) + ((steeringTarget.x - position.x) * (steeringTarget.x - position.x) + (steeringTarget.y - position.y) * (steeringTarget.y - position.y)));
				num3 = (steeringTarget.z - position.z) / (float)global::System.Math.Sqrt((steeringTarget.z - position.z) * (steeringTarget.z - position.z) + ((steeringTarget.x - position.x) * (steeringTarget.x - position.x) + (steeringTarget.y - position.y) * (steeringTarget.y - position.y)));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num5 = global::UnityEngine.Vector3.zero.x;
				num4 = global::UnityEngine.Vector3.zero.y;
				num3 = global::UnityEngine.Vector3.zero.z;
			}
			float speed = base.playerAvatarPresenter.PlayerAvatarView.NavMeshAgent.speed;
			navMeshAgent.velocity = new global::UnityEngine.Vector3
			{
				x = num5 * speed,
				y = num4 * speed,
				z = num3 * speed
			};
			global::UnityEngine.Vector3 velocity = base.playerAvatarPresenter.PlayerAvatarView.NavMeshAgent.velocity;
			float num6;
			if (!ActionData.IsStoppedNoPositionChangeOverPeriod)
			{
				num6 = velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y);
			}
			else
			{
				UpdateTimePositionUnchanged();
				if (!(_timePositionUnchanged >= 0.5f))
				{
					num6 = velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y);
				}
				else
				{
					PlayerAvatarPresenter playerAvatarPresenter = base.playerAvatarPresenter;
					ActionData.SetTargetPos(playerAvatarPresenter.Position);
					PlayerAvatarView playerAvatarView = base.playerAvatarPresenter.PlayerAvatarView;
					PlayerStateActionData actionData = ActionData;
					bool flag = playerAvatarView.NavMeshAgent.SetDestination(actionData.TargetPosition);
					num6 = 0f;
				}
			}
			PlayerStateActionData actionData2 = ActionData;
			PlayerAvatarView playerAvatarView2 = base.playerAvatarPresenter.PlayerAvatarView;
			float x = actionData2.TargetPosition.x;
			float y = actionData2.TargetPosition.y;
			float z = actionData2.TargetPosition.z;
			global::UnityEngine.Vector3 position2 = playerAvatarView2.transform.position;
			if (num6 <= 0.01f)
			{
				PlayerStateActionData actionData3 = ActionData;
				float destinationThreshold = actionData3.DestinationThreshold;
				if (!((float)global::System.Math.Sqrt((z - position2.z) * (z - position2.z) + ((x - position2.x) * (x - position2.x) + (y - position2.y) * (y - position2.y))) < destinationThreshold))
				{
					LookAt();
					return;
				}
				actionData3.SetInterceptFlag(flag: true);
				nextStatus = PlayerActionState.Idle;
			}
			else
			{
				LookAt();
			}
		}

		private void UpdateTimePositionUnchanged()
		{
			global::UnityEngine.Vector3 position = playerAvatarPresenter.PlayerAvatarView.transform.position;
			float x = _lastPosition.x;
			float y = _lastPosition.y;
			float z = _lastPosition.z;
			float timePositionUnchanged = (((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) < 0.1f) ? (_timePositionUnchanged + global::UnityEngine.Time.deltaTime) : 0f);
			_lastPosition = position;
			_timePositionUnchanged = timePositionUnchanged;
		}

		private void ResetTimePositionUnchanged()
		{
			_timePositionUnchanged = 0f;
		}

		private bool HasNoPositionChangeOverPeriod()
		{
			return _timePositionUnchanged >= 0.5f;
		}

		private void LookAt()
		{
			global::UnityEngine.Quaternion rotation;
			if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteCategory != global::Sekai.MysekaiSiteCategory.housing_home && global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteCategory != global::Sekai.MysekaiSiteCategory.housing_room)
			{
				rotation = global::UnityEngine.Quaternion.LookRotation(playerAvatarPresenter.PlayerAvatarView.NavMeshAgent.velocity);
			}
			else
			{
				global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.LookRotation(playerAvatarPresenter.PlayerAvatarView.NavMeshAgent.velocity).eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				rotation = global::UnityEngine.Quaternion.Euler(0f, vector2.y, 0f);
			}
			playerAvatarPresenter.PlayerAvatarView.transform.rotation = rotation;
		}
	}
}
