using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai.Multi;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class NPCActionPointApproach
	{
		private enum Step
		{
			WalkingToActionPoint,
			MovingToExactPoint,
			SwitchingToIdleAnim,
			Done
		}

		private const float EXACT_ARRIVE_EPSILON = 0.005f;

		private const float APPROACH_STOPPING_DISTANCE = 0.01f;

		public const float WALK_STALL_TIMEOUT_SECONDS = 3f;

		public const float WALK_STALL_PROGRESS_EPSILON = 0.05f;

		private float _originalStoppingDistance;

		private float _walkStallSeconds;

		private global::UnityEngine.Vector3 _walkStallAnchorPosition;

		private bool _hasModifiedStoppingDistance;

		private const float EXACT_MOVE_MAX_DISTANCE = 0.5f;

		private const float EXACT_MOVE_WALK_BLEND_SECONDS = 0.1f;

		private const float EXACT_MOVE_WALK_MIN_DISTANCE = 0.15f;

		private const float EXACT_MOVE_IDLE_BLEND_SECONDS = 0.15f;

		private global::UnityEngine.Vector3 _exactTargetPosition;

		private float _exactMoveSpeed;

		private float _exactMoveElapsedSeconds;

		private float _exactMoveTimeoutSeconds;

		private bool _restoreNavMeshAfterExactMove;

		private readonly NPCAvatarPresenter _presenter;

		private Step _step;

		private FixtureAttachPoint _actionPoint;

		public NPCActionPointApproach(NPCAvatarPresenter presenter)
		{
			_presenter = presenter;
		}

		public void Start(FixtureController fixture, NPCAvatarAITalkData locateSource, int characterUnitId)
		{
			_actionPoint = null;
			if (fixture != null)
			{
				if (fixture.ActionPoints == null)
				{
					StartSwitchingToIdleAnim();
					return;
				}
				if (fixture.ActionPoints.Count == 0)
				{
					StartSwitchingToIdleAnim();
					return;
				}
				_actionPoint = GetTargetActionPoint(fixture, locateSource, characterUnitId);
				FixtureAttachPoint actionPoint = _actionPoint;
				if (actionPoint == null)
				{
					StartSwitchingToIdleAnim();
					return;
				}
				global::UnityEngine.Vector3 position = actionPoint.StartLoc.transform.position;
				float y;
				float num;
				float num2;
				if (!global::UnityEngine.AI.NavMesh.SamplePosition(position, out var hit, 0.5f, -1))
				{
					float z = position.z;
					float x = position.x;
					y = position.y;
					num = x;
					num2 = z;
				}
				else
				{
					position = ((global::UnityEngine.AI.NavMeshHit)hit).position;
					float z2 = position.z;
					float x2 = position.x;
					y = position.y;
					num = x2;
					num2 = z2;
				}
				global::UnityEngine.Vector3 position2 = _presenter.Position;
				if ((float)global::System.Math.Sqrt((position2.z - num2) * (position2.z - num2) + ((position2.x - num) * (position2.x - num) + (position2.y - y) * (position2.y - y))) > 0.01f)
				{
					global::UnityEngine.AI.NavMeshAgent navMeshAgent = _presenter.NavMeshAgent;
					if (!(navMeshAgent != null))
					{
						StartMovingToExactPoint();
						return;
					}
					if (!navMeshAgent.isActiveAndEnabled)
					{
						StartMovingToExactPoint();
						return;
					}
					if (!navMeshAgent.isOnNavMesh)
					{
						StartMovingToExactPoint();
						return;
					}
					_presenter.SetupMoveNavMesh();
					_presenter.ChangeStateTypeOnly(NPCActionStateType.AutoMove);
					_originalStoppingDistance = navMeshAgent.stoppingDistance;
					navMeshAgent.stoppingDistance = 0.01f;
					_hasModifiedStoppingDistance = true;
					bool flag = navMeshAgent.SetDestination(position);
					NPCAvatarPresenter presenter = _presenter;
					_walkStallSeconds = 0f;
					_walkStallAnchorPosition = presenter.Position;
					_step = Step.WalkingToActionPoint;
				}
				else
				{
					StartMovingToExactPoint();
				}
			}
			else
			{
				StartSwitchingToIdleAnim();
			}
		}

		public void Cancel()
		{
			if (_step == Step.Done)
			{
				return;
			}
			RestoreStoppingDistance();
			Step step = _step;
			if (step == Step.WalkingToActionPoint)
			{
				global::UnityEngine.AI.NavMeshAgent navMeshAgent = _presenter.NavMeshAgent;
				if (navMeshAgent != null)
				{
					if (!navMeshAgent.isActiveAndEnabled)
					{
						step = _step;
					}
					else if (!navMeshAgent.isOnNavMesh)
					{
						step = _step;
					}
					else
					{
						navMeshAgent.ResetPath();
						navMeshAgent.velocity = global::UnityEngine.Vector3.zero;
						step = _step;
					}
				}
				else
				{
					step = _step;
				}
			}
			if (step == Step.MovingToExactPoint)
			{
				FinishExactMove();
			}
			_step = Step.Done;
		}

		public bool Update()
		{
			switch (_step)
			{
			case Step.WalkingToActionPoint:
				UpdateWalkingToActionPoint();
				break;
			case Step.MovingToExactPoint:
				UpdateMovingToExactPoint();
				break;
			case Step.SwitchingToIdleAnim:
				UpdateSwitchingToIdleAnim();
				break;
			}
			return _step == Step.Done;
		}

		private void UpdateWalkingToActionPoint()
		{
			global::UnityEngine.AI.NavMeshAgent navMeshAgent = _presenter.NavMeshAgent;
			if (!(navMeshAgent == null))
			{
				if (!navMeshAgent.isActiveAndEnabled)
				{
					RestoreStoppingDistance();
					StartSwitchingToIdleAnim();
				}
				else
				{
					if (navMeshAgent.pathPending)
					{
						return;
					}
					if (navMeshAgent.hasPath && navMeshAgent.pathStatus != global::UnityEngine.AI.NavMeshPathStatus.PathInvalid && navMeshAgent.remainingDistance > navMeshAgent.stoppingDistance)
					{
						UpdateWalkStallDetection();
						return;
					}
					if (navMeshAgent.isOnNavMesh)
					{
						navMeshAgent.ResetPath();
					}
					RestoreStoppingDistance();
					StartMovingToExactPoint();
				}
			}
			else
			{
				RestoreStoppingDistance();
				StartSwitchingToIdleAnim();
			}
		}

		private void UpdateWalkStallDetection()
		{
			global::UnityEngine.Vector3 position = _presenter.Position;
			float x = _walkStallAnchorPosition.x;
			float y = _walkStallAnchorPosition.y;
			float z = _walkStallAnchorPosition.z;
			if ((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) > 0.05f)
			{
				_walkStallAnchorPosition = position;
				_walkStallSeconds = 0f;
				return;
			}
			float walkStallSeconds = _walkStallSeconds;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			_walkStallSeconds = walkStallSeconds + deltaTime;
			if (walkStallSeconds + deltaTime < 3f)
			{
				return;
			}
			global::UnityEngine.AI.NavMeshAgent navMeshAgent = _presenter.NavMeshAgent;
			if (navMeshAgent != null)
			{
				if (!navMeshAgent.isOnNavMesh)
				{
					RestoreStoppingDistance();
					StartMovingToExactPoint();
					return;
				}
				navMeshAgent.ResetPath();
			}
			RestoreStoppingDistance();
			StartMovingToExactPoint();
		}

		private void RestoreStoppingDistance()
		{
			if (_hasModifiedStoppingDistance)
			{
				NPCAvatarPresenter presenter = _presenter;
				_hasModifiedStoppingDistance = false;
				global::UnityEngine.AI.NavMeshAgent navMeshAgent = presenter.NavMeshAgent;
				if (navMeshAgent != null)
				{
					navMeshAgent.stoppingDistance = _originalStoppingDistance;
				}
			}
		}

		private void StartMovingToExactPoint()
		{
			FixtureAttachPoint actionPoint = _actionPoint;
			if (actionPoint != null && !(actionPoint.StartLoc == null))
			{
				global::UnityEngine.Transform viewTransform = _presenter.GetViewTransform();
				if (!(viewTransform == null))
				{
					global::UnityEngine.Vector3 position = _actionPoint.StartLoc.transform.position;
					global::UnityEngine.Vector3 position2 = viewTransform.position;
					_exactTargetPosition = new global::UnityEngine.Vector3
					{
						x = position.x,
						y = position2.y,
						z = position.z
					};
					global::UnityEngine.Vector3 position3 = viewTransform.position;
					float x = _exactTargetPosition.x;
					float y = _exactTargetPosition.y;
					float z = _exactTargetPosition.z;
					if (!((float)global::System.Math.Sqrt((position3.z - z) * (position3.z - z) + ((position3.x - x) * (position3.x - x) + (position3.y - y) * (position3.y - y))) < 0.005f) && !((float)global::System.Math.Sqrt((position3.z - z) * (position3.z - z) + ((position3.x - x) * (position3.x - x) + (position3.y - y) * (position3.y - y))) > 0.5f))
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion masterMysekaiCharacterTalkMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkMotion(_presenter.CharacterUnitId);
						if (masterMysekaiCharacterTalkMotion != null)
						{
							float num = (_exactMoveSpeed = masterMysekaiCharacterTalkMotion.NavMeshWalkSpeed);
							if (!(num <= 0f))
							{
								NPCAvatarPresenter presenter = _presenter;
								_exactMoveElapsedSeconds = 0f;
								_exactMoveTimeoutSeconds = (float)global::System.Math.Sqrt((position3.z - z) * (position3.z - z) + ((position3.x - x) * (position3.x - x) + (position3.y - y) * (position3.y - y))) / num + 1f;
								global::Cysharp.Threading.Tasks.UniTask task;
								if (!((float)global::System.Math.Sqrt((position3.z - z) * (position3.z - z) + ((position3.x - x) * (position3.x - x) + (position3.y - y) * (position3.y - y))) >= 0.15f))
								{
									task = presenter.ChangeAnimation(presenter.GetIdleMotionName(), hasExitTime: true, 0.15f, 1f, playEndAnimation: false);
								}
								else
								{
									presenter.SetupMoveNonNavMesh(NPCAvatarMoveSpeedType.Walk);
									NPCAvatarPresenter presenter2 = _presenter;
									task = presenter2.ChangeAnimationWithSuffixAsync(presenter2.GetCurrentMoveTypeMotionName(), hasExitTime: true, NPCAvatarMotioSuffixType.Loop, 0.1f, 1f, playEndAnimation: false);
								}
								task.Forget();
								global::UnityEngine.AI.NavMeshAgent navMeshAgent = _presenter.NavMeshAgent;
								bool restoreNavMeshAfterExactMove = navMeshAgent != null && navMeshAgent.enabled;
								NPCAvatarPresenter presenter3 = _presenter;
								_restoreNavMeshAfterExactMove = restoreNavMeshAfterExactMove;
								presenter3.SetNavMesh(state: false);
								_step = Step.MovingToExactPoint;
								return;
							}
						}
					}
				}
			}
			Finish();
		}

		private void UpdateMovingToExactPoint()
		{
			global::UnityEngine.Transform viewTransform = _presenter.GetViewTransform();
			if (viewTransform == null)
			{
				FinishExactMove();
				StartSwitchingToIdleAnim();
				return;
			}
			float exactMoveElapsedSeconds = _exactMoveElapsedSeconds;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float exactMoveTimeoutSeconds = _exactMoveTimeoutSeconds;
			_exactMoveElapsedSeconds = exactMoveElapsedSeconds + deltaTime;
			if (!(exactMoveElapsedSeconds + deltaTime >= exactMoveTimeoutSeconds))
			{
				global::UnityEngine.Vector3 position = viewTransform.position;
				float num = _exactTargetPosition.z;
				float exactMoveSpeed = _exactMoveSpeed;
				float num2 = _exactTargetPosition.x;
				float num3 = _exactTargetPosition.y;
				float deltaTime2 = global::UnityEngine.Time.deltaTime;
				if ((num - position.z) * (num - position.z) + ((num2 - position.x) * (num2 - position.x) + (num3 - position.y) * (num3 - position.y)) != 0f && (!(exactMoveSpeed * deltaTime2 >= 0f) || !((num - position.z) * (num - position.z) + ((num2 - position.x) * (num2 - position.x) + (num3 - position.y) * (num3 - position.y)) <= exactMoveSpeed * deltaTime2 * (exactMoveSpeed * deltaTime2))))
				{
					float num4 = position.x + exactMoveSpeed * deltaTime2 * ((num2 - position.x) / (float)global::System.Math.Sqrt((num - position.z) * (num - position.z) + ((num2 - position.x) * (num2 - position.x) + (num3 - position.y) * (num3 - position.y))));
					float num5 = position.y + exactMoveSpeed * deltaTime2 * ((num3 - position.y) / (float)global::System.Math.Sqrt((num - position.z) * (num - position.z) + ((num2 - position.x) * (num2 - position.x) + (num3 - position.y) * (num3 - position.y))));
					num = position.z + exactMoveSpeed * deltaTime2 * ((num - position.z) / (float)global::System.Math.Sqrt((num - position.z) * (num - position.z) + ((num2 - position.x) * (num2 - position.x) + (num3 - position.y) * (num3 - position.y))));
					num3 = num5;
					num2 = num4;
				}
				viewTransform.position = new global::UnityEngine.Vector3
				{
					x = num2,
					y = num3,
					z = num
				};
				float x = _exactTargetPosition.x;
				global::UnityEngine.Vector3 exactTargetPosition = _exactTargetPosition;
				float y = _exactTargetPosition.y;
				float z = _exactTargetPosition.z;
				if ((num2 - x) * (num2 - x) + (num3 - y) * (num3 - y) + (num - z) * (num - z) >= 2.5E-05f)
				{
					return;
				}
				viewTransform.position = exactTargetPosition;
			}
			FinishExactMove();
			Finish();
		}

		private void FinishExactMove()
		{
			if (!_restoreNavMeshAfterExactMove)
			{
				return;
			}
			global::UnityEngine.Transform viewTransform = _presenter.GetViewTransform();
			if (!(viewTransform == null) && global::UnityEngine.AI.NavMesh.SamplePosition(viewTransform.position, out var hit, 0.05f, -1))
			{
				global::UnityEngine.Vector3 position = ((global::UnityEngine.AI.NavMeshHit)hit).position;
				global::UnityEngine.Vector3 position2 = viewTransform.position;
				if ((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)) < 0.0025f)
				{
					_presenter.SetNavMesh(state: true);
				}
			}
		}

		private void Finish()
		{
			_presenter.Stop();
			_step = Step.Done;
		}

		private void StartSwitchingToIdleAnim()
		{
			_presenter.ChangeAnimation("mov_cw_normal_idle001", hasExitTime: true, 0.5f, 1f, playEndAnimation: false).Forget();
			_step = Step.SwitchingToIdleAnim;
		}

		private void UpdateSwitchingToIdleAnim()
		{
			if (!_presenter.ActionModel.IsAnimationChanging)
			{
				_step = Step.Done;
			}
		}

		public static FixtureAttachPoint GetTargetActionPoint(FixtureController fixture, NPCAvatarAITalkData locateSource, int characterUnitId)
		{
			if (fixture != null)
			{
				if (fixture.ActionPoints == null)
				{
					return null;
				}
				if (fixture.ActionPoints.Count == 0)
				{
					return null;
				}
				if (locateSource != null)
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList = locateSource.FixtureNpcActionLocateDataList;
					if (fixtureNpcActionLocateDataList == null)
					{
						return fixture.ActionPoints[0];
					}
					global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = fixtureNpcActionLocateDataList.FirstOrDefault((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData d) => characterUnitId == d.gameCharacterUnitId);
					if (fixtureNpcActionLocateData.gameCharacterUnitId == 0)
					{
						return fixture.ActionPoints[0];
					}
					if ((uint)fixtureNpcActionLocateData.index >> 31 << 31 != 0)
					{
						return fixture.ActionPoints[0];
					}
					if (fixture.ActionPoints.Count <= fixtureNpcActionLocateData.index)
					{
						return fixture.ActionPoints[0];
					}
					return fixture.ActionPoints[fixtureNpcActionLocateData.index];
				}
				return fixture.ActionPoints[0];
			}
			return null;
		}

		public static global::UnityEngine.Vector3 GetFixtureLookTarget(NPCAvatarPresenter presenter, FixtureController fixture, NPCAvatarAITalkData talkData, int characterUnitId)
		{
			FixtureAttachPoint fixtureAttachPoint;
			global::UnityEngine.GameObject gameObject;
			if (talkData != null)
			{
				if (talkData.HasFixutureTimeline)
				{
					fixtureAttachPoint = GetTargetActionPoint(fixture, talkData, characterUnitId);
					if (fixtureAttachPoint == null)
					{
						gameObject = null;
						fixtureAttachPoint = null;
					}
					else
					{
						gameObject = fixtureAttachPoint.StartLoc;
					}
				}
				else
				{
					gameObject = null;
					fixtureAttachPoint = null;
				}
			}
			else
			{
				gameObject = null;
				fixtureAttachPoint = null;
			}
			float z;
			float y;
			float x;
			if (gameObject != null)
			{
				global::UnityEngine.Vector3 position = presenter.Position;
				global::UnityEngine.Vector3 forward = fixtureAttachPoint.StartLoc.transform.forward;
				float num = position.x + forward.x;
				float num2 = position.y + forward.y;
				z = position.z + forward.z;
				y = num2;
				x = num;
			}
			else
			{
				global::UnityEngine.Vector3 globalPosition = fixture.GlobalPosition;
				float x2 = globalPosition.x;
				float y2 = globalPosition.y;
				z = globalPosition.z;
				y = y2;
				x = x2;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}
	}
}
