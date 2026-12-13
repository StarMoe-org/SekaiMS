using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class CommunicationWhileDoingWaitLowerState : NPCLowerStateBase, ISomeCharacterCommunicationLowerState, IReservationHostLowerState
	{
		private enum Phase
		{
			Gathering,
			Tweeting,
			WaitingTalkEnd,
			Done
		}

		private readonly global::Sekai.ApiData.MasterMysekaiCharacterTalk _masterTalk;

		private NPCAvatarAITalkData _talkData;

		private long _planId;

		private float _gatherDeadlineTime;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> _reservedMembers = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();

		private const float RECRUIT_RETRY_GRACE_SECONDS = 10f;

		private const float RECRUIT_RETRY_INTERVAL_SECONDS = 1f;

		private const float GATHERING_STALL_TIMEOUT_SECONDS = 15f;

		private const float GATHERING_ARRIVAL_DISTANCE = 0.25f;

		private const float FINAL_APPROACH_SPEED = 0.3f;

		private Phase _phase;

		private float _phaseTimer;

		private float _gatheringElapsedTime;

		private float _lastGatheringProgressTime;

		private float _lastRecruitRetryTime;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> _arrivedCharacters = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> _approachingCharacters = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();

		private global::UnityEngine.GameObject _tweetTransform;

		private bool _isTweetShowing;

		private const float CENTER_LOOK_MIN_DISTANCE = 0.05f;

		public NPCAvatarAITalkData ActiveTalkData => _talkData;

		public override bool CanInterrupt => true;

		public override bool CanBeRecruited => false;

		public override bool IsMultiCharacterAction => true;

		public bool IsAcceptingArrivals()
		{
			if (_phase != Phase.Gathering)
			{
				return false;
			}
			return !IsDeadlinePassed();
		}

		private bool IsDeadlinePassed()
		{
			if (CountPendingReservationHolders() >= 1)
			{
				return global::UnityEngine.Time.time >= _gatherDeadlineTime;
			}
			return false;
		}

		public CommunicationWhileDoingWaitLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk = null, NPCAvatarAITalkData talkData = null)
			: base(presenter, model, arrivalContext)
		{
			_masterTalk = masterTalk;
			_talkData = talkData;
		}

		protected override void OnEnter()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> arrivedCharacters = _arrivedCharacters;
			_phase = Phase.Done;
			_lastGatheringProgressTime = 0f;
			_lastRecruitRetryTime = 0f;
			_phaseTimer = 0f;
			_gatheringElapsedTime = 0f;
			int count = arrivedCharacters.Count;
			arrivedCharacters.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> approachingCharacters = _approachingCharacters;
			int count2 = approachingCharacters.Count;
			approachingCharacters.Clear();
			if (_model.AIModel.CommunicationWhileDoingWaitType != NPCAvatarCommunicationWhileDoingWaitType.Inprogress && TryResolveTalkData())
			{
				_model.AIModel.UpdateCommunicationWhileDoingWaitType(NPCAvatarCommunicationWhileDoingWaitType.Inprogress);
				_model.AIModel.SetTweetId(_masterTalk);
				_model.AIModel.SetAITalkDataDirectly(_talkData);
				FixtureController targetFixture = _talkData.TargetFixture;
				if (targetFixture != null)
				{
					NPCAvatarModel model = _model;
					targetFixture.SetNPCOnlyTalkUsingFlag(true, model.CharacterUnitId, _talkData.NpcAvatarAITalkType);
				}
				_planId = NPCTalkReservationUtility.IssuePlanId();
				float time = global::UnityEngine.Time.time;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> reservedMembers = _reservedMembers;
				_gatherDeadlineTime = time + 30f;
				int count3 = reservedMembers.Count;
				reservedMembers.Clear();
				if (RecruitSubCharacters())
				{
					MoveSelfToActionPointIfNeeded();
					_phase = Phase.Gathering;
				}
			}
		}

		protected override void OnUpdate()
		{
			Phase phase = _phase;
			if ((uint)phase <= 3u)
			{
				switch (phase)
				{
				case Phase.Done:
					IsComplete = true;
					break;
				case Phase.WaitingTalkEnd:
					UpdateWaitingTalkEnd();
					break;
				case Phase.Tweeting:
					UpdateTweeting();
					break;
				default:
					UpdateGathering();
					break;
				}
			}
		}

		protected override void OnExit()
		{
			RestoreApproachingCharacters();
			HideTweet();
			_model.AIModel.UpdateCommunicationWhileDoingWaitType(NPCAvatarCommunicationWhileDoingWaitType.Done);
			NPCAvatarAITalkData talkData = _talkData;
			if (talkData != null)
			{
				FixtureController targetFixture = talkData.TargetFixture;
				if (targetFixture != null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.ReleaseUsingFixture(_model.CharacterUnitId, targetFixture);
				}
			}
			_model.AIModel.ClearAITalkData();
			_presenter.ActionModel?.SetSkipNextRest(skip: true);
			_presenter.SetLastSomeCharacterCommunicationTime(global::UnityEngine.Time.time);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = NPCTalkReservationUtility.ClearReservations(_reservedMembers, _planId);
			if (list == null)
			{
				throw new global::System.NullReferenceException();
			}
			DissolveSubCharacters(list);
		}

		private bool TryResolveTalkData()
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk = _masterTalk;
			if (masterTalk == null)
			{
				return false;
			}
			NPCAvatarAITalkData talkData = _talkData;
			if (talkData == null)
			{
				NPCUpperStateResult arrivalContext = _arrivalContext;
				if (arrivalContext == null)
				{
					return false;
				}
				FixtureController targetFixture = arrivalContext.TargetFixture;
				if (targetFixture == null)
				{
					return false;
				}
				if (!NPCAvatarAITalkDataFactory.TryCreateWaitingWithCommunicationTalkData(masterTalk, targetFixture, _presenter, out var result))
				{
					return false;
				}
				_talkData = result;
				talkData = _talkData;
			}
			if (talkData.TargetFixture == null)
			{
				return false;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarCharacters = _talkData.NPCAvatarCharacters;
			if (nPCAvatarCharacters == null)
			{
				return false;
			}
			return nPCAvatarCharacters.Count > 1;
		}

		private bool RecruitSubCharacters()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = _talkData.NPCAvatarCharacters.Where((NPCAvatarPresenter c) =>
			{
				if (c != null)
				{
					NPCAvatarModel model = _model;
					return c.CharacterUnitId != model.CharacterUnitId;
				}
				return false;
			}).ToList().GetEnumerator();
			bool flag = true;
			try
			{
				while (enumerator.MoveNext())
				{
					NPCAvatarPresenter current = enumerator.Current;
					if (!TryRecruitSubCharacter(current) && !CanWaitForRecruitRetry(current))
					{
						bool flag2 = TryReserveSubCharacter(current);
						flag = flag && flag2;
					}
				}
				return flag;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private bool CanWaitForRecruitRetry(NPCAvatarPresenter sub)
		{
			NPCHFSMController hFSMController = sub.HFSMController;
			if (hFSMController != null)
			{
				if (!hFSMController.CanBeRecruited)
				{
					return false;
				}
				NPCAvatarAITalkData talkData = _talkData;
				if (talkData == null)
				{
					return false;
				}
				if (talkData.TargetFixture == null)
				{
					return false;
				}
				return NPCTalkReservationUtility.CanReserve(sub, _talkData.TargetFixture.LocatedSiteType);
			}
			return false;
		}

		private bool TryReserveSubCharacter(NPCAvatarPresenter sub)
		{
			NPCAvatarAITalkData talkData = _talkData;
			if (talkData == null)
			{
				return false;
			}
			if (talkData.TargetFixture == null)
			{
				return false;
			}
			if (NPCTalkReservationUtility.CanReserve(sub, _talkData.TargetFixture.LocatedSiteType))
			{
				if (!NPCAvatarAITalkDataFactory.TryCreateWaitingWithCommunicationTalkData(targetFixture: _talkData.TargetFixture, masterTalk: _masterTalk, character: sub, result: out var result))
				{
					return false;
				}
				if (!NPCTalkReservationUtility.TryReserve(sub, new NPCTalkReservation(mainPlanTalkData: _talkData, kind: NPCTalkReservationKind.CommunicationWhileDoingWait, planId: _planId, memberTalkData: result)))
				{
					return false;
				}
				if (!_reservedMembers.Contains(sub))
				{
					_reservedMembers.Add(sub);
				}
				return true;
			}
			return false;
		}

		public static bool TryStartSubFromReservation(NPCAvatarPresenter sub, NPCTalkReservation reservation, out string failReason)
		{
			failReason = null;
			NPCAvatarPresenter nPCAvatarPresenter = sub;
			if (nPCAvatarPresenter != null)
			{
				if (reservation == null)
				{
					failReason = "予約データ不正";
					return false;
				}
				if (nPCAvatarPresenter.HFSMController == null)
				{
					failReason = "予約データ不正";
					return false;
				}
				if (reservation.MemberTalkData == null)
				{
					failReason = "予約データ不正";
					return false;
				}
				NPCAvatarAITalkData mainPlanTalkData = reservation.MainPlanTalkData;
				CommunicationWhileDoingWaitLowerState mainState;
				if (mainPlanTalkData != null)
				{
					NPCAvatarPresenter mainNpcAvatarCharacter = mainPlanTalkData.MainNpcAvatarCharacter;
					if (mainNpcAvatarCharacter == null)
					{
						mainState = null;
					}
					else
					{
						NPCLowerStateBase nPCLowerStateBase = mainNpcAvatarCharacter.HFSMController?.CurrentLowerState;
						if (nPCLowerStateBase == null)
						{
							mainState = null;
						}
						else
						{
							mainState = nPCLowerStateBase as CommunicationWhileDoingWaitLowerState;
							if (nPCLowerStateBase is CommunicationWhileDoingWaitLowerState)
							{
								CommunicationWhileDoingWaitLowerState communicationWhileDoingWaitLowerState = nPCLowerStateBase as CommunicationWhileDoingWaitLowerState;
							}
						}
					}
				}
				else
				{
					mainState = null;
				}
				CommunicationWhileDoingWaitLowerState communicationWhileDoingWaitLowerState2 = mainState;
				if (communicationWhileDoingWaitLowerState2 != null)
				{
					if (communicationWhileDoingWaitLowerState2._talkData != reservation.MainPlanTalkData)
					{
						failReason = "募集終了";
						return false;
					}
					if (communicationWhileDoingWaitLowerState2._phase == Phase.Gathering)
					{
						if (communicationWhileDoingWaitLowerState2.IsDeadlinePassed())
						{
							failReason = "受付終了";
							return false;
						}
						if (NPCCommonSomeCharacterTalkUtility.IsReachable(sub, reservation.MemberTalkData.TargetPosition))
						{
							NPCAvatarPresenter nPCAvatarPresenter2 = sub;
							NPCTweetUtility.HideTweet(nPCAvatarPresenter2, nPCAvatarPresenter2.Model);
							sub.ResetFacial();
							sub.Model.AIModel.SetAITalkDataDirectly(reservation.MemberTalkData);
							NPCAvatarPresenter nPCAvatarPresenter3 = sub;
							MoveToPositionUpperState moveToPositionUpperState = new MoveToPositionUpperState(targetPosition: reservation.MemberTalkData.TargetPosition, presenter: nPCAvatarPresenter3, model: nPCAvatarPresenter3.Model);
							moveToPositionUpperState.CanBeRecruited = false;
							sub.HFSMController.ForceInterruptWithUpperState(moveToPositionUpperState, (NPCUpperStateResult result) =>
							{
								NPCAvatarPresenter nPCAvatarPresenter4 = sub;
								return new SubCommunicationWhileDoingWaitLowerState(nPCAvatarPresenter4, nPCAvatarPresenter4.Model, result, mainState);
							});
							return true;
						}
						failReason = "経路なし";
						return false;
					}
					failReason = "受付終了";
					return false;
				}
				failReason = "募集終了";
				return false;
			}
			failReason = "予約データ不正";
			return false;
		}

		private bool TryRecruitSubCharacter(NPCAvatarPresenter sub)
		{
			NPCAvatarPresenter nPCAvatarPresenter = sub;
			NPCHFSMController hFSMController = nPCAvatarPresenter.HFSMController;
			if (hFSMController == null)
			{
				return false;
			}
			if (!nPCAvatarPresenter.Model.AIModel.IsOverPrioritySomeCharacter)
			{
				if (!hFSMController.CanBeRecruited)
				{
					return false;
				}
				if (!NPCAvatarAITalkDataFactory.TryCreateWaitingWithCommunicationTalkData(targetFixture: _talkData.TargetFixture, masterTalk: _masterTalk, character: sub, result: out var result))
				{
					return false;
				}
				if (!NPCCommonSomeCharacterTalkUtility.IsReachable(sub, result.TargetPosition))
				{
					return false;
				}
				NPCAvatarPresenter nPCAvatarPresenter2 = sub;
				NPCAvatarAITalkData talkData = _talkData;
				NPCActionModel actionModel = nPCAvatarPresenter2.ActionModel;
				if (actionModel != null)
				{
					NPCTalkReservation talkReservation = actionModel.TalkReservation;
					if (talkReservation != null && talkReservation.MainPlanTalkData != talkData)
					{
						return false;
					}
				}
				if (!sub.HFSMController.TryCancel())
				{
					return false;
				}
				NPCTalkReservationUtility.DiscardReservationForPlan(sub, _talkData);
				NPCAvatarPresenter nPCAvatarPresenter3 = sub;
				NPCTweetUtility.HideTweet(nPCAvatarPresenter3, nPCAvatarPresenter3.Model);
				sub.ResetFacial();
				sub.Model.AIModel.SetAITalkDataDirectly(result);
				NPCAvatarPresenter nPCAvatarPresenter4 = sub;
				MoveToPositionUpperState moveToPositionUpperState = new MoveToPositionUpperState(targetPosition: result.TargetPosition, presenter: nPCAvatarPresenter4, model: nPCAvatarPresenter4.Model);
				moveToPositionUpperState.CanBeRecruited = false;
				sub.HFSMController.ForceInterruptWithUpperState(moveToPositionUpperState, (NPCUpperStateResult arrivalContext) =>
				{
					NPCAvatarPresenter nPCAvatarPresenter5 = sub;
					return new SubCommunicationWhileDoingWaitLowerState(nPCAvatarPresenter5, nPCAvatarPresenter5.Model, arrivalContext, this);
				});
				return true;
			}
			return false;
		}

		private void MoveSelfToActionPointIfNeeded()
		{
			global::UnityEngine.Vector3 position = _presenter.Position;
			NPCAvatarAITalkData talkData = _talkData;
			float x = talkData.TargetPosition.x;
			float y = talkData.TargetPosition.y;
			float z = talkData.TargetPosition.z;
			if (!((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) < 0.1f))
			{
				global::UnityEngine.AI.NavMeshAgent navMeshAgent = _presenter.NavMeshAgent;
				if (!(navMeshAgent == null) && navMeshAgent.isActiveAndEnabled && navMeshAgent.isOnNavMesh)
				{
					_presenter.SetupMoveNavMesh();
					_presenter.ChangeStateTypeOnly(NPCActionStateType.AutoMove);
					navMeshAgent.SetDestination(_talkData.TargetPosition);
				}
			}
		}

		private bool HasMovingUnarrivedCharacter()
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = _talkData.NPCAvatarCharacters.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					NPCAvatarPresenter current = enumerator.Current;
					if (current == null || _arrivedCharacters.Contains(current) || _approachingCharacters.Contains(current) || !IsMainOrOnPlan(current))
					{
						continue;
					}
					global::UnityEngine.AI.NavMeshAgent navMeshAgent = current.NavMeshAgent;
					if (!(navMeshAgent == null) && navMeshAgent.isActiveAndEnabled && navMeshAgent.isOnNavMesh && navMeshAgent.hasPath)
					{
						global::UnityEngine.Vector3 velocity = navMeshAgent.velocity;
						if (velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y) > 0.01f)
						{
							num = 4;
							break;
						}
					}
				}
			}
			return flag && num == 4;
		}

		private static bool CanStartFinalApproach(NPCAvatarPresenter target)
		{
			if (target.TalkData == null)
			{
				return false;
			}
			global::UnityEngine.Vector3 position = target.Position;
			NPCAvatarAITalkData talkData = target.TalkData;
			float x = talkData.TargetPosition.x;
			float y = talkData.TargetPosition.y;
			float z = talkData.TargetPosition.z;
			if (!((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) >= 0.25f))
			{
				global::UnityEngine.AI.NavMeshAgent navMeshAgent = target.NavMeshAgent;
				if (!(navMeshAgent == null))
				{
					if (!navMeshAgent.isActiveAndEnabled)
					{
						return true;
					}
					if (!navMeshAgent.isOnNavMesh)
					{
						return true;
					}
					if (navMeshAgent.pathPending)
					{
						return false;
					}
					if (!navMeshAgent.hasPath)
					{
						return true;
					}
					if (!(navMeshAgent.remainingDistance > navMeshAgent.stoppingDistance))
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}

		private void TryReissueMoveWhenStalledOutside(NPCAvatarPresenter target)
		{
			if ((target != _presenter && !IsSubCharacterOnPlan(target)) || target.TalkData == null)
			{
				return;
			}
			global::UnityEngine.Vector3 position = target.Position;
			NPCAvatarAITalkData talkData = target.TalkData;
			float x = talkData.TargetPosition.x;
			float y = talkData.TargetPosition.y;
			float z = talkData.TargetPosition.z;
			if (!((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) < 0.25f))
			{
				global::UnityEngine.AI.NavMeshAgent navMeshAgent = target.NavMeshAgent;
				if (!(navMeshAgent == null) && navMeshAgent.isActiveAndEnabled && navMeshAgent.isOnNavMesh && !navMeshAgent.pathPending && (!navMeshAgent.hasPath || !(navMeshAgent.remainingDistance > navMeshAgent.stoppingDistance)))
				{
					target.SetupMoveNavMesh();
					navMeshAgent.SetDestination(target.TalkData.TargetPosition);
				}
			}
		}

		private void StartFinalApproach(NPCAvatarPresenter target)
		{
			_lastGatheringProgressTime = _gatheringElapsedTime;
			target.Stop();
			target.SetNavMesh(state: false);
			target.SetupMoveNonNavMesh(NPCAvatarMoveSpeedType.Walk);
			target.ChangeAnimation(target.GetCurrentMoveTypeMotionName(), hasExitTime: true, 0.5f, 1f, playEndAnimation: false).Forget();
			_approachingCharacters.Add(target);
		}

		private void UpdateFinalApproach()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> approachingCharacters = _approachingCharacters;
			int count = approachingCharacters.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int num = count + -1;
			while (true)
			{
				NPCAvatarPresenter nPCAvatarPresenter = approachingCharacters[num];
				if (TryMoveApproachStep(nPCAvatarPresenter))
				{
					global::UnityEngine.Vector3 position = nPCAvatarPresenter.Position;
					NPCAvatarAITalkData talkData = nPCAvatarPresenter.TalkData;
					float x = talkData.TargetPosition.x;
					float y = talkData.TargetPosition.y;
					float z = talkData.TargetPosition.z;
					if (!((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) > 0.01f))
					{
						_approachingCharacters.RemoveAt(num);
						FinishFinalApproach(nPCAvatarPresenter);
					}
				}
				else
				{
					if (nPCAvatarPresenter != null)
					{
						nPCAvatarPresenter.SetNavMesh(state: true);
						nPCAvatarPresenter.Stop();
					}
					_approachingCharacters.RemoveAt(num);
				}
				if (num + -1 < 0)
				{
					break;
				}
				approachingCharacters = _approachingCharacters;
				num += -1;
			}
		}

		private bool TryMoveApproachStep(NPCAvatarPresenter target)
		{
			if (target != null)
			{
				if (target.TalkData == null)
				{
					return false;
				}
				global::UnityEngine.Transform viewTransform = target.GetViewTransform();
				if (viewTransform == null)
				{
					return false;
				}
				global::UnityEngine.Vector3 position = viewTransform.position;
				NPCAvatarAITalkData talkData = target.TalkData;
				float num = talkData.TargetPosition.x;
				float num2 = talkData.TargetPosition.y;
				float num3 = talkData.TargetPosition.z;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				if ((num3 - position.z) * (num3 - position.z) + ((num - position.x) * (num - position.x) + (num2 - position.y) * (num2 - position.y)) != 0f && (!(deltaTime * 0.3f >= 0f) || !((num3 - position.z) * (num3 - position.z) + ((num - position.x) * (num - position.x) + (num2 - position.y) * (num2 - position.y)) <= deltaTime * 0.3f * (deltaTime * 0.3f))))
				{
					float num4 = position.x + deltaTime * 0.3f * ((num - position.x) / (float)global::System.Math.Sqrt((num3 - position.z) * (num3 - position.z) + ((num - position.x) * (num - position.x) + (num2 - position.y) * (num2 - position.y))));
					float num5 = position.y + deltaTime * 0.3f * ((num2 - position.y) / (float)global::System.Math.Sqrt((num3 - position.z) * (num3 - position.z) + ((num - position.x) * (num - position.x) + (num2 - position.y) * (num2 - position.y))));
					num3 = position.z + deltaTime * 0.3f * ((num3 - position.z) / (float)global::System.Math.Sqrt((num3 - position.z) * (num3 - position.z) + ((num - position.x) * (num - position.x) + (num2 - position.y) * (num2 - position.y))));
					num2 = num5;
					num = num4;
				}
				viewTransform.position = new global::UnityEngine.Vector3
				{
					x = num,
					y = num2,
					z = num3
				};
				return true;
			}
			return false;
		}

		private void FinishFinalApproach(NPCAvatarPresenter target)
		{
			target.SetNavMesh(state: true);
			target.Stop();
			float gatheringElapsedTime = _gatheringElapsedTime;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> arrivedCharacters = _arrivedCharacters;
			_lastGatheringProgressTime = gatheringElapsedTime;
			arrivedCharacters.Add(target);
			RotateArrivedCharactersToCenter();
			target.ChangeState(NPCActionStateType.SomeCharacterCommunication);
		}

		private void RestoreApproachingCharacters()
		{
			foreach (NPCAvatarPresenter approachingCharacter in _approachingCharacters)
			{
				if (approachingCharacter != null)
				{
					approachingCharacter.SetNavMesh(state: true);
					approachingCharacter.Stop();
				}
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> approachingCharacters = _approachingCharacters;
			int count = approachingCharacters.Count;
			approachingCharacters.Clear();
		}

		private void UpdateGathering()
		{
			Phase phase;
			if (IsArrivedCharactersTalkTypeValid())
			{
				_gatheringElapsedTime += global::UnityEngine.Time.deltaTime;
				if (IsDeadlinePassed())
				{
					phase = Phase.Done;
				}
				else
				{
					float num;
					float num2;
					if (!HasMovingUnarrivedCharacter())
					{
						if (CountPendingReservationHolders() > 0)
						{
							num = (_lastGatheringProgressTime = _gatheringElapsedTime);
							num2 = num;
						}
						else
						{
							num = _gatheringElapsedTime;
							num2 = _lastGatheringProgressTime;
						}
					}
					else
					{
						num = (_lastGatheringProgressTime = _gatheringElapsedTime);
						num2 = num;
					}
					if (num - num2 >= 15f)
					{
						phase = Phase.Done;
					}
					else
					{
						if (!AreAllSubCharactersOnPlan())
						{
							if (CountPendingReservationHolders() <= 0)
							{
								if (_gatheringElapsedTime >= 10f)
								{
									phase = Phase.Done;
									goto IL_03d8;
								}
								TryRetryRecruitDroppedSubCharacters();
							}
							else
							{
								TryRetryRecruitDroppedSubCharacters();
							}
						}
						foreach (NPCAvatarPresenter nPCAvatarCharacter in _talkData.NPCAvatarCharacters)
						{
							if (nPCAvatarCharacter != null && !_arrivedCharacters.Contains(nPCAvatarCharacter) && !_approachingCharacters.Contains(nPCAvatarCharacter) && IsMainOrOnPlan(nPCAvatarCharacter))
							{
								if (CanStartFinalApproach(nPCAvatarCharacter))
								{
									StartFinalApproach(nPCAvatarCharacter);
								}
								else
								{
									TryReissueMoveWhenStalledOutside(nPCAvatarCharacter);
								}
							}
						}
						UpdateFinalApproach();
						global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> arrivedCharacters = _arrivedCharacters;
						global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarCharacters = _talkData.NPCAvatarCharacters;
						if (arrivedCharacters.Count != nPCAvatarCharacters.Count)
						{
							return;
						}
						ShowTweet();
						_phaseTimer = 0f;
						phase = Phase.Tweeting;
					}
				}
			}
			else
			{
				phase = Phase.Done;
			}
			IL_03d8:
			_phase = phase;
		}

		private void UpdateTweeting()
		{
			if (_presenter.CurrentStateType != NPCActionStateType.Talk)
			{
				float phaseTimer = _phaseTimer;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				_phaseTimer = phaseTimer + deltaTime;
				if (!(phaseTimer + deltaTime < (float)global::Sekai.ClientConfig.Mysekai.CommunicationWhileDoingWaitTime / 1000f))
				{
					HideTweet();
					_phase = Phase.WaitingTalkEnd;
				}
			}
			else
			{
				HideTweet();
				_phase = Phase.WaitingTalkEnd;
			}
		}

		public override void OnPresenterStateChanged(NPCActionStateType stateType)
		{
			if (stateType == NPCActionStateType.Talk && _phase == Phase.Tweeting)
			{
				HideTweet();
				_phase = Phase.WaitingTalkEnd;
			}
		}

		private void UpdateWaitingTalkEnd()
		{
			if (_presenter.CurrentStateType != NPCActionStateType.Talk)
			{
				_phase = Phase.Done;
			}
		}

		private void TryRetryRecruitDroppedSubCharacters()
		{
			float gatheringElapsedTime = _gatheringElapsedTime;
			if (gatheringElapsedTime - _lastRecruitRetryTime < 1f)
			{
				return;
			}
			NPCAvatarAITalkData talkData = _talkData;
			_lastRecruitRetryTime = gatheringElapsedTime;
			foreach (NPCAvatarPresenter nPCAvatarCharacter in talkData.NPCAvatarCharacters)
			{
				if (nPCAvatarCharacter != null)
				{
					NPCAvatarModel model = _model;
					if (nPCAvatarCharacter.CharacterUnitId != model.CharacterUnitId && !_arrivedCharacters.Contains(nPCAvatarCharacter) && !IsSubCharacterOnPlan(nPCAvatarCharacter) && !TryRecruitSubCharacter(nPCAvatarCharacter) && !CanWaitForRecruitRetry(nPCAvatarCharacter) && !TryReserveSubCharacter(nPCAvatarCharacter))
					{
						_phase = Phase.Done;
						break;
					}
				}
			}
		}

		private bool AreAllSubCharactersOnPlan()
		{
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = _talkData.NPCAvatarCharacters.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						num = 6;
						break;
					}
					NPCAvatarPresenter current = enumerator.Current;
					if (current == null)
					{
						num = 5;
						break;
					}
					NPCAvatarModel model = _model;
					if (current.CharacterUnitId == model.CharacterUnitId || _arrivedCharacters.Contains(current) || IsSubCharacterOnPlan(current))
					{
						continue;
					}
					num = 5;
					break;
				}
			}
			return num != 5;
		}

		private bool IsSubCharacterOnPlan(NPCAvatarPresenter target)
		{
			NPCHFSMController hFSMController = target.HFSMController;
			if (hFSMController != null)
			{
				if (hFSMController.CurrentPhase != HFSMPhase.Upper || !IsCommunicationWhileDoingWaitTalk(target) || target.TalkData?.TargetFixture != _talkData.TargetFixture)
				{
					NPCLowerStateBase currentLowerState = target.HFSMController.CurrentLowerState;
					if (currentLowerState != null)
					{
						bool flag = currentLowerState is SubCommunicationWhileDoingWaitLowerState;
						if (!flag)
						{
							return NPCTalkReservationUtility.IsHoldingReservation(target, _planId);
						}
						if (flag)
						{
							return true;
						}
						return NPCTalkReservationUtility.IsHoldingReservation(target, _planId);
					}
					return NPCTalkReservationUtility.IsHoldingReservation(target, _planId);
				}
				return true;
			}
			return false;
		}

		private bool IsMainOrOnPlan(NPCAvatarPresenter target)
		{
			NPCAvatarModel model = _model;
			if (target.CharacterUnitId == model.CharacterUnitId)
			{
				return true;
			}
			if (NPCTalkReservationUtility.IsHoldingReservation(target, _planId))
			{
				return false;
			}
			return IsSubCharacterOnPlan(target);
		}

		private bool IsHoldingThisPlanReservation(NPCAvatarPresenter target)
		{
			return NPCTalkReservationUtility.IsHoldingReservation(target, _planId);
		}

		private bool HasPendingReservationHolder()
		{
			return CountPendingReservationHolders() > 0;
		}

		private int CountPendingReservationHolders()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = _reservedMembers.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					num += (NPCTalkReservationUtility.IsHoldingReservation(enumerator.Current, _planId) ? 1 : 0);
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private bool IsArrivedCharactersTalkTypeValid()
		{
			if (IsCommunicationWhileDoingWaitTalk(_presenter))
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = _arrivedCharacters.GetEnumerator();
				int num;
				while (true)
				{
					bool flag;
					try
					{
						if (enumerator.MoveNext())
						{
							flag = IsCommunicationWhileDoingWaitTalk(enumerator.Current);
							goto IL_00c0;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							num = 0;
							break;
						}
						throw;
					}
					num = 6;
					IL_00f3:
					enumerator.Dispose();
					break;
					IL_00c0:
					if (flag)
					{
						continue;
					}
					num = 5;
					goto IL_00f3;
				}
				return num != 5;
			}
			return false;
		}

		private static bool IsCommunicationWhileDoingWaitTalk(NPCAvatarPresenter character)
		{
			if (character == null)
			{
				return false;
			}
			if (character.TalkData == null)
			{
				return false;
			}
			return character.TalkData.NpcAvatarAITalkType == NPCAvatarAITalkType.CommunicationWhileDoingWait;
		}

		private void RotateArrivedCharactersToCenter()
		{
			global::UnityEngine.Vector3 centerPosition = MysekaiTalkUtility.GetCenterPosition(_arrivedCharacters);
			foreach (NPCAvatarPresenter arrivedCharacter in _arrivedCharacters)
			{
				global::UnityEngine.Vector3 position = arrivedCharacter.Position;
				if (!((float)global::System.Math.Sqrt((position.z - centerPosition.z) * (position.z - centerPosition.z) + ((position.x - centerPosition.x) * (position.x - centerPosition.x) + (position.y - centerPosition.y) * (position.y - centerPosition.y))) < 0.05f))
				{
					arrivedCharacter.DoLookAtAsync(duration: MysekaiUtility.GetRotateTime(arrivedCharacter, centerPosition), towards: centerPosition).Forget();
				}
			}
		}

		private void ShowTweet()
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(_masterTalk.id);
			if (masterMysekaiCharacterTalkPreActionByTalkId != null)
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkTweet masterMysekaiCharacterTalkTweet = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkTweet(masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkTweetId);
				if (masterMysekaiCharacterTalkTweet != null)
				{
					global::UnityEngine.Vector3 centerPosition = MysekaiTalkUtility.GetCenterPosition(_talkData.NPCAvatarCharacters);
					_tweetTransform = new global::UnityEngine.GameObject($"tweet_transform tweet_id{masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkTweetId}");
					_tweetTransform.transform.position = centerPosition;
					EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
					NPCAvatarModel model = _model;
					instance.Publish(MysekaiEventType.TweetUI, new TweetHUDEvent(targetTransform: _tweetTransform.transform, type: MysekaiEventType.TweetUI, characterUnitId: model.CharacterUnitId, content: masterMysekaiCharacterTalkTweet.text, state: true, siteType: _model.CurrentSiteType));
					NPCAvatarPresenter presenter = _presenter;
					_isTweetShowing = true;
					presenter.ChangeStateTypeOnly(NPCActionStateType.Tweet);
				}
			}
		}

		private void HideTweet()
		{
			if (_isTweetShowing)
			{
				EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
				NPCAvatarModel model = _model;
				instance.Publish(MysekaiEventType.TweetUI, new TweetHUDEvent(MysekaiEventType.TweetUI, model.CharacterUnitId, string.Empty, state: false, null, model.CurrentSiteType));
				_isTweetShowing = false;
			}
			if (_tweetTransform != null)
			{
				UnityEngine.Object.Destroy(_tweetTransform);
				_tweetTransform = null;
			}
		}

		private void DissolveSubCharacters(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> unconsumedReservationHolders)
		{
			NPCAvatarAITalkData talkData = _talkData;
			if (talkData == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarCharacters = talkData.NPCAvatarCharacters;
			if (nPCAvatarCharacters == null)
			{
				return;
			}
			foreach (NPCAvatarPresenter item in nPCAvatarCharacters)
			{
				if (item == null)
				{
					continue;
				}
				NPCAvatarModel model = _model;
				if (item.CharacterUnitId != model.CharacterUnitId && item.CurrentStateType != NPCActionStateType.Talk && !unconsumedReservationHolders.Contains(item))
				{
					NPCAvatarAITalkData talkData2 = item.TalkData;
					if (talkData2 != null && talkData2.NpcAvatarAITalkType == NPCAvatarAITalkType.CommunicationWhileDoingWait)
					{
						item.Model.AIModel.ClearAITalkData();
					}
					item.SetLastSomeCharacterCommunicationTime(global::UnityEngine.Time.time);
					item.ActionModel?.SetSkipNextRest(skip: true);
					bool flag = item.TryCancelCurrentObjective();
				}
			}
		}
	}
}
