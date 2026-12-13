using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Timeline;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class SubFixtureActionLowerState : NPCLowerStateBase
	{
		private enum Phase
		{
			MovingToActionPoint,
			Rotating,
			WaitingMainComplete
		}

		private readonly FixtureController _targetFixture;

		private readonly NPCAvatarAITalkData _talkData;

		private Phase _phase;

		private float _mainOffPlanElapsedTime;

		private const float MAIN_OFF_PLAN_RELEASE_GRACE_SECONDS = 1f;

		public override bool BlocksPhotoShotCapture => true;

		public override bool CanBeRecruited => false;

		public override bool IsMultiCharacterAction => true;

		public bool IsArrived { get; private set; }

		public NPCAvatarAITalkData SharedTalkData => _talkData;

		public override bool CanInterrupt => false;

		public SubFixtureActionLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, FixtureController targetFixture, NPCAvatarAITalkData talkData = null)
			: base(presenter, model, arrivalContext)
		{
			_targetFixture = targetFixture;
			_talkData = talkData;
		}

		protected override void OnEnter()
		{
			FixtureController targetFixture = _targetFixture;
			IsArrived = false;
			if (targetFixture != null)
			{
				_presenter.ChangeStateTypeOnly(NPCActionStateType.FixtureAction);
				FixtureController targetFixture2 = _targetFixture;
				if (targetFixture2 != null)
				{
					if (targetFixture2.ActionPoints == null)
					{
						StartRotating();
						return;
					}
					if (_targetFixture.ActionPoints.Count < 1)
					{
						StartRotating();
						return;
					}
					global::UnityEngine.Vector3 actionPointPosition = GetActionPointPosition();
					global::UnityEngine.Vector3 position = _presenter.Position;
					if (!((float)global::System.Math.Sqrt((position.z - actionPointPosition.z) * (position.z - actionPointPosition.z) + ((position.x - actionPointPosition.x) * (position.x - actionPointPosition.x) + (position.y - actionPointPosition.y) * (position.y - actionPointPosition.y))) > 0.01f))
					{
						StartRotating();
						return;
					}
					global::UnityEngine.AI.NavMeshAgent navMeshAgent = _presenter.NavMeshAgent;
					float sqrDistance;
					if (CanWalk(navMeshAgent))
					{
						_presenter.SetupMoveNavMesh();
						_presenter.ChangeStateTypeOnly(NPCActionStateType.AutoMove);
						bool flag = navMeshAgent.SetDestination(actionPointPosition);
						_phase = Phase.MovingToActionPoint;
					}
					else if (!IsFarFromActionPoint(out sqrDistance))
					{
						StartRotating();
					}
					else
					{
						string walkDisabledReason = GetWalkDisabledReason(navMeshAgent);
						IsArrived = false;
						IsComplete = true;
					}
				}
				else
				{
					StartRotating();
				}
			}
			else
			{
				IsArrived = true;
				IsComplete = true;
			}
		}

		private bool IsFarFromActionPoint(out float sqrDistance)
		{
			global::UnityEngine.Vector3 position = _presenter.Position;
			global::UnityEngine.Vector3 actionPointPosition = GetActionPointPosition();
			sqrDistance = (position.z - actionPointPosition.z) * (position.z - actionPointPosition.z) + ((position.x - actionPointPosition.x) * (position.x - actionPointPosition.x) + (position.y - actionPointPosition.y) * (position.y - actionPointPosition.y));
			float num = sqrDistance;
			float wALK_MOVE_MAX_DISTANCE = global::Sekai.Mysekai.Timeline.NPCFixtureTimelineController.WALK_MOVE_MAX_DISTANCE;
			return num > wALK_MOVE_MAX_DISTANCE * wALK_MOVE_MAX_DISTANCE;
		}

		private void FailToJoin(string reason, float sqrDistance)
		{
			IsArrived = false;
			IsComplete = true;
		}

		private static bool CanWalk(global::UnityEngine.AI.NavMeshAgent agent)
		{
			if (!(agent == null))
			{
				if (!agent.isActiveAndEnabled)
				{
					return false;
				}
				return agent.isOnNavMesh;
			}
			return false;
		}

		private static string GetWalkDisabledReason(global::UnityEngine.AI.NavMeshAgent agent)
		{
			if (agent == null)
			{
				return "agent未生成";
			}
			return (!agent.isActiveAndEnabled) ? "agent無効" : "NavMesh外";
		}

		protected override void OnUpdate()
		{
			UpdateMainPlanWatchdog();
			if (!IsComplete)
			{
				switch (_phase)
				{
				case Phase.MovingToActionPoint:
					UpdateMovingToActionPoint();
					break;
				case Phase.Rotating:
					UpdateRotating();
					break;
				}
			}
		}

		private void UpdateMainPlanWatchdog()
		{
			NPCAvatarAITalkData talkData = _talkData;
			if (talkData == null)
			{
				return;
			}
			NPCAvatarPresenter mainNpcAvatarCharacter = talkData.MainNpcAvatarCharacter;
			if (mainNpcAvatarCharacter == null || mainNpcAvatarCharacter == _presenter)
			{
				return;
			}
			if (IsMainOnSharedPlan(mainNpcAvatarCharacter))
			{
				_mainOffPlanElapsedTime = 0f;
				return;
			}
			float mainOffPlanElapsedTime = _mainOffPlanElapsedTime;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			_mainOffPlanElapsedTime = mainOffPlanElapsedTime + deltaTime;
			if (!(mainOffPlanElapsedTime + deltaTime < 1f))
			{
				IsComplete = true;
			}
		}

		private bool IsMainOnSharedPlan(NPCAvatarPresenter main)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = main.ActionModel?.PendingTalkData;
			NPCAvatarAITalkData talkData = _talkData;
			if (nPCAvatarAITalkData != talkData)
			{
				NPCHFSMController hFSMController = main.HFSMController;
				if (hFSMController != null)
				{
					NPCLowerStateBase currentLowerState = hFSMController.CurrentLowerState;
					if (currentLowerState == null)
					{
						return false;
					}
					if (!(currentLowerState is MultiFixtureActionLowerState))
					{
						return false;
					}
					if ((currentLowerState as MultiFixtureActionLowerState).ActiveTalkData != talkData)
					{
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		protected override void OnExit()
		{
			NPCTweetUtility.HideTweet(_presenter, _model);
		}

		private void UpdateMovingToActionPoint()
		{
			global::UnityEngine.AI.NavMeshAgent navMeshAgent = _presenter.NavMeshAgent;
			float sqrDistance2;
			if (CanWalk(navMeshAgent))
			{
				if (navMeshAgent.pathPending)
				{
					return;
				}
				if (navMeshAgent.hasPath && navMeshAgent.pathStatus != global::UnityEngine.AI.NavMeshPathStatus.PathInvalid)
				{
					if (!(navMeshAgent.remainingDistance > navMeshAgent.stoppingDistance))
					{
						if (navMeshAgent.isOnNavMesh)
						{
							navMeshAgent.ResetPath();
							StartRotating();
						}
						else
						{
							StartRotating();
						}
					}
					return;
				}
				if (navMeshAgent.isOnNavMesh)
				{
					navMeshAgent.ResetPath();
				}
				if (IsFarFromActionPoint(out var _))
				{
					IsArrived = false;
					IsComplete = true;
				}
				else
				{
					StartRotating();
				}
			}
			else if (!IsFarFromActionPoint(out sqrDistance2))
			{
				StartRotating();
			}
			else
			{
				string walkDisabledReason = GetWalkDisabledReason(navMeshAgent);
				IsArrived = false;
				IsComplete = true;
			}
		}

		private void StartRotating()
		{
			_presenter.Stop();
			FixtureAttachPoint actionPoint = GetActionPoint();
			if (actionPoint != null)
			{
				global::UnityEngine.Vector3 forward = actionPoint.StartLoc.transform.forward;
				global::UnityEngine.Vector3 position = _presenter.Position;
				float rotateTime = MysekaiUtility.GetRotateTime(_presenter, new global::UnityEngine.Vector3
				{
					x = forward.x + position.x,
					y = forward.y + position.y,
					z = forward.z + position.z
				});
				_presenter.DoLookAtAsync(new global::UnityEngine.Vector3
				{
					x = forward.x + position.x,
					y = forward.y + position.y,
					z = forward.z + position.z
				}, rotateTime).Forget();
				_phase = Phase.Rotating;
			}
			else
			{
				FinishArrival();
			}
		}

		private void UpdateRotating()
		{
			if (!_presenter.ActionModel.IsRotating)
			{
				FinishArrival();
			}
		}

		private void FinishArrival()
		{
			_presenter.ChangeStateTypeOnly(NPCActionStateType.FixtureAction);
			IsArrived = true;
			_phase = Phase.WaitingMainComplete;
		}

		private FixtureAttachPoint GetActionPoint()
		{
			if (_targetFixture.ActionPoints != null)
			{
				if (_targetFixture.ActionPoints.Count == 0)
				{
					return null;
				}
				NPCAvatarAITalkData talkData = _talkData;
				if (talkData != null)
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList = talkData.FixtureNpcActionLocateDataList;
					if (fixtureNpcActionLocateDataList == null)
					{
						return _targetFixture.ActionPoints[0];
					}
					global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = fixtureNpcActionLocateDataList.FirstOrDefault((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData d) => _model.CharacterUnitId == d.gameCharacterUnitId);
					if (fixtureNpcActionLocateData.gameCharacterUnitId == 0)
					{
						return _targetFixture.ActionPoints[0];
					}
					if ((uint)fixtureNpcActionLocateData.index >> 31 << 31 != 0)
					{
						return _targetFixture.ActionPoints[0];
					}
					if (_targetFixture.ActionPoints.Count <= fixtureNpcActionLocateData.index)
					{
						return _targetFixture.ActionPoints[0];
					}
					return _targetFixture.ActionPoints[fixtureNpcActionLocateData.index];
				}
				return _targetFixture.ActionPoints[0];
			}
			return null;
		}

		private global::UnityEngine.Vector3 GetActionPointPosition()
		{
			FixtureAttachPoint actionPoint = GetActionPoint();
			if (actionPoint != null)
			{
				if (!global::UnityEngine.AI.NavMesh.SamplePosition(actionPoint.StartLoc.transform.position, out var hit, 0.5f, -1))
				{
					return _targetFixture.GlobalPosition;
				}
				return ((global::UnityEngine.AI.NavMeshHit)hit).position;
			}
			return _targetFixture.GlobalPosition;
		}
	}
}
