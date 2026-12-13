using System;
using System.Collections.Generic;
using CP;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class NPCHFSMController
	{
		private struct UpperStateWeightEntry
		{
			public NPCUpperStateType StateType;

			public float Weight;
		}

		private const int MAX_TRANSITIONS_PER_FRAME = 2;

		private const float LOG_FLUSH_INTERVAL = 3f;

		private const float INACTIVE_RECOVERY_SECONDS = 3f;

		private int _transitionsThisFrame;

		private float _inactiveElapsedTime;

		private bool _hasStarted;

		private bool _suppressRecovery;

		private bool _isDisplayOnly;

		private HFSMPhase _currentPhase = HFSMPhase.Inactive;

		private NPCUpperStateBase _upperState;

		private NPCLowerStateBase _lowerState;

		private readonly NPCAvatarPresenter _presenter;

		private readonly NPCAvatarModel _model;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCHFSMController.UpperStateWeightEntry> _upperStateWeights = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCHFSMController.UpperStateWeightEntry>();

		private global::System.Func<global::Sekai.Mysekai.NPCUpperStateType, global::Sekai.Mysekai.NPCUpperStateBase> _upperStateFactory;

		private global::System.Func<global::Sekai.Mysekai.NPCUpperStateResult, global::Sekai.Mysekai.NPCLowerStateBase> _lowerStateFactory;

		private global::System.Func<global::Sekai.Mysekai.NPCUpperStateResult, global::Sekai.Mysekai.NPCLowerStateBase> _lowerStateFactoryOverride;

		private NPCObjectiveDecider _objectiveDecider;

		public NPCActionModel ActionModel { get; }

		public HFSMPhase CurrentPhase => _currentPhase;

		public NPCUpperStateBase CurrentUpperState => _upperState;

		public NPCLowerStateBase CurrentLowerState => _lowerState;

		public bool IsStoppedIntentionally => _suppressRecovery;

		public bool CanBeRecruited
		{
			get
			{
				NPCActionModel nPCActionModel = ActionModel;
				if (nPCActionModel != null && nPCActionModel.CurrentStateType == NPCActionStateType.Talk)
				{
					return false;
				}
				NPCLowerStateBase lowerState = _lowerState;
				if (lowerState != null)
				{
					return lowerState.CanBeRecruited;
				}
				NPCUpperStateBase upperState = _upperState;
				if (upperState != null)
				{
					return upperState.CanBeRecruited;
				}
				return true;
			}
		}

		public static bool EnableFileLog
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool DebugEnableRest
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		private void InitLog()
		{
		}

		private void Log(string message)
		{
		}

		private void FlushLog()
		{
		}

		public NPCHFSMController(NPCAvatarPresenter presenter, NPCAvatarModel model)
		{
			_presenter = presenter;
			_model = model;
			ActionModel = new NPCActionModel();
			string text = $"Controller生成 pos={presenter.Position}";
		}

		public void SetUpperStateFactory(global::System.Func<global::Sekai.Mysekai.NPCUpperStateType, global::Sekai.Mysekai.NPCUpperStateBase> factory)
		{
			_upperStateFactory = factory;
		}

		public void SetLowerStateFactory(global::System.Func<global::Sekai.Mysekai.NPCUpperStateResult, global::Sekai.Mysekai.NPCLowerStateBase> factory)
		{
			_lowerStateFactory = factory;
		}

		public void SetObjectiveDecider(NPCObjectiveDecider decider)
		{
			_objectiveDecider = decider;
		}

		public void SetUpperStateWeight(NPCUpperStateType stateType, float weight)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCHFSMController.UpperStateWeightEntry> upperStateWeights = _upperStateWeights;
			int num = 0;
			while (num < upperStateWeights.Count)
			{
				if (upperStateWeights[num].StateType != stateType)
				{
					upperStateWeights = _upperStateWeights;
					num++;
					continue;
				}
				_upperStateWeights[num] = new UpperStateWeightEntry
				{
					StateType = stateType,
					Weight = weight
				};
				return;
			}
			upperStateWeights.Add(new UpperStateWeightEntry
			{
				StateType = stateType,
				Weight = weight
			});
		}

		public void Start()
		{
			_hasStarted = true;
			_suppressRecovery = false;
			_inactiveElapsedTime = 0f;
			DecideAndTransitionToNext();
		}

		public NPCObjectivePlan TryDecideObjectivePlan()
		{
			NPCObjectiveDecider objectiveDecider = _objectiveDecider;
			if (objectiveDecider == null)
			{
				return null;
			}
			try
			{
				return objectiveDecider.Decide();
			}
			catch (global::System.Exception ex)
			{
				string text = "*** Decide例外(TryDecideObjectivePlan): " + ex.GetType().Name + ": " + ex.Message + " ***";
				global::CP.LogUtility.LogError($"[HFSM] 行動抽選中に例外が発生しました: {ex}");
				return null;
			}
		}

		public void StartWithPlan(NPCObjectivePlan plan)
		{
			string text = $"StartWithPlan(hasPlan={plan != null}) phase={_currentPhase}";
			_hasStarted = true;
			_suppressRecovery = false;
			_inactiveElapsedTime = 0f;
			ExitCurrentStates();
			_lowerStateFactoryOverride = null;
			_transitionsThisFrame = 0;
			if (plan != null)
			{
				TransitionToPlan(plan);
			}
			else
			{
				DecideAndTransitionToNext();
			}
		}

		public void OnUpdate()
		{
			NPCAvatarModel model = _model;
			_transitionsThisFrame = 0;
			if (model.IsInFixtureTimeline)
			{
				return;
			}
			NPCActionModel nPCActionModel = ActionModel;
			HFSMPhase currentPhase;
			if (nPCActionModel != null)
			{
				NPCActionStateType currentStateType = nPCActionModel.CurrentStateType;
				currentPhase = _currentPhase;
				if (currentStateType == NPCActionStateType.Talk)
				{
					if (currentPhase == HFSMPhase.Upper)
					{
						TryCancel();
					}
					return;
				}
			}
			else
			{
				currentPhase = _currentPhase;
			}
			if ((uint)currentPhase <= 3u)
			{
				switch (currentPhase)
				{
				case HFSMPhase.Inactive:
					UpdateInactivePhase();
					break;
				case HFSMPhase.Rest:
					UpdateRestPhase();
					break;
				case HFSMPhase.Lower:
					UpdateLowerPhase();
					break;
				default:
					UpdateUpperPhase();
					break;
				}
			}
		}

		public void ForceInterrupt(NPCUpperStateType nextUpperStateType)
		{
			string text = $"ForceInterrupt({nextUpperStateType}) phase={_currentPhase} transitions={_transitionsThisFrame}";
			_hasStarted = true;
			_suppressRecovery = false;
			_inactiveElapsedTime = 0f;
			ExitCurrentStates();
			_lowerStateFactoryOverride = null;
			_transitionsThisFrame = 0;
			TransitionToUpper(nextUpperStateType);
		}

		public void ForceTransitionToLower(NPCLowerStateBase lowerState)
		{
			string text = $"ForceTransitionToLower({lowerState.GetType().Name}) phase={_currentPhase}";
			_hasStarted = true;
			_suppressRecovery = false;
			_inactiveElapsedTime = 0f;
			ExitCurrentStates();
			_lowerStateFactoryOverride = null;
			_lowerState = lowerState;
			_lowerState.Enter();
			_currentPhase = HFSMPhase.Lower;
		}

		public void ForceInterruptWithLowerStateOverride(NPCUpperStateType nextUpperStateType, global::System.Func<global::Sekai.Mysekai.NPCUpperStateResult, global::Sekai.Mysekai.NPCLowerStateBase> lowerStateOverride)
		{
			string text = $"ForceInterruptWithOverride({nextUpperStateType}) phase={_currentPhase} transitions={_transitionsThisFrame}";
			_hasStarted = true;
			_suppressRecovery = false;
			_inactiveElapsedTime = 0f;
			ExitCurrentStates();
			_lowerStateFactoryOverride = lowerStateOverride;
			_transitionsThisFrame = 0;
			TransitionToUpper(nextUpperStateType);
		}

		public void ForceInterruptWithUpperState(NPCUpperStateBase upperState, global::System.Func<global::Sekai.Mysekai.NPCUpperStateResult, global::Sekai.Mysekai.NPCLowerStateBase> lowerStateOverride = null)
		{
			if (upperState != null)
			{
				string text = $"ForceInterruptWithUpperState({upperState.GetType().Name}) phase={_currentPhase}";
				_hasStarted = true;
				_suppressRecovery = false;
				_inactiveElapsedTime = 0f;
				ExitCurrentStates();
				_lowerStateFactoryOverride = lowerStateOverride;
				_upperState = upperState;
				_transitionsThisFrame = 0;
				string text2 = $"Upper開始(instance): {_upperState.GetType().Name} pos={_presenter.Position}";
				_upperState.Enter();
				_currentPhase = HFSMPhase.Upper;
			}
		}

		public bool TryStartCommonSomeCharacterTalk(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk)
		{
			NPCObjectiveDecider objectiveDecider = _objectiveDecider;
			if (objectiveDecider != null)
			{
				NPCObjectivePlan nPCObjectivePlan = objectiveDecider.CreateCommonSomeCharacterTalkPlan(masterTalk);
				if (nPCObjectivePlan == null)
				{
					return false;
				}
				if (!_presenter.TryCancelCurrentObjective())
				{
					return false;
				}
				string text = $"TryStartCommonSomeCharacterTalk talkId={masterTalk.id}";
				_hasStarted = true;
				_suppressRecovery = false;
				_inactiveElapsedTime = 0f;
				ExitCurrentStates();
				_transitionsThisFrame = 0;
				TransitionToPlan(nPCObjectivePlan);
				return true;
			}
			return false;
		}

		public bool TryCancel()
		{
			if ((uint)(_currentPhase + -1) <= 1u)
			{
				NPCLowerStateBase lowerState = _lowerState;
				if (lowerState != null && !lowerState.CanInterrupt)
				{
					string text = "TryCancel() 拒否: " + _lowerState.GetType().Name + ".CanInterrupt=false";
					return false;
				}
			}
			object[] array = new object[4] { _currentPhase, null, null, null };
			NPCUpperStateBase upperState = _upperState;
			string text2;
			if (upperState != null)
			{
				text2 = upperState.GetType().Name;
				if (text2 == null)
				{
					text2 = null;
				}
			}
			else
			{
				text2 = null;
			}
			array[1] = text2;
			NPCLowerStateBase lowerState2 = _lowerState;
			string text3;
			if (lowerState2 != null)
			{
				text3 = lowerState2.GetType().Name;
				if (text3 == null)
				{
					text3 = null;
				}
			}
			else
			{
				text3 = null;
			}
			array[2] = text3;
			array[3] = _suppressRecovery;
			string text4 = string.Format("TryCancel() 成功: phase={0} upper={1} lower={2} suppress={3}", array);
			ExitCurrentStates();
			_lowerStateFactoryOverride = null;
			NPCActionModel actionModel = _presenter.ActionModel;
			if (actionModel != null)
			{
				NPCAvatarAITalkData nPCAvatarAITalkData = actionModel.ConsumePendingTalkData();
			}
			_inactiveElapsedTime = 0f;
			_currentPhase = HFSMPhase.Inactive;
			return true;
		}

		public void Stop()
		{
			_suppressRecovery = true;
			ExitCurrentStates();
			NPCActionModel nPCActionModel = ActionModel;
			if (nPCActionModel != null)
			{
				NPCAvatarAITalkData nPCAvatarAITalkData = nPCActionModel.ConsumePendingTalkData();
			}
			_currentPhase = HFSMPhase.Inactive;
		}

		public void RestartWithRest()
		{
			if (_suppressRecovery)
			{
				HFSMPhase currentPhase = _currentPhase;
				if (currentPhase == HFSMPhase.Inactive)
				{
					_hasStarted = true;
					_suppressRecovery = false;
					_inactiveElapsedTime = 0f;
					EnterRestOrDecideNext();
				}
				else
				{
					string text = $"RestartWithRest() 無視: フェーズが停止状態ではない phase={currentPhase}";
				}
			}
		}

		private void MarkActive()
		{
			_hasStarted = true;
			_suppressRecovery = false;
			_inactiveElapsedTime = 0f;
		}

		public void SetDisplayOnly(bool isDisplayOnly)
		{
			_isDisplayOnly = isDisplayOnly;
		}

		public void ForceStopToInactive()
		{
			string text = $"ForceStopToInactive() phase={_currentPhase}";
			ExitCurrentStates();
			_currentPhase = HFSMPhase.Inactive;
			_inactiveElapsedTime = 0f;
		}

		private void UpdateInactivePhase()
		{
			if (!_isDisplayOnly && _hasStarted && !_suppressRecovery)
			{
				float inactiveElapsedTime = _inactiveElapsedTime;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				_inactiveElapsedTime = inactiveElapsedTime + deltaTime;
				if (!(inactiveElapsedTime + deltaTime < 3f))
				{
					string text = $"Inactive自動復帰: {inactiveElapsedTime + deltaTime:F1}s滞留";
					_transitionsThisFrame = 0;
					_inactiveElapsedTime = 0f;
					DecideAndTransitionToNext();
				}
			}
		}

		private void UpdateUpperPhase()
		{
			NPCUpperStateBase upperState = _upperState;
			if (upperState == null)
			{
				return;
			}
			upperState.Update();
			NPCUpperStateBase upperState2 = _upperState;
			if (upperState2 == null || !upperState2.IsComplete)
			{
				return;
			}
			NPCUpperStateResult result = upperState2.GetResult();
			string text = $"Upper完了: {_upperState.GetType().Name} → result={result.StateType} status={result.MoveStatus} pos={result.ArrivalPosition}";
			_upperState.Exit();
			_upperState = null;
			if (result.MoveStatus == AvatarMoveStatus.Success)
			{
				global::System.Func<global::Sekai.Mysekai.NPCUpperStateResult, global::Sekai.Mysekai.NPCLowerStateBase> lowerStateFactoryOverride = _lowerStateFactoryOverride;
				NPCLowerStateBase nPCLowerStateBase;
				string name;
				string text2;
				if (lowerStateFactoryOverride != null)
				{
					nPCLowerStateBase = lowerStateFactoryOverride(result);
					if (nPCLowerStateBase == null)
					{
						nPCLowerStateBase = DecideLowerState(result);
					}
					_lowerStateFactoryOverride = null;
					name = nPCLowerStateBase.GetType().Name;
					text2 = "Lower生成(override): ";
				}
				else
				{
					nPCLowerStateBase = DecideLowerState(result);
					name = nPCLowerStateBase.GetType().Name;
					text2 = "Lower生成: ";
				}
				string text3 = text2 + name;
				_lowerState = nPCLowerStateBase;
				_lowerState.Enter();
				_currentPhase = HFSMPhase.Lower;
			}
			else
			{
				string text4 = $"Upper失敗: result={result.StateType} status={result.MoveStatus} → 休憩後に再抽選";
				_lowerStateFactoryOverride = null;
				_model.AIModel.ClearAITalkData();
				NPCActionModel actionModel = _presenter.ActionModel;
				if (actionModel != null)
				{
					NPCAvatarAITalkData nPCAvatarAITalkData = actionModel.ConsumePendingTalkData();
				}
				EnterRestOrDecideNext();
			}
		}

		private void UpdateLowerPhase()
		{
			NPCLowerStateBase lowerState = _lowerState;
			if (lowerState != null)
			{
				lowerState.Update();
				NPCLowerStateBase lowerState2 = _lowerState;
				if (lowerState2 != null && lowerState2.IsComplete)
				{
					string text = $"Lower完了: {lowerState2.GetType().Name} elapsed={_lowerState.ElapsedTime:F1}s";
					_lowerState.Exit();
					_lowerState = null;
					EnterRestOrDecideNext();
				}
			}
		}

		private void UpdateRestPhase()
		{
			NPCLowerStateBase lowerState = _lowerState;
			if (lowerState != null)
			{
				lowerState.Update();
				NPCLowerStateBase lowerState2 = _lowerState;
				if (lowerState2 != null && lowerState2.IsComplete)
				{
					string text = $"Rest完了: elapsed={lowerState2.ElapsedTime:F1}s";
					_lowerState.Exit();
					_lowerState = null;
					DecideAndTransitionToNext();
				}
			}
		}

		private void EnterRestOrDecideNext()
		{
			if (_isDisplayOnly)
			{
				_currentPhase = HFSMPhase.Inactive;
				_inactiveElapsedTime = 0f;
				return;
			}
			NPCActionModel nPCActionModel = ActionModel;
			bool skipNextRest = nPCActionModel.SkipNextRest;
			nPCActionModel.SetSkipNextRest(skip: false);
			if (!skipNextRest)
			{
				if (nPCActionModel.TalkReservation != null)
				{
					DecideAndTransitionToNext();
					return;
				}
				NPCAvatarModel model = _model;
				float pauseTime = model.AIModel.PauseTime;
				NPCAvatarPresenter presenter = _presenter;
				float num = 0f;
				float num2 = pauseTime;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				_lowerState = new RestLowerState(presenter, model, null, (num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 & num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 > num)) ? num : num2))))));
				_lowerState.Enter();
				_currentPhase = HFSMPhase.Rest;
				float num5 = 0f;
				float num6 = pauseTime;
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				string text = $"Rest開始: duration={((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 > num5)) ? num5 : num6)))))):F1}s";
			}
			else
			{
				DecideAndTransitionToNext();
			}
		}

		private bool ShouldReturnToTutorialWaiting()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				NPCAvatarAITalkData aITalkData = _model.AIModel.AITalkData;
				if (aITalkData == null)
				{
					return false;
				}
				return aITalkData.NpcAvatarAITalkType == NPCAvatarAITalkType.TutorialWaiting;
			}
			return false;
		}

		private bool TryConsumeTalkReservation()
		{
			NPCActionModel nPCActionModel = ActionModel;
			if (nPCActionModel == null)
			{
				return false;
			}
			NPCTalkReservation talkReservation = nPCActionModel.TalkReservation;
			if (talkReservation != null)
			{
				NPCTalkReservation nPCTalkReservation = nPCActionModel.ConsumeTalkReservation();
				if (!NPCTalkReservationUtility.IsReservationValid(talkReservation, out var _))
				{
					return false;
				}
				string failReason;
				return NPCTalkReservationUtility.TryStartFromReservation(_presenter, talkReservation, out failReason);
			}
			return false;
		}

		private void DecideAndTransitionToNext()
		{
			if (ShouldReturnToTutorialWaiting())
			{
				ForceTransitionToLower(new TutorialWaitLowerState(_presenter, _model, null, 0));
				return;
			}
			NPCAvatarAIModel aIModel = _model.AIModel;
			if (aIModel.IsOverPrioritySomeCharacter)
			{
				aIModel.SetIsOverPrioritySomeCharacter(isOverPrioritySomeCharacter: false);
			}
			if (TryConsumeTalkReservation())
			{
				return;
			}
			NPCObjectiveDecider objectiveDecider = _objectiveDecider;
			if (objectiveDecider != null)
			{
				NPCObjectivePlan nPCObjectivePlan;
				try
				{
					nPCObjectivePlan = objectiveDecider.Decide();
				}
				catch (global::System.Exception ex)
				{
					string text = "*** Decide例外: " + ex.GetType().Name + ": " + ex.Message + " → ルーレットへフォールバック ***";
					global::CP.LogUtility.LogError($"[HFSM] 行動抽選中に例外が発生しました。ルーレットへフォールバックします: {ex}");
					goto IL_0203;
				}
				if (nPCObjectivePlan != null)
				{
					TransitionToPlan(nPCObjectivePlan);
					return;
				}
			}
			IL_0203:
			TransitionToUpper(DecideUpperState());
		}

		private void TransitionToPlan(NPCObjectivePlan plan)
		{
			int transitionsThisFrame = _transitionsThisFrame;
			_transitionsThisFrame = transitionsThisFrame + 1;
			if (transitionsThisFrame + 1 < 3)
			{
				_upperState = plan.CreateUpper?.Invoke();
				if (_upperState == null)
				{
					_currentPhase = HFSMPhase.Inactive;
					_inactiveElapsedTime = 0f;
					return;
				}
				_lowerStateFactoryOverride = plan.CreateLowerOverride;
				string text = $"Upper開始(plan): {_upperState.GetType().Name} transitions={_transitionsThisFrame} pos={_presenter.Position}";
				_upperState.Enter();
				_currentPhase = HFSMPhase.Upper;
			}
			else
			{
				string text2 = $"*** 遷移上限超過! transitions={transitionsThisFrame + 1} → Inactive化 ***";
				_currentPhase = HFSMPhase.Inactive;
				_inactiveElapsedTime = 0f;
			}
		}

		private void TransitionToUpper(NPCUpperStateType stateType)
		{
			int transitionsThisFrame = _transitionsThisFrame;
			_transitionsThisFrame = transitionsThisFrame + 1;
			if (transitionsThisFrame + 1 < 3)
			{
				_upperState = _upperStateFactory?.Invoke(stateType);
				if (_upperState != null)
				{
					string text = $"Upper開始: {_upperState.GetType().Name} (requested={stateType}) transitions={_transitionsThisFrame} pos={_presenter.Position}";
					_upperState.Enter();
					_currentPhase = HFSMPhase.Upper;
				}
				else
				{
					string text2 = $"*** UpperStateFactory returned null for {stateType} → Inactive化 ***";
					_currentPhase = HFSMPhase.Inactive;
					_inactiveElapsedTime = 0f;
				}
			}
			else
			{
				string text2 = $"*** 遷移上限超過! transitions={transitionsThisFrame + 1} → Inactive化 ***";
				_currentPhase = HFSMPhase.Inactive;
				_inactiveElapsedTime = 0f;
			}
		}

		private bool IsTalkingState()
		{
			NPCActionModel nPCActionModel = ActionModel;
			if (nPCActionModel != null)
			{
				return nPCActionModel.CurrentStateType == NPCActionStateType.Talk;
			}
			return false;
		}

		private bool IsLowerStateRunningPhase()
		{
			return (uint)(_currentPhase + -1) < 2u;
		}

		private bool IsMoveFailedResult(NPCUpperStateResult result)
		{
			return result.MoveStatus != AvatarMoveStatus.Success;
		}

		private void ExitCurrentStates()
		{
			NPCUpperStateBase upperState = _upperState;
			if (upperState != null)
			{
				try
				{
					upperState.Exit();
				}
				catch (global::System.Exception arg)
				{
					global::CP.LogUtility.LogError($"[HFSM] UpperState({_upperState.GetType().Name})のExitで例外が発生しました: {arg}");
				}
				_upperState = null;
			}
			NPCLowerStateBase lowerState = _lowerState;
			if (lowerState != null)
			{
				try
				{
					lowerState.Exit();
				}
				catch (global::System.Exception arg2)
				{
					global::CP.LogUtility.LogError($"[HFSM] LowerState({_lowerState.GetType().Name})のExitで例外が発生しました: {arg2}");
				}
				_lowerState = null;
			}
		}

		private NPCUpperStateType DecideUpperState()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCHFSMController.UpperStateWeightEntry> upperStateWeights = _upperStateWeights;
			int count = upperStateWeights.Count;
			if (count != 0)
			{
				float num4;
				if (count >= 1)
				{
					int num = 0;
					float num2 = 0f;
					UpperStateWeightEntry upperStateWeightEntry;
					while (true)
					{
						upperStateWeightEntry = upperStateWeights[num];
						upperStateWeights = _upperStateWeights;
						if (num + 1 >= upperStateWeights.Count)
						{
							break;
						}
						int num3 = num + 1;
						num2 += upperStateWeightEntry.Weight;
						num = num3;
					}
					num4 = num2 + upperStateWeightEntry.Weight;
				}
				else
				{
					num4 = 0f;
				}
				if (num4 <= 0f)
				{
					return NPCUpperStateType.RandomWalk;
				}
				float num5 = UnityEngine.Random.Range(0f, num4);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCHFSMController.UpperStateWeightEntry> upperStateWeights2 = _upperStateWeights;
				int num6 = 0;
				float num7 = 0f;
				int count2;
				while (true)
				{
					count2 = upperStateWeights2.Count;
					if (num6 >= count2)
					{
						break;
					}
					UpperStateWeightEntry upperStateWeightEntry2 = upperStateWeights2[num6];
					if (!(num5 <= num7 + upperStateWeightEntry2.Weight))
					{
						upperStateWeights2 = _upperStateWeights;
						if (upperStateWeights2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						int num8 = num6 + 1;
						num7 += upperStateWeightEntry2.Weight;
						num6 = num8;
						continue;
					}
					string text = $"DecideUpperState: {_upperStateWeights[num6].StateType} (rand={num5:F2}/{num4:F1})";
					return _upperStateWeights[num6].StateType;
				}
				UpperStateWeightEntry upperStateWeightEntry3 = upperStateWeights2[count2 + -1];
				string text2 = $"DecideUpperState: fallback → {upperStateWeightEntry3.StateType}";
				return upperStateWeightEntry3.StateType;
			}
			return NPCUpperStateType.RandomWalk;
		}

		private NPCLowerStateBase DecideLowerState(NPCUpperStateResult result)
		{
			NPCLowerStateBase nPCLowerStateBase = _lowerStateFactory?.Invoke(result);
			if (nPCLowerStateBase == null)
			{
				nPCLowerStateBase = new IdleLowerState(_presenter, _model, result);
			}
			return nPCLowerStateBase;
		}
	}
}
