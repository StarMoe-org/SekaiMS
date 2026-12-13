using System;
using CP;
using ReSekai.Decompiler;
using Sekai.Avatar;
using Sekai.Mysekai.Site;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class PlayerAvatarDashState : PlayerAvatarStateBase
	{
		public const float MIN_RUN_MOTION_SPEED = 0.55f;

		public const float MAX_RUN_MOTION_SPEED = 1.8f;

		public const float NORMAL_ANIMATION_SPEED = 1.75f;

		public const float HARVEST_ANIMATION_SPEED = 2f;

		private const float FPS_MOVESPEED_ADJUST = 2f;

		public override PlayerActionState CurrentActionState => PlayerActionState.Dash;

		public PlayerAvatarDashState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
			: base(presenter, data)
		{
		}

		public override void Initialize()
		{
			PlayerAvatarPresenter playerAvatarPresenter = base.playerAvatarPresenter;
			nextStatus = PlayerActionState.None;
			playerAvatarPresenter.PlayerAvatarView.SetNavMeshAgentActive(isActive: false);
			base.playerAvatarPresenter.ChangeAnimation(global::Sekai.Avatar.AvatarConfig.MysekaiDashMotion);
			if (base.playerAvatarPresenter.PlayerAvatarView.NavMeshAgent != null && base.playerAvatarPresenter.PlayerAvatarView.NavMeshAgent.pathStatus != global::UnityEngine.AI.NavMeshPathStatus.PathInvalid)
			{
				PlayerAvatarView playerAvatarView = base.playerAvatarPresenter.PlayerAvatarView;
				PlayerStateActionData actionData = ActionData;
				playerAvatarView.NavMeshAgent.SetDestination(actionData.TargetPosition);
			}
		}

		public override void UpdateState()
		{
			if (!playerAvatarPresenter.PlayerAvatarView.NavMeshAgent.isOnNavMesh)
			{
				return;
			}
			PlayerStateActionData actionData = ActionData;
			float x = actionData.InputVec.x;
			float y = actionData.InputVec.y;
			float z = actionData.InputVec.z;
			float num = global::ReSekai.Decompiler.NativeImports.atan2f(x, z);
			playerAvatarPresenter.PlayerAvatarView.transform.rotation = global::UnityEngine.Quaternion.Euler(0f, num * 57.29578f, 0f);
			float mysekaiDashSpeedRate = global::Sekai.ClientConfig.Mysekai.MysekaiDashSpeedRate;
			float num2 = global::Sekai.ClientConfig.Mysekai.MysekaiNormalMoveScale;
			float num3;
			if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == global::Sekai.MysekaiSiteType.grassland)
			{
				num2 = global::Sekai.ClientConfig.Mysekai.MysekaiHarvestMoveScale;
				num3 = 2f;
			}
			else
			{
				num3 = 1.75f;
			}
			// SekaiMS: half speed in the VR's first person too, as in the game's own first person.
			CameraStateType currentState = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.CurrentState;
			global::UnityEngine.AI.NavMeshAgent navMeshAgent = playerAvatarPresenter.PlayerAvatarView.NavMeshAgent;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			navMeshAgent.Move(new global::UnityEngine.Vector3
			{
				x = x * (mysekaiDashSpeedRate * ((currentState != CameraStateType.FPS && currentState != CameraStateType.VR) ? num2 : (num2 * 0.5f))) * deltaTime,
				y = y * (mysekaiDashSpeedRate * ((currentState != CameraStateType.FPS && currentState != CameraStateType.VR) ? num2 : (num2 * 0.5f))) * deltaTime,
				z = z * (mysekaiDashSpeedRate * ((currentState != CameraStateType.FPS && currentState != CameraStateType.VR) ? num2 : (num2 * 0.5f))) * deltaTime
			});
			PlayerAvatarView playerAvatarView = playerAvatarPresenter.PlayerAvatarView;
			float speed;
			if (!((float)global::System.Math.Sqrt(x * x + z * z) * num3 < 0.55f))
			{
				float num4 = (float)global::System.Math.Sqrt(x * x + z * z) * num3;
				float num5 = 1.8f;
				float num6 = num4;
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				speed = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
			}
			else
			{
				speed = 0.55f;
			}
			playerAvatarView.UpdateAnimationSpeed(speed);
			global::UnityEngine.Vector3 position = playerAvatarPresenter.PlayerAvatarView.transform.position;
			ActionData.SetTargetPos(position);
			if (playerAvatarPresenter.PlayerAvatarView.NavMeshAgent.pathStatus != global::UnityEngine.AI.NavMeshPathStatus.PathInvalid)
			{
				bool flag = playerAvatarPresenter.PlayerAvatarView.NavMeshAgent.SetDestination(position);
				global::UnityEngine.AI.NavMeshAgent navMeshAgent2 = playerAvatarPresenter.PlayerAvatarView.NavMeshAgent;
				global::UnityEngine.Vector3 steeringTarget = navMeshAgent2.steeringTarget;
				float num11;
				float num12;
				float num13;
				if ((float)global::System.Math.Sqrt((steeringTarget.z - position.z) * (steeringTarget.z - position.z) + ((steeringTarget.x - position.x) * (steeringTarget.x - position.x) + (steeringTarget.y - position.y) * (steeringTarget.y - position.y))) > 1E-05f)
				{
					float num9 = (steeringTarget.x - position.x) / (float)global::System.Math.Sqrt((steeringTarget.z - position.z) * (steeringTarget.z - position.z) + ((steeringTarget.x - position.x) * (steeringTarget.x - position.x) + (steeringTarget.y - position.y) * (steeringTarget.y - position.y)));
					float num10 = (steeringTarget.y - position.y) / (float)global::System.Math.Sqrt((steeringTarget.z - position.z) * (steeringTarget.z - position.z) + ((steeringTarget.x - position.x) * (steeringTarget.x - position.x) + (steeringTarget.y - position.y) * (steeringTarget.y - position.y)));
					num11 = (steeringTarget.z - position.z) / (float)global::System.Math.Sqrt((steeringTarget.z - position.z) * (steeringTarget.z - position.z) + ((steeringTarget.x - position.x) * (steeringTarget.x - position.x) + (steeringTarget.y - position.y) * (steeringTarget.y - position.y)));
					num12 = num10;
					num13 = num9;
				}
				else
				{
					num13 = global::UnityEngine.Vector3.zero.x;
					num12 = global::UnityEngine.Vector3.zero.y;
					num11 = global::UnityEngine.Vector3.zero.z;
				}
				float speed2 = playerAvatarPresenter.PlayerAvatarView.NavMeshAgent.speed;
				navMeshAgent2.velocity = new global::UnityEngine.Vector3
				{
					x = num13 * speed2,
					y = num12 * speed2,
					z = num11 * speed2
				};
			}
		}

		public override void Dispose()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Stop(EffectType.Dash);
		}
	}
}
