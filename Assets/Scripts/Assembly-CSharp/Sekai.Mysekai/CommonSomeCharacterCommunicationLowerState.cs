using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public class CommonSomeCharacterCommunicationLowerState : NPCLowerStateBase, ISomeCharacterCommunicationLowerState, IReservationHostLowerState
	{
		private enum Phase
		{
			Gathering,
			Tweeting,
			WaitingTalkEnd,
			Done
		}

		private readonly global::Sekai.ApiData.MasterMysekaiCharacterTalk _masterTalk;

		private readonly NPCAvatarAITalkData _talkData;

		private readonly global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarAITalkData> _memberTalkDatas;

		private readonly long _planId;

		private float _gatherDeadlineTime;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> _reservedMembers = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();

		private const float GATHERING_STALL_TIMEOUT_SECONDS = 15f;

		private const float RECRUIT_RETRY_GRACE_SECONDS = 10f;

		private const float RECRUIT_RETRY_INTERVAL_SECONDS = 1f;

		private const float FINAL_APPROACH_SPEED = 0.3f;

		private const float CENTER_LOOK_MIN_DISTANCE = 0.05f;

		private Phase _phase;

		private float _phaseTimer;

		private float _gatheringElapsedTime;

		private float _lastGatheringProgressTime;

		private float _lastRecruitRetryTime;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> _arrivedCharacters = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> _approachingCharacters = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();

		private global::UnityEngine.GameObject _tweetTransform;

		private bool _isTweetShowing;

		private int _tweetExpressionCharacterUnitId;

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

		public CommonSomeCharacterCommunicationLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk, NPCAvatarAITalkData talkData, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarAITalkData> memberTalkDatas, long planId, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> reservedMembers)
			: base(presenter, model, arrivalContext)
		{
			_masterTalk = masterTalk;
			_talkData = talkData;
			_memberTalkDatas = memberTalkDatas;
			_planId = planId;
			if (reservedMembers != null)
			{
				_reservedMembers.AddRange(reservedMembers);
			}
		}

		protected override void OnEnter()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> arrivedCharacters = _arrivedCharacters;
			_phase = Phase.Done;
			_tweetExpressionCharacterUnitId = 0;
			_lastGatheringProgressTime = 0f;
			_lastRecruitRetryTime = 0f;
			_phaseTimer = 0f;
			_gatheringElapsedTime = 0f;
			int count = arrivedCharacters.Count;
			arrivedCharacters.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> approachingCharacters = _approachingCharacters;
			int count2 = approachingCharacters.Count;
			approachingCharacters.Clear();
			if (_masterTalk == null)
			{
				return;
			}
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
			int count3 = nPCAvatarCharacters.Count;
			if ((uint)(count3 + -2) > 3u)
			{
				return;
			}
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarAITalkData> memberTalkDatas = _memberTalkDatas;
			if (memberTalkDatas != null && memberTalkDatas.Count == count3)
			{
				_model.AIModel.SetTweetId(_masterTalk);
				_model.AIModel.SetAITalkDataDirectly(_talkData);
				NPCActionModel actionModel = _presenter.ActionModel;
				if (actionModel != null)
				{
					NPCTalkReservationPlan nPCTalkReservationPlan = actionModel.ConsumePendingReservationPlan();
				}
				_gatherDeadlineTime = global::UnityEngine.Time.time + 30f;
				_phase = Phase.Gathering;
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
			_presenter.EndSomeCharacterCommunication();
			foreach (NPCAvatarPresenter arrivedCharacter in _arrivedCharacters)
			{
				arrivedCharacter?.SetFreeLookIKSuppressed(isSuppressed: false);
			}
			HideTweetUi();
			if (_presenter.CurrentStateType != NPCActionStateType.Talk)
			{
				NPCTweetUtility.ResetTweetExpression(_tweetExpressionCharacterUnitId);
				_tweetExpressionCharacterUnitId = 0;
			}
			_model.AIModel.ClearAITalkData();
			_presenter.SetLastSomeCharacterCommunicationTime(global::UnityEngine.Time.time);
			_presenter.ActionModel?.SetSkipNextRest(skip: true);
			DissolvePartner(ClearIssuedReservations());
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> ClearIssuedReservations()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = NPCTalkReservationUtility.ClearReservations(_reservedMembers, _planId);
			if (list == null)
			{
				throw new global::System.NullReferenceException();
			}
			return list;
		}

		private void UpdateGathering()
		{
			if (IsArrivedCharactersTalkTypeValid())
			{
				_gatheringElapsedTime += global::UnityEngine.Time.deltaTime;
				if (IsDeadlinePassed())
				{
					_phase = Phase.Done;
					return;
				}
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
					_phase = Phase.Done;
					return;
				}
				if (!AreAllMembersOnPlan())
				{
					if (_gatheringElapsedTime >= 10f)
					{
						_phase = Phase.Done;
						return;
					}
					TryRetryRecruitDroppedMembers();
				}
				NPCAvatarAITalkData talkData = _talkData;
				int num3 = 0;
				while (true)
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarCharacters = talkData.NPCAvatarCharacters;
					if (num3 >= nPCAvatarCharacters.Count)
					{
						break;
					}
					NPCAvatarPresenter nPCAvatarPresenter = nPCAvatarCharacters[num3];
					if (nPCAvatarPresenter != null && !_arrivedCharacters.Contains(nPCAvatarPresenter) && !_approachingCharacters.Contains(nPCAvatarPresenter) && IsMainOrOnPlan(nPCAvatarPresenter, num3))
					{
						if (CanStartFinalApproach(nPCAvatarPresenter))
						{
							StartFinalApproach(nPCAvatarPresenter);
						}
						else
						{
							TryReissueMoveWhenStalledOutside(nPCAvatarPresenter);
						}
					}
					talkData = _talkData;
					num3++;
				}
				UpdateFinalApproach();
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> arrivedCharacters = _arrivedCharacters;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarCharacters2 = _talkData.NPCAvatarCharacters;
				if (arrivedCharacters.Count == nPCAvatarCharacters2.Count)
				{
					ShowTweet();
					_phaseTimer = 0f;
					_phase = Phase.Tweeting;
				}
			}
			else
			{
				_phase = Phase.Done;
			}
		}

		private bool IsArrivedCharactersTalkTypeValid()
		{
			if (IsCommonSomeCharacterTalk(_presenter))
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
							flag = IsCommonSomeCharacterTalk(enumerator.Current);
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

		private static bool IsCommonSomeCharacterTalk(NPCAvatarPresenter target)
		{
			if (target != null)
			{
				NPCAvatarAITalkData talkData = target.TalkData;
				bool flag;
				NPCAvatarAITalkType nPCAvatarAITalkType2;
				if (talkData != null)
				{
					NPCAvatarAITalkType npcAvatarAITalkType = talkData.NpcAvatarAITalkType;
					NPCAvatarAITalkType? nPCAvatarAITalkType = null;
					nPCAvatarAITalkType = npcAvatarAITalkType;
					NPCAvatarAITalkType valueOrDefault = nPCAvatarAITalkType.GetValueOrDefault();
					flag = nPCAvatarAITalkType.HasValue;
					nPCAvatarAITalkType2 = valueOrDefault;
				}
				else
				{
					nPCAvatarAITalkType2 = NPCAvatarAITalkType.None;
					flag = false;
				}
				return (long)(uint)nPCAvatarAITalkType2 == 19L && flag;
			}
			return false;
		}

		private bool AreAllMembersOnPlan()
		{
			NPCAvatarAITalkData talkData = _talkData;
			int num = 0;
			while (true)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarCharacters = talkData.NPCAvatarCharacters;
				if (num >= nPCAvatarCharacters.Count)
				{
					break;
				}
				NPCAvatarPresenter nPCAvatarPresenter = nPCAvatarCharacters[num];
				if (nPCAvatarPresenter == null)
				{
					return false;
				}
				NPCAvatarModel model = _model;
				if (nPCAvatarPresenter.CharacterUnitId != model.CharacterUnitId && !_arrivedCharacters.Contains(nPCAvatarPresenter) && !IsMemberOnPlan(nPCAvatarPresenter, num))
				{
					return false;
				}
				talkData = _talkData;
				num++;
			}
			return true;
		}

		private bool IsMemberOnPlan(NPCAvatarPresenter target, int memberIndex)
		{
			NPCHFSMController hFSMController = target.HFSMController;
			if (hFSMController != null)
			{
				if (hFSMController.CurrentPhase == HFSMPhase.Upper)
				{
					if (target.TalkData == GetMemberTalkData(memberIndex))
					{
						return true;
					}
					hFSMController = target.HFSMController;
				}
				NPCLowerStateBase currentLowerState = hFSMController.CurrentLowerState;
				if (currentLowerState != null)
				{
					if (!(currentLowerState is SubCommonSomeCharacterWaitLowerState))
					{
						return NPCTalkReservationUtility.IsHoldingReservation(target, _planId);
					}
					if ((currentLowerState as SubCommonSomeCharacterWaitLowerState).SharedTalkData == _talkData)
					{
						return true;
					}
					return NPCTalkReservationUtility.IsHoldingReservation(target, _planId);
				}
				return NPCTalkReservationUtility.IsHoldingReservation(target, _planId);
			}
			return false;
		}

		private bool IsMainOrOnPlan(NPCAvatarPresenter target, int memberIndex)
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
			return IsMemberOnPlan(target, memberIndex);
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

		private NPCAvatarAITalkData GetMemberTalkData(int memberIndex)
		{
			if ((uint)memberIndex >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarAITalkData> memberTalkDatas = _memberTalkDatas;
				if (memberTalkDatas == null)
				{
					return null;
				}
				if (memberTalkDatas.Count <= memberIndex)
				{
					return null;
				}
				return _memberTalkDatas[memberIndex];
			}
			return null;
		}

		private void TryRetryRecruitDroppedMembers()
		{
			float gatheringElapsedTime = _gatheringElapsedTime;
			if (gatheringElapsedTime - _lastRecruitRetryTime < 1f)
			{
				return;
			}
			NPCAvatarAITalkData talkData = _talkData;
			_lastRecruitRetryTime = gatheringElapsedTime;
			int num = 0;
			while (true)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarCharacters = talkData.NPCAvatarCharacters;
				if (num >= nPCAvatarCharacters.Count)
				{
					break;
				}
				NPCAvatarPresenter nPCAvatarPresenter = nPCAvatarCharacters[num];
				if (nPCAvatarPresenter != null)
				{
					NPCAvatarModel model = _model;
					if (nPCAvatarPresenter.CharacterUnitId != model.CharacterUnitId && !_arrivedCharacters.Contains(nPCAvatarPresenter) && !IsMemberOnPlan(nPCAvatarPresenter, num))
					{
						NPCAvatarAITalkData memberTalkData = GetMemberTalkData(num);
						if (memberTalkData != null && !NPCCommonSomeCharacterTalkUtility.TryRecruitMember(nPCAvatarPresenter, memberTalkData, _talkData) && !CanWaitForRecruitRetry(nPCAvatarPresenter))
						{
							TryReserveDroppedMember(nPCAvatarPresenter, memberTalkData);
							if (_phase == Phase.Done)
							{
								break;
							}
						}
					}
				}
				talkData = _talkData;
				num++;
			}
		}

		private bool CanWaitForRecruitRetry(NPCAvatarPresenter target)
		{
			NPCHFSMController hFSMController = target.HFSMController;
			if (hFSMController != null)
			{
				if (!hFSMController.CanBeRecruited)
				{
					return false;
				}
				return NPCTalkReservationUtility.CanReserve(target, _model.CurrentSiteType);
			}
			return false;
		}

		private void TryReserveDroppedMember(NPCAvatarPresenter target, NPCAvatarAITalkData memberTalkData)
		{
			if (NPCTalkReservationUtility.CanReserve(target, _model.CurrentSiteType))
			{
				if (NPCTalkReservationUtility.TryReserve(target, new NPCTalkReservation(NPCTalkReservationKind.CommonSomeCharacter, _planId, _talkData, memberTalkData)) && !_reservedMembers.Contains(target))
				{
					_reservedMembers.Add(target);
				}
			}
			else
			{
				_phase = Phase.Done;
			}
		}

		private bool HasMovingUnarrivedCharacter()
		{
			NPCAvatarAITalkData talkData = _talkData;
			int num = 0;
			int count;
			while (true)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarCharacters = talkData.NPCAvatarCharacters;
				count = nPCAvatarCharacters.Count;
				if (num >= count)
				{
					break;
				}
				NPCAvatarPresenter nPCAvatarPresenter = nPCAvatarCharacters[num];
				if (nPCAvatarPresenter != null && !_arrivedCharacters.Contains(nPCAvatarPresenter) && !_approachingCharacters.Contains(nPCAvatarPresenter) && IsMainOrOnPlan(nPCAvatarPresenter, num))
				{
					global::UnityEngine.AI.NavMeshAgent navMeshAgent = nPCAvatarPresenter.NavMeshAgent;
					if (!(navMeshAgent == null) && navMeshAgent.isActiveAndEnabled && navMeshAgent.isOnNavMesh && navMeshAgent.hasPath)
					{
						global::UnityEngine.Vector3 velocity = navMeshAgent.velocity;
						if (velocity.z * velocity.z + (velocity.x * velocity.x + velocity.y * velocity.y) > 0.01f)
						{
							return num < count;
						}
					}
				}
				talkData = _talkData;
				num++;
			}
			return num < count;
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
			float nPC_GATHERING_ARRIVAL_DISTANCE = MysekaiConstants.NPC_GATHERING_ARRIVAL_DISTANCE;
			if (!((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) >= nPC_GATHERING_ARRIVAL_DISTANCE))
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
			if (target.TalkData == null)
			{
				return;
			}
			global::UnityEngine.Vector3 position = target.Position;
			NPCAvatarAITalkData talkData = target.TalkData;
			float x = talkData.TargetPosition.x;
			float y = talkData.TargetPosition.y;
			float z = talkData.TargetPosition.z;
			float nPC_GATHERING_ARRIVAL_DISTANCE = MysekaiConstants.NPC_GATHERING_ARRIVAL_DISTANCE;
			if (!((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) < nPC_GATHERING_ARRIVAL_DISTANCE))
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
			target.SetFreeLookIKSuppressed(isSuppressed: true);
			RotateArrivedCharactersToCenter();
			target.ChangeState(NPCActionStateType.SomeCharacterCommunication);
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

		private void UpdateTweeting()
		{
			if (_presenter.CurrentStateType == NPCActionStateType.Talk)
			{
				HideTweetUi();
				_phase = Phase.WaitingTalkEnd;
				return;
			}
			float phaseTimer = _phaseTimer;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			_phaseTimer = phaseTimer + deltaTime;
			if (!(phaseTimer + deltaTime < (float)global::Sekai.ClientConfig.Mysekai.CommunicationWhileDoingWaitTime / 1000f))
			{
				HideTweetUi();
				NPCTweetUtility.ResetTweetExpression(_tweetExpressionCharacterUnitId);
				_tweetExpressionCharacterUnitId = 0;
				_phase = Phase.WaitingTalkEnd;
			}
		}

		public override void OnPresenterStateChanged(NPCActionStateType stateType)
		{
			if (stateType == NPCActionStateType.Talk)
			{
				_presenter.EndSomeCharacterCommunication();
				if (_phase == Phase.Tweeting)
				{
					HideTweetUi();
					_phase = Phase.WaitingTalkEnd;
				}
			}
		}

		private void UpdateWaitingTalkEnd()
		{
			if (_presenter.CurrentStateType != NPCActionStateType.Talk)
			{
				_phase = Phase.Done;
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
					global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk = _masterTalk;
					_isTweetShowing = true;
					int tweetExpressionCharacterUnitId = NPCTweetUtility.ApplyCommonSomeCharacterTweetExpression(masterTalk, masterMysekaiCharacterTalkTweet);
					NPCAvatarPresenter presenter = _presenter;
					_tweetExpressionCharacterUnitId = tweetExpressionCharacterUnitId;
					presenter.ChangeStateTypeOnly(NPCActionStateType.Tweet);
				}
			}
		}

		private void HideTweetUi()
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

		private void ResetTweetExpression()
		{
			NPCTweetUtility.ResetTweetExpression(_tweetExpressionCharacterUnitId);
			_tweetExpressionCharacterUnitId = 0;
		}

		private void DissolvePartner(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> unconsumedReservationHolders)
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
					if (talkData2 != null && talkData2.NpcAvatarAITalkType == NPCAvatarAITalkType.CommonSomeCharacter)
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
