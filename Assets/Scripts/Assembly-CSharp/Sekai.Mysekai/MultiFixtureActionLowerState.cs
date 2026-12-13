using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MultiFixtureActionLowerState : NPCLowerStateBase, IReservationHostLowerState
	{
		private enum Phase
		{
			LookingAt,
			WaitingSubsArrival,
			ApproachingActionPoint,
			PlayingTimeline,
			Done
		}

		private readonly global::Sekai.ApiData.MasterMysekaiCharacterTalk _masterTalk;

		private readonly NPCAvatarAITalkData _preTalkData;

		private Phase _phase;

		private NPCAvatarAITalkData _activeTalkData;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> _subCharacters = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.SubFixtureActionLowerState> _subStates = new global::System.Collections.Generic.List<global::Sekai.Mysekai.SubFixtureActionLowerState>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.SubFixtureActionLowerState> _previousSubStates = new global::System.Collections.Generic.List<global::Sekai.Mysekai.SubFixtureActionLowerState>();

		private const float RECRUIT_RETRY_GRACE_SECONDS = 10f;

		private const float RECRUIT_RETRY_INTERVAL_SECONDS = 1f;

		private long _planId;

		private float _gatherDeadlineTime;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> _reservedMembers = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();

		private float _waitingElapsedTime;

		private float _lastRecruitRetryTime;

		private readonly NPCActionPointApproach _approach;

		private bool _isTimelineCompleted;

		private global::System.Threading.CancellationTokenSource _cts;

		private bool _isPlayingTimeline;

		public override bool BlocksPhotoShotCapture => true;

		public override bool CanBeRecruited => false;

		public override bool IsMultiCharacterAction => true;

		public NPCAvatarAITalkData ActiveTalkData => _activeTalkData;

		public override bool CanInterrupt => false;

		public bool IsAcceptingArrivals()
		{
			if ((uint)_phase <= 1u)
			{
				return !IsDeadlinePassed();
			}
			return false;
		}

		private bool IsDeadlinePassed()
		{
			if (CountPendingReservationHolders() >= 1)
			{
				return global::UnityEngine.Time.time >= _gatherDeadlineTime;
			}
			return false;
		}

		public MultiFixtureActionLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk = null, NPCAvatarAITalkData talkData = null)
			: base(presenter, model, arrivalContext)
		{
			_masterTalk = masterTalk;
			_preTalkData = talkData;
			_approach = new NPCActionPointApproach(presenter);
		}

		protected override void OnEnter()
		{
			_activeTalkData = null;
			_phase = Phase.Done;
			_isPlayingTimeline = false;
			_isTimelineCompleted = false;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> subCharacters = _subCharacters;
			int count = subCharacters.Count;
			subCharacters.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.SubFixtureActionLowerState> subStates = _subStates;
			int count2 = subStates.Count;
			subStates.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.SubFixtureActionLowerState> previousSubStates = _previousSubStates;
			int count3 = previousSubStates.Count;
			previousSubStates.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> reservedMembers = _reservedMembers;
			_waitingElapsedTime = 0f;
			_lastRecruitRetryTime = 0f;
			int count4 = reservedMembers.Count;
			reservedMembers.Clear();
			NPCActionModel actionModel = _presenter.ActionModel;
			if (actionModel != null)
			{
				NPCTalkReservationPlan nPCTalkReservationPlan = actionModel.ConsumePendingReservationPlan();
				if (nPCTalkReservationPlan == null)
				{
					_planId = 0L;
				}
				else
				{
					_planId = nPCTalkReservationPlan.PlanId;
					_reservedMembers.AddRange(nPCTalkReservationPlan.ReservedMembers);
				}
			}
			else
			{
				_planId = 0L;
			}
			float time = global::UnityEngine.Time.time;
			NPCUpperStateResult arrivalContext = _arrivalContext;
			NPCAvatarPresenter presenter = _presenter;
			_gatherDeadlineTime = time + 30f;
			presenter.TargetFixture = arrivalContext?.TargetFixture;
			NPCUpperStateResult arrivalContext2 = _arrivalContext;
			_presenter.LastActionFixture = arrivalContext2?.TargetFixture;
			NPCUpperStateResult arrivalContext3 = _arrivalContext;
			if (arrivalContext3 != null)
			{
				FixtureController targetFixture = arrivalContext3.TargetFixture;
				if (targetFixture != null && _masterTalk != null)
				{
					NPCAvatarAITalkData nPCAvatarAITalkData = _preTalkData;
					if (nPCAvatarAITalkData == null || nPCAvatarAITalkData.TargetFixture != targetFixture)
					{
						NPCAvatarModel model = _model;
						nPCAvatarAITalkData = NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(model.AIModel, _masterTalk.id, _presenter, targetFixture);
						if (nPCAvatarAITalkData == null)
						{
							goto IL_045e;
						}
					}
					_activeTalkData = nPCAvatarAITalkData;
					_model.AIModel.SetTweetId(_masterTalk);
					_model.AIModel.SetAITalkDataDirectly(nPCAvatarAITalkData);
					global::UnityEngine.Vector3 vector = NPCActionPointApproach.GetFixtureLookTarget(_presenter, targetFixture, nPCAvatarAITalkData, _model.CharacterUnitId);
					float rotateTime = MysekaiUtility.GetRotateTime(_presenter, vector);
					_presenter.DoLookAtAsync(vector, rotateTime).Forget();
					_phase = Phase.LookingAt;
					return;
				}
			}
			IL_045e:
			_presenter.ActionModel?.DissolvePendingRecruitedSubCharacters("Multi起動失敗");
		}

		protected override void OnUpdate()
		{
			Phase phase = _phase;
			if ((uint)phase > 4u)
			{
				return;
			}
			switch (phase)
			{
			case Phase.Done:
				IsComplete = true;
				break;
			case Phase.PlayingTimeline:
				UpdatePlayingTimeline();
				break;
			case Phase.ApproachingActionPoint:
				if (_approach.Update())
				{
					StartPlayingTimeline();
				}
				break;
			case Phase.WaitingSubsArrival:
				UpdateWaitingSubsArrival();
				break;
			default:
				UpdateLookingAt();
				break;
			}
		}

		protected override void OnExit()
		{
			NPCActionPointApproach approach = _approach;
			_isPlayingTimeline = false;
			approach.Cancel();
			global::System.Threading.CancellationTokenSource cts = _cts;
			if (cts != null)
			{
				cts.Cancel();
				_cts?.Dispose();
			}
			_cts = null;
			NPCTweetUtility.HideTweet(_presenter, _model);
			NPCActionModel actionModel = _presenter.ActionModel;
			if (actionModel != null)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = actionModel.ConsumePendingRecruitedSubCharacters();
			}
			if (NPCTalkReservationUtility.ClearReservations(_reservedMembers, _planId) == null)
			{
				throw new global::System.NullReferenceException();
			}
			NPCAvatarAITalkData nPCAvatarAITalkData = _activeTalkData;
			bool flag;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator;
			if (nPCAvatarAITalkData == null)
			{
				nPCAvatarAITalkData = _preTalkData;
				if (nPCAvatarAITalkData == null)
				{
					flag = true;
					nPCAvatarAITalkData = null;
					goto IL_02e4;
				}
				enumerator = nPCAvatarAITalkData.NPCAvatarCharacters.GetEnumerator();
			}
			else
			{
				enumerator = nPCAvatarAITalkData.NPCAvatarCharacters.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					NPCAvatarPresenter current = enumerator.Current;
					if (current != null)
					{
						NPCAvatarModel model = _model;
						if (current.CharacterUnitId != model.CharacterUnitId && IsJoinedSub(current, nPCAvatarAITalkData))
						{
							current.SetLastSomeCharacterCommunicationTime(global::UnityEngine.Time.time);
							current.HFSMController?.ForceInterrupt(NPCUpperStateType.RandomWalk);
						}
					}
				}
				flag = false;
			}
			finally
			{
				enumerator.Dispose();
			}
			IL_02e4:
			_presenter.SetLastSomeCharacterCommunicationTime(global::UnityEngine.Time.time);
			NPCUpperStateResult arrivalContext = _arrivalContext;
			if (arrivalContext != null)
			{
				FixtureController targetFixture = arrivalContext.TargetFixture;
				if (targetFixture != null)
				{
					if (!flag)
					{
						foreach (NPCAvatarPresenter nPCAvatarCharacter in nPCAvatarAITalkData.NPCAvatarCharacters)
						{
							if (nPCAvatarCharacter != null)
							{
								NPCAvatarModel model2 = _model;
								int characterUnitId = nPCAvatarCharacter.CharacterUnitId;
								if (characterUnitId != model2.CharacterUnitId)
								{
									targetFixture.SetNPCOnlyTalkUsingFlag(isUsing: false, characterUnitId, NPCAvatarAITalkType.MultipleCharacterFixture);
								}
							}
						}
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.ReleaseUsingFixture(_model.CharacterUnitId, targetFixture);
				}
			}
			NPCAvatarAIModel aIModel = _model.AIModel;
			aIModel.SetTweetId(0);
			aIModel.ClearAITalkData();
			_presenter.TargetFixture = null;
		}

		private void UpdateLookingAt()
		{
			if (_presenter.ActionModel.IsRotating)
			{
				return;
			}
			if (!TryAdoptPendingRecruitedSubCharacters())
			{
				RecruitSubCharacters();
				if (_phase == Phase.Done)
				{
					return;
				}
			}
			Phase phase;
			if (CountSubs() != 0)
			{
				_waitingElapsedTime = 0f;
				_lastRecruitRetryTime = 0f;
				phase = Phase.WaitingSubsArrival;
			}
			else
			{
				phase = Phase.Done;
			}
			_phase = phase;
		}

		private bool TryAdoptPendingRecruitedSubCharacters()
		{
			NPCActionModel actionModel = _presenter.ActionModel;
			if (actionModel == null)
			{
				return false;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = actionModel.ConsumePendingRecruitedSubCharacters();
			if (list == null)
			{
				return false;
			}
			if (list.Count != 0)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> subCharacters = _subCharacters;
				int count = subCharacters.Count;
				subCharacters.Clear();
				global::System.Collections.Generic.List<global::Sekai.Mysekai.SubFixtureActionLowerState> subStates = _subStates;
				int count2 = subStates.Count;
				subStates.Clear();
				{
					foreach (NPCAvatarPresenter item in list)
					{
						if (item == null)
						{
							continue;
						}
						NPCHFSMController hFSMController = item.HFSMController;
						if (hFSMController == null)
						{
							continue;
						}
						NPCLowerStateBase currentLowerState = hFSMController.CurrentLowerState;
						if (currentLowerState != null && currentLowerState is SubFixtureActionLowerState)
						{
							SubFixtureActionLowerState subFixtureActionLowerState = currentLowerState as SubFixtureActionLowerState;
							if (subFixtureActionLowerState.SharedTalkData == _activeTalkData)
							{
								_subCharacters.Add(item);
								_subStates.Add(subFixtureActionLowerState);
							}
						}
					}
					return true;
				}
			}
			return false;
		}

		private void RecruitSubCharacters()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> subCharacters = _subCharacters;
			int count = subCharacters.Count;
			subCharacters.Clear();
			foreach (NPCAvatarPresenter nPCAvatarCharacter in _activeTalkData.NPCAvatarCharacters)
			{
				if (nPCAvatarCharacter != null)
				{
					NPCAvatarModel model = _model;
					if (nPCAvatarCharacter.CharacterUnitId != model.CharacterUnitId)
					{
						_subCharacters.Add(nPCAvatarCharacter);
					}
				}
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.SubFixtureActionLowerState> subStates = _subStates;
			int count2 = subStates.Count;
			subStates.Clear();
			FixtureController targetFixture = _activeTalkData.TargetFixture;
			if (targetFixture != null)
			{
				foreach (NPCAvatarPresenter subCharacter in _subCharacters)
				{
					if (CanCallSubForThisPlan(subCharacter, targetFixture.LocatedSiteType))
					{
						continue;
					}
					_phase = Phase.Done;
					return;
				}
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			foreach (NPCAvatarPresenter subCharacter2 in _subCharacters)
			{
				if (!subCharacter2.Model.AIModel.IsOverPrioritySomeCharacter)
				{
					NPCHFSMController hFSMController = subCharacter2.HFSMController;
					if (hFSMController != null && hFSMController.CanBeRecruited && subCharacter2.CanReachAssignedActionPoint(_arrivalContext?.TargetFixture, _activeTalkData, approachesActionPoint: true) && subCharacter2.HFSMController.TryCancel())
					{
						NPCTweetUtility.HideTweet(subCharacter2, subCharacter2.Model);
						subCharacter2.ResetFacial();
						SubFixtureActionLowerState subFixtureActionLowerState = new SubFixtureActionLowerState(targetFixture: _arrivalContext?.TargetFixture, presenter: subCharacter2, model: subCharacter2.Model, arrivalContext: null, talkData: _activeTalkData);
						subCharacter2.HFSMController.ForceTransitionToLower(subFixtureActionLowerState);
						_subStates.Add(subFixtureActionLowerState);
						list.Add(subCharacter2);
					}
				}
			}
		}

		private void UpdateWaitingSubsArrival()
		{
			_waitingElapsedTime += global::UnityEngine.Time.deltaTime;
			if (!IsDeadlinePassed())
			{
				RefreshSubStates();
				if (AreAllSubsArrived())
				{
					ProceedToTimeline();
				}
				else
				{
					if (AreAllSubsOnPlan())
					{
						return;
					}
					if (CountPendingReservationHolders() <= 0)
					{
						if (_waitingElapsedTime >= 10f)
						{
							_phase = Phase.Done;
						}
						else
						{
							TryRetryRecruitDroppedSubCharacters();
						}
					}
					else
					{
						TryRetryRecruitDroppedSubCharacters();
					}
				}
			}
			else
			{
				_phase = Phase.Done;
			}
		}

		private void RefreshSubStates()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.SubFixtureActionLowerState> previousSubStates = _previousSubStates;
			int count = previousSubStates.Count;
			previousSubStates.Clear();
			if (count > 0)
			{
				previousSubStates = _previousSubStates;
			}
			previousSubStates.AddRange(_subStates);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> subCharacters = _subCharacters;
			int count2 = subCharacters.Count;
			subCharacters.Clear();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.SubFixtureActionLowerState> subStates = _subStates;
			int count3 = subStates.Count;
			subStates.Clear();
			foreach (NPCAvatarPresenter nPCAvatarCharacter in _activeTalkData.NPCAvatarCharacters)
			{
				if (nPCAvatarCharacter == null)
				{
					continue;
				}
				NPCAvatarModel model = _model;
				if (nPCAvatarCharacter.CharacterUnitId == model.CharacterUnitId)
				{
					continue;
				}
				NPCHFSMController hFSMController = nPCAvatarCharacter.HFSMController;
				if (hFSMController == null)
				{
					continue;
				}
				NPCLowerStateBase currentLowerState = hFSMController.CurrentLowerState;
				if (currentLowerState != null && currentLowerState is SubFixtureActionLowerState)
				{
					SubFixtureActionLowerState subFixtureActionLowerState = currentLowerState as SubFixtureActionLowerState;
					if (subFixtureActionLowerState.SharedTalkData == _activeTalkData)
					{
						_subCharacters.Add(nPCAvatarCharacter);
						_subStates.Add(subFixtureActionLowerState);
						bool flag = _previousSubStates.Contains(subFixtureActionLowerState);
					}
				}
			}
		}

		private int CountSubs()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = _activeTalkData.NPCAvatarCharacters.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					NPCAvatarPresenter current = enumerator.Current;
					if (current != null)
					{
						NPCAvatarModel model = _model;
						if (model == null)
						{
							throw new global::System.NullReferenceException();
						}
						num = ((current.CharacterUnitId != model.CharacterUnitId) ? (num + 1) : num);
					}
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private int CountArrivedSubs()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.SubFixtureActionLowerState>.Enumerator enumerator = _subStates.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					num += (enumerator.Current.IsArrived ? 1 : 0);
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private bool AreAllSubsArrived()
		{
			int num = CountSubs();
			if (num != 0)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.SubFixtureActionLowerState> subStates = _subStates;
				if (subStates.Count < num)
				{
					return false;
				}
				return subStates.All((SubFixtureActionLowerState s) => s.IsArrived);
			}
			return false;
		}

		private bool AreAllSubsOnPlan()
		{
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = _activeTalkData.NPCAvatarCharacters.GetEnumerator())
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
					if (current.CharacterUnitId == model.CharacterUnitId || IsSubOnPlan(current))
					{
						continue;
					}
					num = 5;
					break;
				}
			}
			return num != 5;
		}

		private bool IsSubOnPlan(NPCAvatarPresenter sub)
		{
			if (IsJoinedSub(sub, _activeTalkData))
			{
				return true;
			}
			return NPCTalkReservationUtility.IsHoldingReservation(sub, _planId);
		}

		private static bool IsJoinedSub(NPCAvatarPresenter sub, NPCAvatarAITalkData planTalkData)
		{
			if (sub != null)
			{
				NPCHFSMController hFSMController = sub.HFSMController;
				if (hFSMController == null)
				{
					return false;
				}
				NPCLowerStateBase currentLowerState = hFSMController.CurrentLowerState;
				if (currentLowerState == null)
				{
					return false;
				}
				if (!(currentLowerState is SubFixtureActionLowerState))
				{
					return false;
				}
				return (currentLowerState as SubFixtureActionLowerState).SharedTalkData == planTalkData;
			}
			return false;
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
					NPCAvatarPresenter current = enumerator.Current;
					if (NPCTalkReservationUtility.IsHoldingReservation(current, _planId))
					{
						num += ((!IsJoinedSub(current, _activeTalkData)) ? 1 : 0) & 1;
					}
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void TryRetryRecruitDroppedSubCharacters()
		{
			float waitingElapsedTime = _waitingElapsedTime;
			if (waitingElapsedTime - _lastRecruitRetryTime < 1f)
			{
				return;
			}
			NPCAvatarAITalkData activeTalkData = _activeTalkData;
			_lastRecruitRetryTime = waitingElapsedTime;
			foreach (NPCAvatarPresenter nPCAvatarCharacter in activeTalkData.NPCAvatarCharacters)
			{
				if (nPCAvatarCharacter == null)
				{
					continue;
				}
				NPCAvatarModel model = _model;
				if (nPCAvatarCharacter.CharacterUnitId != model.CharacterUnitId && !IsSubOnPlan(nPCAvatarCharacter) && !NPCMultiFixtureRecruitUtility.TryRecruitSubCharacter(nPCAvatarCharacter, _activeTalkData) && !CanWaitForRecruitRetry(nPCAvatarCharacter))
				{
					TryReserveDroppedSubCharacter(nPCAvatarCharacter);
					if (_phase == Phase.Done)
					{
						break;
					}
				}
			}
		}

		private bool CanCallSubForThisPlan(NPCAvatarPresenter sub, global::Sekai.MysekaiSiteType siteType)
		{
			if (NPCTalkReservationUtility.IsHoldingReservation(sub, _planId))
			{
				return true;
			}
			return NPCTalkReservationUtility.CanReserve(sub, siteType);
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
				NPCAvatarAITalkData activeTalkData = _activeTalkData;
				if (activeTalkData == null)
				{
					return false;
				}
				if (activeTalkData.TargetFixture == null)
				{
					return false;
				}
				return NPCTalkReservationUtility.CanReserve(sub, _activeTalkData.TargetFixture.LocatedSiteType);
			}
			return false;
		}

		private void TryReserveDroppedSubCharacter(NPCAvatarPresenter sub)
		{
			NPCAvatarAITalkData activeTalkData = _activeTalkData;
			if (activeTalkData != null)
			{
				if (activeTalkData.TargetFixture == null)
				{
					_phase = Phase.Done;
					return;
				}
				if (!NPCTalkReservationUtility.CanReserve(sub, _activeTalkData.TargetFixture.LocatedSiteType))
				{
					_phase = Phase.Done;
					return;
				}
				long num = _planId;
				if (num == 0L)
				{
					num = (_planId = NPCTalkReservationUtility.IssuePlanId());
				}
				if (NPCMultiFixtureRecruitUtility.TryReserveSubCharacter(sub, _activeTalkData, num) && !_reservedMembers.Contains(sub))
				{
					_reservedMembers.Add(sub);
				}
			}
			else
			{
				_phase = Phase.Done;
			}
		}

		private void ProceedToTimeline()
		{
			Phase phase;
			if (_activeTalkData.HasFixutureTimeline)
			{
				NPCUpperStateResult arrivalContext = _arrivalContext;
				_isPlayingTimeline = true;
				FixtureController fixture = arrivalContext?.TargetFixture;
				NPCAvatarModel model = _model;
				_approach.Start(fixture, _preTalkData, model.CharacterUnitId);
				phase = Phase.ApproachingActionPoint;
			}
			else
			{
				phase = Phase.Done;
			}
			_phase = phase;
		}

		private void StartPlayingTimeline()
		{
			NPCUpperStateResult arrivalContext = _arrivalContext;
			if (arrivalContext != null)
			{
				FixtureController targetFixture = arrivalContext.TargetFixture;
				if (targetFixture != null)
				{
					foreach (NPCAvatarPresenter nPCAvatarCharacter in _activeTalkData.NPCAvatarCharacters)
					{
						if (nPCAvatarCharacter != null)
						{
							targetFixture.SetNPCOnlyTalkUsingFlag(isUsing: true, nPCAvatarCharacter.CharacterUnitId, NPCAvatarAITalkType.MultipleCharacterFixture);
						}
					}
				}
			}
			_model.AIModel.SetAITalkDataDirectly(_activeTalkData);
			foreach (NPCAvatarPresenter subCharacter in _subCharacters)
			{
				subCharacter.Model.AIModel.SetAITalkDataDirectly(_activeTalkData);
			}
			_cts = new global::System.Threading.CancellationTokenSource();
			PlayTimelineBridgeAsync(_activeTalkData.IsSomeNpcFixtureAction).Forget();
			_phase = Phase.PlayingTimeline;
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid PlayTimelineBridgeAsync(bool isSomeNpcFixtureAction)
		{
			try
			{
				if (isSomeNpcFixtureAction)
				{
					_presenter.ChangeStateTypeOnly(NPCActionStateType.MainSomeNpcFixtureAction);
					await NPCFixtureTimelineUtility.PlayMultiFixtureTimelineAsync(_presenter, _model, _cts.Token).SuppressCancellationThrow();
				}
				else
				{
					_presenter.ChangeStateTypeOnly(NPCActionStateType.FixtureAction);
					await NPCFixtureTimelineUtility.PlaySingleFixtureTimelineAsync(_presenter, _model, _cts.Token).SuppressCancellationThrow();
				}
			}
			finally
			{
				_isTimelineCompleted = true;
			}
		}

		private void UpdatePlayingTimeline()
		{
			if (!_isTimelineCompleted)
			{
				return;
			}
			_model.AIModel.ClearAITalkData();
			foreach (NPCAvatarPresenter subCharacter in _subCharacters)
			{
				subCharacter.Model.AIModel.ClearAITalkData();
			}
			_isPlayingTimeline = false;
			_phase = Phase.Done;
		}
	}
}
